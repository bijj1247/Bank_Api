using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bank_API.Models
{

    public enum AccountType
    {
        Savings = 1,
        Current = 2,
        FixedDeposit = 3,
        Salary = 4,
        Joint = 5
    }

    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        // Auto-generated in service layer — format: BRANCHCODE(4) + YEAR(4) + RANDOM(8) = 16 digits
        // Example: 1004202500123456
        [Required]
        [MaxLength(16)]
        [MinLength(16)]
        public string AccountNumber { get; set; } = string.Empty;

        [Required]
        public AccountType AccountType { get; set; }  // "Savings", "Current", "Salary" — no enum

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0.00m;

        // Timestamp when account was created — helps in account number generation
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key — Many-to-One with Customer (unidirectional)
        [Required]
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        // Navigation Property
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
