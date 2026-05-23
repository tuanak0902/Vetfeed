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

            // 3. Process Items with FEFO
            foreach (var itemDto in createDto.Items)
            {
                // 3a. Allocate Batches using FEFO
                var allocations = await _inventoryService.AllocateFEFOAsync(createDto.WarehouseId, itemDto.ProductId, itemDto.Quantity);

                foreach (var allocation in allocations)
                {
                    var itemTotal = allocation.Quantity * itemDto.UnitPrice;
                    subtotal += itemTotal;

                    // 3b. Decrease Stock for this specific batch
                    await _inventoryService.DecreaseStockAsync(
                        createDto.WarehouseId,
                        itemDto.ProductId,
                        allocation.BatchId,
                        allocation.Quantity,
                        invoice.Id,
                        $"Sales Invoice: {invoice.SalesInvoiceCode}"
                    );

                    // 3c. Create Invoice Item linked to specific batch
                    var item = new SalesInvoiceItem
                    {
                        Id = Guid.NewGuid(),
                        SalesInvoiceId = invoice.Id,
                        ProductId = itemDto.ProductId,
                        WarehouseId = createDto.WarehouseId,
                        BatchId = allocation.BatchId,
                        Quantity = allocation.Quantity,
                        UnitPrice = itemDto.UnitPrice,
                        SaleUnit = itemDto.Unit,
                        Notes = itemDto.Notes
                    };

                    invoiceItems.Add(item);
                }
            }


            // 4. Final Calculations
            invoice.SubtotalAmount = subtotal;
            invoice.DiscountPercent = createDto.DiscountPercent;
            invoice.DiscountAmount = subtotal * (createDto.DiscountPercent / 100);
            invoice.FinalAmount = invoice.SubtotalAmount - invoice.DiscountAmount;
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
