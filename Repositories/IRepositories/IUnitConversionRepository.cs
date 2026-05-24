using Vetfeed.Models;

namespace Vetfeed.Repositories.IRepositories;

public interface IUnitConversionRepository : IBaseRepository<UnitConversion>
{
    Task<IEnumerable<UnitConversion>> GetByProductAsync(Guid productId);
    Task<UnitConversion?> GetByProductAndImportUnitAsync(Guid productId, string importUnit);
    void DeleteRange(IEnumerable<UnitConversion> entities);
}
