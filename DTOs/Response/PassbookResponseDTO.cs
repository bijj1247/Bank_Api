namespace Bank_API.DTOs.Response
{
    public class PassbookResponseDTO
    {
        public int AccountId { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountType { get; set; } = string.Empty;
        public decimal CurrentBalance { get; set; }
        public ICollection<PassbookEntryDTO> Entries { get; set; } = new List<PassbookEntryDTO>();
    }

    public class PassbookEntryDTO
    {
        public int TransId { get; set; }
        public string TransType { get; set; } = string.Empty;       // "Deposit" or "Withdraw"
        public decimal Amount { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }
        public decimal BalanceAfterTransaction { get; set; }        // Running balance snapshot
    }
}
