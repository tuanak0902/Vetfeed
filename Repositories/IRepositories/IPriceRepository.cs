using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IPriceRepository : IBaseRepository<Price>
{
    Task<Price?> GetActivePriceAsync(Guid productId);
    Task<IEnumerable<Price>> GetHistoryByProductAsync(Guid productId);
}
