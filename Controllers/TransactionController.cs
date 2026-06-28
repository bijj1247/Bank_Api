using Bank_API.DTOs.Transaction;
using Bank_API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bank_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        // POST api/transaction
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> PerformTransaction([FromBody] TransactionDTO dto)
        {
            var transaction = await _transactionService.PerformTransactionAsync(dto);
            return CreatedAtAction(nameof(GetTransactionById), new { id = transaction.TransId }, transaction);
        }

        // GET api/transaction
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllTransactions()
        {
            var transactions = await _transactionService.GetAllTransactionsAsync();
            return Ok(transactions);
        }

        // GET api/transaction/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetTransactionById(int id)
        {
            var transaction = await _transactionService.GetTransactionByIdAsync(id);
            if (transaction == null)
                return NotFound($"Transaction with ID {id} not found");

            return Ok(transaction);
        }

        // GET api/transaction/account/{accountId}
        [HttpGet("account/{accountId}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetTransactionsByAccountId(int accountId)
        {
            var transactions = await _transactionService.GetTransactionsByAccountIdAsync(accountId);
            return Ok(transactions);
        }

        // GET api/transaction/customer/{customerId}
        [HttpGet("customer/{customerId}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetTransactionsByCustomerId(int customerId)
        {
            var transactions = await _transactionService.GetTransactionsByCustomerIdAsync(customerId);
            return Ok(transactions);
        }

        // GET api/transaction/passbook/{accountId}
        [HttpGet("passbook/{accountId}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<IActionResult> GetPassbook(int accountId)
        {
            var passbook = await _transactionService.GetPassbookAsync(accountId);
            return Ok(passbook);
        }
    }
}
