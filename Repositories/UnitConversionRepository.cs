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

    public async Task<UnitConversion?> GetByProductAndImportUnitAsync(Guid productId, string importUnit)
    {
        return await _dbSet
            .FirstOrDefaultAsync(u => u.ProductId == productId && u.ImportUnit == importUnit);
    }

    public void DeleteRange(IEnumerable<UnitConversion> entities)
    {
        _dbSet.RemoveRange(entities);
    }
}
