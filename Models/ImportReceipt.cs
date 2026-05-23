using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Import receipt from supplier
    /// </summary>
    public class ImportReceipt
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public string? ImportReceiptCode { get; set; }

        public Guid SupplierId { get; set; }

        public Guid WarehouseId { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal DebtAmount { get; set; }

        public PaymentMethodEnum PaymentMethod { get; set; }

        public ImportReceiptStatusEnum Status { get; set; }

        public string? Notes { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Navigation
        public Supplier? Supplier { get; set; }
        public Warehouse? Warehouse { get; set; }
        public ICollection<ImportReceiptItem>? ImportReceiptItems { get; set; }
    }
}