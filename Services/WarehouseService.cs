using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Enums;
using Vetfeed.StoreContext;
using Vetfeed.Services.IServices;
using Vetfeed.Helpers;

namespace Vetfeed.Services;

public class WarehouseService : IWarehouseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoreProvider _storeProvider;

    public WarehouseService(IUnitOfWork unitOfWork, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _storeProvider = storeProvider;
    }

    public async Task<PaginatedList<WarehouseDto>> GetWarehousesAsync(WarehouseFilterDto filter)
    {
        var pagedWarehouses = await _unitOfWork.Warehouses.GetPagedAsync(filter);
        
        return new PaginatedList<WarehouseDto>
        {
            Items = pagedWarehouses.Items.Select(MapToDto),
            TotalCount = pagedWarehouses.TotalCount,
            PageNumber = pagedWarehouses.PageNumber,
            PageSize = pagedWarehouses.PageSize
        };
    }

    public async Task<WarehouseDto?> GetWarehouseByIdAsync(Guid id)
    {
        var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(id);
        return warehouse == null ? null : MapToDto(warehouse);
    }

    public async Task<WarehouseDto> CreateWarehouseAsync(WarehouseCreateDto dto)
    {
        if (await _unitOfWork.Warehouses.ExistsByCodeAsync(dto.WarehouseCode))
            throw new Exception("Warehouse code already exists.");

        if (await _unitOfWork.Warehouses.ExistsByNameAsync(dto.WarehouseName))
            throw new Exception("Warehouse name already exists.");

        var storeId = _storeProvider.StoreId ?? Guid.Empty;

        var warehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            StoreId = storeId,
            WarehouseCode = dto.WarehouseCode,
            WarehouseName = dto.WarehouseName,
            Address = dto.Address,
            Status = dto.Status,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Warehouses.AddAsync(warehouse);
        await _unitOfWork.CompleteAsync();

        return MapToDto(warehouse);
    }

    public async Task UpdateWarehouseAsync(Guid id, WarehouseUpdateDto dto)
    {
        var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(id);
        if (warehouse == null) throw new Exception("Warehouse not found.");

        if (await _unitOfWork.Warehouses.ExistsByCodeAsync(dto.WarehouseCode, id))
            throw new Exception("Warehouse code already exists.");

        if (await _unitOfWork.Warehouses.ExistsByNameAsync(dto.WarehouseName, id))
            throw new Exception("Warehouse name already exists.");

        warehouse.WarehouseCode = dto.WarehouseCode;
        warehouse.WarehouseName = dto.WarehouseName;
        warehouse.Address = dto.Address;
        warehouse.Status = dto.Status;
        warehouse.Notes = dto.Notes;

        _unitOfWork.Warehouses.Update(warehouse);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteWarehouseAsync(Guid id)
    {
        var warehouse = await _unitOfWork.Warehouses.GetByIdAsync(id);
        if (warehouse == null) throw new Exception("Warehouse not found.");

        if (await _unitOfWork.Warehouses.HasDependenciesAsync(id))
            throw new Exception("Cannot delete warehouse as it is referenced in transactions or inventory.");

        warehouse.Status = WarehouseStatusEnum.DELETED;
        _unitOfWork.Warehouses.Update(warehouse);
        await _unitOfWork.CompleteAsync();
    }

    private WarehouseDto MapToDto(Warehouse warehouse)
    {
        return new WarehouseDto
        {
            Id = warehouse.Id,
            WarehouseCode = warehouse.WarehouseCode,
            WarehouseName = warehouse.WarehouseName,
            Address = warehouse.Address,
            Status = warehouse.Status,
            Notes = warehouse.Notes,
            CreatedAt = warehouse.CreatedAt
        };
    }
}
