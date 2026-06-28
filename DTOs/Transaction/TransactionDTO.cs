using Bank_API.Models;
using System.ComponentModel.DataAnnotations;

namespace Bank_API.DTOs.Transaction
{
    public class TransactionDTO
    {
        [Required(ErrorMessage = "Account ID is required")]
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Transaction type is required")]
        //[RegularExpression(@"^(Deposit|Withdraw)$", ErrorMessage = "Transaction type must be Deposit or Withdraw")]
        public TransactionType TransType { get; set; }

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }

        // Optional narration — e.g. "ATM Withdrawal", "Cash Deposit"
        [MaxLength(255, ErrorMessage = "Description cannot exceed 255 characters")]
        public string? Description { get; set; }
    }
}
