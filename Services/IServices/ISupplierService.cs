using Vetfeed.DTOs;

namespace Vetfeed.Services.IServices;

public interface ISupplierService
{
    Task<PaginatedList<SupplierDto>> GetSuppliersAsync(SupplierFilterDto filter);
    Task<SupplierDto?> GetSupplierByIdAsync(Guid id);
    Task<SupplierDto> CreateSupplierAsync(SupplierCreateDto dto);
    Task UpdateSupplierAsync(Guid id, SupplierUpdateDto dto);
    Task DeleteSupplierAsync(Guid id);

    // Supplier Product Management
    Task<IEnumerable<SupplierProductDto>> GetSupplierProductsAsync(Guid supplierId);
    Task AddSupplierProductAsync(Guid supplierId, SupplierProductAddDto dto);
    Task UpdateSupplierProductAsync(Guid supplierId, Guid productId, SupplierProductUpdateDto dto);
    Task RemoveSupplierProductAsync(Guid supplierId, Guid productId);
}
