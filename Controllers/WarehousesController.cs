using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Helpers;
using Vetfeed.Services.IServices;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WarehousesController : ControllerBase
{
    private readonly IWarehouseService _warehouseService;

    public WarehousesController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<WarehouseDto>>>> GetWarehouses([FromQuery] WarehouseFilterDto filter)
    {
        var result = await _warehouseService.GetWarehousesAsync(filter);
        return Ok(ApiResponse<PaginatedList<WarehouseDto>>.SuccessResult(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<WarehouseDto>>> GetWarehouse(Guid id)
    {
        var result = await _warehouseService.GetWarehouseByIdAsync(id);
        if (result == null) return NotFound(ApiResponse.FailureResult("Warehouse not found."));
        return Ok(ApiResponse<WarehouseDto>.SuccessResult(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<WarehouseDto>>> CreateWarehouse(WarehouseCreateDto dto)
    {
        var result = await _warehouseService.CreateWarehouseAsync(dto);
        return CreatedAtAction(nameof(GetWarehouse), new { id = result.Id }, ApiResponse<WarehouseDto>.SuccessResult(result, "Warehouse created successfully."));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateWarehouse(Guid id, WarehouseUpdateDto dto)
    {
        await _warehouseService.UpdateWarehouseAsync(id, dto);
        return Ok(ApiResponse.SuccessResult("Warehouse updated successfully."));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteWarehouse(Guid id)
    {
        await _warehouseService.DeleteWarehouseAsync(id);
        return Ok(ApiResponse.SuccessResult("Warehouse deleted successfully."));
    }
}
