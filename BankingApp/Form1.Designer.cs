namespace BankingApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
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
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.Location = new Point(25, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(100, 25);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome!";
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(425, 18);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 32);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblBalanceTitle
            // 
            lblBalanceTitle.AutoSize = true;
            lblBalanceTitle.ForeColor = Color.DimGray;
            lblBalanceTitle.Location = new Point(25, 62);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(95, 15);
            lblBalanceTitle.TabIndex = 2;
            lblBalanceTitle.Text = "Current Balance:";
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBalance.ForeColor = Color.DarkGreen;
            lblBalance.Location = new Point(25, 84);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(85, 37);
            lblBalance.TabIndex = 3;
            lblBalance.Text = "$0.00";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(25, 144);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(85, 15);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "Enter Amount:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(25, 166);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(220, 23);
            txtAmount.TabIndex = 5;
            // 
            // btnDeposit
            // 
            btnDeposit.Location = new Point(265, 162);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(115, 34);
            btnDeposit.TabIndex = 6;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = true;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.Location = new Point(395, 162);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(120, 34);
            btnWithdraw.TabIndex = 7;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = true;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Location = new Point(25, 214);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(114, 15);
            lblHistory.TabIndex = 8;
            lblHistory.Text = "Transaction History:";
            // 
            // lstHistory
            // 
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(25, 238);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(490, 169);
            lstHistory.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(540, 435);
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
            Name = "Form1";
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
