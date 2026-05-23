using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IImportReceiptRepository : IBaseRepository<ImportReceipt>
{
    Task<bool> ExistsByCodeAsync(string code, Guid? excludeId = null);
}
