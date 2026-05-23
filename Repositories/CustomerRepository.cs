using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Enums;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Helpers;

namespace Vetfeed.Repositories;

public class CustomerRepository : BaseRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<PaginatedList<Customer>> GetPagedAsync(CustomerFilterDto filter)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            query = query.Where(c => 
                (c.CustomerName != null && c.CustomerName.ToLower().Contains(keyword)) ||
                (c.CustomerCode != null && c.CustomerCode.ToLower().Contains(keyword)) ||
                (c.PhoneNumber != null && c.PhoneNumber.Contains(keyword)));
        }

        if (filter.Status.HasValue)
            query = query.Where(c => c.Status == filter.Status.Value);
        else
            query = query.Where(c => c.Status != CustomerStatusEnum.DELETED);

        if (filter.CustomerType.HasValue)
            query = query.Where(c => c.CustomerType == filter.CustomerType.Value);

        query = filter.SortBy?.ToLower() switch
        {
            "name" => query.OrderBy(c => c.CustomerName),
            "code" => query.OrderBy(c => c.CustomerCode),
            "date" => query.OrderByDescending(c => c.CreatedAt),
            "debt" => query.OrderByDescending(c => c.CurrentDebtAmount),
            _ => query.OrderByDescending(c => c.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PaginatedList<Customer>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(c => c.CustomerCode == code && c.Id != excludeId && c.Status != CustomerStatusEnum.DELETED);
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(c => c.CustomerName == name && c.Id != excludeId && c.Status != CustomerStatusEnum.DELETED);
    }

    public async Task<bool> HasDependenciesAsync(Guid id)
    {
        // Check if customer has any invoices or return receipts
        var hasInvoices = await _context.SalesInvoices.AnyAsync(i => i.CustomerId == id);
        if (hasInvoices) return true;

        var hasReturns = await _context.ReturnReceipts.AnyAsync(r => r.CustomerId == id);
        if (hasReturns) return true;

        return false;
    }
}
