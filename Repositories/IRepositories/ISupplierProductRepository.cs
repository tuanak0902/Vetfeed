using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories.IRepositories;

public interface ISupplierProductRepository : IBaseRepository<SupplierProduct>
{
    Task<IEnumerable<SupplierProduct>> GetBySupplierIdAsync(Guid supplierId);
    Task<SupplierProduct?> GetBySupplierAndProductAsync(Guid supplierId, Guid productId);
}
