using Microsoft.EntityFrameworkCore;
using Vetfeed.Data;
using Vetfeed.Models;
using Vetfeed.Repositories.IRepositories;

namespace Vetfeed.Repositories
{
    public class DebtRepository : BaseRepository<Debt>, IDebtRepository
    {
        public DebtRepository(VetFeedDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Debt>> GetByEntityAsync(Guid entityId, Enums.EntityTypeEnum entityType)
        {
            return await _dbSet
                .Where(x => x.EntityId == entityId && x.EntityType == entityType)
                .OrderByDescending(x => x.IncurredAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Debt>> GetByReferenceAsync(Guid referenceId)
        {
            return await _dbSet
                .Where(x => x.ReferenceId == referenceId)
                .OrderByDescending(x => x.IncurredAt)
                .ToListAsync();
        }
    }
}
