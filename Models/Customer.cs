using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Customer management table
    /// </summary>
    public class Customer
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public string? CustomerCode { get; set; }

        public string? CustomerName { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public CustomerTypeEnum CustomerType { get; set; }

        public decimal? DebtLimit { get; set; }

        public decimal TotalPurchaseAmount { get; set; }

        public decimal CurrentDebtAmount { get; set; }

        public CustomerStatusEnum Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<SalesInvoice>? SalesInvoices { get; set; }
        public ICollection<ReturnReceipt>? ReturnReceipts { get; set; }
    }
}