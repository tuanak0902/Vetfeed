using Microsoft.AspNetCore.Mvc;
using Vetfeed.DTOs;
using Vetfeed.Helpers;
using Vetfeed.Services.IServices;

namespace Vetfeed.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedList<SupplierDto>>>> GetSuppliers([FromQuery] SupplierFilterDto filter)
    {
        var result = await _supplierService.GetSuppliersAsync(filter);
        return Ok(ApiResponse<PaginatedList<SupplierDto>>.SuccessResult(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> GetSupplier(Guid id)
    {
        var supplier = await _supplierService.GetSupplierByIdAsync(id);
        if (supplier == null)
            return NotFound(ApiResponse<SupplierDto>.FailureResult("Supplier not found."));

        return Ok(ApiResponse<SupplierDto>.SuccessResult(supplier));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<SupplierDto>>> CreateSupplier([FromBody] SupplierCreateDto dto)
    {
        var result = await _supplierService.CreateSupplierAsync(dto);
        return CreatedAtAction(nameof(GetSupplier), new { id = result.Id }, ApiResponse<SupplierDto>.SuccessResult(result, "Supplier created successfully."));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse>> UpdateSupplier(Guid id, [FromBody] SupplierUpdateDto dto)
    {
        await _supplierService.UpdateSupplierAsync(id, dto);
        return Ok(ApiResponse.SuccessResult("Supplier updated successfully."));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse>> DeleteSupplier(Guid id)
    {
        await _supplierService.DeleteSupplierAsync(id);
        return Ok(ApiResponse.SuccessResult("Supplier deleted successfully."));
    }

    // --- Supplier Product Endpoints ---

    [HttpGet("{id}/products")]
    public async Task<ActionResult<ApiResponse<IEnumerable<SupplierProductDto>>>> GetSupplierProducts(Guid id)
    {
        var result = await _supplierService.GetSupplierProductsAsync(id);
        return Ok(ApiResponse<IEnumerable<SupplierProductDto>>.SuccessResult(result));
    }

    [HttpPost("{id}/products")]
    public async Task<ActionResult<ApiResponse>> AddSupplierProduct(Guid id, [FromBody] SupplierProductAddDto dto)
    {
        await _supplierService.AddSupplierProductAsync(id, dto);
        return Ok(ApiResponse.SuccessResult("Product linked to supplier successfully."));
    }

    [HttpPut("{id}/products/{productId}")]
    public async Task<ActionResult<ApiResponse>> UpdateSupplierProduct(Guid id, Guid productId, [FromBody] SupplierProductUpdateDto dto)
    {
        await _supplierService.UpdateSupplierProductAsync(id, productId, dto);
        return Ok(ApiResponse.SuccessResult("Supplier-Product link updated successfully."));
    }

    [HttpDelete("{id}/products/{productId}")]
    public async Task<ActionResult<ApiResponse>> RemoveSupplierProduct(Guid id, Guid productId)
    {
        await _supplierService.RemoveSupplierProductAsync(id, productId);
        return Ok(ApiResponse.SuccessResult("Product unlinked from supplier successfully."));
    }
}
