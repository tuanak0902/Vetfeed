using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Vetfeed.Models
{
    /// <summary>
    /// Product batch (lot)
    /// </summary>
    public class Batch
    {
        [Key]
        public Guid Id { get; set; }

        public string? BatchCode { get; set; }

        public Guid ProductId { get; set; }

        public DateTime? ManufactureDate { get; set; }

        public DateTime ExpiryDate { get; set; }

        // Navigation
        public Product? Product { get; set; }

        public ICollection<Inventory>? Inventories { get; set; }
        public ICollection<ImportReceiptItem>? ImportReceiptItems { get; set; }
        public ICollection<SalesInvoiceItem>? SalesInvoiceItems { get; set; }
        public ICollection<WarehouseTransferItem>? WarehouseTransferItems { get; set; }
        public ICollection<ReturnReceiptItem>? ReturnReceiptItems { get; set; }
        public ICollection<StockMovement>? StockMovements { get; set; }
    }
}