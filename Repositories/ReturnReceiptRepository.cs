using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class ReturnReceiptRepository : BaseRepository<ReturnReceipt>, IReturnReceiptRepository
{
    public ReturnReceiptRepository(VetFeedDbContext context) : base(context)
    {
    }
}
