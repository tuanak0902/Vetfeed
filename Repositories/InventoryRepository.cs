using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class InventoryRepository : BaseRepository<Inventory>, IInventoryRepository
{
    public InventoryRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<Inventory?> GetByWarehouseAndBatchAsync(Guid warehouseId, Guid batchId)
    {
        return await _dbSet.FirstOrDefaultAsync(i => i.WarehouseId == warehouseId && i.BatchId == batchId);
    }

    public async Task<Inventory?> GetByWarehouseAndBatchForUpdateAsync(Guid warehouseId, Guid batchId)
    {
        // Use FOR UPDATE to lock the selected inventory row within a transaction
        var list = await _dbSet.FromSqlInterpolated($"SELECT * FROM \"Inventories\" WHERE \"WarehouseId\" = {warehouseId} AND \"BatchId\" = {batchId} FOR UPDATE").ToListAsync();
        return list.FirstOrDefault();
    }

    public async Task<IEnumerable<Inventory>> GetByProductIdAsync(Guid productId)
    {
        return await _dbSet.Include(i => i.Batch)
            .Where(i => i.Batch != null && i.Batch.ProductId == productId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inventory>> GetAvailableByProductAsync(Guid warehouseId, Guid productId)
    {
        return await _dbSet.Include(i => i.Batch)
            .Where(i => i.WarehouseId == warehouseId && i.Batch != null && i.Batch.ProductId == productId && i.BaseQuantity > 0)
            .OrderBy(i => i.Batch!.ExpiryDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Inventory>> GetAvailableByProductForUpdateAsync(Guid warehouseId, Guid productId)
    {
        var inventories = await _dbSet.FromSqlInterpolated($"SELECT i.* FROM \"Inventories\" i JOIN \"Batches\" b ON i.\"BatchId\" = b.\"Id\" WHERE i.\"WarehouseId\" = {warehouseId} AND b.\"ProductId\" = {productId} AND i.\"BaseQuantity\" > 0 ORDER BY b.\"ExpiryDate\" FOR UPDATE").ToListAsync();
        // Ensure Batch navigation is loaded
        foreach (var inv in inventories)
        {
            await _context.Entry(inv).Reference(x => x.Batch).LoadAsync();
        }
        return inventories;
    }

    public async Task<IEnumerable<Inventory>> GetByWarehouseAndBatchIdsAsync(Guid warehouseId, IEnumerable<Guid> batchIds)
    {
        var ids = batchIds.ToList();
        if (!ids.Any()) return new List<Inventory>();
        return await _dbSet.Include(i => i.Batch)
            .Where(i => i.WarehouseId == warehouseId && ids.Contains(i.BatchId))
            .ToListAsync();
    }

    public async Task<IEnumerable<Inventory>> GetByWarehouseAndBatchIdsForUpdateAsync(Guid warehouseId, IEnumerable<Guid> batchIds)
    {
        var ids = batchIds.ToList();
        if (!ids.Any()) return new List<Inventory>();
        var list = new List<Inventory>();
        foreach (var b in ids)
        {
            var inv = await GetByWarehouseAndBatchForUpdateAsync(warehouseId, b);
            if (inv != null) list.Add(inv);
        }
        return list;
    }

}

