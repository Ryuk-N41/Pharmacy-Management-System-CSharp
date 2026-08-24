using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pharmacy
{
    public partial class Seller_Dashboard : Form
    {
        public Seller_Dashboard()
        {
            InitializeComponent();
            LoadSellerBoard();
            WelcomeLabel.Text = $"Welcome, {SessionManager.Name}";

        }

        private void LoadSellerBoard()
        {
            // Create an instance of the Seller_Board UserControl
            Seller_Board sellerBoardUC = new Seller_Board();

            // Clear any previous controls in kryptonPanel2 (optional, if needed)
            kryptonPanel2.Controls.Clear();

            // Optionally, set the UserControl to fill the panel
            sellerBoardUC.Dock = DockStyle.Fill;

            // Add the Seller_Board UserControl to kryptonPanel2
            kryptonPanel2.Controls.Add(sellerBoardUC);

            // Bring the panel to the front (if necessary)
            kryptonPanel2.BringToFront();
        }

        public string GetLoggedInSellerID()
        {
            return SessionManager.SellerID; // Retrieves SellerID from session storage
        }


        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Create an instance of the Sell_Medicine UserControl
            Sell_Medicine sellMedicineUC = new Sell_Medicine();

            // Clear any previous controls in the panel (optional, if needed)
            kryptonPanel2.Controls.Clear();

            // Optionally, set the UserControl to fill the panel or form
            sellMedicineUC.Dock = DockStyle.Fill;

            // Add the Sell_Medicine UserControl to the panel
            kryptonPanel2.Controls.Add(sellMedicineUC);

            // Bring the panel to the front (if necessary)
            kryptonPanel2.BringToFront();
        }

        private void kryptonPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            // Show confirmation before logging out
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Open the Login form first
                Login loginForm = new Login();
                loginForm.Show();

                // Close only the current form (which hides all other forms too)
                this.Close();
            }
        }

        private void Seller_Dashboard_Load(object sender, EventArgs e)
        {

        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            // Create an instance of the Sell_Medicine UserControl
            Seller_Board sellDashBoardUC = new Seller_Board();

            // Clear any previous controls in the panel (optional, if needed)
            kryptonPanel2.Controls.Clear();

            // Optionally, set the UserControl to fill the panel or form
            sellDashBoardUC.Dock = DockStyle.Fill;

            // Add the Sell_Medicine UserControl to the panel
            kryptonPanel2.Controls.Add(sellDashBoardUC);

            // Bring the panel to the front (if necessary)
            kryptonPanel2.BringToFront();
        }

        private void Customer_Click(object sender, EventArgs e)
        {
            // Create an instance of the Sell_Medicine UserControl
            Seller_Customer sellCustomerUC = new Seller_Customer();

            // Clear any previous controls in the panel (optional, if needed)
            kryptonPanel2.Controls.Clear();

            // Optionally, set the UserControl to fill the panel or form
            sellCustomerUC.Dock = DockStyle.Fill;

            // Add the Sell_Medicine UserControl to the panel
            kryptonPanel2.Controls.Add(sellCustomerUC);

            // Bring the panel to the front (if necessary)
            kryptonPanel2.BringToFront();
        }
    }
}
