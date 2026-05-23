using Vetfeed.DTOs;
using Vetfeed.Enums;
using Vetfeed.Helpers;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Services.IServices;
using Vetfeed.StoreContext;

namespace Vetfeed.Services;

public class DebtService : IDebtService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStoreProvider _storeProvider;

    public DebtService(IUnitOfWork unitOfWork, IStoreProvider storeProvider)
    {
        _unitOfWork = unitOfWork;
        _storeProvider = storeProvider;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Summary list
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<ApiResponse<PaginatedList<DebtSummaryDto>>> GetDebtSummaryAsync(DebtFilterDto filter)
    {
        var summaries = new List<DebtSummaryDto>();

        // Customers with debt
        if (!filter.EntityType.HasValue || filter.EntityType == EntityTypeEnum.CUSTOMER)
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            var customerDebtors = customers.Where(c => c.CurrentDebtAmount != 0);

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.ToLower();
                customerDebtors = customerDebtors.Where(c =>
                    (c.CustomerName != null && c.CustomerName.ToLower().Contains(kw)) ||
                    (c.PhoneNumber != null && c.PhoneNumber.Contains(kw)));
            }

            summaries.AddRange(customerDebtors.Select(c => new DebtSummaryDto
            {
                EntityId = c.Id,
                EntityType = EntityTypeEnum.CUSTOMER,
                EntityName = c.CustomerName,
                PhoneNumber = c.PhoneNumber,
                CurrentDebtAmount = c.CurrentDebtAmount
            }));
        }

        // Suppliers with debt
        if (!filter.EntityType.HasValue || filter.EntityType == EntityTypeEnum.SUPPLIER)
        {
            var suppliers = await _unitOfWork.Suppliers.GetAllAsync();
            var supplierDebtors = suppliers.Where(s => s.CurrentDebtAmount != 0);

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var kw = filter.Keyword.ToLower();
                supplierDebtors = supplierDebtors.Where(s =>
                    (s.SupplierName != null && s.SupplierName.ToLower().Contains(kw)) ||
                    (s.PhoneNumber != null && s.PhoneNumber.Contains(kw)));
            }

            summaries.AddRange(supplierDebtors.Select(s => new DebtSummaryDto
            {
                EntityId = s.Id,
                EntityType = EntityTypeEnum.SUPPLIER,
                EntityName = s.SupplierName,
                PhoneNumber = s.PhoneNumber,
                CurrentDebtAmount = s.CurrentDebtAmount
            }));
        }

        var totalCount = summaries.Count;
        var paged = summaries
            .OrderByDescending(x => Math.Abs(x.CurrentDebtAmount))
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        return ApiResponse<PaginatedList<DebtSummaryDto>>.SuccessResult(new PaginatedList<DebtSummaryDto>
        {
            Items = paged,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        });
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Detail (for modal)
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<ApiResponse<DebtDetailDto>> GetDebtDetailAsync(EntityTypeEnum entityType, Guid entityId)
    {
        string? entityName = null;
        string? phoneNumber = null;
        string? address = null;
        decimal currentDebt = 0;

        if (entityType == EntityTypeEnum.CUSTOMER)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(entityId);
            if (customer == null)
                return ApiResponse<DebtDetailDto>.FailureResult("Customer not found.");
            entityName = customer.CustomerName;
            phoneNumber = customer.PhoneNumber;
            address = customer.Address;
            currentDebt = customer.CurrentDebtAmount;
        }
        else
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(entityId);
            if (supplier == null)
                return ApiResponse<DebtDetailDto>.FailureResult("Supplier not found.");
            entityName = supplier.SupplierName;
            phoneNumber = supplier.PhoneNumber;
            address = supplier.Address;
            currentDebt = supplier.CurrentDebtAmount;
        }

        var ledger = await _unitOfWork.Debts.GetByEntityAsync(entityId, entityType);

        // Enrich with reference codes
        var transactions = new List<DebtTransactionDto>();
        foreach (var entry in ledger)
        {
            string? referenceCode = null;

            if (entry.ReferenceId.HasValue)
            {
                if (entityType == EntityTypeEnum.CUSTOMER)
                {
                    var invoice = await _unitOfWork.SalesInvoices.GetByIdAsync(entry.ReferenceId.Value);
                    referenceCode = invoice?.SalesInvoiceCode;
                }
                else
                {
                    var receipt = await _unitOfWork.ImportReceipts.GetByIdAsync(entry.ReferenceId.Value);
                    referenceCode = receipt?.ImportReceiptCode;
                }
            }

            transactions.Add(new DebtTransactionDto
            {
                Id = entry.Id,
                ReferenceId = entry.ReferenceId,
                ReferenceCode = referenceCode,
                Amount = entry.Amount,
                IncurredAt = entry.IncurredAt,
                DueDate = entry.DueDate,
                Notes = entry.Notes
            });
        }

        return ApiResponse<DebtDetailDto>.SuccessResult(new DebtDetailDto
        {
            EntityId = entityId,
            EntityType = entityType,
            EntityName = entityName,
            PhoneNumber = phoneNumber,
            Address = address,
            CurrentDebtAmount = currentDebt,
            Transactions = transactions
        });
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Internal: record a single ledger change
    // Called by SalesInvoiceService and ImportService inside their transactions.
    // ─────────────────────────────────────────────────────────────────────────

    public async Task RecordDebtChangeAsync(
        EntityTypeEnum entityType,
        Guid entityId,
        Guid storeId,
        decimal changeAmount,
        Guid? referenceId = null,
        string? notes = null,
        DateTime? dueDate = null)
    {
        // 1. Write ledger entry
        var entry = new Debt
        {
            Id = Guid.NewGuid(),
            StoreId = storeId,
            EntityType = entityType,
            EntityId = entityId,
            ReferenceId = referenceId,
            Amount = changeAmount,
            IncurredAt = DateTime.UtcNow,
            DueDate = dueDate,
            Notes = notes
        };
        await _unitOfWork.Debts.AddAsync(entry);

        // 2. Update aggregate balance on the entity
        if (entityType == EntityTypeEnum.CUSTOMER)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(entityId)
                ?? throw new Exception($"Customer {entityId} not found when updating debt.");
            customer.CurrentDebtAmount += changeAmount;
            // TotalPurchaseAmount increases for positive (sale) entries
            if (changeAmount > 0)
                customer.TotalPurchaseAmount += changeAmount;
        }
        else
        {
            var supplier = await _unitOfWork.Suppliers.GetByIdAsync(entityId)
                ?? throw new Exception($"Supplier {entityId} not found when updating debt.");
            supplier.CurrentDebtAmount += changeAmount;
        }
        // Caller (service) is responsible for calling CompleteAsync / CommitTransactionAsync
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Manual payment recording
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<ApiResponse<object>> RecordPaymentAsync(RecordDebtPaymentDto dto)
    {
        var response = new ApiResponse<object>();
        try
        {
            if (dto.PaymentAmount <= 0)
                throw new Exception("Payment amount must be greater than zero.");

            var storeId = _storeProvider.StoreId ?? Guid.Empty;

            await _unitOfWork.BeginTransactionAsync();

            // Negative amount = reducing debt
            await RecordDebtChangeAsync(
                entityType: dto.EntityType,
                entityId: dto.EntityId,
                storeId: storeId,
                changeAmount: -dto.PaymentAmount,
                referenceId: null,
                notes: dto.Notes ?? "Manual debt payment");

            await _unitOfWork.CompleteAsync();
            await _unitOfWork.CommitTransactionAsync();

            response.Success = true;
            response.Message = "Payment recorded successfully.";
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync();
            response.Success = false;
            response.Message = ex.Message;
        }
        return response;
    }
}
