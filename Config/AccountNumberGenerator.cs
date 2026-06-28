namespace Bank_API.Config
{
    public static class AccountNumberGenerator
    {
        private static readonly Random _random = new Random();
        private const string BranchCode = "1004";   // Fixed branch code — can be dynamic later

        /// <summary>
        /// Generates a 16-digit unique bank account number.
        /// Format: BRANCHCODE(4) + YEAR(4) + RANDOM(8)
        /// Example: 1004202500123456
        /// </summary>
        public static string Generate()
        {
            string year = DateTime.UtcNow.Year.ToString();                    // 4 digits — e.g. 2025
            string randomPart = _random.Next(10000000, 99999999).ToString();        // 8 digits — e.g. 00123456

            return $"{BranchCode}{year}{randomPart}";
        }

        /// <summary>
        /// Validates that an account number matches the expected 16-digit format.
        /// </summary>
        public static bool IsValid(string accountNumber)
        {
            return !string.IsNullOrWhiteSpace(accountNumber)
                && accountNumber.Length == 16
                && accountNumber.All(char.IsDigit);
        }
    }
}
