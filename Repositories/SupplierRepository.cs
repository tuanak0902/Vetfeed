using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Enums;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class SupplierRepository : BaseRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<PaginatedList<Supplier>> GetPagedAsync(SupplierFilterDto filter)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            query = query.Where(s => 
                (s.SupplierName != null && s.SupplierName.ToLower().Contains(keyword)) ||
                (s.SupplierCode != null && s.SupplierCode.ToLower().Contains(keyword)) ||
                (s.PhoneNumber != null && s.PhoneNumber.Contains(keyword)));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(s => s.Status == filter.Status.Value);
        }
        else
        {
            // Default: Hide deleted unless specifically requested
            query = query.Where(s => s.Status != SupplierStatusEnum.DELETED);
        }

        // Apply sorting
        query = filter.SortBy?.ToLower() switch
        {
            "name" => query.OrderBy(s => s.SupplierName),
            "code" => query.OrderBy(s => s.SupplierCode),
            "date" => query.OrderByDescending(s => s.CreatedAt),
            _ => query.OrderByDescending(s => s.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PaginatedList<Supplier>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(s => s.SupplierCode == code && s.Id != excludeId && s.Status != SupplierStatusEnum.DELETED);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(s => s.SupplierName == name && s.Id != excludeId && s.Status != SupplierStatusEnum.DELETED);
    }

    public async Task<bool> HasDependenciesAsync(Guid id)
    {
        // Check if supplier is referenced in ImportReceipts
        var hasReceipts = await _context.ImportReceipts.AnyAsync(r => r.SupplierId == id);
        if (hasReceipts) return true;

        // Check if supplier is referenced in SupplierProducts
        var hasProducts = await _context.SupplierProducts.AnyAsync(p => p.SupplierId == id);
        if (hasProducts) return true;

        // Check if supplier is referenced in Debts (assuming EntityType covers Supplier)
        var hasDebts = await _context.Debts.AnyAsync(d => d.EntityId == id);
        if (hasDebts) return true;

        return false;
    }
}
