using Bank_API.DTOs.Customer;
using Bank_API.DTOs.Response;

namespace Bank_API.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerResponseDTO>> GetAllCustomersAsync();
        Task<CustomerResponseDTO?> GetCustomerByIdAsync(int customerId);
        Task<CustomerResponseDTO> RegisterCustomerAsync(CreateCustomerDTO dto);
        Task<CustomerResponseDTO?> UpdateCustomerAsync(int customerId, UpdateCustomerDTO dto);
        Task<bool> DeleteCustomerAsync(int customerId);
    }
}
