using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Services.IServices;

public interface ICustomerService
{
    Task<PaginatedList<CustomerDto>> GetCustomersAsync(CustomerFilterDto filter);
    Task<CustomerDto?> GetCustomerByIdAsync(Guid id);
    Task<CustomerDto> CreateCustomerAsync(CustomerCreateDto dto);
    Task UpdateCustomerAsync(Guid id, CustomerUpdateDto dto);
    Task DeleteCustomerAsync(Guid id);
}
