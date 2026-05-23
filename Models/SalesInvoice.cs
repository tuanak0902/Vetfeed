using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Sales invoice
    /// </summary>
    public class SalesInvoice
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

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

        public DateTime? DueDate { get; set; }

        public string? Notes { get; set; }

        // Navigation
        public Customer? Customer { get; set; }
        public ICollection<SalesInvoiceItem>? SalesInvoiceItems { get; set; }
        public ICollection<ReturnReceipt>? ReturnReceipts { get; set; }
    }
}