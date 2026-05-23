using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class StockMovementRepository : BaseRepository<StockMovement>, IStockMovementRepository
{
    public StockMovementRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<StockMovement>> GetByReferenceIdAsync(Guid referenceId)
    {
        return await _dbSet.Where(sm => sm.ReferenceId == referenceId).ToListAsync();
    }
}
