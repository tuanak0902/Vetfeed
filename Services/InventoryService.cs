using Vetfeed.Models;
using Vetfeed.Enums;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;

namespace Vetfeed.Services;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoreProvider _storeProvider;

    public InventoryService(IUnitOfWork unitOfWork, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _storeProvider = storeProvider;
    }

    public async Task IncreaseStockAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null)
    {
        var inventory = await _unitOfWork.Inventories.GetByWarehouseAndBatchAsync(warehouseId, batchId);

        if (inventory == null)
        {
            inventory = new Inventory
            {
                Id = Guid.NewGuid(),
                WarehouseId = warehouseId,
                BatchId = batchId,
                BaseQuantity = 0,
                AverageCostPrice = 0,
                UpdatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Inventories.AddAsync(inventory);
        }

        inventory.BaseQuantity += quantity;
        inventory.UpdatedAt = DateTime.UtcNow;

        await CreateStockMovementAsync(warehouseId, productId, batchId, StockMovementTypeEnum.IMPORT, quantity, inventory.BaseQuantity, referenceId, notes);

    }

    public async Task DecreaseStockAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null)
    {
        // Use FOR UPDATE variant to lock the inventory row within an existing transaction
        var inventory = await _unitOfWork.Inventories.GetByWarehouseAndBatchForUpdateAsync(warehouseId, batchId);

        if (inventory == null || inventory.BaseQuantity < quantity)
        {
            throw new Exception("Insufficient stock in warehouse.");
        }

        inventory.BaseQuantity -= quantity;
        inventory.UpdatedAt = DateTime.UtcNow;

        await CreateStockMovementAsync(warehouseId, productId, batchId, StockMovementTypeEnum.EXPORT, -quantity, inventory.BaseQuantity, referenceId, notes);

    }

    public async Task TransferStockAsync(Guid sourceWarehouseId, Guid destinationWarehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null)
    {
        // 1. Decrease from source
        await DecreaseStockAsync(sourceWarehouseId, productId, batchId, quantity, referenceId, $"Transfer Out: {notes}");

        // Update: Transfer Out movement is handled in DecreaseStockAsync, but I should probably use a specific type if I want it to be TRANSFER_OUT.
        // Actually, let's just use the DecreaseStockAsync and then manual movement if needed, 
        // but better to have DecreaseStockAsync accept the type.


        // 2. Increase in destination
        var inventory = await _unitOfWork.Inventories.GetByWarehouseAndBatchAsync(destinationWarehouseId, batchId);
        if (inventory == null)
        {
            inventory = new Inventory
            {
                Id = Guid.NewGuid(),
                WarehouseId = destinationWarehouseId,
                BatchId = batchId,
                BaseQuantity = 0,
                AverageCostPrice = 0,
                UpdatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Inventories.AddAsync(inventory);
        }

        inventory.BaseQuantity += quantity;
        inventory.UpdatedAt = DateTime.UtcNow;

        await CreateStockMovementAsync(destinationWarehouseId, productId, batchId, StockMovementTypeEnum.TRANSFER_IN, quantity, inventory.BaseQuantity, referenceId, $"Transfer In: {notes}");

    }

    public async Task DecreaseStockForTransferAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null)
    {
        var inventory = await _unitOfWork.Inventories.GetByWarehouseAndBatchAsync(warehouseId, batchId);

        if (inventory == null || inventory.BaseQuantity < quantity)
        {
            throw new Exception("Insufficient stock in warehouse.");
        }

        inventory.BaseQuantity -= quantity;
        inventory.UpdatedAt = DateTime.UtcNow;

        await CreateStockMovementAsync(warehouseId, productId, batchId, StockMovementTypeEnum.TRANSFER_OUT, -quantity, inventory.BaseQuantity, referenceId, notes);
    }

    public async Task IncreaseStockForTransferAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null)
    {
        var inventory = await _unitOfWork.Inventories.GetByWarehouseAndBatchAsync(warehouseId, batchId);
        if (inventory == null)
        {
            inventory = new Inventory
            {
                Id = Guid.NewGuid(),
                WarehouseId = warehouseId,
                BatchId = batchId,
                BaseQuantity = 0,
                AverageCostPrice = 0,
                UpdatedAt = DateTime.UtcNow
            };
            await _unitOfWork.Inventories.AddAsync(inventory);
        }

        inventory.BaseQuantity += quantity;
        inventory.UpdatedAt = DateTime.UtcNow;

        await CreateStockMovementAsync(warehouseId, productId, batchId, StockMovementTypeEnum.TRANSFER_IN, quantity, inventory.BaseQuantity, referenceId, notes);
    }

    public async Task<List<(Guid BatchId, decimal Quantity)>> AllocateFEFOAsync(Guid warehouseId, Guid productId, decimal quantity)
    {
        // Lock available inventory rows for FEFO allocation to prevent concurrent allocations
        var inventories = await _unitOfWork.Inventories.GetAvailableByProductForUpdateAsync(warehouseId, productId);

        var result = new List<(Guid BatchId, decimal Quantity)>();
        decimal remaining = quantity;

        // Note: Repository should ideally return these ordered by ExpiryDate
        foreach (var inv in inventories.OrderBy(i => i.Batch?.ExpiryDate))
        {

            if (remaining <= 0) break;

            decimal allocated = Math.Min(inv.BaseQuantity, remaining);
            result.Add((inv.BatchId, allocated));
            remaining -= allocated;
        }

        if (remaining > 0)
        {
            throw new Exception("Insufficient stock for FEFO allocation.");
        }

        return result;
    }

    private async Task CreateStockMovementAsync(Guid warehouseId, Guid productId, Guid batchId, StockMovementTypeEnum type, decimal quantity, decimal newBalance, Guid referenceId, string? notes)
    {
        var movement = new StockMovement
        {
            Id = Guid.NewGuid(),
            StoreId = _storeProvider.StoreId ?? Guid.Empty,
            WarehouseId = warehouseId,
            ProductId = productId,
            BatchId = batchId,
            MovementType = type,
            Quantity = quantity,
            NewBalance = newBalance,
            ReferenceId = referenceId,
            Notes = notes,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.StockMovements.AddAsync(movement);
    }
}
