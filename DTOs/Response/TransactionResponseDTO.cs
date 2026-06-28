namespace Bank_API.DTOs.Response
{
    public class TransactionResponseDTO
    {
        public int TransId { get; set; }
        public string TransType { get; set; } = string.Empty;   // "Deposit" or "Withdraw"
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }

        // Account details
        public int AccountId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
    }
}
