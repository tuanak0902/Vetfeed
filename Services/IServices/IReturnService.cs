using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Services.IServices;

public interface IReturnService
{
    Task<ApiResponse<ReturnReceiptDto>> CreateReturnAsync(CreateReturnReceiptDto createDto);
    Task<ApiResponse<ReturnReceiptDto>> GetByIdAsync(Guid id);
}

