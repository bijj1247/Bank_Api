using Bank_API.Data;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Bank_API.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly BankApiContext _context;

        public AddressRepository(BankApiContext context)
        {
            _context = context;
        }

        // Get address by ID
        public async Task<Address?> GetAddressByIdAsync(int addressId)
        {
            return await _context.Addresses
                                 .FirstOrDefaultAsync(a => a.AddressId == addressId);
        }

        // Add new address — called during customer registration
        public async Task<Address> AddAddressAsync(Address address)
        {
            await _context.Addresses.AddAsync(address);
            await _context.SaveChangesAsync();
            return address;
        }

        // Update address — only update fields that are not null (PATCH behavior)
        public async Task<Address?> UpdateAddressAsync(int addressId, string? city, string? state, string? pincode)
        {
            var existingAddress = await _context.Addresses
                                                .FirstOrDefaultAsync(a => a.AddressId == addressId);
            if (existingAddress == null)
                return null;    // Address not found — do NOT create new record

            // Only update fields that are provided (not null)
            if (city != null) existingAddress.City = city;
            if (state != null) existingAddress.State = state;
            if (pincode != null) existingAddress.Pincode = pincode;

            await _context.SaveChangesAsync();
            return existingAddress;
        }
    }
}
