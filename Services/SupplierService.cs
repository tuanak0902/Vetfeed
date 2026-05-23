using Vetfeed.DTOs;
using Vetfeed.Models;
using Vetfeed.Repositories;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Enums;
using Vetfeed.StoreContext;
using Vetfeed.Services.IServices;

namespace Vetfeed.Services;

public class SupplierService : ISupplierService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoreProvider _storeProvider;

    public SupplierService(IUnitOfWork unitOfWork, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _storeProvider = storeProvider;
    }

    public async Task<PaginatedList<SupplierDto>> GetSuppliersAsync(SupplierFilterDto filter)
    {
        var pagedSuppliers = await _unitOfWork.Suppliers.GetPagedAsync(filter);
        
        return new PaginatedList<SupplierDto>
        {
            Items = pagedSuppliers.Items.Select(MapToDto),
            TotalCount = pagedSuppliers.TotalCount,
            PageNumber = pagedSuppliers.PageNumber,
            PageSize = pagedSuppliers.PageSize
        };
    }

    public async Task<SupplierDto?> GetSupplierByIdAsync(Guid id)
    {
        var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);
        return supplier == null ? null : MapToDto(supplier);
    }

    public async Task<SupplierDto> CreateSupplierAsync(SupplierCreateDto dto)
    {
        // Unique checks
        if (await _unitOfWork.Suppliers.ExistsByCodeAsync(dto.SupplierCode))
            throw new Exception("Supplier code already exists.");

        if (await _unitOfWork.Suppliers.ExistsByNameAsync(dto.SupplierName))
            throw new Exception("Supplier name already exists.");

        var supplier = new Supplier
        {
            Id = Guid.NewGuid(),
            StoreId = _storeProvider.StoreId ?? Guid.Empty, // TODO: Handle Admin case properly
            SupplierCode = dto.SupplierCode,
            SupplierName = dto.SupplierName,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            Status = dto.Status,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Suppliers.AddAsync(supplier);
        await _unitOfWork.CompleteAsync();

        return MapToDto(supplier);
    }

    public async Task UpdateSupplierAsync(Guid id, SupplierUpdateDto dto)
    {
        var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);
        if (supplier == null) throw new Exception("Supplier not found.");

        // Unique checks
        if (await _unitOfWork.Suppliers.ExistsByCodeAsync(dto.SupplierCode, id))
            throw new Exception("Supplier code already exists.");

        if (await _unitOfWork.Suppliers.ExistsByNameAsync(dto.SupplierName, id))
            throw new Exception("Supplier name already exists.");

        supplier.SupplierCode = dto.SupplierCode;
        supplier.SupplierName = dto.SupplierName;
        supplier.PhoneNumber = dto.PhoneNumber;
        supplier.Address = dto.Address;
        supplier.Status = dto.Status;
        supplier.Notes = dto.Notes;

        _unitOfWork.Suppliers.Update(supplier);
        await _unitOfWork.CompleteAsync();
    }

    public async Task DeleteSupplierAsync(Guid id)
    {
        var supplier = await _unitOfWork.Suppliers.GetByIdAsync(id);
        if (supplier == null) throw new Exception("Supplier not found.");

        // Dependency check
        if (await _unitOfWork.Suppliers.HasDependenciesAsync(id))
            throw new Exception("Cannot delete supplier as it is referenced by historical records (invoices, receipts, or debt).");

        // Soft delete
        supplier.Status = SupplierStatusEnum.DELETED;
        _unitOfWork.Suppliers.Update(supplier);
        await _unitOfWork.CompleteAsync();
    }

    public async Task<IEnumerable<SupplierProductDto>> GetSupplierProductsAsync(Guid supplierId)
    {
        var links = await _unitOfWork.SupplierProducts.GetBySupplierIdAsync(supplierId);
        return links.Select(MapToSupplierProductDto);
    }

    public async Task AddSupplierProductAsync(Guid supplierId, SupplierProductAddDto dto)
    {
        var supplier = await _unitOfWork.Suppliers.GetByIdAsync(supplierId);
        if (supplier == null) throw new Exception("Supplier not found.");

        var product = await _unitOfWork.Products.GetByIdAsync(dto.ProductId);
        if (product == null) throw new Exception("Product not found.");

        var existing = await _unitOfWork.SupplierProducts.GetBySupplierAndProductAsync(supplierId, dto.ProductId);
        if (existing != null) throw new Exception("This product is already linked to the supplier.");

        var link = new SupplierProduct
        {
            Id = Guid.NewGuid(),
            SupplierId = supplierId,
            ProductId = dto.ProductId,
            DefaultImportPrice = dto.DefaultImportPrice,
            Status = dto.Status,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.SupplierProducts.AddAsync(link);
        await _unitOfWork.CompleteAsync();
    }

    public async Task UpdateSupplierProductAsync(Guid supplierId, Guid productId, SupplierProductUpdateDto dto)
    {
        var link = await _unitOfWork.SupplierProducts.GetBySupplierAndProductAsync(supplierId, productId);
        if (link == null) throw new Exception("Supplier-Product link not found.");

        link.DefaultImportPrice = dto.DefaultImportPrice;
        if (dto.Status != default) link.Status = dto.Status;
        link.Notes = dto.Notes;

        _unitOfWork.SupplierProducts.Update(link);
        await _unitOfWork.CompleteAsync();
    }

    public async Task RemoveSupplierProductAsync(Guid supplierId, Guid productId)
    {
        var link = await _unitOfWork.SupplierProducts.GetBySupplierAndProductAsync(supplierId, productId);
        if (link == null) throw new Exception("Supplier-Product link not found.");

        _unitOfWork.SupplierProducts.Delete(link);
        await _unitOfWork.CompleteAsync();
    }

    private SupplierDto MapToDto(Supplier supplier)
    {
        return new SupplierDto
        {
            Id = supplier.Id,
            SupplierCode = supplier.SupplierCode,
            SupplierName = supplier.SupplierName,
            PhoneNumber = supplier.PhoneNumber,
            Address = supplier.Address,
            Status = supplier.Status,
            Notes = supplier.Notes,
            CreatedAt = supplier.CreatedAt
        };
    }

    private SupplierProductDto MapToSupplierProductDto(SupplierProduct link)
    {
        return new SupplierProductDto
        {
            Id = link.Id,
            SupplierId = link.SupplierId,
            ProductId = link.ProductId,
            ProductName = link.Product?.ProductName,
            ProductCode = link.Product?.ProductCode,
            DefaultImportPrice = link.DefaultImportPrice,
            Status = link.Status,
            Notes = link.Notes,
            CreatedAt = link.CreatedAt
        };
    }
}
