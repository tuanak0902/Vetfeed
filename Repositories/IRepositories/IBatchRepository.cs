using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IBatchRepository : IBaseRepository<Batch>
{
    Task<Batch?> GetByCodeAndProductAsync(string batchCode, Guid productId);
}
