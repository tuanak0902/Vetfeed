using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface ISalesInvoiceRepository : IBaseRepository<SalesInvoice>
{
    Task<IEnumerable<SalesInvoice>> GetAllWithItemsAsync();
    Task<SalesInvoice?> GetByIdWithItemsAsync(Guid id);
    Task<Vetfeed.DTOs.PaginatedList<SalesInvoice>> GetPagedAsync(Vetfeed.DTOs.SalesInvoiceFilterDto filter);
}
