using System;
using System.Windows.Forms;
using AgriculturalManagementSystem.Users;
using AgriculturalManagementSystem.Crops;
using AgriculturalManagementSystem.History;

namespace AgriculturalManagementSystem.forms
{
    public partial class LoginForm : Form
    {
        private LoginService loginService;
        private CropService cropService;
        private HistoryService historyService;

        public LoginForm(CropService cropService, HistoryService historyService)
        {
            InitializeComponent();

            loginService = new LoginService();
            this.cropService = cropService;
            this.historyService = historyService;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please select your role.");
                return;
            }

            string role = cmbRole.SelectedItem.ToString();
            string password = txtPassword.Text;

            Form dashboard = null;

            if (role == "Admin")
            {
                if (loginService.AdminLogin(password))
                {
                    dashboard = new AdminDashboard(cropService, historyService);
                }
                else
                {
                    MessageBox.Show("Incorrect admin password.");
                    return;
                }
            }
            else if (role == "Farmer")
            {
                if (loginService.FarmerLogin())
                {
                    dashboard = new FarmerDashboard(cropService);

                }
            }

            if (dashboard != null)
            {
                dashboard.FormClosed += (s, args) => this.Show();
                dashboard.Show();
                this.Hide();
                txtPassword.Clear();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblRole_Click(object sender, EventArgs e)
        {
        }

        private void lblHeading_Click(object sender, EventArgs e)
        {
        }
    }
}
