using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class BatchRepository : BaseRepository<Batch>, IBatchRepository
{
    public BatchRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<Batch?> GetByCodeAndProductAsync(string batchCode, Guid productId)
    {
        return await _dbSet.FirstOrDefaultAsync(b => b.BatchCode == batchCode && b.ProductId == productId);
    }
}
