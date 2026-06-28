using Bank_API.Data;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bank_API.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly BankApiContext _context;
        public CustomerRepository(BankApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers
                                 .Include(c => c.User)
                                    .ThenInclude(u => u.Role)
                                 .Include(c => c.Address)
                                 .Include(c => c.Accounts)
                                 .ToListAsync();
        }

        // Get customer by ID with all related data
        public async Task<Customer?> GetCustomerByIdAsync(int customerId)
        {
            return await _context.Customers
                                 .Include(c => c.User)
                                    .ThenInclude(u => u.Role)
                                 .Include(c => c.Address)
                                 .Include(c => c.Accounts)
                                 .FirstOrDefaultAsync(c => c.CustomerId == customerId);
        }

        // Get customer by email — used for duplicate check
        public async Task<Customer?> GetCustomerByEmailAsync(string email)
        {
            return await _context.Customers
                                 .Include(c => c.User)
                                 .Include(c => c.Address)
                                 .FirstOrDefaultAsync(c => c.EmailId.ToLower() == email.ToLower());
        }

        public async Task<Customer> AddCustomerAsync(Customer cust)
        {
            await _context.Customers.AddAsync(cust);
            await _context.SaveChangesAsync();
            return cust;
        }

        public async Task<Customer?> UpdateCustomerAsync(int customerId, string? emailId, string? contactNo, DateTime? dateOfBirth, string? city, string? state, string? pincode)
        {
            var existingCustomer = await _context.Customers
                                                 .Include(c => c.Address)
                                                 .FirstOrDefaultAsync(c => c.CustomerId == customerId);
            if (existingCustomer == null)
                return null;

            // Only update fields that are provided (not null)
            if (emailId != null) existingCustomer.EmailId = emailId;
            if (contactNo != null) existingCustomer.ContactNo = contactNo;
            if (dateOfBirth != null) existingCustomer.DateOfBirth = dateOfBirth.Value;

            if (city != null) existingCustomer.Address.City = city;
            if (state != null) existingCustomer.Address.State = state;
            if (pincode != null) existingCustomer.Address.Pincode = pincode;

            await _context.SaveChangesAsync();
            return existingCustomer;
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers
                                         .FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customer == null)
                return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        // Check if customer already exists by email — used during registration
        public async Task<bool> CustomerExistsAsync(string email)
        {
            return await _context.Customers
                                 .AnyAsync(c => c.EmailId.ToLower() == email.ToLower());
        }

        public async Task<Customer?> GetCustomerByUserIdAsync(int userId)
        {
            return await _context.Customers
                                 .Include(c => c.User)
                                    .ThenInclude(u => u.Role)
                                 .Include(c => c.Address)
                                 .Include(c => c.Accounts)
                                 .FirstOrDefaultAsync(c => c.UserId == userId);
        }

    }
}
