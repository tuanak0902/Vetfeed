using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Helpers;

namespace Vetfeed.Services.IServices;

public interface IDebtService
{
    /// <summary>
    /// Returns a paged summary list (one row per customer/supplier with a non-zero balance).
    /// </summary>
    Task<ApiResponse<PaginatedList<DebtSummaryDto>>> GetDebtSummaryAsync(DebtFilterDto filter);

    /// <summary>
    /// Returns full detail + transaction history for a single entity.
    /// </summary>
    Task<ApiResponse<DebtDetailDto>> GetDebtDetailAsync(EntityTypeEnum entityType, Guid entityId);

    /// <summary>
    /// Internal: creates a ledger entry and updates the aggregate balance.
    /// Positive amount = debt incurred. Negative amount = debt repaid.
    /// </summary>
    Task RecordDebtChangeAsync(
        EntityTypeEnum entityType,
        Guid entityId,
        Guid storeId,
        decimal changeAmount,
        Guid? referenceId = null,
        string? notes = null,
        DateTime? dueDate = null);

    /// <summary>
    /// Records a manual debt payment (reduces balance).
    /// </summary>
    Task<ApiResponse<object>> RecordPaymentAsync(RecordDebtPaymentDto dto);
}
