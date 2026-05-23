using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class ImportReceiptItemRepository : BaseRepository<ImportReceiptItem>, IImportReceiptItemRepository
{
    public ImportReceiptItemRepository(VetFeedDbContext context) : base(context)
    {
    }
}
