using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Enums;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class ProductRepository : BaseRepository<Product>, IProductRepository
{
    public ProductRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<PaginatedList<Product>> GetPagedAsync(ProductFilterDto filter)
    {
        var query = _dbSet.AsNoTracking()
            .Include(p => p.Prices)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            query = query.Where(p => 
                (p.ProductName != null && p.ProductName.ToLower().Contains(keyword)) ||
                (p.ProductCode != null && p.ProductCode.ToLower().Contains(keyword)));
        }

        if (filter.Status.HasValue)
            query = query.Where(p => p.Status == filter.Status.Value);
        else
            query = query.Where(p => p.Status != ProductStatusEnum.DELETED);

        if (filter.ProductType.HasValue)
            query = query.Where(p => p.ProductType == filter.ProductType.Value);

        query = filter.SortBy?.ToLower() switch
        {
            "name" => query.OrderBy(p => p.ProductName),
            "code" => query.OrderBy(p => p.ProductCode),
            "date" => query.OrderByDescending(p => p.CreatedAt),
            _ => query.OrderByDescending(p => p.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PaginatedList<Product>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<Product?> GetWithDetailsAsync(Guid id)
    {
        return await _dbSet
            .Include(p => p.Prices)
            .Include(p => p.UnitConversions)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(p => p.ProductCode == code && p.Id != excludeId && p.Status != ProductStatusEnum.DELETED);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(p => p.ProductName == name && p.Id != excludeId && p.Status != ProductStatusEnum.DELETED);
    }

    public async Task<bool> HasDependenciesAsync(Guid id)
    {
        // Check SalesInvoiceItems (through Batches)
        var hasSales = await _context.SalesInvoiceItems.AnyAsync(i => i.Batch != null && i.Batch.ProductId == id);
        if (hasSales) return true;

        var hasBatches = await _context.Batches.AnyAsync(b => b.ProductId == id);
        if (hasBatches) return true;

        var hasInventories = await _context.Inventories.AnyAsync(i => i.Batch != null && i.Batch.ProductId == id);
        if (hasInventories) return true;

        return false;
    }
}
