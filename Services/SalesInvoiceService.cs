using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Helpers;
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


    public async Task<ApiResponse<SalesInvoiceDto>> CreateInvoiceAsync(CreateSalesInvoiceDto createDto)
    {
        var response = new ApiResponse<SalesInvoiceDto>();
        
        try
        {
            await _unitOfWork.BeginTransactionAsync();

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
                PaymentStatus = PaymentStatusEnum.UNPAID,
                DepositAmount = createDto.DepositAmount,
                Notes = createDto.Notes
            };

            decimal subtotal = 0;
            var invoiceItems = new List<SalesInvoiceItem>();

            // 3. Process each item: batch must be provided and validated
            foreach (var itemDto in createDto.Items)
            {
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

                // Compute line total
                var itemTotal = itemDto.Quantity * itemDto.UnitPrice;
                subtotal += itemTotal;

                // Decrease stock for the specified warehouse + batch
                await _inventoryService.DecreaseStockAsync(
                    createDto.WarehouseId,
                    itemDto.ProductId,
                    itemDto.BatchId,
                    itemDto.Quantity,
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
                    SaleUnit = itemDto.Unit,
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
            invoice.DebtAmount = invoice.FinalAmount - invoice.DepositAmount;

            // 5. Save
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

            response.Data = new SalesInvoiceDto
            {
                Id = invoice.Id,
                SalesInvoiceCode = invoice.SalesInvoiceCode,
                FinalAmount = invoice.FinalAmount,
                DebtAmount = invoice.DebtAmount
            };
            response.Message = "Sales invoice created successfully.";
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }


    public Task<ApiResponse<SalesInvoiceDto>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }
}
