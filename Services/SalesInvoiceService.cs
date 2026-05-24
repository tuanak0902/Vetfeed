using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;

namespace Vetfeed.Services;

public class SalesInvoiceService : ISalesInvoiceService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryService _inventoryService;
    private readonly IStoreProvider _storeProvider;
    private readonly IDebtService _debtService;

    public SalesInvoiceService(
        IUnitOfWork unitOfWork,
        IInventoryService inventoryService,
        IStoreProvider storeProvider,
        IDebtService debtService)
    {
        _unitOfWork = unitOfWork;
        _inventoryService = inventoryService;
        _storeProvider = storeProvider;
        _debtService = debtService;
    }

    public async Task<SalesInvoiceDto> CreateInvoiceAsync(CreateSalesInvoiceDto createDto)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            // 1. Minimal Validation: Customer Existence
            var customer = await _unitOfWork.Customers.GetByIdAsync(createDto.CustomerId);
            if (customer == null)
            {
                throw new Exception("Customer not found.");
            }

            // 2. Initialize Invoice
            var storeId = _storeProvider.StoreId ?? Guid.Empty;
            var invoice = new SalesInvoice
            {
                Id = Guid.NewGuid(),
                StoreId = storeId,
                SalesInvoiceCode = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",
                CustomerId = createDto.CustomerId,
                SaleDate = createDto.SaleDate,
                PaymentMethod = createDto.PaymentMethod,
                DepositAmount = createDto.DepositAmount,
                DueDate = createDto.DueDate,
                Notes = createDto.Notes
            };

            decimal subtotal = 0;
            var invoiceItems = new List<SalesInvoiceItem>();

            // 3. Process each item: batch must be provided and validated
            foreach (var itemDto in createDto.Items)
            {
                var product = await _unitOfWork.Products.GetWithDetailsAsync(itemDto.ProductId);
                if (product == null)
                {
                    throw new Exception($"Product {itemDto.ProductId} not found.");
                }

                // Validate batch exists and belongs to product
                var batch = await _unitOfWork.Batches.GetByIdAsync(itemDto.BatchId);
                if (batch == null)
                {
                    throw new Exception($"Batch {itemDto.BatchId} not found.");
                }
                if (batch.ProductId != itemDto.ProductId)
                {
                    throw new Exception($"Batch {itemDto.BatchId} does not belong to product {itemDto.ProductId}.");
                }

                // Check expiry
                if (batch.ExpiryDate < DateTime.UtcNow)
                {
                    throw new Exception($"Batch {itemDto.BatchId} is expired.");
                }

                var saleUnit = itemDto.Unit?.Trim();
                if (string.IsNullOrWhiteSpace(saleUnit))
                {
                    throw new Exception($"Sale unit is required for product {product.ProductName}.");
                }

                decimal conversionRate = 1;
                if (product.BaseUnit != saleUnit)
                {
                    var conversion = product.UnitConversions
                        .FirstOrDefault(u => u.ImportUnit == saleUnit);

                    if (conversion == null)
                    {
                        throw new Exception($"Unit conversion from {saleUnit} to {product.BaseUnit} not found for product {product.ProductName}.");
                    }

                    conversionRate = conversion.ConversionRate;
                }

                var convertedQuantity = itemDto.Quantity * conversionRate;

                // Compute line total
                var itemTotal = itemDto.Quantity * itemDto.UnitPrice;
                subtotal += itemTotal;

                // Decrease stock for the specified warehouse + batch
                await _inventoryService.DecreaseStockAsync(
                    createDto.WarehouseId,
                    itemDto.ProductId,
                    itemDto.BatchId,
                    convertedQuantity,
                    invoice.Id,
                    $"Sales Invoice: {invoice.SalesInvoiceCode}"
                );

                var item = new SalesInvoiceItem
                {
                    Id = Guid.NewGuid(),
                    SalesInvoiceId = invoice.Id,
                    ProductId = itemDto.ProductId,
                    WarehouseId = createDto.WarehouseId,
                    BatchId = itemDto.BatchId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    SaleUnit = saleUnit,
                    ConvertedQuantity = convertedQuantity,
                    Notes = itemDto.Notes
                };

                invoiceItems.Add(item);
            }

            // 4. Final Calculations
            invoice.SubtotalAmount = subtotal;
            invoice.DiscountPercent = createDto.DiscountPercent;
            invoice.DiscountAmount = subtotal * (createDto.DiscountPercent / 100);

            if (invoice.DiscountAmount > subtotal)
            {
                throw new Exception("Discount cannot exceed subtotal.");
            }

            invoice.FinalAmount = invoice.SubtotalAmount - invoice.DiscountAmount;

            if (invoice.FinalAmount < 0)
            {
                throw new Exception("Final amount cannot be negative.");
            }

            if (invoice.DepositAmount < 0)
            {
                throw new Exception("Deposit amount cannot be negative.");
            }

            if (invoice.DepositAmount > invoice.FinalAmount)
            {
                throw new Exception("Deposit amount cannot be greater than final amount.");
            }

            invoice.DebtAmount = invoice.FinalAmount - invoice.DepositAmount;
            invoice.PaymentStatus = invoice.DebtAmount == 0
                ? PaymentStatusEnum.PAID
                : PaymentStatusEnum.UNPAID;

            if (invoice.PaymentMethod != PaymentMethodEnum.DEBT && invoice.DebtAmount > 0)
            {
                throw new Exception("Only DEBT payment method can have an unpaid amount. Please pay in full or choose DEBT.");
            }

            if (invoice.PaymentMethod == PaymentMethodEnum.DEBT && invoice.DebtAmount == 0)
            {
                throw new Exception("DEBT payment method requires an unpaid amount. Please choose CASH or BANK_TRANSFER for a fully paid invoice.");
            }

            if (invoice.DueDate.HasValue && invoice.DueDate.Value.Date < invoice.SaleDate.Date)
            {
                throw new Exception("Due date cannot be before sale date.");
            }

            // 5. Save
            invoice.SalesInvoiceItems = invoiceItems;
            await _unitOfWork.SalesInvoices.AddAsync(invoice);
            foreach (var item in invoiceItems)
            {
                await _unitOfWork.SalesInvoiceItems.AddAsync(item);
            }

            // 6. Record debt if customer didn't pay in full
            if (invoice.DebtAmount > 0)
            {
                await _debtService.RecordDebtChangeAsync(
                    entityType: Enums.EntityTypeEnum.CUSTOMER,
                    entityId: invoice.CustomerId,
                    storeId: storeId,
                    changeAmount: invoice.DebtAmount,
                    referenceId: invoice.Id,
                    notes: $"Debt from invoice {invoice.SalesInvoiceCode}",
                    dueDate: createDto.DueDate);
            }

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            return MapToDto(invoice);
        }
        catch (Exception)
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<SalesInvoiceDto?> GetByIdAsync(Guid id)
    {
        var invoice = await _unitOfWork.SalesInvoices.GetByIdWithItemsAsync(id);
        if (invoice == null) return null;
        return MapToDto(invoice);
    }

    public async Task<PaginatedList<SalesInvoiceDto>> GetInvoicesAsync(SalesInvoiceFilterDto filter)
    {
        var paged = await _unitOfWork.SalesInvoices.GetPagedAsync(filter);
        var dtoItems = paged.Items.Select(MapToDto).ToList();
        return new PaginatedList<SalesInvoiceDto>
        {
            Items = dtoItems,
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    private SalesInvoiceDto MapToDto(SalesInvoice invoice)
    {
        var dto = new SalesInvoiceDto
        {
            Id = invoice.Id,
            SalesInvoiceCode = invoice.SalesInvoiceCode,
            CustomerId = invoice.CustomerId,
            SaleDate = invoice.SaleDate,
            SubtotalAmount = invoice.SubtotalAmount,
            DiscountPercent = invoice.DiscountPercent,
            DiscountAmount = invoice.DiscountAmount,
            FinalAmount = invoice.FinalAmount,
            PaymentMethod = invoice.PaymentMethod,
            PaymentStatus = invoice.PaymentStatus,
            DepositAmount = invoice.DepositAmount,
            DebtAmount = invoice.DebtAmount,
            Items = invoice.SalesInvoiceItems?.Select(i => new SalesInvoiceItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                SaleUnit = i.SaleUnit
            }).ToList() ?? new List<SalesInvoiceItemDto>()
        };

        return dto;
    }
}
