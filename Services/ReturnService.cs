using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Helpers;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;

namespace Vetfeed.Services;

public class ReturnService : IReturnService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryService _inventoryService;
    private readonly IStoreProvider _storeProvider;

    public ReturnService(IUnitOfWork unitOfWork, IInventoryService inventoryService, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _inventoryService = inventoryService;
        _storeProvider = storeProvider;
    }

    public async Task<ApiResponse<ReturnReceiptDto>> CreateReturnAsync(CreateReturnReceiptDto createDto)
    {
        var response = new ApiResponse<ReturnReceiptDto>();


        try
        {
            await _unitOfWork.BeginTransactionAsync();

            // 1. Get SalesInvoice to link customer
            var invoice = await _unitOfWork.SalesInvoices.GetByIdAsync(createDto.SalesInvoiceId);
            if (invoice == null)

            {
                throw new Exception("Sales invoice not found.");
            }

            var returnReceipt = new ReturnReceipt
            {
                Id = Guid.NewGuid(),
                StoreId = _storeProvider.StoreId ?? Guid.Empty,
                ReturnReceiptCode = $"RET-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",
                ReturnDate = createDto.ReturnDate,
                SalesInvoiceId = createDto.SalesInvoiceId,
                CustomerId = invoice.CustomerId,
                Reason = createDto.Reason,
                RefundMethod = createDto.RefundMethod,
                TotalAmount = createDto.Items.Sum(i => i.Quantity * i.RefundUnitPrice)
            };

            await _unitOfWork.ReturnReceipts.AddAsync(returnReceipt);

            foreach (var itemDto in createDto.Items)
            {
                var item = new ReturnReceiptItem
                {
                    Id = Guid.NewGuid(),
                    ReturnReceiptId = returnReceipt.Id,
                    BatchId = itemDto.BatchId,
                    ReturnQuantity = itemDto.Quantity,
                    RefundUnitPrice = itemDto.RefundUnitPrice,
                    ReturnUnit = itemDto.Unit,
                    Notes = itemDto.Notes
                };

                await _unitOfWork.ReturnReceiptItems.AddAsync(item);

                // Domain Logic: Increase stock upon return
                await _inventoryService.IncreaseStockAsync(
                    itemDto.WarehouseId,
                    itemDto.ProductId,
                    itemDto.BatchId,
                    itemDto.Quantity,
                    returnReceipt.Id,
                    $"Customer Return: {returnReceipt.ReturnReceiptCode}"
                );
            }


            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            response.Data = new ReturnReceiptDto 
            { 
                Id = returnReceipt.Id,
                ReturnReceiptCode = returnReceipt.ReturnReceiptCode,
                TotalAmount = returnReceipt.TotalAmount
            };
            response.Message = "Return receipt created successfully.";
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }

    public Task<ApiResponse<ReturnReceiptDto>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

}
