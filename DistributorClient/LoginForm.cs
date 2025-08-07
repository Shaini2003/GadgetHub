using DistributorClient.Models;
using DistributorClient.Services;
using System;
using System.Windows.Forms;

namespace DistributorClient
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string password = txtPassword.Text;

            string result = await ApiService.LoginAsync(email, password);
            if (result == "Success")
            {
                var distributor = new Distributor { Email = email }; // Ideally get full object from API
                MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Hide(); // hide login
                var dashboard = new MainForm(distributor);
                dashboard.Show(); // not ShowDialog()
            }

        }
    }
}
