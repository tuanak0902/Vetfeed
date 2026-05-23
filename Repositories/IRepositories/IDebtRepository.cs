using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories
{
    public interface IDebtRepository : IBaseRepository<Debt>
    {
        Task<IEnumerable<Debt>> GetByEntityAsync(Guid entityId, Enums.EntityTypeEnum entityType);
        Task<IEnumerable<Debt>> GetByReferenceAsync(Guid referenceId);
    }
}
