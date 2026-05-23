using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class WarehouseTransferItemRepository : BaseRepository<WarehouseTransferItem>, IWarehouseTransferItemRepository
{
    public WarehouseTransferItemRepository(VetFeedDbContext context) : base(context)
    {
    }
}
