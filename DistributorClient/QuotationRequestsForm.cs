using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;
using DistributorClient.Models;

namespace DistributorClient
{
    public partial class QuotationRequestsForm : Form
    {
        private readonly Distributor _distributor;
        private readonly HttpClient _httpClient;

        public QuotationRequestsForm(Distributor distributor)
        {
            InitializeComponent();
            _distributor = distributor;
            _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7293/api/") };
        }

        private async void QuotationRequestsForm_Load(object sender, EventArgs e)
        {
            try
            {
                var requests = await _httpClient.GetFromJsonAsync<List<QuotationRequest>>("QuotationRequest");
                dgvRequests.Rows.Clear();

                foreach (var r in requests)
                {
                    dgvRequests.Rows.Add(r.Id, r.ProductId, r.Quantity, r.RequestedDate.ToShortDateString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading quotation requests: {ex.Message}");
            }
        }
    }
}
