using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IUnitConversionRepository : IBaseRepository<UnitConversion>
{
    Task<IEnumerable<UnitConversion>> GetByProductAsync(Guid productId);
    void DeleteRange(IEnumerable<UnitConversion> entities);
}
