using System.ComponentModel.DataAnnotations;

namespace Bank_API.DTOs.Customer
{
    public class UpdateCustomerDTO
    {
        // All fields nullable — only provided fields will be updated (PATCH behavior)

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(150, ErrorMessage = "Email cannot exceed 150 characters")]
        public string? EmailId { get; set; }

        [MaxLength(15, ErrorMessage = "Contact number cannot exceed 15 characters")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Contact number must be exactly 10 digits")]
        public string? ContactNo { get; set; }

        public DateTime? DateOfBirth { get; set; }

        // Address fields — all optional
        [MaxLength(100, ErrorMessage = "City cannot exceed 100 characters")]
        public string? City { get; set; }

        [MaxLength(100, ErrorMessage = "State cannot exceed 100 characters")]
        public string? State { get; set; }

        [RegularExpression(@"^\d{6}$", ErrorMessage = "Pincode must be exactly 6 digits")]
        public string? Pincode { get; set; }
    }
}
