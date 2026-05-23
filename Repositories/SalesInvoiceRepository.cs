using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories;

public class SalesInvoiceRepository : BaseRepository<SalesInvoice>, ISalesInvoiceRepository
{
    public SalesInvoiceRepository(VetFeedDbContext context) : base(context)
    {
    }
}
