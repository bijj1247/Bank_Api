using Bank_API.Models;

namespace Bank_API.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        Task<IEnumerable<Account>> GetAllAccountsAsync();
        Task<IEnumerable<Account>> GetAccountsByCustomerIdAsync(int customerId);
        Task<Account?> GetAccountByIdAsync(int accountId);
        Task<Account?> GetAccountByAccountNumberAsync(string accountNumber);
        Task<Account> AddAccountAsync(Account account);
        Task<Account?> UpdateAccountAsync(int accountId, AccountType? accountType);  // enum now
        Task<bool> DeleteAccountAsync(int accountId);
        Task<bool> AccountExistsAsync(string accountNumber);
        Task UpdateBalanceAsync(int accountId, decimal newBalance);
    }
}
