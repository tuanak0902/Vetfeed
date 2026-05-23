using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Supplier management table
    /// </summary>
    public class Supplier
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public string? SupplierCode { get; set; }

        public string? SupplierName { get; set; }

        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }

        public decimal CurrentDebtAmount { get; set; }

        public SupplierStatusEnum Status { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation
        public ICollection<SupplierProduct>? SupplierProducts { get; set; }
        public ICollection<ImportReceipt>? ImportReceipts { get; set; }
    }
}