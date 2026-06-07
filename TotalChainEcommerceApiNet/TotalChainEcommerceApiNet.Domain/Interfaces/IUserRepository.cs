using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserByEmail(string email);
    Task<bool> UserExists(string email);
    Task<User?> GetUserWithCart(string email);
    Task<IEnumerable<User>> GetAll();
}
