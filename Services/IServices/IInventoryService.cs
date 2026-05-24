using Vetfeed.Models;
using Vetfeed.Enums;

namespace Vetfeed.Services.IServices;

public interface IInventoryService
{
    Task IncreaseStockAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null);
    Task DecreaseStockAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null);
    Task TransferStockAsync(Guid sourceWarehouseId, Guid destinationWarehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null);
    Task DecreaseStockForTransferAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null);
    Task IncreaseStockForTransferAsync(Guid warehouseId, Guid productId, Guid batchId, decimal quantity, Guid referenceId, string? notes = null);
    Task<List<(Guid BatchId, decimal Quantity)>> AllocateFEFOAsync(Guid warehouseId, Guid productId, decimal quantity);

}
