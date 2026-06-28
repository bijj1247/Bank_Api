using Bank_API.Data;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bank_API.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly BankApiContext _context;

        public UserRepository(BankApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == user.UserId);
            if (existingUser == null)
                return null;    // User not found — do NOT create new record

            existingUser.Username = user.Username;
            existingUser.Password = user.Password;
            existingUser.RoleId = user.RoleId;

            await _context.SaveChangesAsync();
            return existingUser;
        }

        // Delete user by ID
        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        // Check if username already exists — used during registration
        public async Task<bool> UserExistsAsync(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username.ToLower() == username.ToLower());
        }

        // Get user by username — used during login
        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users
                                 .Include(u => u.Role)
                                 .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
        }

    }
}
