using Bank_API.DTOs.Response;
using Bank_API.DTOs.Transaction;
using Bank_API.Exceptions;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Bank_API.Services.Interfaces;
namespace Bank_API.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IAccountRepository _accountRepository;

        public TransactionService(ITransactionRepository transactionRepository, IAccountRepository accountRepository)
        {
            _transactionRepository = transactionRepository;
            _accountRepository = accountRepository;
        }

        // Get all transactions — Admin only
        public async Task<IEnumerable<TransactionResponseDTO>> GetAllTransactionsAsync()
        {
            var transactions = await _transactionRepository.GetAllTransactionsAsync();
            return transactions.Select(MapToResponseDTO);
        }

        // Get all transactions of a specific account
        public async Task<IEnumerable<TransactionResponseDTO>> GetTransactionsByAccountIdAsync(int accountId)
        {
            // Check if account exists
            var account = await _accountRepository.GetAccountByIdAsync(accountId)
                ?? throw new NotFoundException($"Account with ID {accountId} not found");

            var transactions = await _transactionRepository.GetTransactionsByAccountIdAsync(accountId);
            return transactions.Select(MapToResponseDTO);
        }

        // Get all transactions of a customer across all their accounts
        public async Task<IEnumerable<TransactionResponseDTO>> GetTransactionsByCustomerIdAsync(int customerId)
        {
            var transactions = await _transactionRepository.GetTransactionsByCustomerIdAsync(customerId);
            return transactions.Select(MapToResponseDTO);
        }
        //
        // Get single transaction by ID
        public async Task<TransactionResponseDTO?> GetTransactionByIdAsync(int transId)
        {
            var transaction = await _transactionRepository.GetTransactionByIdAsync(transId)
                ?? throw new NotFoundException($"Transaction with ID {transId} not found");

            return MapToResponseDTO(transaction);
        }

        // Perform Deposit or Withdraw
        public async Task<TransactionResponseDTO> PerformTransactionAsync(TransactionDTO dto)
        {
            // Fetch account — must exist
            var account = await _accountRepository.GetAccountByIdAsync(dto.AccountId)
                ?? throw new NotFoundException($"Account with ID {dto.AccountId} not found");

            decimal newBalance;

            
                
            if (dto.TransType == TransactionType.Deposit)
             {
                // Deposit — add amount to balance
                newBalance = account.Balance + dto.Amount;
            }
            else if (dto.TransType == TransactionType.Withdraw)
            {
                // Withdraw — check sufficient balance first
                if (account.Balance < dto.Amount)
                    throw new Exception($"Insufficient balance. Available balance: {account.Balance}");

                newBalance = account.Balance - dto.Amount;
            }
            else
            {
                throw new Exception("Invalid transaction type. Must be 'Deposit' or 'Withdraw'");
            }

            // Step 1 — Update account balance first
            await _accountRepository.UpdateBalanceAsync(account.AccountId, newBalance);

            // Step 2 — Save transaction record
            var transaction = new Transaction
            {
                TransType = dto.TransType,
                Amount = dto.Amount,
                Description = dto.Description,
                Date = DateTime.UtcNow,
                AccountId = dto.AccountId
            };

            var createdTransaction = await _transactionRepository.AddTransactionAsync(transaction);

            // Fetch full transaction with nav properties for response
            var fullTransaction = await _transactionRepository.GetTransactionByIdAsync(createdTransaction.TransId);
            return MapToResponseDTO(fullTransaction!);
        }

        // Get passbook — all transactions with running balance
        public async Task<PassbookResponseDTO> GetPassbookAsync(int accountId)
        {
            // Fetch account — must exist
            var account = await _accountRepository.GetAccountByIdAsync(accountId)
                ?? throw new NotFoundException($"Account with ID {accountId} not found");

            // Fetch transactions ordered oldest → newest for running balance calculation
            var transactions = (await _transactionRepository.GetTransactionsByAccountIdAsync(accountId))
                                .OrderBy(t => t.Date)
                                .ToList();

            // Calculate running balance per transaction
            decimal runningBalance = 0;
            var entries = new List<PassbookEntryDTO>();

            foreach (var t in transactions)
            {
                if (t.TransType == TransactionType.Deposit)
                    runningBalance += t.Amount;
                else if (t.TransType == TransactionType.Deposit)
                    runningBalance -= t.Amount;

                entries.Add(new PassbookEntryDTO
                {
                    TransId = t.TransId,
                    TransType = t.TransType.ToString(),
                    Amount = t.Amount,
                    Description = t.Description,
                    Date = t.Date,
                    BalanceAfterTransaction = runningBalance
                });
            }

            return new PassbookResponseDTO
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType.ToString(),
                CurrentBalance = account.Balance,
                Entries = entries
            };
        }

        // Map Transaction entity to TransactionResponseDTO — private helper
        private TransactionResponseDTO MapToResponseDTO(Transaction transaction)
        {
            return new TransactionResponseDTO
            {
                TransId = transaction.TransId,
                TransType = transaction.TransType.ToString(),
                Amount = transaction.Amount,
                Description = transaction.Description,
                Date = transaction.Date,
                AccountId = transaction.AccountId,
                AccountNumber = transaction.Account.AccountNumber
            };
        }
    }
}
