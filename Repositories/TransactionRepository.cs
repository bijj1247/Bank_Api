using Bank_API.Data;
using Bank_API.Repositories.Interfaces;
using Bank_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Bank_API.Repositories
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly BankApiContext _context;

        public TransactionRepository(BankApiContext context)
        {
            _context = context;
        }

        // Get all transactions — Admin only
        public async Task<IEnumerable<Transaction>> GetAllTransactionsAsync()
        {
            return await _context.Transactions
                                 .Include(t => t.Account)
                                    .ThenInclude(a => a.Customer)
                                 .OrderByDescending(t => t.Date)
                                 .ToListAsync();
        }

        // Get all transactions of a specific account
        public async Task<IEnumerable<Transaction>> GetTransactionsByAccountIdAsync(int accountId)
        {
            return await _context.Transactions
                                 .Include(t => t.Account)
                                 .Where(t => t.AccountId == accountId)
                                 .OrderByDescending(t => t.Date)
                                 .ToListAsync();
        }

        // Get all transactions of a specific customer (across all their accounts)
        public async Task<IEnumerable<Transaction>> GetTransactionsByCustomerIdAsync(int customerId)
        {
            return await _context.Transactions
                                 .Include(t => t.Account)
                                 .Where(t => t.Account.CustomerId == customerId)
                                 .OrderByDescending(t => t.Date)
                                 .ToListAsync();
        }

        // Get transaction by ID
        public async Task<Transaction?> GetTransactionByIdAsync(int transId)
        {
            return await _context.Transactions
                                 .Include(t => t.Account)
                                    .ThenInclude(a => a.Customer)
                                 .FirstOrDefaultAsync(t => t.TransId == transId);
        }

        // Add new transaction — Deposit or Withdraw
        // Balance update is handled in service layer before calling this
        public async Task<Transaction> AddTransactionAsync(Transaction transaction)
        {
            await _context.Transactions.AddAsync(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }
    }
}
