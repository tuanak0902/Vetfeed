using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Enums;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Helpers;

namespace Vetfeed.Repositories;

public class WarehouseRepository : BaseRepository<Warehouse>, IWarehouseRepository
{
    public WarehouseRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<PaginatedList<Warehouse>> GetPagedAsync(WarehouseFilterDto filter)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            query = query.Where(w => 
                (w.WarehouseName != null && w.WarehouseName.ToLower().Contains(keyword)) ||
                (w.WarehouseCode != null && w.WarehouseCode.ToLower().Contains(keyword)));
        }

        if (filter.Status.HasValue)
            query = query.Where(w => w.Status == filter.Status.Value);
        else
            query = query.Where(w => w.Status != WarehouseStatusEnum.DELETED);

        query = filter.SortBy?.ToLower() switch
        {
            "name" => query.OrderBy(w => w.WarehouseName),
            "code" => query.OrderBy(w => w.WarehouseCode),
            "date" => query.OrderByDescending(w => w.CreatedAt),
            _ => query.OrderByDescending(w => w.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PaginatedList<Warehouse>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(w => w.WarehouseCode == code && w.Id != excludeId && w.Status != WarehouseStatusEnum.DELETED);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(w => w.WarehouseName == name && w.Id != excludeId && w.Status != WarehouseStatusEnum.DELETED);
    }

    public async Task<bool> HasDependenciesAsync(Guid id)
    {
        var hasInventories = await _context.Inventories.AnyAsync(i => i.WarehouseId == id);
        if (hasInventories) return true;

        var hasImports = await _context.ImportReceipts.AnyAsync(i => i.WarehouseId == id);
        if (hasImports) return true;

        var hasSales = await _context.SalesInvoiceItems.AnyAsync(i => i.WarehouseId == id);
        if (hasSales) return true;

        var hasTransferFrom = await _context.WarehouseTransfers.AnyAsync(t => t.FromWarehouseId == id);
        if (hasTransferFrom) return true;

        var hasTransferTo = await _context.WarehouseTransfers.AnyAsync(t => t.ToWarehouseId == id);
        if (hasTransferTo) return true;

        return false;
    }
}
