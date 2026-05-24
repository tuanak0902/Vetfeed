using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Services.IServices;

public interface ITransferService
{
    Task<WarehouseTransferDto> CreateTransferAsync(CreateWarehouseTransferDto createDto);
    Task<WarehouseTransferDto> GetByIdAsync(Guid id);
    Task<PaginatedList<WarehouseTransferDto>> GetTransfersAsync(WarehouseTransferFilterDto filterDto);
    Task<WarehouseTransferDto> ConfirmTransferAsync(Guid id);
    Task<WarehouseTransferDto> CancelTransferAsync(Guid id);
}

