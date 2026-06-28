using Bank_API.Data;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bank_API.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly BankApiContext _context;

        public RoleRepository(BankApiContext con)
        {
            _context = con;
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            return await _context.Roles.ToListAsync();
        }
        // Get role by ID
        public async Task<Role?> GetRoleByIdAsync(int roleId)
        {
            return await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == roleId);
        }
        // Get role by Name — used during user registration to assign role
        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Roles.FirstOrDefaultAsync(r => r.Name.ToLower() == roleName.ToLower());
        }
    }
}