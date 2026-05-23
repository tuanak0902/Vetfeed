using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Helpers;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;

namespace Vetfeed.Services;

public class TransferService : ITransferService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IInventoryService _inventoryService;
    private readonly IStoreProvider _storeProvider;

    public TransferService(IUnitOfWork unitOfWork, IInventoryService inventoryService, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _inventoryService = inventoryService;
        _storeProvider = storeProvider;
    }

    public async Task<ApiResponse<WarehouseTransferDto>> CreateTransferAsync(CreateWarehouseTransferDto createDto)
    {
        var response = new ApiResponse<WarehouseTransferDto>();


        try
        {
            await _unitOfWork.BeginTransactionAsync();

            var transfer = new WarehouseTransfer
            {
                Id = Guid.NewGuid(),
                StoreId = _storeProvider.StoreId ?? Guid.Empty,
                TransferCode = $"TRF-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",
                FromWarehouseId = createDto.FromWarehouseId,
                ToWarehouseId = createDto.ToWarehouseId,
                TransferDate = createDto.TransferDate,
                Notes = createDto.Notes,
                CreatedAt = DateTime.UtcNow
            };


            await _unitOfWork.WarehouseTransfers.AddAsync(transfer);

            foreach (var itemDto in createDto.Items)
            {
                var item = new WarehouseTransferItem
                {
                    Id = Guid.NewGuid(),
                    WarehouseTransferId = transfer.Id,
                    BatchId = itemDto.BatchId,
                    TransferQuantity = itemDto.Quantity,
                    Status = WarehouseTransferItemStatusEnum.RECEIVED, // For now, simple immediate transfer
                    Notes = $"Transfer item via {transfer.TransferCode}"
                };

                await _unitOfWork.WarehouseTransferItems.AddAsync(item);

                // Domain Logic: Shared Inventory Mutation
                await _inventoryService.TransferStockAsync(
                    transfer.FromWarehouseId,
                    transfer.ToWarehouseId,
                    itemDto.ProductId,
                    itemDto.BatchId,
                    itemDto.Quantity,
                    transfer.Id,
                    $"Warehouse Transfer: {transfer.TransferCode}"
                );
            }

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            response.Data = new WarehouseTransferDto 
            { 
                Id = transfer.Id,
                TransferCode = transfer.TransferCode,
                FromWarehouseId = transfer.FromWarehouseId,
                ToWarehouseId = transfer.ToWarehouseId,
                TransferDate = transfer.TransferDate
            };

            response.Message = "Transfer created successfully.";
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            response.Success = false;
            response.Message = ex.Message;
        }

        return response;
    }


    public Task<ApiResponse<WarehouseTransferDto>> GetByIdAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<ApiResponse<IEnumerable<WarehouseTransferDto>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

}
