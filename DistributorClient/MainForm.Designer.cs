namespace DistributorClient
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private Button btnViewQuotations;
        private Button btnOrders;
        private Button btnLogout;
        private Button btnQuotationResponses;
        private Label lblWelcome;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnViewQuotations = new Button();
            btnOrders = new Button();
            btnLogout = new Button();
            btnQuotationResponses = new Button();
            lblWelcome = new Label();
            SuspendLayout();
            // 
            // btnViewQuotations
            // 
            btnViewQuotations.BackColor = Color.FromArgb(0, 122, 204);
            btnViewQuotations.FlatAppearance.BorderSize = 0;
            btnViewQuotations.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 144, 255);
            btnViewQuotations.FlatStyle = FlatStyle.Flat;
            btnViewQuotations.Font = new Font("Segoe UI", 10F);
            btnViewQuotations.ForeColor = Color.White;
            btnViewQuotations.Location = new Point(90, 80);
            btnViewQuotations.Name = "btnViewQuotations";
            btnViewQuotations.Size = new Size(200, 40);
            btnViewQuotations.TabIndex = 1;
            btnViewQuotations.Text = "View Quotation Requests";
            btnViewQuotations.UseVisualStyleBackColor = false;
            btnViewQuotations.Click += btnViewQuotations_Click;
            // 
            // btnOrders
            // 
            btnOrders.BackColor = Color.FromArgb(0, 122, 204);
            btnOrders.FlatAppearance.BorderSize = 0;
            btnOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 144, 255);
            btnOrders.FlatStyle = FlatStyle.Flat;
            btnOrders.Font = new Font("Segoe UI", 10F);
            btnOrders.ForeColor = Color.White;
            btnOrders.Location = new Point(90, 140);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(200, 40);
            btnOrders.TabIndex = 2;
            btnOrders.Text = "View Orders";
            btnOrders.UseVisualStyleBackColor = false;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(220, 53, 69);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 77, 77);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(90, 260);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(200, 40);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnQuotationResponses
            // 
            btnQuotationResponses.BackColor = Color.FromArgb(0, 122, 204);
            btnQuotationResponses.FlatAppearance.BorderSize = 0;
            btnQuotationResponses.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 144, 255);
            btnQuotationResponses.FlatStyle = FlatStyle.Flat;
            btnQuotationResponses.Font = new Font("Segoe UI", 10F);
            btnQuotationResponses.ForeColor = Color.White;
            btnQuotationResponses.Location = new Point(90, 200);
            btnQuotationResponses.Name = "btnQuotationResponses";
            btnQuotationResponses.Size = new Size(200, 40);
            btnQuotationResponses.TabIndex = 3;
            btnQuotationResponses.Text = "Quotation Responses";
            btnQuotationResponses.UseVisualStyleBackColor = false;
            btnQuotationResponses.Click += btnQuotationResponses_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(33, 37, 41);
            lblWelcome.Location = new Point(50, 30);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(267, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome, Distributor!";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 244, 249);
            ClientSize = new Size(413, 376);
            Controls.Add(lblWelcome);
            Controls.Add(btnViewQuotations);
            Controls.Add(btnOrders);
            Controls.Add(btnQuotationResponses);
            Controls.Add(btnLogout);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Distributor Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}