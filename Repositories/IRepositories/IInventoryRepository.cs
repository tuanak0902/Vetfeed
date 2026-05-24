using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IInventoryRepository : IBaseRepository<Inventory>
{
    Task<Inventory?> GetByWarehouseAndBatchAsync(Guid warehouseId, Guid batchId);
    Task<IEnumerable<Inventory>> GetByProductIdAsync(Guid productId);
    Task<IEnumerable<Inventory>> GetAvailableByProductAsync(Guid warehouseId, Guid productId);

    Task<IEnumerable<Inventory>> GetByWarehouseAndBatchIdsAsync(Guid warehouseId, IEnumerable<Guid> batchIds);
    Task<Inventory?> GetByWarehouseAndBatchForUpdateAsync(Guid warehouseId, Guid batchId);
    Task<IEnumerable<Inventory>> GetAvailableByProductForUpdateAsync(Guid warehouseId, Guid productId);
    Task<IEnumerable<Inventory>> GetByWarehouseAndBatchIdsForUpdateAsync(Guid warehouseId, IEnumerable<Guid> batchIds);


}
