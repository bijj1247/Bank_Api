using Bank_API.Models;

namespace Bank_API.Repositories.Interfaces
{
    public interface IAddressRepository
    {
        Task<Address?> GetAddressByIdAsync(int addressId);
        Task<Address> AddAddressAsync(Address address);
        Task<Address?> UpdateAddressAsync(int addressId, string? city, string? state, string? pincode);
    }
}
