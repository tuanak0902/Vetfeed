using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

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
}
