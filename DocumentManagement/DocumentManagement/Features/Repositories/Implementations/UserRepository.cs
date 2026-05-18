using DocumentManagement.Features.Data;
using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Features.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        public UserRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }
        public async Task AddAsync(User user)
        {
            using var _context = _factory.CreateDbContext();
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            var user = await _context.Users.FindAsync(id);
            if (user == null) return;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        } 

        public async Task<List<User>> GetAllAsync()
        {
            using var _context = _factory.CreateDbContext();
            return await _context.Users.ToListAsync();
        }
       

        public async Task<User?> GetByIdAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var _context = _factory.CreateDbContext();
            return await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
        }


        public async Task UpdateAsync(User user)
        {
            using var _context = _factory.CreateDbContext();
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
    }
}
