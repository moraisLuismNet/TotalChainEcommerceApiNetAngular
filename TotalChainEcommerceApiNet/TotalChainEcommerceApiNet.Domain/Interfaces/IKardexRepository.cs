using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IKardexRepository : IRepository<Kardex>
{
    Task<IEnumerable<Kardex>> GetAll();
    Task<IEnumerable<Kardex>> GetByProductId(string productId);
    Task<IEnumerable<Kardex>> GetByDateRangeAsync(DateTime from, DateTime to);
}
