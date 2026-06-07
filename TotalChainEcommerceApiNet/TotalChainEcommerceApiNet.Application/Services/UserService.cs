using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Domain.Models;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IHashService _hashService;
    private readonly ICartRepository _cartRepository;

    public UserService(IUserRepository userRepository, IHashService hashService, ICartRepository cartRepository)
    {
        _userRepository = userRepository;
        _hashService = hashService;
        _cartRepository = cartRepository;
    }

    public async Task<UserDTO?> GetUserByEmail(string email)
    {
        var user = await _userRepository.GetUserByEmail(email);
        if (user == null) return null;
        return new UserDTO { Email = user.Email, Name = user.Name, Role = user.Role, CartId = user.CartId, Address = user.Address, PhoneNumber = user.PhoneNumber };
    }

    public async Task<UserDTO> Add(UserRegisterDTO dto)
    {
        if (await _userRepository.UserExists(dto.Email)) return null!;
        var hashResult = _hashService.Hash(dto.Password);
        var user = new User
        {
            Email = dto.Email, Name = dto.Name, Password = hashResult.Hash, Salt = hashResult.Salt, Role = "User", CartId = 0,
            Address = dto.Address, PhoneNumber = dto.PhoneNumber
        };
        await _userRepository.Add(user);
        await _userRepository.Save();
        var cart = new Cart { UserEmail = dto.Email, TotalPrice = 0, Enabled = true };
        await _cartRepository.Add(cart);
        await _cartRepository.Save();
        user.CartId = cart.IdCart;
        _userRepository.Update(user);
        await _userRepository.Save();
        return new UserDTO { Email = user.Email, Name = user.Name, Role = user.Role, CartId = user.CartId, Address = user.Address, PhoneNumber = user.PhoneNumber };
    }

    public async Task<LoginResponseDTO> Login(UserLoginDTO dto)
    {
        var user = await _userRepository.GetUserByEmail(dto.Email);
        if (user == null) return null!;
        var hashResult = _hashService.Hash(dto.Password, user.Salt ?? Array.Empty<byte>());
        if (user.Password != hashResult.Hash) return null!;
        return new LoginResponseDTO
        {
            User = new UserDTO { Email = user.Email, Name = user.Name, Role = user.Role, CartId = user.CartId, Address = user.Address, PhoneNumber = user.PhoneNumber },
            Token = string.Empty, Expiration = DateTime.UtcNow.AddHours(24)
        };
    }

    public async Task<IEnumerable<UserDTO>> GetAll()
    {
        var users = await _userRepository.GetAll();
        return users.Select(u => new UserDTO { Email = u.Email, Name = u.Name, Role = u.Role, CartId = u.CartId, Address = u.Address, PhoneNumber = u.PhoneNumber });
    }

    public async Task<UserDTO> Delete(string email)
    {
        var user = await _userRepository.GetUserByEmail(email);
        if (user == null) return null!;
        var dto = new UserDTO { Email = user.Email, Name = user.Name, Role = user.Role, CartId = user.CartId, Address = user.Address, PhoneNumber = user.PhoneNumber };
        _userRepository.Delete(user);
        await _userRepository.Save();
        return dto;
    }

    public async Task<bool> UserExists(string email) =>
        await _userRepository.UserExists(email);

    public async Task<bool> ChangePassword(string email, ChangePasswordDTO dto)
    {
        var user = await _userRepository.GetUserByEmail(email);
        if (user == null) return false;
        var hashResult = _hashService.Hash(dto.NewPassword);
        user.Password = hashResult.Hash;
        user.Salt = hashResult.Salt;
        _userRepository.Update(user);
        await _userRepository.Save();
        return true;
    }
}
