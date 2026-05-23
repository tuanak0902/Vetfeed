using System;
using System.ComponentModel.DataAnnotations;

namespace Vetfeed.Models
{
    /// <summary>
    /// Sales invoice item (warehouse, batch, quantity)
    /// </summary>
    public class SalesInvoiceItem
    {
        [Key]
        public Guid Id { get; set; }

        public Guid SalesInvoiceId { get; set; }
        public Guid ProductId { get; set; }


        public Guid? WarehouseId { get; set; }


        public Guid? BatchId { get; set; }


        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public string? SaleUnit { get; set; }

        public decimal ConvertedQuantity { get; set; }

        public decimal BaseCostPrice { get; set; }

        public decimal TotalCostAmount { get; set; }

        public string? Notes { get; set; }

        // Navigation
        public SalesInvoice? SalesInvoice { get; set; }
        public Warehouse? Warehouse { get; set; }
        public Batch? Batch { get; set; }
    }
}