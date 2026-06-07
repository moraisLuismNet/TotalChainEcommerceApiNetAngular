using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class CartDetailService : ICartDetailService
{
    private readonly ICartDetailRepository _cartDetailRepository;
    private readonly ICartService _cartService;
    private readonly IProductService _productService;

    public CartDetailService(ICartDetailRepository cartDetailRepository, ICartService cartService, IProductService productService)
    {
        _cartDetailRepository = cartDetailRepository;
        _cartService = cartService;
        _productService = productService;
    }

    public async Task<IEnumerable<CartDetailDTO>> GetCartDetailsByCartId(int cartId) =>
        (await _cartDetailRepository.GetCartDetailsByCartId(cartId)).Select(ToDTO);

    public async Task<CartDetailDTO?> GetCartDetailByAndProduct(int cartId, string productId)
    {
        var detail = await _cartDetailRepository.GetCartDetailByCartAndProduct(cartId, productId);
        return detail == null ? null : ToDTO(detail);
    }

    public async Task<CartDetailDTO> AddCartDetail(CartDetail cartDetail)
    {
        await _cartDetailRepository.Add(cartDetail);
        await _cartDetailRepository.Save();
        return ToDTO(cartDetail);
    }

    public async Task UpdateCartDetail(CartDetail cartDetail)
    {
        _cartDetailRepository.Update(cartDetail);
        await _cartDetailRepository.Save();
    }

    public async Task RemoveCartDetail(CartDetail cartDetail)
    {
        _cartDetailRepository.Delete(cartDetail);
        await _cartDetailRepository.Save();
    }

    public Task<IEnumerable<CartDetailDTO>> GetAll() => Task.FromResult<IEnumerable<CartDetailDTO>>(new List<CartDetailDTO>());

    public async Task<IEnumerable<CartDetailDTO>> GetCartDetails(string userEmail)
    {
        var cart = await _cartService.GetCartByEmail(userEmail);
        if (cart == null) return new List<CartDetailDTO>();
        return (await _cartDetailRepository.GetCartDetailsByCartId(cart.IdCart)).Select(ToDTO);
    }

    public async Task<int> GetCartItemCount(string userEmail)
    {
        var cart = await _cartService.GetCartByEmail(userEmail);
        if (cart == null) return 0;
        return (await _cartDetailRepository.GetCartDetailsByCartId(cart.IdCart)).Sum(d => d.Amount);
    }

    public async Task<CartDetailDTO> AddToCartDetailAndCart(string userEmail, CartItemAddDTO dto)
    {
        var product = await _productService.GetEntityById(dto.ProductId);
        if (product == null) throw new ArgumentException("Product not found");
        var cart = await _cartService.GetOrCreateCart(userEmail);
        if (!cart.Enabled) throw new InvalidOperationException("Cart is disabled");
        var existingDetail = await _cartDetailRepository.GetCartDetailByCartAndProduct(cart.IdCart, product.Id);
        if (existingDetail == null)
        {
            var newDetail = new CartDetail { CartId = cart.IdCart, ProductId = product.Id, Amount = dto.Amount, Price = product.UnitPrice };
            await _cartDetailRepository.Add(newDetail);
            await _cartDetailRepository.Save();
            await _cartService.UpdateTotalPrice(cart.IdCart, product.UnitPrice * dto.Amount);
            return ToDTO(newDetail);
        }
        else
        {
            existingDetail.Amount += dto.Amount;
            _cartDetailRepository.Update(existingDetail);
            await _cartDetailRepository.Save();
            await _cartService.UpdateTotalPrice(cart.IdCart, product.UnitPrice * dto.Amount);
            return ToDTO(existingDetail);
        }
    }

    public async Task<bool> RemoveToCartDetailAndCart(string userEmail, string productId, int amount = 1)
    {
        var cart = await _cartService.GetCartByEmail(userEmail);
        if (cart == null) return false;
        var detail = await _cartDetailRepository.GetCartDetailByCartAndProduct(cart.IdCart, productId);
        if (detail == null) return false;
        int amountToRemove = Math.Min(amount, detail.Amount);
        await _cartService.UpdateTotalPrice(cart.IdCart, -(detail.Price * amountToRemove));
        if (detail.Amount > amountToRemove)
        {
            detail.Amount -= amountToRemove;
            _cartDetailRepository.Update(detail);
        }
        else _cartDetailRepository.Delete(detail);
        await _cartDetailRepository.Save();
        return true;
    }

    private static CartDetailDTO ToDTO(CartDetail d)
    {
        if (d == null) return null!;
        return new CartDetailDTO
        {
            IdCartDetail = d.IdCartDetail, CartId = d.CartId, ProductId = d.ProductId,
            Amount = d.Amount, Price = d.Price, Total = d.Total,
            ProductName = d.Product?.Name ?? string.Empty, ProductCode = d.Product?.Code ?? string.Empty,
            Stock = d.Product?.Stocks?.Sum(s => s.Quantity) ?? 0,
            Product = d.Product != null ? new ProductDTO { Id = d.Product.Id, Code = d.Product.Code, Name = d.Product.Name, UnitPrice = d.Product.UnitPrice, TotalStock = d.Product.Stocks?.Sum(s => s.Quantity) ?? 0 } : null
        };
    }
}
