using Bank_API.DTOs.Response;
using Bank_API.DTOs.Transaction;

namespace Bank_API.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionResponseDTO>> GetAllTransactionsAsync();
        Task<IEnumerable<TransactionResponseDTO>> GetTransactionsByAccountIdAsync(int accountId);
        Task<IEnumerable<TransactionResponseDTO>> GetTransactionsByCustomerIdAsync(int customerId);
        Task<TransactionResponseDTO?> GetTransactionByIdAsync(int transId);
        Task<TransactionResponseDTO> PerformTransactionAsync(TransactionDTO dto);
        Task<PassbookResponseDTO> GetPassbookAsync(int accountId);
    }
}
