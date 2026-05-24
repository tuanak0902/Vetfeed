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
                Status = ImportReceiptStatusEnum.PENDING,
                Notes = dto.Notes,
                UpdatedAt = DateTime.UtcNow
            };

            decimal totalAmount = 0;

            // 3. Process Items
            var receiptItems = new List<ImportReceiptItem>();
            if (dto.Items == null || !dto.Items.Any())
                throw new Exception("Import receipt must contain at least one item.");

            foreach (var itemDto in dto.Items)
            {
                // Validate Product
                var product = await _unitOfWork.Products.GetByIdAsync(itemDto.ProductId);
                if (product == null) throw new Exception($"Product with ID {itemDto.ProductId} not found.");

                // Validate that this supplier actually supplies this product
                var supplierProduct = await _unitOfWork.SupplierProducts
                    .GetBySupplierAndProductAsync(dto.SupplierId, itemDto.ProductId);
                if (supplierProduct == null)
                    throw new Exception($"Product \"{product.ProductName}\" is not supplied by the selected supplier.");
                if (supplierProduct.Status != Vetfeed.Enums.SupplierProductStatusEnum.ACTIVE)
                    throw new Exception($"Product \"{product.ProductName}\" is currently inactive for the selected supplier.");

                if (itemDto.Quantity <= 0)
                    throw new Exception("Quantity must be greater than 0.");

                if (itemDto.UnitPrice <= 0)
                    throw new Exception("Unit price must be greater than 0.");

                // Check for Unit Conversion
                decimal conversionRate = 1;
                if (product.BaseUnit != itemDto.ImportUnit)
                {
                    var conversion = await _unitOfWork.UnitConversions.GetByProductAndImportUnitAsync(itemDto.ProductId, itemDto.ImportUnit);
                    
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

                // 5. Stock is NOT increased here — only when the receipt is APPROVED.
            }

            receipt.TotalAmount = totalAmount;
            receipt.PaidAmount = dto.PaidAmount;
            receipt.DebtAmount = totalAmount - dto.PaidAmount;
            receipt.PaymentMethod = dto.PaymentMethod;

            // Only DEBT is allowed to carry an unpaid balance.
            if (dto.PaidAmount < 0)
                throw new Exception("Paid amount cannot be negative.");

            if (receipt.DebtAmount < 0)
                throw new Exception("Paid amount cannot be greater than total amount.");

            if (dto.PaymentMethod != Vetfeed.Enums.PaymentMethodEnum.DEBT && receipt.DebtAmount > 0)
                throw new Exception("Only DEBT payment method can have an unpaid amount. Please pay in full or choose DEBT.");

            await _unitOfWork.ImportReceipts.AddAsync(receipt);

            foreach (var item in receiptItems)
            {
                await _unitOfWork.ImportReceiptItems.AddAsync(item);
            }

            // Debt is NOT recorded here — a PENDING receipt carries no financial obligation yet.
            // Debt is committed to the ledger only when the receipt is APPROVED.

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

    public async Task<ImportReceiptDto> UpdateImportAsync(Guid id, ImportReceiptUpdateDto dto)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var receipt = await _unitOfWork.ImportReceipts.GetByIdAsync(id)
                ?? throw new Exception("Import receipt not found.");

            if (receipt.Status != ImportReceiptStatusEnum.PENDING)
            {
                throw new InvalidOperationException(
                    "Only PENDING receipts can be modified.");
            }

            // Validate supplier
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(dto.SupplierId)
                ?? throw new Exception($"Supplier with ID {dto.SupplierId} not found.");

            // Validate warehouse
            var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(dto.WarehouseId)
                ?? throw new Exception($"Warehouse with ID {dto.WarehouseId} not found.");

            // Update header fields
            receipt.SupplierId = dto.SupplierId;
            receipt.WarehouseId = dto.WarehouseId;
            receipt.Notes = dto.Notes;
            receipt.PaidAmount = dto.PaidAmount;
            receipt.PaymentMethod = dto.PaymentMethod;
            receipt.DebtAmount = receipt.TotalAmount - dto.PaidAmount;
            receipt.UpdatedAt = DateTime.UtcNow;

            // Only DEBT is allowed to carry an unpaid balance.
            if (dto.PaidAmount < 0)
                throw new Exception("Paid amount cannot be negative.");

            if (receipt.DebtAmount < 0)
                throw new Exception("Paid amount cannot be greater than total amount.");

            if (dto.PaymentMethod != Vetfeed.Enums.PaymentMethodEnum.DEBT && receipt.DebtAmount > 0)
                throw new Exception("Only DEBT payment method can have an unpaid amount. Please pay in full or choose DEBT.");

            _unitOfWork.ImportReceipts.Update(receipt);
            // No debt ledger entry while still PENDING — debt is committed on Approve.

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            return await GetImportByIdAsync(receipt.Id) ?? throw new Exception("Error retrieving updated receipt.");
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<ImportReceiptDto> ApproveImportAsync(Guid id)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var receipt = await _unitOfWork.ImportReceipts.GetByIdAsync(id)
                ?? throw new Exception("Import receipt not found.");

            var approved = await _unitOfWork.ImportReceipts.TryApproveAsync(id);

            if (!approved)
                throw new InvalidOperationException("Only PENDING receipts can be approved.");
            receipt = await _unitOfWork.ImportReceipts.GetByIdAsync(id)
                ?? throw new Exception("Import receipt not found.");

            // Increase stock for each item in the receipt
            var items = (await _unitOfWork.ImportReceiptItems.GetAllAsync())
                .Where(i => i.ImportReceiptId == receipt.Id)
                .ToList();

            foreach (var item in items)
            {
                var batch = await _unitOfWork.Batches.GetByIdAsync(item.BatchId)
                    ?? throw new Exception($"Batch with ID {item.BatchId} not found.");

                await _inventoryService.IncreaseStockAsync(
                    receipt.WarehouseId,
                    batch.ProductId,
                    batch.Id,
                    item.ConvertedQuantity,
                    receipt.Id,
                    $"Approved import from {receipt.ImportReceiptCode}");
            }

            receipt.UpdatedAt = DateTime.UtcNow;

            // Record the true unpaid amount (TotalAmount - PaidAmount) to the debt ledger.
            decimal debtToRecord = receipt.DebtAmount;

            if (debtToRecord > 0)
            {
                await _debtService.RecordDebtChangeAsync(
                    entityType: Vetfeed.Enums.EntityTypeEnum.SUPPLIER,
                    entityId: receipt.SupplierId,
                    storeId: receipt.StoreId,
                    changeAmount: debtToRecord,
                    referenceId: receipt.Id,
                    notes: $"Debt from approved import receipt {receipt.ImportReceiptCode}");
            }

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            return await GetImportByIdAsync(receipt.Id) ?? throw new Exception("Error retrieving approved receipt.");
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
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
