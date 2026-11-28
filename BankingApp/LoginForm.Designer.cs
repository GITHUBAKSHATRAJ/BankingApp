namespace BankingApp
{
    partial class LoginForm
    {
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblHint = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPin = new Label();
            txtPin = new TextBox();
            btnLogin = new Button();
            btnRegister = new Button();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.Location = new Point(60, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(224, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Simple Bank Login";

            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 9.5F);
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(62, 78);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(254, 17);
            lblHint.TabIndex = 1;
            lblHint.Text = "Demo login: username 'user' | PIN '1234'";

            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(60, 125);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(74, 19);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username:";

            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.Location = new Point(60, 150);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(440, 26);
            txtUsername.TabIndex = 3;

            lblPin.AutoSize = true;
            lblPin.Font = new Font("Segoe UI", 10F);
            lblPin.Location = new Point(60, 195);
            lblPin.Name = "lblPin";
            lblPin.Size = new Size(34, 19);
            lblPin.TabIndex = 4;
            lblPin.Text = "PIN:";

            txtPin.Font = new Font("Segoe UI", 10.5F);
            txtPin.Location = new Point(60, 220);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(440, 26);
            txtPin.TabIndex = 5;
            txtPin.UseSystemPasswordChar = true;

            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Location = new Point(60, 285);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(210, 38);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            btnRegister.Font = new Font("Segoe UI", 10F);
            btnRegister.Location = new Point(290, 285);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(210, 38);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;

            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 460);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(txtPin);
            Controls.Add(lblPin);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblHint);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Bank - Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblHint;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPin;
        private TextBox txtPin;
        private Button btnLogin;
        private Button btnRegister;
    }
}
