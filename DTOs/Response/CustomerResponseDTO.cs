namespace Bank_API.DTOs.Response
{
    public class CustomerResponseDTO
    {
        public int CustomerId { get; set; }
        public string EmailId { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }

        // Address details
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;

        // User details
        public string Username { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
    }
}
