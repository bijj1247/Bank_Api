using System.ComponentModel.DataAnnotations;
using Bank_API.Models;

namespace Bank_API.DTOs.Account
{
    public class CreateAccountDTO
    {
        [Required(ErrorMessage = "Account type is required")]
        public AccountType AccountType { get; set; }

        [Required(ErrorMessage = "Customer ID is required")]
        public int CustomerId { get; set; }

        // Optional initial deposit amount — defaults to 0
        [Range(0, double.MaxValue, ErrorMessage = "Initial deposit cannot be negative")]
        public decimal InitialDeposit { get; set; } = 0.00m;
    }
}
