using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Application.Mapping;
using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartDetailRepository _cartDetailRepository;
    private readonly IProductRepository _productRepository;
    private readonly IEmailService _emailService;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly string _adminEmail;

    public CartService(ICartRepository cartRepository, ICartDetailRepository cartDetailRepository, IProductRepository productRepository, IEmailService emailService, IServiceScopeFactory scopeFactory, IOptions<EmailConfiguration> emailConfig)
    {
        _cartRepository = cartRepository;
        _cartDetailRepository = cartDetailRepository;
        _productRepository = productRepository;
        _emailService = emailService;
        _scopeFactory = scopeFactory;
        _adminEmail = emailConfig.Value.AdminEmail;
    }

    private void DecrementStock(Product product, int amount)
    {
        if (product.Stocks != null && product.Stocks.Any())
        {
            var stock = product.Stocks.First();
            var previous = stock.Quantity;
            stock.Quantity = Math.Max(0, stock.Quantity - amount);
            if (stock.Quantity <= product.MinStock && stock.Quantity < previous)
            {
                _ = NotifyLowStockAsync(product, stock.Quantity);
            }
        }
    }

    private async Task NotifyLowStockAsync(Product product, int currentStock)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            var body = $@"
<h2>Low Stock Alert</h2>
<p><strong>Product:</strong> {product.Name}</p>
<p><strong>Code:</strong> {product.Code}</p>
<p><strong>Current Stock:</strong> {currentStock}</p>
<p><strong>Min Stock:</strong> {product.MinStock}</p>
<p>Please restock this product as soon as possible.</p>";
            await emailService.SendEmailAsync(_adminEmail, $"Low Stock Alert — {product.Name}", body, "LowStock");
        }
        catch
        {
        }
    }

    private void IncrementStock(Product product, int amount)
    {
        if (product.Stocks != null && product.Stocks.Any())
        {
            var stock = product.Stocks.First();
            stock.Quantity += amount;
        }
    }

    public async Task<CartDTO?> GetCartByUser(string userEmail)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail, true);
        return cart?.ToDTO();
    }

    public async Task<CartDTO?> GetCartByEmail(string email)
    {
        var cart = await _cartRepository.GetCartByUserEmail(email, false);
        return cart?.ToDTO();
    }

    public Task<bool> GetCartStatus(string email) => Task.FromResult(true);

    public async Task<IEnumerable<CartDTO>> GetAll() =>
        (await _cartRepository.GetAllCarts()).Select(c => c.ToDTO());

    public async Task<IEnumerable<CartDTO>> GetDisabledCarts() =>
        (await _cartRepository.GetDisabledCarts()).Select(c => c.ToDTO());

    public async Task<CartDTO> DisableCart(string email)
    {
        var cart = await _cartRepository.GetCartByUserEmail(email, true);
        if (cart == null) throw new InvalidOperationException("No active cart found");
        cart.Enabled = false;
        cart.TotalPrice = 0;
        _cartRepository.Update(cart);
        await _cartDetailRepository.DeleteCartDetailsByCartId(cart.IdCart);
        await _cartRepository.Save();
        return cart.ToDTO();
    }

    public async Task<CartDTO> EnableCart(string email)
    {
        var cart = await _cartRepository.GetCartByUserEmail(email, false);
        if (cart == null) throw new InvalidOperationException("No cart found");
        cart.Enabled = true;
        _cartRepository.Update(cart);
        await _cartRepository.Save();
        return cart.ToDTO();
    }

    public async Task<CartDTO> AddItemToCart(string userEmail, CartItemAddDTO dto)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail);
        if (cart == null)
        {
            cart = await _cartRepository.GetCartByUserEmail(userEmail, false);
            if (cart != null)
            {
                cart.Enabled = true;
                cart.TotalPrice = 0;
                _cartRepository.Update(cart);
                await _cartDetailRepository.DeleteCartDetailsByCartId(cart.IdCart);
            }
            else
            {
                cart = new Cart { UserEmail = userEmail, TotalPrice = 0, Enabled = true };
                await _cartRepository.Add(cart);
            }
            await _cartRepository.Save();
        }
        var product = await _productRepository.GetById(dto.ProductId);
        if (product == null) throw new ArgumentException("Product not found");
        DecrementStock(product, dto.Amount);
        var detail = await _cartDetailRepository.GetCartDetailByCartAndProduct(cart.IdCart, dto.ProductId);
        if (detail == null)
        {
            detail = new CartDetail { CartId = cart.IdCart, ProductId = dto.ProductId, Amount = dto.Amount, Price = product.UnitPrice };
            await _cartDetailRepository.Add(detail);
        }
        else
        {
            detail.Amount += dto.Amount;
            _cartDetailRepository.Update(detail);
        }
        cart.TotalPrice += product.UnitPrice * dto.Amount;
        await _cartRepository.Save();
        return cart.ToDTO();
    }

    public async Task<CartDTO> UpdateCartItem(string userEmail, CartItemUpdateDTO dto)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail);
        if (cart == null) throw new ArgumentException("Cart not found");
        var detail = await _cartDetailRepository.GetCartDetailByCartAndProduct(cart.IdCart, dto.ProductId);
        if (detail == null) throw new ArgumentException("Item not found in cart");
        var diff = dto.Amount - detail.Amount;
        if (diff != 0)
        {
            var product = await _productRepository.GetById(dto.ProductId);
            if (product != null)
            {
                if (diff > 0) DecrementStock(product, diff);
                else IncrementStock(product, -diff);
            }
        }
        detail.Amount = dto.Amount;
        _cartDetailRepository.Update(detail);
        await _cartRepository.Save();
        return cart.ToDTO();
    }

    public async Task<CartDTO> RemoveCartItem(string userEmail, string productId, int amount = 1)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail);
        if (cart == null) throw new ArgumentException("Cart not found");
        var detail = await _cartDetailRepository.GetCartDetailByCartAndProduct(cart.IdCart, productId);
        if (detail == null) throw new ArgumentException("Item not found in cart");
        if (detail.Amount < amount) throw new ArgumentException("Insufficient quantity in cart");
        var product = await _productRepository.GetById(productId);
        if (product != null) IncrementStock(product, amount);
        detail.Amount -= amount;
        cart.TotalPrice -= detail.Price * amount;
        if (detail.Amount <= 0)
        {
            _cartDetailRepository.Delete(detail);
        }
        else
        {
            _cartDetailRepository.Update(detail);
        }
        await _cartRepository.Save();
        return cart.ToDTO();
    }

    public async Task<CartDTO> ClearCart(string userEmail)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail);
        if (cart == null) throw new ArgumentException("Cart not found");
        if (cart.CartDetails != null)
        {
            foreach (var detail in cart.CartDetails)
            {
                var product = await _productRepository.GetById(detail.ProductId);
                if (product != null) IncrementStock(product, detail.Amount);
            }
        }
        await _cartDetailRepository.DeleteCartDetailsByCartId(cart.IdCart);
        cart.TotalPrice = 0;
        await _cartRepository.Save();
        return cart.ToDTO();
    }

    public async Task<decimal> GetCartTotal(string userEmail)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail);
        if (cart?.CartDetails == null) return 0;
        return cart.CartDetails.Sum(cd => cd.Amount * cd.Price);
    }

    public async Task UpdateTotalPrice(int cartId, decimal amount)
    {
        var cart = await _cartRepository.GetById(cartId.ToString());
        if (cart != null)
        {
            cart.TotalPrice += amount;
            _cartRepository.Update(cart);
            await _cartRepository.Save();
        }
    }

    public async Task<CartDTO> GetOrCreateCart(string userEmail)
    {
        var cart = await _cartRepository.GetCartByUserEmail(userEmail, false);
        if (cart == null)
        {
            cart = new Cart { UserEmail = userEmail, TotalPrice = 0, Enabled = true };
            await _cartRepository.Add(cart);
            await _cartRepository.Save();
        }
        return cart.ToDTO();
    }
}
