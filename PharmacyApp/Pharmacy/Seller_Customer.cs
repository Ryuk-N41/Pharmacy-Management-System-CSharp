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
    public partial class Seller_Customer : UserControl
    {
        public Seller_Customer()
        {
            InitializeComponent();
            LoadSalesReport();
        }

        private void Seller_Customer_Load(object sender, EventArgs e)
        {
            LoadCustomerData();
        }

        private void LoadCustomerData()
        {
            try
            {
                // Create a new connection using your connection string
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30");

                // Open the connection
                con.Open();

                // Query to select all columns from the Customer table
                string query = "SELECT * FROM Customer";

                // Create a DataAdapter to retrieve the data
                SqlDataAdapter dataAdapter = new SqlDataAdapter(query, con);

                // Create a DataTable to hold the data
                DataTable dataTable = new DataTable();

                // Fill the DataTable with the data from the database
                dataAdapter.Fill(dataTable);

                // Set the DataSource of the KryptonDataGridView to the DataTable
                kryptonDataGridView1.DataSource = dataTable;

                // Close the connection
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer data: " + ex.Message);
            }
        }


        private void LoadSalesReport()
        {
            try
            {
                // Open a connection to the database
                SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30");
                con.Open();

                // Query to get overall sales (Example: Sales by Product)
                string query = "SELECT Medicine_Name, SUM(Total_Price) AS TotalSales FROM InvoiceDetails GROUP BY Medicine_Name";
                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader reader = cmd.ExecuteReader();

                // Clear previous data from the chart
                chart1.Series.Clear();

                // Add a new series to the chart
                Series series = chart1.Series.Add("Sales Report");
                series.ChartType = SeriesChartType.Column; // Use column chart for sales data
                series.XValueMember = "Medicine_Name"; // X-axis will be Medicine Name
                series.YValueMembers = "TotalSales"; // Y-axis will be Total Sales

                // Create a DataTable to store the query result
                DataTable dataTable = new DataTable();
                dataTable.Load(reader);

                // Bind the DataTable to the chart
                chart1.DataSource = dataTable;

                // Refresh the chart to display data
                chart1.DataBind();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales report: " + ex.Message);
            }
        }
    }
}
