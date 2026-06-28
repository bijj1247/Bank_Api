using Bank_API.Data;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Bank_API.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BankApiContext _context;

        public AccountRepository(BankApiContext context)
        {
            _context = context;  
        }

        // Get all accounts with customer details — Admin only
        public async Task<IEnumerable<Account>> GetAllAccountsAsync()
        {
            return await _context.Accounts
                                 .Include(a => a.Customer)
                                    .ThenInclude(c => c.User)
                                 .Include(a => a.Transactions)
                                 .ToListAsync();
        }

        // Get all accounts of a specific customer
        public async Task<IEnumerable<Account>> GetAccountsByCustomerIdAsync(int customerId)
        {
            return await _context.Accounts
                                 .Include(a => a.Customer)
                                 .Include(a => a.Transactions)
                                 .Where(a => a.CustomerId == customerId)
                                 .ToListAsync();
        }

        // Get account by ID
        public async Task<Account?> GetAccountByIdAsync(int accountId)
        {
            return await _context.Accounts
                                 .Include(a => a.Customer)
                                    .ThenInclude(c => c.User)
                                 .Include(a => a.Transactions)
                                 .FirstOrDefaultAsync(a => a.AccountId == accountId);
        }

        // Get account by account number — used during transaction
        public async Task<Account?> GetAccountByAccountNumberAsync(string accountNumber)
        {
            return await _context.Accounts
                                 .Include(a => a.Customer)
                                 .Include(a => a.Transactions)
                                 .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }

        // Add new account — account number generated in service layer
        public async Task<Account> AddAccountAsync(Account account)
        {
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
            return account;
        }

        // Update account — only AccountType can be updated (enum)
        // Balance is never updated directly — only via transactions
        public async Task<Account?> UpdateAccountAsync(int accountId, AccountType? accountType)
        {
            var existingAccount = await _context.Accounts
                                                .FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (existingAccount == null)
                return null;    // Account not found — do NOT create new record

            // Only update if a new AccountType is provided
            if (accountType.HasValue) existingAccount.AccountType = accountType.Value;

            await _context.SaveChangesAsync();
            return existingAccount;
        }

        // Delete account by ID — Admin only
        public async Task<bool> DeleteAccountAsync(int accountId)
        {
            var account = await _context.Accounts
                                        .FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account == null)
                return false;

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
            return true;
        }

        // Check if account number already exists — used during account creation
        public async Task<bool> AccountExistsAsync(string accountNumber)
        {
            return await _context.Accounts
                                 .AnyAsync(a => a.AccountNumber == accountNumber);
        }

        // Update balance — called internally during deposit/withdraw only
        public async Task UpdateBalanceAsync(int accountId, decimal newBalance)
        {
            var account = await _context.Accounts
                                        .FirstOrDefaultAsync(a => a.AccountId == accountId);
            if (account != null)
            {
                account.Balance = newBalance;
                await _context.SaveChangesAsync();
            }
        }
    }
}
