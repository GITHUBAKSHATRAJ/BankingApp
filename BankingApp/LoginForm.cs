namespace BankingApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string pin = txtPin.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pin))
            {
                MessageBox.Show(
                    "Please enter both your username and PIN.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            BankAccount? account = BankStore.Login(username, pin);
            if (account == null)
            {
                MessageBox.Show(
                    "Invalid username or PIN. Try again.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtPin.Clear();
                txtPin.Focus();
                return;
            }

            OpenDashboard(account);
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            using var registerForm = new RegisterForm();
            if (registerForm.ShowDialog(this) == DialogResult.OK && registerForm.CreatedAccount != null)
            {
                txtUsername.Text = registerForm.CreatedAccount.Username;
                txtPin.Clear();
                txtPin.Focus();
            }
        }

        private void OpenDashboard(BankAccount account)
        {
            var dashboard = new DashboardForm(account);
            dashboard.FormClosed += (_, _) =>
            {
                if (dashboard.LoggedOut)
                {
                    txtPin.Clear();
                    Show();
                    txtPin.Focus();
                }
                else
                {
                    Close();
                }
            };

            Hide();
            dashboard.Show();
        }
    }
}
