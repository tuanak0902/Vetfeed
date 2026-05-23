using Vetfeed.DTOs;
using Vetfeed.Helpers;

namespace Vetfeed.Services.IServices;

public interface IWarehouseService
{
    Task<PaginatedList<WarehouseDto>> GetWarehousesAsync(WarehouseFilterDto filter);
    Task<WarehouseDto?> GetWarehouseByIdAsync(Guid id);
    Task<WarehouseDto> CreateWarehouseAsync(WarehouseCreateDto dto);
    Task UpdateWarehouseAsync(Guid id, WarehouseUpdateDto dto);
    Task DeleteWarehouseAsync(Guid id);
}
