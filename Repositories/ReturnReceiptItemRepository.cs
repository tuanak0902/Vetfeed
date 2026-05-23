using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class ReturnReceiptItemRepository : BaseRepository<ReturnReceiptItem>, IReturnReceiptItemRepository
{
    public ReturnReceiptItemRepository(VetFeedDbContext context) : base(context)
    {
    }
}
