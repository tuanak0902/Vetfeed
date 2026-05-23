using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class PriceRepository : BaseRepository<Price>, IPriceRepository
{
    public PriceRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<Price?> GetActivePriceAsync(Guid productId)
    {
        var now = DateTime.UtcNow;
        return await _dbSet
            .Where(p => p.ProductId == productId && p.EffectiveFrom <= now && (p.EffectiveTo == null || p.EffectiveTo > now))
            .OrderByDescending(p => p.EffectiveFrom)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Price>> GetHistoryByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(p => p.ProductId == productId)
            .OrderByDescending(p => p.EffectiveFrom)
            .ToListAsync();
    }
}
