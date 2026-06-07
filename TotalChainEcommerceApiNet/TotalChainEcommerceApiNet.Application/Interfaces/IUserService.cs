using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IUserService
{
    Task<UserDTO?> GetUserByEmail(string email);
    Task<UserDTO> Add(UserRegisterDTO userRegisterDTO);
    Task<LoginResponseDTO> Login(UserLoginDTO userLoginDTO);
    Task<IEnumerable<UserDTO>> GetAll();
    Task<UserDTO> Delete(string email);
    Task<bool> UserExists(string email);
    Task<bool> ChangePassword(string email, ChangePasswordDTO changePasswordDTO);
}
