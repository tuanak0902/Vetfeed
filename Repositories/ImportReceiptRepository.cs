using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;
using Vetfeed.Enums;

namespace Vetfeed.Repositories;

public class ImportReceiptRepository : BaseRepository<ImportReceipt>, IImportReceiptRepository
{
    public ImportReceiptRepository(VetFeedDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null)
    {
        return await _dbSet.AnyAsync(r => r.ImportReceiptCode == code && r.Id != excludeId);
    }
    public async Task<bool> TryApproveAsync(Guid receiptId)
    {
        var rowsAffected = await _dbSet
            .Where(r =>
                r.Id == receiptId &&
                r.Status == ImportReceiptStatusEnum.PENDING)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(r => r.Status, ImportReceiptStatusEnum.APPROVED)
                .SetProperty(r => r.UpdatedAt, DateTime.UtcNow));

        return rowsAffected > 0;
    }
}
