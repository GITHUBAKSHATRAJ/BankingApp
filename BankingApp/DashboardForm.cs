using System.Globalization;

namespace BankingApp
{
    public partial class DashboardForm : Form
    {
        private readonly BankAccount _account;

        public bool LoggedOut { get; private set; }

        public DashboardForm(BankAccount account)
        {
            _account = account;
            InitializeComponent();
            RefreshDisplay();
        }

        private void btnDeposit_Click(object? sender, EventArgs e)
        {
            if (!TryGetAmount(out decimal amount))
            {
                return;
            }

            if (!_account.Deposit(amount, out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Deposit Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtAmount.Clear();
            RefreshDisplay();
        }

        private void btnWithdraw_Click(object? sender, EventArgs e)
        {
            if (!TryGetAmount(out decimal amount))
            {
                return;
            }

            if (!_account.Withdraw(amount, out string errorMessage))
            {
                MessageBox.Show(errorMessage, "Withdraw Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtAmount.Clear();
            RefreshDisplay();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            LoggedOut = true;
            Close();
        }

        private bool TryGetAmount(out decimal amount)
        {
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount) || amount <= 0m)
            {
                MessageBox.Show(
                    "Please enter a valid positive number (for example: 50 or 25.50).",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAmount.Focus();
                return false;
            }

            return true;
        }

        private void RefreshDisplay()
        {
            lblWelcome.Text = $"Welcome, {_account.AccountHolder}!";
            lblBalance.Text = _account.Balance.ToString("C2");

            lstHistory.BeginUpdate();
            lstHistory.Items.Clear();
            foreach (Transaction entry in _account.TransactionHistory)
            {
                lstHistory.Items.Add(entry.ToString());
            }
            lstHistory.EndUpdate();
        }
    }
}
