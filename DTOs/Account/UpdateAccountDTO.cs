using System.ComponentModel.DataAnnotations;
using Bank_API.Models;

namespace Bank_API.DTOs.Account
{
    public class UpdateAccountDTO
    {
        // Only AccountType can be updated — nullable for PATCH behavior
        [Required(ErrorMessage = "Account type is required")]
        public AccountType? AccountType { get; set; }
    }
}
