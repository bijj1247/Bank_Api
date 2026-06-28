using Bank_API.Models;

namespace Bank_API.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllCustomersAsync();
        Task<Customer?> GetCustomerByIdAsync(int customerId);
        Task<Customer?> GetCustomerByEmailAsync(string email);
        Task<Customer?> GetCustomerByUserIdAsync(int userId);
        Task<Customer> AddCustomerAsync(Customer customer);
        Task<Customer?> UpdateCustomerAsync(int customerId, string? emailId, string? contactNo, DateTime? dateOfBirth, string? city, string? state, string? pincode);
        Task<bool> DeleteCustomerAsync(int customerId);
        Task<bool> CustomerExistsAsync(string email);
    }
}
