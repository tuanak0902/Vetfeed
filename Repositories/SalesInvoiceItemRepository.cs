using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class SalesInvoiceItemRepository : BaseRepository<SalesInvoiceItem>, ISalesInvoiceItemRepository
{
    public SalesInvoiceItemRepository(VetFeedDbContext context) : base(context)
    {
    }
}
