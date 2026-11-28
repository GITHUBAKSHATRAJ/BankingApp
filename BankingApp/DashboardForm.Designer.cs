namespace BankingApp
{
    partial class DashboardForm
    {
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnLogout = new Button();
            lblBalanceTitle = new Label();
            lblBalance = new Label();
            lblAmount = new Label();
            txtAmount = new TextBox();
            btnDeposit = new Button();
            btnWithdraw = new Button();
            lblHistory = new Label();
            lstHistory = new ListBox();
            SuspendLayout();

            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.Location = new Point(35, 25);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(100, 25);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";

            btnLogout.Font = new Font("Segoe UI", 9.5F);
            btnLogout.Location = new Point(425, 20);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 32);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            lblBalanceTitle.AutoSize = true;
            lblBalanceTitle.Font = new Font("Segoe UI", 9F);
            lblBalanceTitle.ForeColor = Color.DimGray;
            lblBalanceTitle.Location = new Point(35, 68);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(95, 15);
            lblBalanceTitle.TabIndex = 2;
            lblBalanceTitle.Text = "Current Balance:";

            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBalance.ForeColor = Color.DarkGreen;
            lblBalance.Location = new Point(35, 88);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(85, 37);
            lblBalance.TabIndex = 3;
            lblBalance.Text = "$0.00";

            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 9.5F);
            lblAmount.Location = new Point(35, 142);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(90, 17);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "Enter Amount:";

            txtAmount.Font = new Font("Segoe UI", 10.5F);
            txtAmount.Location = new Point(35, 165);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(220, 26);
            txtAmount.TabIndex = 5;

            btnDeposit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDeposit.Location = new Point(275, 161);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(115, 35);
            btnDeposit.TabIndex = 6;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = true;
            btnDeposit.Click += btnDeposit_Click;

            btnWithdraw.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnWithdraw.Location = new Point(405, 161);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(120, 35);
            btnWithdraw.TabIndex = 7;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = true;
            btnWithdraw.Click += btnWithdraw_Click;

            lblHistory.AutoSize = true;
            lblHistory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblHistory.Location = new Point(35, 218);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(130, 17);
            lblHistory.TabIndex = 8;
            lblHistory.Text = "Transaction History:";

            lstHistory.Font = new Font("Segoe UI", 9.5F);
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(35, 242);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(490, 185);
            lstHistory.TabIndex = 9;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 460);
            Controls.Add(lstHistory);
            Controls.Add(lblHistory);
            Controls.Add(btnWithdraw);
            Controls.Add(btnDeposit);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(lblBalance);
            Controls.Add(lblBalanceTitle);
            Controls.Add(btnLogout);
            Controls.Add(lblWelcome);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Bank - Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblWelcome;
        private Button btnLogout;
        private Label lblBalanceTitle;
        private Label lblBalance;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnDeposit;
        private Button btnWithdraw;
        private Label lblHistory;
        private ListBox lstHistory;
    }
}
