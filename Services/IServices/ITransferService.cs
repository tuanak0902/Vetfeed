using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Services.IServices;

public interface ITransferService
{
    Task<ApiResponse<WarehouseTransferDto>> CreateTransferAsync(CreateWarehouseTransferDto createDto);
    Task<ApiResponse<WarehouseTransferDto>> GetByIdAsync(Guid id);
    Task<ApiResponse<IEnumerable<WarehouseTransferDto>>> GetAllAsync();
}

