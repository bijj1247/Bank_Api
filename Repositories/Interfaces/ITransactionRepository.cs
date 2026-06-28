using Bank_API.Models;
namespace Bank_API.Repositories.Interfaces
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllTransactionsAsync();
        Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId);
        Task<IEnumerable<Transaction>> GetTransactionsByCustomerIdAsync(int customerId);
        Task<Transaction?> GetTransactionByIdAsync(int transId);
        Task<Transaction> AddTransactionAsync(Transaction transaction);
    }
}
