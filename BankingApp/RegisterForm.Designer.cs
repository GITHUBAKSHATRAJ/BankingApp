namespace BankingApp
{
    partial class RegisterForm
    {
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPin = new Label();
            txtPin = new TextBox();
            btnCreate = new Button();
            btnCancel = new Button();
            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(40, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(224, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Create New Account";

            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.5F);
            lblName.Location = new Point(40, 70);
            lblName.Name = "lblName";
            lblName.Size = new Size(69, 17);
            lblName.TabIndex = 1;
            lblName.Text = "Full Name:";

            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(40, 92);
            txtName.Name = "txtName";
            txtName.Size = new Size(360, 25);
            txtName.TabIndex = 2;

            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9.5F);
            lblUsername.Location = new Point(40, 130);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(70, 17);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Username:";

            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(40, 152);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(360, 25);
            txtUsername.TabIndex = 4;

            lblPin.AutoSize = true;
            lblPin.Font = new Font("Segoe UI", 9.5F);
            lblPin.Location = new Point(40, 190);
            lblPin.Name = "lblPin";
            lblPin.Size = new Size(93, 17);
            lblPin.TabIndex = 5;
            lblPin.Text = "PIN (4+ digits):";

            txtPin.Font = new Font("Segoe UI", 10F);
            txtPin.Location = new Point(40, 212);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(360, 25);
            txtPin.TabIndex = 6;
            txtPin.UseSystemPasswordChar = true;

            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.Location = new Point(40, 270);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(170, 38);
            btnCreate.TabIndex = 7;
            btnCreate.Text = "Register";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;

            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.Location = new Point(230, 270);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(170, 38);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;

            AcceptButton = btnCreate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(440, 350);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(txtPin);
            Controls.Add(lblPin);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Simple Bank - Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPin;
        private TextBox txtPin;
        private Button btnCreate;
        private Button btnCancel;
    }
}
