using Vetfeed.Models;
using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Repositories.IRepositories;

public interface IWarehouseRepository : IBaseRepository<Warehouse>
{
    Task<PaginatedList<Warehouse>> GetPagedAsync(WarehouseFilterDto filter);
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null);
    Task<bool> HasDependenciesAsync(Guid id);
}
