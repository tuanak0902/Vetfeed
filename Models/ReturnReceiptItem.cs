using System;
using System.ComponentModel.DataAnnotations;

namespace Vetfeed.Models
{
    /// <summary>
    /// Return receipt item details (batch, quantity, refund price)
    /// </summary>
    public class ReturnReceiptItem
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ReturnReceiptId { get; set; }

        public Guid BatchId { get; set; }

        public decimal ReturnQuantity { get; set; }

        public decimal RefundUnitPrice { get; set; }

        public string? ReturnUnit { get; set; }

        public string? Notes { get; set; }

        // Navigation
        public ReturnReceipt? ReturnReceipt { get; set; }
        public Batch? Batch { get; set; }
    }
}