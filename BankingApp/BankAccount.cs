namespace BankingApp
{
    /// <summary>
    /// Represents a single user's bank account with balance and transaction history.
    /// </summary>
    public class BankAccount
    {
        public string AccountHolder { get; }
        public string Username { get; }
        public string Pin { get; }
        public decimal Balance { get; private set; }
        public List<string> TransactionHistory { get; } = new();

        public BankAccount(string accountHolder, string username, string pin, decimal initialBalance = 0m)
        {
            AccountHolder = accountHolder;
            Username = username;
            Pin = pin;
            Balance = initialBalance;

            if (initialBalance > 0m)
            {
                AddHistory("Opening Balance", initialBalance);
            }
        }

        public bool Deposit(decimal amount, out string errorMessage)
        {
            if (amount <= 0m)
            {
                errorMessage = "Please enter an amount greater than 0.";
                return false;
            }

            Balance += amount;
            AddHistory("Deposit", amount);
            errorMessage = string.Empty;
            return true;
        }

        public bool Withdraw(decimal amount, out string errorMessage)
        {
            if (amount <= 0m)
            {
                errorMessage = "Please enter an amount greater than 0.";
                return false;
            }

            if (amount > Balance)
            {
                errorMessage = "Insufficient funds for this withdrawal.";
                return false;
            }

            Balance -= amount;
            AddHistory("Withdraw", amount);
            errorMessage = string.Empty;
            return true;
        }

        private void AddHistory(string action, decimal amount)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            // Insert at index 0 so the newest transaction appears at the top.
            TransactionHistory.Insert(0, $"[{timestamp}] {action}: {amount:C2} | Balance: {Balance:C2}");
        }
    }

    /// <summary>
    /// Simple in-memory store holding accounts for the current app session.
    /// </summary>
    public static class BankStore
    {
        private static readonly List<BankAccount> Accounts = new()
        {
            new BankAccount("Demo User", "user", "1234", 1000m)
        };

        public static BankAccount? Login(string username, string pin)
        {
            string cleanUser = username.Trim();
            return Accounts.FirstOrDefault(a =>
                string.Equals(a.Username, cleanUser, StringComparison.OrdinalIgnoreCase) &&
                a.Pin == pin);
        }

        public static BankAccount? Register(string accountHolder, string username, string pin, out string errorMessage)
        {
            string cleanName = accountHolder.Trim();
            string cleanUser = username.Trim();
            string cleanPin = pin.Trim();

            if (string.IsNullOrWhiteSpace(cleanName) ||
                string.IsNullOrWhiteSpace(cleanUser) ||
                string.IsNullOrWhiteSpace(cleanPin))
            {
                errorMessage = "All fields are required.";
                return null;
            }

            if (cleanPin.Length < 4 || !cleanPin.All(char.IsDigit))
            {
                errorMessage = "PIN must be at least 4 digits.";
                return null;
            }

            bool exists = Accounts.Any(a =>
                string.Equals(a.Username, cleanUser, StringComparison.OrdinalIgnoreCase));
            if (exists)
            {
                errorMessage = "That username is already taken.";
                return null;
            }

            var account = new BankAccount(cleanName, cleanUser, cleanPin, 0m);
            Accounts.Add(account);
            errorMessage = string.Empty;
            return account;
        }
    }
}
