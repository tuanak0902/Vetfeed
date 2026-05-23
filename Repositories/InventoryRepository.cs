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

}

