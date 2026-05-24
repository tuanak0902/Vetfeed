using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class SalesInvoiceDto
{
    public Guid Id { get; set; }
    public string? SalesInvoiceCode { get; set; }
    public Guid CustomerId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal SubtotalAmount { get; set; }
    public decimal DiscountPercent { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalAmount { get; set; }
    public PaymentMethodEnum PaymentMethod { get; set; }
    public PaymentStatusEnum PaymentStatus { get; set; }
    public decimal DepositAmount { get; set; }
    public decimal DebtAmount { get; set; }
    public List<SalesInvoiceItemDto> Items { get; set; } = new();
}

public class SalesInvoiceItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string? SaleUnit { get; set; }
}

public class CreateSalesInvoiceDto
{
    [Required]
    public Guid CustomerId { get; set; }

    [Required]
    public Guid WarehouseId { get; set; }

    [Required]

    public DateTime SaleDate { get; set; }

    [Range(0, 100)]
    public decimal DiscountPercent { get; set; }

    [Range(0, double.MaxValue)]
    public decimal DepositAmount { get; set; }

    public PaymentMethodEnum PaymentMethod { get; set; }

    public string? Notes { get; set; }

    public DateTime? DueDate { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreateSalesInvoiceItemDto> Items { get; set; } = new();
}

public class CreateSalesInvoiceItemDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public Guid BatchId { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }

    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal UnitPrice { get; set; }

    public string? Unit { get; set; }
    public string? Notes { get; set; }
}

public class SalesInvoiceFilterDto
{
    public string? Keyword { get; set; }
    public Guid? WarehouseId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; }
}
