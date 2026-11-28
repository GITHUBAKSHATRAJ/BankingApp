namespace BankingApp
{
    public partial class RegisterForm : Form
    {
        public BankAccount? CreatedAccount { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            BankAccount? account = BankStore.Register(
                txtName.Text,
                txtUsername.Text,
                txtPin.Text,
                out string errorMessage);

            if (account == null)
            {
                MessageBox.Show(
                    errorMessage,
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            CreatedAccount = account;
            MessageBox.Show(
                $"Account created for {account.AccountHolder}! You can now log in.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
