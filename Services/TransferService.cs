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

    public async Task<WarehouseTransferDto> CreateTransferAsync(CreateWarehouseTransferDto createDto)
    {
        // Validate basic rules
        if (createDto.FromWarehouseId == createDto.ToWarehouseId)
            throw new ArgumentException("FromWarehouseId must be different from ToWarehouseId.");

        if (createDto.Items == null || !createDto.Items.Any())
            throw new ArgumentException("Transfer must contain at least one item.");

        var duplicateBatches = createDto.Items.GroupBy(i => i.BatchId).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        if (duplicateBatches.Any())
            throw new ArgumentException("BatchId must be unique per transfer.");

        if (createDto.Items.Any(i => i.Quantity <= 0))
            throw new ArgumentException("All transfer quantities must be greater than zero.");

        // Check availability in source warehouse (batched query)
        var batchIds = createDto.Items.Select(i => i.BatchId).Distinct().ToList();
        var inventories = (await _unitOfWork.Inventories.GetByWarehouseAndBatchIdsAsync(createDto.FromWarehouseId, batchIds))
            .ToDictionary(i => i.BatchId, i => i);

        var shortages = new List<string>();
        foreach (var item in createDto.Items)
        {
            if (!inventories.TryGetValue(item.BatchId, out var inv) || inv.BaseQuantity < item.Quantity)
            {
                var available = inv?.BaseQuantity ?? 0;
                shortages.Add($"Batch {item.BatchId} has {available} available, requested {item.Quantity}.");
            }
        }

        if (shortages.Any())
            throw new ArgumentException("Insufficient stock: " + string.Join("; ", shortages));

        // Persist transfer as PENDING (no stock mutation yet)
        var transfer = new WarehouseTransfer
        {
            Id = Guid.NewGuid(),
            StoreId = _storeProvider.StoreId ?? Guid.Empty,
            TransferCode = $"TRF-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",
            FromWarehouseId = createDto.FromWarehouseId,
            ToWarehouseId = createDto.ToWarehouseId,
            TransferDate = createDto.TransferDate,
            Status = WarehouseTransferStatusEnum.PENDING,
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
                Notes = $"Transfer item via {transfer.TransferCode}"
            };

            await _unitOfWork.WarehouseTransferItems.AddAsync(item);
        }

        await _unitOfWork.CompleteAsync();

        return new WarehouseTransferDto
        {
            Id = transfer.Id,
            TransferCode = transfer.TransferCode ?? string.Empty,
            FromWarehouseId = transfer.FromWarehouseId,
            ToWarehouseId = transfer.ToWarehouseId,
            TransferDate = transfer.TransferDate
        };
    }

    public async Task<WarehouseTransferDto> ConfirmTransferAsync(Guid id)
    {
        var transfer = await _unitOfWork.WarehouseTransfers.GetByIdWithItemsAsync(id);
        if (transfer == null)
            throw new KeyNotFoundException("Transfer not found.");

        if (transfer.Status == WarehouseTransferStatusEnum.CANCELLED)
            throw new ArgumentException("Cannot confirm a cancelled transfer.");

        // Idempotency and transactional application
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var outMovements = (await _unitOfWork.StockMovements.GetByReferenceIdAndTypeAsync(transfer.Id, StockMovementTypeEnum.TRANSFER_OUT)).ToList();

            var items = transfer.WarehouseTransferItems?.ToList() ?? new List<WarehouseTransferItem>();

            if (outMovements.Any())
            {
                // If fully applied and matches items -> idempotent success
                if (outMovements.Count == items.Count)
                {
                    bool mismatch = false;
                    foreach (var it in items)
                    {
                        var mv = outMovements.FirstOrDefault(m => m.BatchId == it.BatchId);
                        if (mv == null || Math.Abs(mv.Quantity) != it.TransferQuantity)
                        {
                            mismatch = true;
                            break;
                        }
                    }

                    if (!mismatch)
                    {
                        transfer.Status = WarehouseTransferStatusEnum.RECEIVED;
                        await _unitOfWork.CompleteAsync();
                        await _unitOfWork.CommitTransactionAsync();
                        return MapToDto(transfer);
                    }
                }

                await _unitOfWork.RollbackTransactionAsync();
                throw new InvalidOperationException("Partial or inconsistent stock movements detected for this transfer. Manual intervention required.");
            }

            // Re-check availability inside transaction (batched)
            var batchIds = items.Select(i => i.BatchId).Distinct().ToList();
            var inventories = (await _unitOfWork.Inventories.GetByWarehouseAndBatchIdsAsync(transfer.FromWarehouseId, batchIds))
                .ToDictionary(i => i.BatchId, i => i);

            foreach (var it in items)
            {
                if (!inventories.TryGetValue(it.BatchId, out var inv) || inv.BaseQuantity < it.TransferQuantity)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw new ArgumentException($"Insufficient stock for batch {it.BatchId}.");
                }
            }

            // Apply stock movements (no SaveChanges inside inventory service)
            foreach (var it in items)
            {
                var productId = it.Batch?.ProductId ?? Guid.Empty;
                await _inventoryService.DecreaseStockForTransferAsync(transfer.FromWarehouseId, productId, it.BatchId, it.TransferQuantity, transfer.Id, $"Warehouse Transfer: {transfer.TransferCode}");
                await _inventoryService.IncreaseStockForTransferAsync(transfer.ToWarehouseId, productId, it.BatchId, it.TransferQuantity, transfer.Id, $"Warehouse Transfer: {transfer.TransferCode}");
                // item-level statuses are not tracked; only transfer-level status is updated
            }

            transfer.Status = WarehouseTransferStatusEnum.RECEIVED;
            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            return MapToDto(transfer);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<WarehouseTransferDto> CancelTransferAsync(Guid id)
    {
        var transfer = await _unitOfWork.WarehouseTransfers.GetByIdWithItemsAsync(id);
        if (transfer == null)
            throw new KeyNotFoundException("Transfer not found.");

        if (transfer.Status == WarehouseTransferStatusEnum.RECEIVED)
            throw new InvalidOperationException("Cannot cancel a transfer that has been received.");

        // If any transfer-related stock movements exist, disallow cancel
        var movements = await _unitOfWork.StockMovements.GetByReferenceIdAsync(transfer.Id);
        if (movements.Any())
            throw new InvalidOperationException("Cannot cancel transfer with applied stock movements.");

        transfer.Status = WarehouseTransferStatusEnum.CANCELLED;
        // item-level statuses are not tracked; only transfer-level status is updated

        _unitOfWork.WarehouseTransfers.Update(transfer);
        await _unitOfWork.CompleteAsync();

        return MapToDto(transfer);
    }

    public async Task<PaginatedList<WarehouseTransferDto>> GetTransfersAsync(WarehouseTransferFilterDto filterDto)
    {
        var pagedTransfers = await _unitOfWork.WarehouseTransfers.GetPagedAsync(filterDto);
        return new PaginatedList<WarehouseTransferDto>
        {
            Items = pagedTransfers.Items.Select(MapToDto),
            TotalCount = pagedTransfers.TotalCount,
            PageNumber = pagedTransfers.PageNumber,
            PageSize = pagedTransfers.PageSize
        };
    }
    public async Task<WarehouseTransferDto> GetByIdAsync(Guid id)
    {
        var transfer = await _unitOfWork.WarehouseTransfers.GetByIdWithItemsAsync(id);
        if (transfer == null)
        {
            throw new KeyNotFoundException("Transfer not found.");
        }

        return MapToDto(transfer);
    }

    public Task<ApiResponse<IEnumerable<WarehouseTransferDto>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    private WarehouseTransferDto MapToDto(WarehouseTransfer transfer)
    {
        return new WarehouseTransferDto
        {
            Id = transfer.Id,
            TransferCode = transfer.TransferCode ?? string.Empty,
            FromWarehouseId = transfer.FromWarehouseId,
            FromWarehouseName = transfer.FromWarehouse?.WarehouseName ?? string.Empty,
            ToWarehouseId = transfer.ToWarehouseId,
            ToWarehouseName = transfer.ToWarehouse?.WarehouseName ?? string.Empty,
            TransferDate = transfer.TransferDate,
            Notes = transfer.Notes,
            Status = transfer.Status,
            Items = transfer.WarehouseTransferItems == null
                ? new List<WarehouseTransferItemDto>()
                : transfer.WarehouseTransferItems.Select(MapItemToDto).ToList()
        };
    }

    private WarehouseTransferItemDto MapItemToDto(WarehouseTransferItem item)
    {
        return new WarehouseTransferItemDto
        {
            Id = item.Id,
            ProductId = item.Batch?.ProductId ?? Guid.Empty,
            ProductName = item.Batch?.Product?.ProductName ?? string.Empty,
            BatchId = item.BatchId,
            BatchCode = item.Batch?.BatchCode ?? string.Empty,
            Quantity = item.TransferQuantity,
            Unit = item.Batch?.Product?.BaseUnit ?? string.Empty
        };
    }

}
