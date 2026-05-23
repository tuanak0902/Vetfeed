using Vetfeed.Models;
using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Repositories.IRepositories;

public interface ICustomerRepository : IBaseRepository<Customer>
{
    Task<PaginatedList<Customer>> GetPagedAsync(CustomerFilterDto filter);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
    Task<bool> HasDependenciesAsync(Guid id);
}
