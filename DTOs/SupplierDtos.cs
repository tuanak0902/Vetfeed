using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class SupplierDto
{
    public Guid Id { get; set; }
    public string? SupplierCode { get; set; }
    public string? SupplierName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public SupplierStatusEnum Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SupplierCreateDto
{
    [Required(ErrorMessage = "Supplier code is required")]
    public string SupplierCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Supplier name is required")]
    public string SupplierName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [Phone(ErrorMessage = "Invalid phone number format")]
    public string PhoneNumber { get; set; } = string.Empty;

    public string? Address { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public SupplierStatusEnum Status { get; set; } = SupplierStatusEnum.ACTIVE;

    public string? Notes { get; set; }
}

public class SupplierUpdateDto : SupplierCreateDto
{
}

public class SupplierFilterDto
{
    public string? Keyword { get; set; }
    public SupplierStatusEnum? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
}

public class PaginatedList<T>
{
    public IEnumerable<T> Items { get; set; } = new List<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public class SupplierProductDto
{
    public Guid Id { get; set; }
    public Guid SupplierId { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? ProductCode { get; set; }
    public decimal? DefaultImportPrice { get; set; }
    public SupplierProductStatusEnum Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SupplierProductAddDto
{
    [Required]
    public Guid ProductId { get; set; }
    public decimal? DefaultImportPrice { get; set; }
    public SupplierProductStatusEnum Status { get; set; } = SupplierProductStatusEnum.ACTIVE;
    public string? Notes { get; set; }
}

public class SupplierProductUpdateDto
{
    public decimal? DefaultImportPrice { get; set; }
    public SupplierProductStatusEnum Status { get; set; }
    public string? Notes { get; set; }
}
