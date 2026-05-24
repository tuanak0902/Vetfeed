using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Enums;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class WarehouseTransferRepository : BaseRepository<WarehouseTransfer>, IWarehouseTransferRepository
{
    public WarehouseTransferRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<PaginatedList<WarehouseTransfer>> GetPagedAsync(
        WarehouseTransferFilterDto filter)
    {
        var query = _dbSet
            .Include(w => w.FromWarehouse)
            .Include(w => w.ToWarehouse)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            query = query.Where(w =>
                (w.TransferCode != null &&
                 w.TransferCode.Contains(filter.Keyword)) ||

                (w.Notes != null &&
                 w.Notes.Contains(filter.Keyword)));
        }

        if (filter.FromWarehouseId.HasValue)
        {
            query = query.Where(w =>
                w.FromWarehouseId == filter.FromWarehouseId.Value);
        }

        if (filter.ToWarehouseId.HasValue)
        {
            query = query.Where(w =>
                w.ToWarehouseId == filter.ToWarehouseId.Value);
        }

        if (filter.TransferDate.HasValue)
        {
            var date = filter.TransferDate.Value.Date;

            query = query.Where(w =>
                w.TransferDate.Date == date);
        }

        // Your entity has no Status field currently
        // Remove Status filter unless you add Status into entity

        query = filter.SortBy?.ToLower() switch
        {
            "transferdate" => query.OrderBy(w => w.TransferDate),
            "transferdate_desc" => query.OrderByDescending(w => w.TransferDate),
            "createdat" => query.OrderBy(w => w.CreatedAt),
            _ => query.OrderByDescending(w => w.CreatedAt)
        };
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();
        return new PaginatedList<WarehouseTransfer>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<WarehouseTransfer?> GetByIdWithItemsAsync(Guid id)
    {
        return await _dbSet
            .Include(w => w.FromWarehouse)
            .Include(w => w.ToWarehouse)
            .Include(w => w.WarehouseTransferItems!)
                .ThenInclude(i => i.Batch)
                    .ThenInclude(b => b!.Product)
            .FirstOrDefaultAsync(w => w.Id == id);
    }
}
