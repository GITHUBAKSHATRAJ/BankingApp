namespace BankingApp
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;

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
            lblName = new Label();
            txtName = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPin = new Label();
            txtPin = new TextBox();
            btnCreate = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(30, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(209, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Create New Account";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 68);
            lblName.Name = "lblName";
            lblName.Size = new Size(64, 15);
            lblName.TabIndex = 1;
            lblName.Text = "Full Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(30, 89);
            txtName.Name = "txtName";
            txtName.Size = new Size(330, 23);
            txtName.TabIndex = 2;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(30, 126);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(63, 15);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Username:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(30, 147);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(330, 23);
            txtUsername.TabIndex = 4;
            // 
            // lblPin
            // 
            lblPin.AutoSize = true;
            lblPin.Location = new Point(30, 184);
            lblPin.Name = "lblPin";
            lblPin.Size = new Size(88, 15);
            lblPin.TabIndex = 5;
            lblPin.Text = "PIN (4+ digits):";
            // 
            // txtPin
            // 
            txtPin.Location = new Point(30, 205);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(330, 23);
            txtPin.TabIndex = 6;
            txtPin.UseSystemPasswordChar = true;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(30, 255);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(155, 36);
            btnCreate.TabIndex = 7;
            btnCreate.Text = "Register";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(205, 255);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(155, 36);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // RegisterForm
            // 
            AcceptButton = btnCreate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(394, 320);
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
