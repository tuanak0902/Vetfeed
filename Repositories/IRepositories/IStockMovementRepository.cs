using Vetfeed.Models;
using Vetfeed.Enums;

namespace Vetfeed.Repositories.IRepositories;

public interface IStockMovementRepository : IBaseRepository<StockMovement>
{
    Task<IEnumerable<StockMovement>> GetByReferenceIdAsync(Guid referenceId);
    Task<IEnumerable<StockMovement>> GetByReferenceIdAndTypeAsync(Guid referenceId, StockMovementTypeEnum type);
}
