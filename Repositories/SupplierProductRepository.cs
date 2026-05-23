using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class SupplierProductRepository : BaseRepository<SupplierProduct>, ISupplierProductRepository
{
    public SupplierProductRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SupplierProduct>> GetBySupplierIdAsync(Guid supplierId)
    {
        return await _dbSet.AsNoTracking()
            .Include(sp => sp.Product)
            .Where(sp => sp.SupplierId == supplierId)
            .ToListAsync();
    }

    public async Task<SupplierProduct?> GetBySupplierAndProductAsync(Guid supplierId, Guid productId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(sp => sp.SupplierId == supplierId && sp.ProductId == productId);
    }
}
