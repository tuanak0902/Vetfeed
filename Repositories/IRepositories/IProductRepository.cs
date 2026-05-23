using Vetfeed.DTOs;
using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IProductRepository : IBaseRepository<Product>
{
    Task<PaginatedList<Product>> GetPagedAsync(ProductFilterDto filter);
    Task<Product?> GetWithDetailsAsync(Guid id);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
    Task<bool> HasDependenciesAsync(Guid id);
}
