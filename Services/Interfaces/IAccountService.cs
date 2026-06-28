using Bank_API.DTOs.Account;
using Bank_API.DTOs.Response;

namespace Bank_API.Services.Interfaces
{
    public interface IAccountService
    {
        Task<IEnumerable<AccountResponseDTO>> GetAllAccountsAsync();
        Task<IEnumerable<AccountResponseDTO>> GetAccountsByCustomerIdAsync(int customerId);
        Task<AccountResponseDTO?> GetAccountByIdAsync(int accountId);
        Task<AccountResponseDTO> CreateAccountAsync(CreateAccountDTO dto);
        Task<AccountResponseDTO?> UpdateAccountAsync(int accountId, UpdateAccountDTO dto);
        Task<bool> DeleteAccountAsync(int accountId);
    }
}
