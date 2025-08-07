using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;
using DistributorClient.Models;

namespace DistributorClient
{
    public partial class QuotationResponsesForm : Form
    {
        private readonly Distributor _distributor;
        private readonly HttpClient _httpClient;

        public QuotationResponsesForm(Distributor distributor)
        {
            InitializeComponent();
            _distributor = distributor;
            _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7293/api/") };
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRequestId.Text, out int requestId) ||
                !decimal.TryParse(txtPricePerUnit.Text, out decimal price) ||
                !int.TryParse(txtAvailableQty.Text, out int qty) ||
                !int.TryParse(txtDeliveryDays.Text, out int days))
            {
                MessageBox.Show("Please enter valid values.");
                return;
            }

            var response = new QuotationResponse
            {
                QuotationRequestId = requestId,
                DistributorId = _distributor.DistributorId,
                PricePerUnit = price,
                AvailableQuantity = qty,
                EstimatedDeliveryDays = days
            };

            try
            {
                var result = await _httpClient.PostAsJsonAsync("QuotationResponse", response);
                if (result.IsSuccessStatusCode)
                    MessageBox.Show("Quotation response submitted.");
                else
                    MessageBox.Show($"Submission failed: {result.StatusCode}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting response: {ex.Message}");
            }
        }
    }
}
