using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.DTOs;
using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IWarehouseTransferRepository : IBaseRepository<WarehouseTransfer>
{
    Task<PaginatedList<WarehouseTransfer>> GetPagedAsync(WarehouseTransferFilterDto filterDto);
    Task<WarehouseTransfer?> GetByIdWithItemsAsync(Guid id);
}
