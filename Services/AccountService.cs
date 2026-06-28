using Bank_API.Config;
using Bank_API.DTOs.Account;
using Bank_API.DTOs.Response;
using Bank_API.Exceptions;
using Bank_API.Models;
using Bank_API.Repositories.Interfaces;
using Bank_API.Services.Interfaces;
namespace Bank_API.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ICustomerRepository _customerRepository;

        public AccountService(IAccountRepository accountRepository, ICustomerRepository customerRepository)
        {
            _accountRepository = accountRepository;
            _customerRepository = customerRepository;
        }

        // Get all accounts — Admin only
        public async Task<IEnumerable<AccountResponseDTO>> GetAllAccountsAsync()
        {
            var accounts = await _accountRepository.GetAllAccountsAsync();
            return accounts.Select(MapToResponseDTO);
        }

        // Get all accounts of a specific customer
        public async Task<IEnumerable<AccountResponseDTO>> GetAccountsByCustomerIdAsync(int customerId)
        {
            // Check if customer exists
            var customer = await _customerRepository.GetCustomerByIdAsync(customerId)
                ?? throw new NotFoundException($"Customer with ID {customerId} not found");

            var accounts = await _accountRepository.GetAccountsByCustomerIdAsync(customerId);
            return accounts.Select(MapToResponseDTO);
        }

        // Get account by ID
        public async Task<AccountResponseDTO?> GetAccountByIdAsync(int accountId)
        {
            var account = await _accountRepository.GetAccountByIdAsync(accountId)
                ?? throw new NotFoundException($"Account with ID {accountId} not found");

            return MapToResponseDTO(account);
        }

        // Create new account for a customer
        public async Task<AccountResponseDTO> CreateAccountAsync(CreateAccountDTO dto)
        {
            // Check if customer exists
            var customer = await _customerRepository.GetCustomerByIdAsync(dto.CustomerId)
                ?? throw new NotFoundException($"Customer with ID {dto.CustomerId} not found");

            // Generate unique account number — loop until no collision
            string accountNumber;
            do
            {
                accountNumber = AccountNumberGenerator.Generate();
            }
            while (await _accountRepository.AccountExistsAsync(accountNumber));

            // Create account entity
            var account = new Account
            {
                AccountNumber = accountNumber,
                AccountType = dto.AccountType,
                Balance = dto.InitialDeposit,
                CustomerId = dto.CustomerId,
                CreatedAt = DateTime.UtcNow
            };

            var createdAccount = await _accountRepository.AddAccountAsync(account);

            // Fetch full account with nav properties for response
            var fullAccount = await _accountRepository.GetAccountByIdAsync(createdAccount.AccountId);
            return MapToResponseDTO(fullAccount!);
        }

        // Update account — only AccountType can be updated
        public async Task<AccountResponseDTO?> UpdateAccountAsync(int accountId, UpdateAccountDTO dto)
        {
            var updatedAccount = await _accountRepository.UpdateAccountAsync(accountId, dto.AccountType)
                ?? throw new NotFoundException($"Account with ID {accountId} not found");

            return MapToResponseDTO(updatedAccount);
        }

        // Delete account — Admin only
        public async Task<bool> DeleteAccountAsync(int accountId)
        {
            var result = await _accountRepository.DeleteAccountAsync(accountId);
            if (!result)
                throw new NotFoundException($"Account with ID {accountId} not found");

            return result;
        }

        // Map Account entity to AccountResponseDTO — private helper
        private AccountResponseDTO MapToResponseDTO(Account account)
        {
            return new AccountResponseDTO
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType.ToString(),
                Balance = account.Balance,
                CreatedAt = account.CreatedAt,
                CustomerId = account.CustomerId,
                CustomerEmail = account.Customer.EmailId,
                CustomerName = account.Customer.User.Username
            };
        }
    }
}
