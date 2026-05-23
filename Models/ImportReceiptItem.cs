using System;
using System.ComponentModel.DataAnnotations;

namespace Vetfeed.Models
{
    /// <summary>
    /// Import receipt item (batch + quantity)
    /// </summary>
    public class ImportReceiptItem
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ImportReceiptId { get; set; }

        public Guid BatchId { get; set; }

        public decimal Quantity { get; set; }

        public decimal? UnitPrice { get; set; }

        public string? ImportUnit { get; set; }

        public decimal ConvertedQuantity { get; set; }

        public decimal BaseUnitPrice { get; set; }

        // Navigation
        public ImportReceipt? ImportReceipt { get; set; }
        public Batch? Batch { get; set; }
    }
}