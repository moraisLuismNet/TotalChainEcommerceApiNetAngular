using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IStockRepository : IRepository<Stock>
{
    Task<IEnumerable<Stock>> GetAll();
    Task<IEnumerable<Stock>> GetByProductId(string productId);
}
