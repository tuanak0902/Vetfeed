using Vetfeed.DTOs;
using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface ISupplierRepository : IBaseRepository<Supplier>
{
    Task<PaginatedList<Supplier>> GetPagedAsync(SupplierFilterDto filter);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
    Task<bool> HasDependenciesAsync(Guid id);
}
