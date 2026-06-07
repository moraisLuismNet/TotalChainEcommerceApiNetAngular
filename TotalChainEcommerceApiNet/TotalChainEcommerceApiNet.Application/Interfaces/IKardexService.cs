using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IKardexService
{
    Task<IEnumerable<KardexDTO>> GetAll();
    Task<KardexDTO> GetById(int id);
    Task<IEnumerable<KardexDTO>> GetByProductId(string productId);
    Task<IEnumerable<KardexDTO>> GetByDateRangeAsync(DateTime from, DateTime to);
    Task<KardexDTO> RegisterEntry(string productId, int quantity);
    Task<KardexDTO> RegisterExit(string productId, int quantity);
}
