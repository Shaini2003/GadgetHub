namespace DistributorClient
{
    partial class QuotationResponsesForm
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtRequestId, txtPricePerUnit, txtAvailableQty, txtDeliveryDays;
        private Button btnSubmit;
        private Label lblRequestId, lblPricePerUnit, lblAvailableQty, lblDeliveryDays;

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtRequestId = new TextBox();
            txtPricePerUnit = new TextBox();
            txtAvailableQty = new TextBox();
            txtDeliveryDays = new TextBox();
            btnSubmit = new Button();
            lblRequestId = new Label();
            lblPricePerUnit = new Label();
            lblAvailableQty = new Label();
            lblDeliveryDays = new Label();

            SuspendLayout();

            // Form Styling
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 249); // Light blue-gray background
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // lblRequestId
            lblRequestId.Text = "Request ID:";
            lblRequestId.Location = new System.Drawing.Point(30, 40);
            lblRequestId.Size = new System.Drawing.Size(100, 25);
            lblRequestId.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            lblRequestId.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41); // Dark gray text
            lblRequestId.Name = "lblRequestId";

            // txtRequestId
            txtRequestId.Location = new System.Drawing.Point(130, 37);
            txtRequestId.Size = new System.Drawing.Size(220, 30);
            txtRequestId.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtRequestId.BackColor = System.Drawing.Color.White;
            txtRequestId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtRequestId.Name = "txtRequestId";
            txtRequestId.Margin = new System.Windows.Forms.Padding(5);

            // lblPricePerUnit
            lblPricePerUnit.Text = "Price Per Unit:";
            lblPricePerUnit.Location = new System.Drawing.Point(30, 80);
            lblPricePerUnit.Size = new System.Drawing.Size(100, 25);
            lblPricePerUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            lblPricePerUnit.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            lblPricePerUnit.Name = "lblPricePerUnit";

            // txtPricePerUnit
            txtPricePerUnit.Location = new System.Drawing.Point(130, 77);
            txtPricePerUnit.Size = new System.Drawing.Size(220, 30);
            txtPricePerUnit.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPricePerUnit.BackColor = System.Drawing.Color.White;
            txtPricePerUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPricePerUnit.Name = "txtPricePerUnit";
            txtPricePerUnit.Margin = new System.Windows.Forms.Padding(5);

            // lblAvailableQty
            lblAvailableQty.Text = "Available Qty:";
            lblAvailableQty.Location = new System.Drawing.Point(30, 120);
            lblAvailableQty.Size = new System.Drawing.Size(100, 25);
            lblAvailableQty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            lblAvailableQty.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            lblAvailableQty.Name = "lblAvailableQty";

            // txtAvailableQty
            txtAvailableQty.Location = new System.Drawing.Point(130, 117);
            txtAvailableQty.Size = new System.Drawing.Size(220, 30);
            txtAvailableQty.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtAvailableQty.BackColor = System.Drawing.Color.White;
            txtAvailableQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtAvailableQty.Name = "txtAvailableQty";
            txtAvailableQty.Margin = new System.Windows.Forms.Padding(5);

            // lblDeliveryDays
            lblDeliveryDays.Text = "Delivery Days:";
            lblDeliveryDays.Location = new System.Drawing.Point(30, 160);
            lblDeliveryDays.Size = new System.Drawing.Size(100, 25);
            lblDeliveryDays.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            lblDeliveryDays.ForeColor = System.Drawing.Color.FromArgb(33, 37, 41);
            lblDeliveryDays.Name = "lblDeliveryDays";

            // txtDeliveryDays
            txtDeliveryDays.Location = new System.Drawing.Point(130, 157);
            txtDeliveryDays.Size = new System.Drawing.Size(220, 30);
            txtDeliveryDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtDeliveryDays.BackColor = System.Drawing.Color.White;
            txtDeliveryDays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtDeliveryDays.Name = "txtDeliveryDays";
            txtDeliveryDays.Margin = new System.Windows.Forms.Padding(5);

            // btnSubmit
            btnSubmit.Text = "Submit";
            btnSubmit.Location = new System.Drawing.Point(130, 200);
            btnSubmit.Size = new System.Drawing.Size(120, 35);
            btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnSubmit.BackColor = System.Drawing.Color.FromArgb(0, 122, 204); // Modern blue
            btnSubmit.ForeColor = System.Drawing.Color.White;
            btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 144, 255); // Hover effect
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Click += btnSubmit_Click;

            // QuotationResponsesForm
            ClientSize = new System.Drawing.Size(400, 280);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblRequestId, txtRequestId,
                lblPricePerUnit, txtPricePerUnit,
                lblAvailableQty, txtAvailableQty,
                lblDeliveryDays, txtDeliveryDays,
                btnSubmit
            });
            Name = "QuotationResponsesForm";
            Text = "Submit Quotation Response";
            Font = new System.Drawing.Font("Segoe UI", 9F);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}