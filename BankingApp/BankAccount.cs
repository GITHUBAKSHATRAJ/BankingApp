namespace BankingApp
{
    public record Transaction(DateTime Timestamp, string Action, decimal Amount, decimal BalanceAfter)
    {
        public override string ToString() =>
            $"[{Timestamp:yyyy-MM-dd HH:mm:ss}] {Action}: {Amount:C2} | Balance: {BalanceAfter:C2}";
    }

    public class BankAccount
    {
        private readonly string _pin;
        private readonly List<Transaction> _transactionHistory = [];

        public string AccountHolder { get; }
        public string Username { get; }
        public decimal Balance { get; private set; }
        public IReadOnlyList<Transaction> TransactionHistory => _transactionHistory.AsReadOnly();

        public BankAccount(string accountHolder, string username, string pin, decimal initialBalance = 0m)
        {
            AccountHolder = accountHolder;
            Username = username;
            _pin = pin;
            Balance = initialBalance;

            if (initialBalance > 0m)
            {
                RecordTransaction("Opening Balance", initialBalance);
            }
        }

        public bool VerifyPin(string pin) => _pin == pin;

        public bool Deposit(decimal amount, out string errorMessage)
        {
            if (amount <= 0m)
            {
                errorMessage = "Please enter an amount greater than 0.";
                return false;
            }

            Balance += amount;
            RecordTransaction("Deposit", amount);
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
            RecordTransaction("Withdraw", amount);
            errorMessage = string.Empty;
            return true;
        }

        private void RecordTransaction(string action, decimal amount)
        {
            _transactionHistory.Insert(0, new Transaction(DateTime.Now, action, amount, Balance));
        }
    }

    public static class BankStore
    {
        private static readonly List<BankAccount> Accounts =
        [
            new BankAccount("Demo User", "user", "1234", 1000m)
        ];

        public static BankAccount? Login(string username, string pin)
        {
            string cleanUser = username.Trim();
            return Accounts.FirstOrDefault(a =>
                string.Equals(a.Username, cleanUser, StringComparison.OrdinalIgnoreCase) &&
                a.VerifyPin(pin));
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
