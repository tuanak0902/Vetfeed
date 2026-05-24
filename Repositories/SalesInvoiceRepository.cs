using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using Vetfeed.DTOs;


namespace Vetfeed.Repositories;

public class SalesInvoiceRepository : BaseRepository<SalesInvoice>, ISalesInvoiceRepository
{
    public SalesInvoiceRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<SalesInvoice>> GetAllWithItemsAsync()
    {
        return await _dbSet
            .Include(si => si.SalesInvoiceItems)
                .ThenInclude(i => i.Batch)
            .Include(si => si.Customer)
            .ToListAsync();
    }

    public async Task<SalesInvoice?> GetByIdWithItemsAsync(Guid id)
    {
        return await _dbSet
            .Include(si => si.SalesInvoiceItems)
                .ThenInclude(i => i.Batch)
            .Include(si => si.Customer)
            .FirstOrDefaultAsync(si => si.Id == id);
    }

    public async Task<PaginatedList<SalesInvoice>> GetPagedAsync(SalesInvoiceFilterDto filter)
    {
        var query = _dbSet
            .Include(si => si.SalesInvoiceItems)
                .ThenInclude(i => i.Batch)
            .Include(si => si.Customer)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            query = query.Where(si =>
                (si.SalesInvoiceCode != null && si.SalesInvoiceCode.Contains(filter.Keyword)) ||
                (si.Notes != null && si.Notes.Contains(filter.Keyword)) ||
                (si.Customer != null && si.Customer.CustomerName != null && si.Customer.CustomerName.Contains(filter.Keyword))
            );
        }

        if (filter.WarehouseId.HasValue)
        {
            var wid = filter.WarehouseId.Value;
            query = query.Where(si => si.SalesInvoiceItems != null && si.SalesInvoiceItems.Any(i => i.WarehouseId == wid));
        }

        if (filter.FromDate.HasValue)
        {
            var from = filter.FromDate.Value.Date;
            query = query.Where(si => si.SaleDate.Date >= from);
        }

        if (filter.ToDate.HasValue)
        {
            var to = filter.ToDate.Value.Date;
            query = query.Where(si => si.SaleDate.Date <= to);
        }

        query = filter.SortBy?.ToLower() switch
        {
            "saledate" => query.OrderBy(si => si.SaleDate),
            "saledate_desc" => query.OrderByDescending(si => si.SaleDate),
            "createdat" => query.OrderBy(si => si.SaleDate),
            _ => query.OrderByDescending(si => si.SaleDate)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PaginatedList<SalesInvoice>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }
}
