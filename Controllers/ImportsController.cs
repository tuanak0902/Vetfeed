using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Helpers;
using Vetfeed.Services.IServices;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportsController : ControllerBase
{
    private readonly IImportService _importService;

    public ImportsController(IImportService importService)
    {
        _importService = importService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<ImportReceiptDto>>>> GetImports([FromQuery] ImportFilterDto filter)
    {
        var result = await _importService.GetImportsAsync(filter);
        return Ok(ApiResponse<PaginatedList<ImportReceiptDto>>.SuccessResult(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ImportReceiptDto>>> GetImportById(Guid id)
    {
        var result = await _importService.GetImportByIdAsync(id);
        if (result == null) return NotFound(ApiResponse.FailureResult("Import receipt not found."));
        return Ok(ApiResponse<ImportReceiptDto>.SuccessResult(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ImportReceiptDto>>> CreateImport([FromBody] ImportReceiptCreateDto dto)
    {
        try
        {
            var result = await _importService.CreateImportAsync(dto);
            return CreatedAtAction(nameof(GetImportById), new { id = result.Id }, ApiResponse<ImportReceiptDto>.SuccessResult(result));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.FailureResult(ex.Message));
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ImportReceiptDto>>> UpdateImport(Guid id, [FromBody] ImportReceiptUpdateDto dto)
    {
        try
        {
            var result = await _importService.UpdateImportAsync(id, dto);
            return Ok(ApiResponse<ImportReceiptDto>.SuccessResult(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse.FailureResult(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.FailureResult(ex.Message));
        }
    }

    [HttpPatch("{id}/approve")]
    public async Task<ActionResult<ApiResponse<ImportReceiptDto>>> ApproveImport(Guid id)
    {
        try
        {
            var result = await _importService.ApproveImportAsync(id);
            return Ok(ApiResponse<ImportReceiptDto>.SuccessResult(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse.FailureResult(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse.FailureResult(ex.Message));
        }
    }
}
