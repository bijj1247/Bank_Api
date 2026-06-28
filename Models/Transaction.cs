using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bank_API.Models
{
    
    public enum TransactionType
    {
        Withdraw = 1,
        Deposit = 2
    }


    public class Transaction
    {
        [Key]
        public int TransId { get; set; }

        // "Deposit" or "Withdraw" — no enum
        [Required]
        [MaxLength(20)]
        public TransactionType TransType { get; set; }

        // Amount must be greater than 0
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // Narration — e.g. "ATM Withdrawal", "Cash Deposit"
        [MaxLength(255)]
        public string? Description { get; set; }

        // Auto-set by server — not accepted from user input
        public DateTime Date { get; set; } = DateTime.UtcNow;

        // Foreign Key — Many-to-One with Account (unidirectional)
        [Required]
        [ForeignKey("Account")]
        public int AccountId { get; set; }

        public Account Account { get; set; } = null!;
    }
}
