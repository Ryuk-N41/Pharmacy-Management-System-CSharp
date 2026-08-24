using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Pharmacy
{
    public partial class Seller_Board : UserControl
    {
        public Seller_Board()
        {
            InitializeComponent();
            LoadSellerCommission();
            LoadSellerSalesAmount();
        }

        private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void Seller_Board_Load(object sender, EventArgs e)
        {
            LoadSellerInvoices();
            
           
        }

        private void LoadSellerInvoices()
        {
            string loggedInSellerID = SessionManager.SellerID; // Get the current logged-in Seller ID

            if (string.IsNullOrEmpty(loggedInSellerID))
            {
                MessageBox.Show("Error: Seller ID not found.");
                return;
            }

            // Define the SQL query to fetch invoice data for the logged-in seller
            string query = "SELECT InvoiceNumber, Date, C_Number,Seller, TotalPrice FROM Invoice WHERE Seller = @SellerID";

            // Manually create a new connection for this function
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SellerID", loggedInSellerID);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Bind data to DataGridView
                        kryptonDataGridView1.DataSource = dt;
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }


        private void LoadSellerSalesAmount()
        {
            string sellerID = SessionManager.SellerID; // Get the logged-in seller's ID

            if (string.IsNullOrEmpty(sellerID))
            {
                MessageBox.Show("Error: Seller ID not found.");
                return;
            }

            // SQL query to sum the TotalPrice where Seller column matches sellerID
            string query = "SELECT SUM(TotalPrice) FROM Invoice WHERE Seller = @SellerID";

            // Manually create a new connection for this function
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@SellerID", sellerID);

                    object result = cmd.ExecuteScalar();

                    if (result != DBNull.Value && result != null)
                    {
                        kryptonTextBox1.Text = ($"৳{result:F2}"); // Display total sales amount
                    }
                    else
                    {
                        kryptonTextBox1.Text = "0"; // If no sales found, display 0
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error fetching sales amount: " + ex.Message);
                }
            }
        }

        private void LoadSellerCommission()
        {
            // Get logged-in seller ID
            string sellerID = SessionManager.SellerID;
            if (string.IsNullOrEmpty(sellerID))
            {
                MessageBox.Show("Error: No seller is currently logged in.");
                return;
            }

            // Database connection string (if not using DatabaseConnection class)
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30";

            string query = "SELECT Commission FROM Seller WHERE SellerID = @SellerID";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SellerID", sellerID);
                        object result = cmd.ExecuteScalar(); // Fetch commission value

                        if (result != null)
                        {
                            kryptonTextBox2.Text = ($"৳{result:F2}"); // Display in text box
                        }
                        else
                        {
                            kryptonTextBox2.Text = "0"; // Default value if no commission is found
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving commission: " + ex.Message);
                }
            }

        }

        private string GetLoggedInSellID()
        {
            return SessionManager.SellerID; // Ensure SessionManager is properly storing SellerID
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            string loggedInSellerID = GetLoggedInSellID(); // Fetch the logged-in SellerID
            if (string.IsNullOrEmpty(loggedInSellerID))
            {
                MessageBox.Show("No seller is logged in!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Pass the SellerID to UpdatePassSeller form
            UpdatePassSeller updatePasswordForm = new UpdatePassSeller();
            updatePasswordForm.ShowDialog();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
        

        private void chart2_Click(object sender, EventArgs e)
        {

        }

        


    }
}
