using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bank_API.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        [RegularExpression(@"^[A-Za-z\s]+$",ErrorMessage = "Name can contain only letters and spaces.")]
        public string Name { get; set; } = string.Empty;


        //emailid
        [Required(ErrorMessage = "Email address is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email cannot exceed 150 characters.")]
        public string EmailId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required.")]
        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [StringLength(15, MinimumLength = 10,
            ErrorMessage = "Contact number must be between 10 and 15 digits.")]
        [RegularExpression(@"^\d{10,15}$",
            ErrorMessage = "Contact number must contain only digits.")]
        public string ContactNo { get; set; } = string.Empty;


        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }


        // ===================Navigation properites==================

        // Foreign Key — One-to-One with User
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } = null!;

        // Foreign Key — One-to-One with Address (unidirectional)
        public int AddressId { get; set; }

        [ForeignKey("AddressId")]
        public Address Address { get; set; } = null!;

        // Navigation Properties
        public ICollection<Account> Accounts { get; set; } = new List<Account>();


    }
}
