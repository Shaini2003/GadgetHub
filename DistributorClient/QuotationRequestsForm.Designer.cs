namespace DistributorClient
{
    partial class QuotationRequestsForm
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvRequests;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dgvRequests = new DataGridView();

            SuspendLayout();

            // Form Styling
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 249); // Light blue-gray background
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // dgvRequests
            dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRequests.BackgroundColor = System.Drawing.Color.White;
            dgvRequests.GridColor = System.Drawing.Color.FromArgb(200, 200, 200);
            dgvRequests.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvRequests.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvRequests.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 122, 204); // Modern blue
            dgvRequests.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvRequests.EnableHeadersVisualStyles = false;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.ReadOnly = true;
            dgvRequests.Columns.Add("Id", "Request ID");
            dgvRequests.Columns.Add("ProductId", "Product ID");
            dgvRequests.Columns.Add("Quantity", "Quantity");
            dgvRequests.Columns.Add("RequestedDate", "Requested Date");
            dgvRequests.Location = new System.Drawing.Point(20, 20);
            dgvRequests.Size = new System.Drawing.Size(510, 300);
            dgvRequests.Name = "dgvRequests";

            // QuotationRequestsForm
            ClientSize = new System.Drawing.Size(550, 360);
            Controls.Add(dgvRequests);
            Name = "QuotationRequestsForm";
            Text = "Quotation Requests";
            Font = new System.Drawing.Font("Segoe UI", 9F);
            Load += QuotationRequestsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}