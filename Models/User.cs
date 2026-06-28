using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
//using Microsoft.da/
namespace Bank_API.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required(ErrorMessage = "Username must be length greater than 5 less than 15")]
        [StringLength(15, MinimumLength = 5)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [ForeignKey("Role")]        // ← points to nav property name
        public int RoleId { get; set; }

        public Role Role { get; set; } = null!;

        // Navigation Properties
        public Customer? Customer { get; set; }
    }
}
