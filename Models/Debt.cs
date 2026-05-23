using System;
using System.ComponentModel.DataAnnotations;
using Vetfeed.Enums;

namespace Vetfeed.Models
{
    /// <summary>
    /// Debt ledger (debt transactions)
    /// </summary>
    public class Debt
    {
        [Key]
        public Guid Id { get; set; }

        public Guid StoreId { get; set; }

        public EntityTypeEnum EntityType { get; set; } // Customer or Supplier

        public Guid EntityId { get; set; }

        public Guid? ReferenceId { get; set; } // Related document (invoice, receipt, etc.)

        public decimal Amount { get; set; } // + increase debt, - decrease debt

        public DateTime IncurredAt { get; set; }

        public DateTime? DueDate { get; set; }

        public string? Notes { get; set; }
    }
}