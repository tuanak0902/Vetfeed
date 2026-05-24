using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Services.IServices;
using Vetfeed.Helpers;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TransfersController : ControllerBase
{
    private readonly ITransferService _transferService;

    public TransfersController(ITransferService transferService)
    {
        _transferService = transferService;
    }
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<WarehouseTransferDto>>>> GetTransfers(
        [FromQuery] WarehouseTransferFilterDto filterDto)
    {
        try
        {
            var paged = await _transferService.GetTransfersAsync(filterDto);
            return Ok(ApiResponse<PaginatedList<WarehouseTransferDto>>.SuccessResult(paged, "Transfers retrieved successfully."));
        }
        catch (ArgumentException ae)
        {
            return BadRequest(ApiResponse<PaginatedList<WarehouseTransferDto>>.FailureResult(ae.Message));
        }
        catch (KeyNotFoundException knf)
        {
            return NotFound(ApiResponse<PaginatedList<WarehouseTransferDto>>.FailureResult(knf.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, ApiResponse<PaginatedList<WarehouseTransferDto>>.FailureResult("An internal error occurred."));
        }
    }
    [HttpPost]
    public async Task<ActionResult<ApiResponse<WarehouseTransferDto>>> CreateTransfer(CreateWarehouseTransferDto createDto)
    {
        try
        {
            var dto = await _transferService.CreateTransferAsync(createDto);
            return Ok(ApiResponse<WarehouseTransferDto>.SuccessResult(dto, "Transfer created successfully."));
        }
        catch (ArgumentException ae)
        {
            return BadRequest(ApiResponse<WarehouseTransferDto>.FailureResult(ae.Message));
        }
        catch (KeyNotFoundException knf)
        {
            return NotFound(ApiResponse<WarehouseTransferDto>.FailureResult(knf.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, ApiResponse<WarehouseTransferDto>.FailureResult("An internal error occurred."));
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<WarehouseTransferDto>>> GetById(Guid id)
    {
        try
        {
            var dto = await _transferService.GetByIdAsync(id);
            return Ok(ApiResponse<WarehouseTransferDto>.SuccessResult(dto, "Transfer retrieved."));
        }
        catch (KeyNotFoundException knf)
        {
            return NotFound(ApiResponse<WarehouseTransferDto>.FailureResult(knf.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, ApiResponse<WarehouseTransferDto>.FailureResult("An internal error occurred."));
        }
    }

    [HttpPost("{id}/confirm")]
    public async Task<ActionResult<ApiResponse<WarehouseTransferDto>>> ConfirmTransfer(Guid id)
    {
        try
        {
            var dto = await _transferService.ConfirmTransferAsync(id);
            return Ok(ApiResponse<WarehouseTransferDto>.SuccessResult(dto, "Transfer confirmed and stock updated."));
        }
        catch (ArgumentException ae)
        {
            return BadRequest(ApiResponse<WarehouseTransferDto>.FailureResult(ae.Message));
        }
        catch (InvalidOperationException ioe)
        {
            return Conflict(ApiResponse<WarehouseTransferDto>.FailureResult(ioe.Message));
        }
        catch (KeyNotFoundException knf)
        {
            return NotFound(ApiResponse<WarehouseTransferDto>.FailureResult(knf.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, ApiResponse<WarehouseTransferDto>.FailureResult("An internal error occurred."));
        }
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<ApiResponse<WarehouseTransferDto>>> CancelTransfer(Guid id)
    {
        try
        {
            var dto = await _transferService.CancelTransferAsync(id);
            return Ok(ApiResponse<WarehouseTransferDto>.SuccessResult(dto, "Transfer cancelled."));
        }
        catch (ArgumentException ae)
        {
            return BadRequest(ApiResponse<WarehouseTransferDto>.FailureResult(ae.Message));
        }
        catch (InvalidOperationException ioe)
        {
            return Conflict(ApiResponse<WarehouseTransferDto>.FailureResult(ioe.Message));
        }
        catch (KeyNotFoundException knf)
        {
            return NotFound(ApiResponse<WarehouseTransferDto>.FailureResult(knf.Message));
        }
        catch (Exception)
        {
            return StatusCode(500, ApiResponse<WarehouseTransferDto>.FailureResult("An internal error occurred."));
        }
    }


}
