using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class WarehouseTransferRepository : BaseRepository<WarehouseTransfer>, IWarehouseTransferRepository
{
    public WarehouseTransferRepository(VetFeedDbContext context) : base(context)
    {
    }
}
