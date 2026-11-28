namespace BankingApp
{
    partial class LoginForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(202, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Simple Bank Login";
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.ForeColor = Color.DimGray;
            lblHint.Location = new Point(32, 62);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(216, 15);
            lblHint.TabIndex = 1;
            lblHint.Text = "Demo login: username 'user' | PIN '1234'";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(30, 100);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(30, 121);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(330, 23);
            txtUsername.TabIndex = 3;
            // 
            // lblPin
            // 
            lblPin.AutoSize = true;
            lblPin.Location = new Point(30, 160);
            lblPin.Name = "lblPin";
            lblPin.Size = new Size(29, 15);
            lblPin.TabIndex = 4;
            lblPin.Text = "PIN:";
            // 
            // txtPin
            // 
            txtPin.Location = new Point(30, 181);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(330, 23);
            txtPin.TabIndex = 5;
            txtPin.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(30, 232);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(155, 36);
            btnLogin.TabIndex = 6;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(205, 232);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(155, 36);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Create Account";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(394, 300);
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
