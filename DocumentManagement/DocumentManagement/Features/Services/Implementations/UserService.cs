using DocumentManagement.Features.Data.Enums;
using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using DocumentManagement.Features.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace DocumentManagement.Features.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
        public Task DeleteUser(int id) => _repo.DeleteAsync(id);
            
        public Task<List<User>> GetAllUsers() => _repo.GetAllAsync();

        public async Task<User?> GetUserById(int id) 
        {
            var user = await _repo.GetByIdAsync(id);
            return user ?? throw new Exception("User not found");
        }

        public async Task<User?> Login(string username, string password)
        {
            // Auto-seed: Create a default admin if the database is empty
            var allUsers = await _repo.GetAllAsync();
            if (allUsers == null || allUsers.Count == 0)
            {
                await Register(new User
                {
                    Username = "admin",
                    Password = "admin", // Will be hashed by Register
                    Name = "Administrator",
                    Email = "admin@system.com",
                    Role = Roles.Admin
                });
            }

            var user = await _repo.GetByUsernameAsync(username);

            if (user == null) { return null; }

            var hashedInput = Hash(password);
            if (user.Password == hashedInput)
            {
                return user;
            }

            // Fallback for plain text (to fix existing users created with the previous bug)
            if (user.Password == password)
            {
                user.Password = hashedInput;
                await _repo.UpdateAsync(user);
                return user;
            }

            // Fallback for truncated hashes (to fix users created when MaxLength was 30)
            if (user.Password.Length == 30 && hashedInput.StartsWith(user.Password))
            {
                user.Password = hashedInput;
                await _repo.UpdateAsync(user);
                return user;
            }

            return null;
        }

        public async Task Register(User user) 
        {
            var existingUser = await _repo.GetByUsernameAsync(user.Username);
            if (existingUser != null) throw new Exception("User already exists");
            user.Password = Hash(user.Password);
            await _repo.AddAsync(user); 
        }

        public async Task UpdateUser(User user)
        {
            var dbUser = await _repo.GetByIdAsync(user.Id);
            if (dbUser != null && dbUser.Password != user.Password)
            {
                user.Password = Hash(user.Password);
            }
            await _repo.UpdateAsync(user);
        }
        private String Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
