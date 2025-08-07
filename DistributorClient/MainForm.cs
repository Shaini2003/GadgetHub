using DistributorClient.Models;
using System;
using System.Windows.Forms;

namespace DistributorClient
{
    public partial class MainForm : Form
    {
        private readonly Distributor _distributor;

        public MainForm(Distributor distributor)
        {
            InitializeComponent();
            _distributor = distributor ?? throw new ArgumentNullException(nameof(distributor));
            lblWelcome.Text = $"Welcome, {_distributor.Email}!";
        }

        private void btnViewQuotations_Click(object sender, EventArgs e)
        {
            var quotationForm = new QuotationRequestsForm(_distributor);
            quotationForm.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            var orderItemsForm = new OrderItemsForm();
            orderItemsForm.ShowDialog(); // or .Show() if you want it non-modal
        }


        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // Closes dashboard
            Application.Restart(); // Optional: restart app to go back to login
        }

        private void btnQuotationResponses_Click(object sender, EventArgs e)
        {
            var responseForm = new QuotationResponsesForm(_distributor);
            responseForm.ShowDialog();
        }
    }
}
