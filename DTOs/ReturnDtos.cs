using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.DTOs;

public class ReturnReceiptDto
{
    public Guid Id { get; set; }
    public string ReturnReceiptCode { get; set; } = null!;
    public DateTime ReturnDate { get; set; }
    public Guid SalesInvoiceId { get; set; }
    public Guid CustomerId { get; set; }
    public string? Reason { get; set; }
    public decimal TotalAmount { get; set; }
    public RefundMethodEnum RefundMethod { get; set; }
    public List<ReturnReceiptItemDto> Items { get; set; } = new();
}

public class ReturnReceiptItemDto
{
    public Guid Id { get; set; }
    public Guid BatchId { get; set; }
    public decimal ReturnQuantity { get; set; }
    public decimal RefundUnitPrice { get; set; }
    public string? ReturnUnit { get; set; }
    public string? Notes { get; set; }
}

public class CreateReturnReceiptDto
{
    [Required]
    public Guid SalesInvoiceId { get; set; }
    
    [Required]
    public DateTime ReturnDate { get; set; }
    
    public string? Reason { get; set; }
    
    [Required]
    public RefundMethodEnum RefundMethod { get; set; }
    
    [Required]
    [MinLength(1)]
    public List<CreateReturnReceiptItemDto> Items { get; set; } = new();
}

public class CreateReturnReceiptItemDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public Guid WarehouseId { get; set; }

    [Required]
    public Guid BatchId { get; set; }

    
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Quantity { get; set; }
    
    [Required]
    public decimal RefundUnitPrice { get; set; }
    
    public string? Unit { get; set; }
    public string? Notes { get; set; }
}
