using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class ImportReceiptDto
{
    public Guid Id { get; set; }
    public string? ImportReceiptCode { get; set; }
    public Guid SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public Guid WarehouseId { get; set; }
    public string? WarehouseName { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal DebtAmount { get; set; }
    public PaymentMethodEnum PaymentMethod { get; set; }
    public ImportReceiptStatusEnum Status { get; set; }
    public string? Notes { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<ImportReceiptItemDto> Items { get; set; } = new();
}

public class ImportReceiptItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? ProductCode { get; set; }
    public string? BatchCode { get; set; }
    public DateTime? ManufactureDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public decimal Quantity { get; set; }
    public string? ImportUnit { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal ConvertedQuantity { get; set; }
    public decimal BaseUnitPrice { get; set; }
}

public class ImportReceiptCreateDto
{
    [Required]
    public Guid SupplierId { get; set; }

    [Required]
    public Guid WarehouseId { get; set; }

    public string? ImportReceiptCode { get; set; }

    public string? Notes { get; set; }

    [Range(0, double.MaxValue)]
    public decimal PaidAmount { get; set; }

    public PaymentMethodEnum PaymentMethod { get; set; }

    public DateTime? DueDate { get; set; }

    [Required]
    [MinLength(1, ErrorMessage = "At least one item is required")]
    public List<ImportReceiptItemCreateDto> Items { get; set; } = new();
}

public class ImportReceiptItemCreateDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public string BatchCode { get; set; } = string.Empty;

    public DateTime? ManufactureDate { get; set; }

    [Required]
    public DateTime ExpiryDate { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
    public decimal Quantity { get; set; }

    [Required]
    public string ImportUnit { get; set; } = string.Empty;

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Unit price cannot be negative")]
    public decimal UnitPrice { get; set; }
}

public class ImportFilterDto
{
    public string? Keyword { get; set; }
    public Guid? SupplierId { get; set; }
    public Guid? WarehouseId { get; set; }
    public ImportReceiptStatusEnum? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class ImportReceiptUpdateDto
{
    [Required]
    public Guid SupplierId { get; set; }

    [Required]
    public Guid WarehouseId { get; set; }

    public string? Notes { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Paid amount cannot be negative")]
    public decimal PaidAmount { get; set; }

    public PaymentMethodEnum PaymentMethod { get; set; }

    public DateTime? DueDate { get; set; }
}
