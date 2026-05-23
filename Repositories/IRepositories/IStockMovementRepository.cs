using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IStockMovementRepository : IBaseRepository<StockMovement>
{
    Task<IEnumerable<StockMovement>> GetByReferenceIdAsync(Guid referenceId);
}
