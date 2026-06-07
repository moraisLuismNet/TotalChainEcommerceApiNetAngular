using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Enums;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class KardexService : IKardexService
{
    private readonly IKardexRepository _kardexRepository;
    private readonly IProductRepository _productRepository;

    public KardexService(IKardexRepository kardexRepository, IProductRepository productRepository)
    {
        _kardexRepository = kardexRepository;
        _productRepository = productRepository;
    }

    public async Task<IEnumerable<KardexDTO>> GetAll()
    {
        var records = await _kardexRepository.GetAll();
        return records.Select(ToDTO);
    }

    public async Task<KardexDTO> GetById(int id)
    {
        var record = await _kardexRepository.GetById(id.ToString());
        return ToDTO(record!);
    }

    public async Task<IEnumerable<KardexDTO>> GetByProductId(string productId)
    {
        var records = await _kardexRepository.GetByProductId(productId);
        return records.Select(ToDTO);
    }

    public async Task<IEnumerable<KardexDTO>> GetByDateRangeAsync(DateTime from, DateTime to)
    {
        var records = await _kardexRepository.GetByDateRangeAsync(from, to);
        return records.Select(ToDTO);
    }

    public async Task<KardexDTO> RegisterEntry(string productId, int quantity)
    {
        var product = await _productRepository.GetById(productId);
        if (product == null)
            throw new ArgumentException($"Product with ID {productId} not found");

        var totalStock = product.Stocks?.Sum(s => s.Quantity) ?? 0;

        var kardex = new Kardex
        {
            ProductId = productId,
            Date = DateTime.UtcNow,
            MovementType = MovementType.Purchase,
            Quantity = quantity,
            StockBefore = totalStock,
            StockAfter = totalStock + quantity,
        };

        await _kardexRepository.Add(kardex);

        if (product.Stocks != null && product.Stocks.Any())
        {
            var stock = product.Stocks.First();
            stock.Quantity += quantity;
        }
        await _productRepository.UpdateAsync(product);

        var saved = await _kardexRepository.GetById(kardex.Id.ToString());
        return ToDTO(saved!);
    }

    public async Task<KardexDTO> RegisterExit(string productId, int quantity)
    {
        var product = await _productRepository.GetById(productId);
        if (product == null)
            throw new ArgumentException($"Product with ID {productId} not found");

        var totalStock = product.Stocks?.Sum(s => s.Quantity) ?? 0;
        if (quantity > totalStock)
            throw new InvalidOperationException("Cannot exit more than available stock");

        var kardex = new Kardex
        {
            ProductId = productId,
            Date = DateTime.UtcNow,
            MovementType = MovementType.Sale,
            Quantity = quantity,
            StockBefore = totalStock,
            StockAfter = totalStock - quantity,
        };

        await _kardexRepository.Add(kardex);

        if (product.Stocks != null && product.Stocks.Any())
        {
            var stock = product.Stocks.First();
            stock.Quantity -= quantity;
        }
        await _productRepository.UpdateAsync(product);

        var saved = await _kardexRepository.GetById(kardex.Id.ToString());
        return ToDTO(saved!);
    }

    private static KardexDTO ToDTO(Kardex k)
    {
        if (k == null) return null!;
        return new KardexDTO
        {
            Id = k.Id,
            ProductId = k.ProductId,
            ProductName = k.Product?.Name,
            ProductCode = k.Product?.Code,
            Date = k.Date,
            MovementType = k.MovementType.ToString(),
            Quantity = k.Quantity,
            StockBefore = k.StockBefore,
            StockAfter = k.StockAfter,
        };
    }
}
