using Vetfeed.Models;
using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;
using Microsoft.EntityFrameworkCore;

namespace Vetfeed.Services;

public class ImportService : IImportService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoreProvider _storeProvider;
    private readonly IInventoryService _inventoryService;
    private readonly IDebtService _debtService;

    public ImportService(
        IUnitOfWork unitOfWork,
        IStoreProvider storeProvider,
        IInventoryService inventoryService,
        IDebtService debtService)
    {
        _unitOfWork = unitOfWork;
        _storeProvider = storeProvider;
        _inventoryService = inventoryService;
        _debtService = debtService;
    }

    public async Task<ImportReceiptDto> CreateImportAsync(ImportReceiptCreateDto dto)
    {
        // 1. Start DB transaction
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var storeId = _storeProvider.StoreId ?? Guid.Empty;

            // 2. Create ImportReceipt
            var receipt = new ImportReceipt
            {
                Id = Guid.NewGuid(),
                StoreId = storeId,
                ImportReceiptCode = dto.ImportReceiptCode ?? $"IMP-{DateTime.UtcNow:yyyyMMddHHmmss}",
                SupplierId = dto.SupplierId,
                WarehouseId = dto.WarehouseId,
                TotalAmount = 0, // Will sum up later
                Status = ImportReceiptStatusEnum.APPROVED, // Auto-approve for now based on requirements
                Notes = dto.Notes,
                UpdatedAt = DateTime.UtcNow
            };

            decimal totalAmount = 0;

            // 3. Process Items
            var receiptItems = new List<ImportReceiptItem>();

            foreach (var itemDto in dto.Items)
            {
                // Validate Product
                var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                if (product == null) throw new Exception($"Product with ID {itemDto.ProductId} not found.");

                // Check for Unit Conversion
                decimal conversionRate = 1;
                if (product.BaseUnit != itemDto.ImportUnit)
                {
                    var conversion = (await _unitOfWork.UnitConversions.GetAllAsync())
                        .FirstOrDefault(uc => uc.ProductId == itemDto.ProductId && uc.ImportUnit == itemDto.ImportUnit);
                    
                    if (conversion == null) 
                        throw new Exception($"Unit conversion from {itemDto.ImportUnit} to {product.BaseUnit} not found for product {product.ProductName}.");
                    
                    conversionRate = conversion.ConversionRate;
                }

                // 4. Create or update Batch (Lot)
                var batch = await _unitOfWork.Batches.GetByCodeAndProductAsync(itemDto.BatchCode, itemDto.ProductId);
                if (batch == null)
                {
                    if (itemDto.ManufactureDate >= itemDto.ExpiryDate)
                        throw new Exception($"Manufacturing date must be before expiration date for batch {itemDto.BatchCode}.");

                    batch = new Batch
                    {
                        Id = Guid.NewGuid(),
                        BatchCode = itemDto.BatchCode,
                        ProductId = itemDto.ProductId,
                        ManufactureDate = itemDto.ManufactureDate,
                        ExpiryDate = itemDto.ExpiryDate
                    };
                    await _unitOfWork.Batches.AddAsync(batch);
                }

                decimal convertedQuantity = itemDto.Quantity * conversionRate;
                decimal baseUnitPrice = itemDto.UnitPrice / conversionRate;

                var receiptItem = new ImportReceiptItem
                {
                    Id = Guid.NewGuid(),
                    ImportReceiptId = receipt.Id,
                    BatchId = batch.Id,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    ImportUnit = itemDto.ImportUnit,
                    ConvertedQuantity = convertedQuantity,
                    BaseUnitPrice = baseUnitPrice
                };

                receiptItems.Add(receiptItem);
                totalAmount += (itemDto.Quantity * itemDto.UnitPrice);

                // 5. Increase WarehouseStock & Log Movement
                await _inventoryService.IncreaseStockAsync(
                    dto.WarehouseId, 
                    itemDto.ProductId, 
                    batch.Id, 
                    convertedQuantity, 
                    receipt.Id, 
                    $"Import from {receipt.ImportReceiptCode}");
            }


            receipt.TotalAmount = totalAmount;
            receipt.PaidAmount = dto.PaidAmount;
            receipt.DebtAmount = totalAmount - dto.PaidAmount;
            receipt.PaymentMethod = dto.PaymentMethod;

            await _unitOfWork.ImportReceipts.AddAsync(receipt);

            foreach (var item in receiptItems)
            {
                await _unitOfWork.ImportReceiptItems.AddAsync(item);
            }

            // Record supplier debt if not fully paid
            if (receipt.DebtAmount > 0)
            {
                await _debtService.RecordDebtChangeAsync(
                    entityType: Vetfeed.Enums.EntityTypeEnum.SUPPLIER,
                    entityId: receipt.SupplierId,
                    storeId: storeId,
                    changeAmount: receipt.DebtAmount,
                    referenceId: receipt.Id,
                    notes: $"Debt from import receipt {receipt.ImportReceiptCode}",
                    dueDate: dto.DueDate);
            }

            // 7. Commit
            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            return await GetImportByIdAsync(receipt.Id) ?? throw new Exception("Error retrieving created receipt.");
        }
        catch (Exception)
        {
            // 8. Rollback
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<PaginatedList<ImportReceiptDto>> GetImportsAsync(ImportFilterDto filter)
    {
        var query = (await _unitOfWork.ImportReceipts.GetAllAsync()).AsQueryable();

        if (filter.SupplierId.HasValue) query = query.Where(r => r.SupplierId == filter.SupplierId.Value);
        if (filter.WarehouseId.HasValue) query = query.Where(r => r.WarehouseId == filter.WarehouseId.Value);
        if (filter.Status.HasValue) query = query.Where(r => r.Status == filter.Status.Value);
        if (filter.FromDate.HasValue) query = query.Where(r => r.UpdatedAt >= filter.FromDate.Value);
        if (filter.ToDate.HasValue) query = query.Where(r => r.UpdatedAt <= filter.ToDate.Value);

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            query = query.Where(r => r.ImportReceiptCode != null && r.ImportReceiptCode.ToLower().Contains(keyword));
        }

        var totalCount = query.Count();
        var paged = query.OrderByDescending(r => r.UpdatedAt)
                         .Skip((filter.PageNumber - 1) * filter.PageSize)
                         .Take(filter.PageSize)
                         .ToList();

        var dtos = new List<ImportReceiptDto>();
        foreach (var r in paged)
        {
            dtos.Add(await MapToDto(r));
        }

        return new PaginatedList<ImportReceiptDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<ImportReceiptDto?> GetImportByIdAsync(Guid id)
    {
        var receipt = await _unitOfWork.ImportReceipts.GetByIdAsync(id);
        if (receipt == null) return null;

        return await MapToDto(receipt);
    }

    private async Task<ImportReceiptDto> MapToDto(ImportReceipt r)
    {
        var supplier = await _unitOfWork.Suppliers.GetByIdAsync(r.SupplierId);
        var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(r.WarehouseId);
        
        // This is a bit inefficient, but following the simple pattern for now
        var items = (await _unitOfWork.ImportReceiptItems.GetAllAsync())
                    .Where(i => i.ImportReceiptId == r.Id)
                    .Select(i => new ImportReceiptItemDto
                    {
                        Id = i.Id,
                        ProductId = Guid.Empty, // Placeholder as we need to fetch batch -> product
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        ImportUnit = i.ImportUnit,
                        ConvertedQuantity = i.ConvertedQuantity,
                        BaseUnitPrice = i.BaseUnitPrice
                    }).ToList();

        // Hydrate items with batch/product info
        foreach (var item in items)
        {
            var receiptItem = (await _unitOfWork.ImportReceiptItems.GetByIdAsync(item.Id));
            if (receiptItem != null)
            {
                var batch = await _unitOfWork.Batches.GetByIdAsync(receiptItem.BatchId);
                if (batch != null)
                {
                    item.BatchCode = batch.BatchCode;
                    item.ManufactureDate = batch.ManufactureDate;
                    item.ExpiryDate = batch.ExpiryDate;
                    item.ProductId = batch.ProductId;
                    var prod = await _unitOfWork.Products.GetByIdAsync(batch.ProductId);
                    item.ProductName = prod?.ProductName;
                    item.ProductCode = prod?.ProductCode;
                }
            }
        }

        return new ImportReceiptDto
        {
            Id = r.Id,
            ImportReceiptCode = r.ImportReceiptCode,
            SupplierId = r.SupplierId,
            SupplierName = supplier?.SupplierName,
            WarehouseId = r.WarehouseId,
            WarehouseName = warehouse?.WarehouseName,
            TotalAmount = r.TotalAmount,
            PaidAmount = r.PaidAmount,
            DebtAmount = r.DebtAmount,
            PaymentMethod = r.PaymentMethod,
            Status = r.Status,
            Notes = r.Notes,
            UpdatedAt = r.UpdatedAt,
            Items = items
        };
    }
}
