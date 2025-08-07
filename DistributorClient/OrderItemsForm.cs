using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;
using DistributorClient.Models;

namespace DistributorClient
{
    public partial class OrderItemsForm : Form
    {
        private readonly HttpClient _httpClient;

        public OrderItemsForm()
        {
            InitializeComponent();
            _httpClient = new HttpClient { BaseAddress = new Uri("https://localhost:7293/api/") };
        }

        private async void OrderItemsForm_Load(object sender, EventArgs e)
        {
            try
            {
                var items = await _httpClient.GetFromJsonAsync<List<OrderItem>>("OrderItems");
                dgvOrderItems.Rows.Clear();

                foreach (var item in items)
                {
                    dgvOrderItems.Rows.Add(item.OrderItemId, item.OrderId, item.ProductId, item.Quantity, item.Status);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading order items: {ex.Message}");
            }
        }

        private async void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrderItems.CurrentRow == null)
            {
                MessageBox.Show("Please select a row.");
                return;
            }

            string newStatus = txtStatus.Text;
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                MessageBox.Show("Please enter a valid status.");
                return;
            }

            try
            {
                int orderItemId = Convert.ToInt32(dgvOrderItems.CurrentRow.Cells["OrderItemId"].Value);
                int orderId = Convert.ToInt32(dgvOrderItems.CurrentRow.Cells["OrderId"].Value);
                int productId = Convert.ToInt32(dgvOrderItems.CurrentRow.Cells["ProductId"].Value);
                int quantity = Convert.ToInt32(dgvOrderItems.CurrentRow.Cells["Quantity"].Value);

                var updatedItem = new OrderItemUpdateDto
                {
                    OrderItemId = orderItemId,
                    OrderId = orderId,
                    ProductId = productId,
                    Quantity = quantity,
                    Status = newStatus
                };

                var response = await _httpClient.PutAsJsonAsync($"OrderItems/{orderItemId}", updatedItem);
                if (response.IsSuccessStatusCode)
                {
                    dgvOrderItems.CurrentRow.Cells["Status"].Value = newStatus;
                    MessageBox.Show("Status updated.");
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Update failed: {response.StatusCode}\n{error}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating status: {ex.Message}");
            }
        }

    }
}
