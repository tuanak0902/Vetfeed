using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Customer return receipt
    /// </summary>
    public class ReturnReceipt
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public string? ReturnReceiptCode { get; set; }

        public DateTime ReturnDate { get; set; }

        public Guid SalesInvoiceId { get; set; }

        public Guid CustomerId { get; set; }

        public string? Reason { get; set; }

        public decimal TotalAmount { get; set; }

        public RefundMethodEnum RefundMethod { get; set; }

        // Navigation
        public SalesInvoice? SalesInvoice { get; set; }
        public Customer? Customer { get; set; }
        public ICollection<ReturnReceiptItem>? ReturnReceiptItems { get; set; }
    }
}