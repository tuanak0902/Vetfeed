using Vetfeed.Enums;

namespace Vetfeed.DTOs;

/// <summary>
/// Summary row shown in the debt list view (one per customer/supplier).
/// </summary>
public class DebtSummaryDto
{
    public Guid EntityId { get; set; }
    public EntityTypeEnum EntityType { get; set; }
    public string? EntityName { get; set; }
    public string? PhoneNumber { get; set; }
    public decimal CurrentDebtAmount { get; set; }
}

/// <summary>
/// Full detail (header + transaction history) shown in the modal.
/// </summary>
public class DebtDetailDto
{
    public Guid EntityId { get; set; }
    public EntityTypeEnum EntityType { get; set; }
    public string? EntityName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public decimal CurrentDebtAmount { get; set; }
    public List<DebtTransactionDto> Transactions { get; set; } = new();
}

/// <summary>
/// A single ledger entry (positive = debt incurred, negative = debt paid).
/// </summary>
public class DebtTransactionDto
{
    public Guid Id { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? ReferenceCode { get; set; }  // Invoice/receipt code for display
    public decimal Amount { get; set; }          // +incurred / -repaid
    public DateTime IncurredAt { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// DTO for recording a manual debt payment.
/// </summary>
public class RecordDebtPaymentDto
{
    public Guid EntityId { get; set; }
    public EntityTypeEnum EntityType { get; set; }
    public decimal PaymentAmount { get; set; }
    public string? Notes { get; set; }
}

/// <summary>
/// Filter parameters for the debt summary list.
/// </summary>
public class DebtFilterDto
{
    public EntityTypeEnum? EntityType { get; set; }
    public string? Keyword { get; set; }         // Name / phone search
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
