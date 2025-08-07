namespace DistributorClient
{
    partial class OrderItemsForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvOrderItems;
        private TextBox txtStatus;
        private Button btnUpdateStatus;
        private Label lblStatus;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvOrderItems = new DataGridView();
            txtStatus = new TextBox();
            btnUpdateStatus = new Button();
            lblStatus = new Label();

            SuspendLayout();

            // Form Styling
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 249); // Light blue-gray background
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // dgvOrderItems
            dgvOrderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.BackgroundColor = System.Drawing.Color.White;
            dgvOrderItems.GridColor = System.Drawing.Color.FromArgb(200, 200, 200);
            dgvOrderItems.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvOrderItems.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvOrderItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 122, 204); // Modern blue
            dgvOrderItems.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvOrderItems.EnableHeadersVisualStyles = false;
            dgvOrderItems.RowHeadersVisible = false;
            dgvOrderItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.Columns.Add("OrderItemId", "Order Item ID");
            dgvOrderItems.Columns.Add("OrderId", "Order ID");
            dgvOrderItems.Columns.Add("ProductId", "Product ID");
            dgvOrderItems.Columns.Add("Quantity", "Quantity");
            dgvOrderItems.Columns.Add("Status", "Status");
            dgvOrderItems.Location = new System.Drawing.Point(20, 20);
            dgvOrderItems.Size = new System.Drawing.Size(610, 250);
            dgvOrderItems.Name = "dgvOrderItems";

            // lblStatus
            lblStatus.Text = "New Status:";
            lblStatus.Location = new System.Drawing.Point(20, 280);
            lblStatus.Size = new System.Drawing.Size(100, 25);
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            lblStatus.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41); // Dark gray text
            lblStatus.Name = "lblStatus";

            // txtStatus
            txtStatus.Location = new System.Drawing.Point(120, 277);
            txtStatus.Size = new System.Drawing.Size(200, 30);
            txtStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtStatus.BackColor = System.Drawing.Color.White;
            txtStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtStatus.Name = "txtStatus";
            txtStatus.Margin = new System.Windows.Forms.Padding(5);

            // btnUpdateStatus
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.Location = new System.Drawing.Point(330, 275);
            btnUpdateStatus.Size = new System.Drawing.Size(120, 35);
            btnUpdateStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnUpdateStatus.BackColor = System.Drawing.Color.FromArgb(0, 122, 204); // Modern blue
            btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUpdateStatus.FlatAppearance.BorderSize = 0;
            btnUpdateStatus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 144, 255); // Hover effect
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Click += btnUpdateStatus_Click;

            // OrderItemsForm
            ClientSize = new System.Drawing.Size(650, 340);
            Controls.Add(dgvOrderItems);
            Controls.Add(lblStatus);
            Controls.Add(txtStatus);
            Controls.Add(btnUpdateStatus);
            Name = "OrderItemsForm";
            Text = "Order Item Status Editor";
            Font = new System.Drawing.Font("Segoe UI", 9F);
            Load += OrderItemsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}