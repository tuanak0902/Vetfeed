using Vetfeed.DTOs;

namespace Vetfeed.Services.IServices;

public interface ISalesInvoiceService
{
    Task<SalesInvoiceDto> CreateInvoiceAsync(CreateSalesInvoiceDto createDto);
    Task<SalesInvoiceDto?> GetByIdAsync(Guid id);
    Task<PaginatedList<SalesInvoiceDto>> GetInvoicesAsync(SalesInvoiceFilterDto filter);
}
