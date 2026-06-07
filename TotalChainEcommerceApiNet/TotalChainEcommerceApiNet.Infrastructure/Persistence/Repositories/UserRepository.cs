using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public UserRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public Task<User?> GetById(string id) =>
        throw new NotImplementedException("Users use email as primary key. Use GetUserByEmail instead.");

    public async Task Add(User entity) => await _context.Users.AddAsync(entity);
    public void Update(User entity) => _context.Users.Update(entity);
    public void Delete(User entity) => _context.Users.Remove(entity);
    public async Task Save() => await _context.SaveChangesAsync();

    public async Task<IEnumerable<User>> GetAll() =>
        await _context.Users.AsNoTracking().ToListAsync();

    public async Task<User?> GetUserByEmail(string email) =>
        await _context.Users.Include(u => u.Cart).FirstOrDefaultAsync(u => u.Email == email);

    public async Task<bool> UserExists(string email) =>
        await _context.Users.AnyAsync(u => u.Email == email);

    public async Task<User?> GetUserWithCart(string email) =>
        await _context.Users.Include(u => u.Cart).ThenInclude(c => c.CartDetails).ThenInclude(cd => cd.Product).FirstOrDefaultAsync(u => u.Email == email);
}
