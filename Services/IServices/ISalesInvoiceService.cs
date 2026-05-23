using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Services.IServices;

public interface ISalesInvoiceService
{
    Task<ApiResponse<SalesInvoiceDto>> CreateInvoiceAsync(CreateSalesInvoiceDto createDto);
    Task<ApiResponse<SalesInvoiceDto>> GetByIdAsync(Guid id);
}
