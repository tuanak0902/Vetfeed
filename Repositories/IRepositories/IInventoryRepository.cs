using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IInventoryRepository : IBaseRepository<Inventory>
{
    Task<Inventory?> GetByWarehouseAndBatchAsync(Guid warehouseId, Guid batchId);
    Task<IEnumerable<Inventory>> GetByProductIdAsync(Guid productId);
    Task<IEnumerable<Inventory>> GetAvailableByProductAsync(Guid warehouseId, Guid productId);


}
