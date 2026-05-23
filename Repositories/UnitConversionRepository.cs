using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class UnitConversionRepository : BaseRepository<UnitConversion>, IUnitConversionRepository
{
    public UnitConversionRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<UnitConversion>> GetByProductAsync(Guid productId)
    {
        return await _dbSet
            .Where(u => u.ProductId == productId)
            .ToListAsync();
    }

    public void DeleteRange(IEnumerable<UnitConversion> entities)
    {
        _dbSet.RemoveRange(entities);
    }
}
