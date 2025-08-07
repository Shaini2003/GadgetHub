namespace DistributorClient
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtEmail;
        private TextBox txtPassword;
        private Label lblEmail;
        private Label lblPassword;
        private Button btnLogin;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            txtEmail = new TextBox();
            txtPassword = new TextBox();
            lblEmail = new Label();
            lblPassword = new Label();
            btnLogin = new Button();

            SuspendLayout();

            // Form Styling
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 249); // Light blue-gray background
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // lblEmail
            lblEmail.Location = new System.Drawing.Point(40, 50);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(100, 25);
            lblEmail.Text = "Email:";
            lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41); // Dark gray text

            // txtEmail
            txtEmail.Location = new System.Drawing.Point(140, 47);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(220, 30);
            txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtEmail.BackColor = System.Drawing.Color.White;
            txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtEmail.TabIndex = 0;
            txtEmail.Margin = new System.Windows.Forms.Padding(5);

            // lblPassword
            lblPassword.Location = new System.Drawing.Point(40, 90);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(100, 25);
            lblPassword.Text = "Password:";
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            lblPassword.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);

            // txtPassword
            txtPassword.Location = new System.Drawing.Point(140, 87);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(220, 30);
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPassword.BackColor = System.Drawing.Color.White;
            txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPassword.PasswordChar = '*';
            txtPassword.TabIndex = 1;
            txtPassword.Margin = new System.Windows.Forms.Padding(5);

            // btnLogin
            btnLogin.Location = new System.Drawing.Point(140, 140);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(100, 35);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnLogin.BackColor = System.Drawing.Color.FromArgb(0, 122, 204); // Modern blue
            btnLogin.ForeColor = System.Drawing.Color.White;
            btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 144, 255); // Hover effect
            btnLogin.Click += btnLogin_Click;

            // LoginForm
            ClientSize = new System.Drawing.Size(400, 250);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(lblEmail);
            Controls.Add(lblPassword);
            Controls.Add(btnLogin);
            Name = "LoginForm";
            Text = "Distributor Login";
            Font = new System.Drawing.Font("Segoe UI", 9F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}