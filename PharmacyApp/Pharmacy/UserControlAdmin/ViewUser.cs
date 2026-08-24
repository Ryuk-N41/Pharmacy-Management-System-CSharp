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

namespace Pharmacy
{
    public partial class ViewUser : UserControl
    {
        public ViewUser()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void LoadData()
        {
            SqlConnection con = DatabaseConnection.GetConnection();
            DatabaseConnection.OpenConnection();

            // Use SELECT * to get all columns from TABLESS
            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TABLESS where Category='Admin'", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();

            // Fill the DataTable with the data
            dataAdapter.Fill(dataTable);

            if (dataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data found.");
            }
            else
            {
                kryptonDataGridView2.DataSource = dataTable;  // Ensure DataGridView is bound to the data
                kryptonDataGridView2.Refresh();  // Refresh the DataGridView to reflect data
            }

            con.Close();
        }

        public void LoadData2()
        {
            SqlConnection con = DatabaseConnection.GetConnection();
            DatabaseConnection.OpenConnection();

            // Use SELECT * to get all columns from TABLESS
            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TABLESS where Category='Pharmacist'", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();

            // Fill the DataTable with the data
            dataAdapter.Fill(dataTable);

            if (dataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data found.");
            }
            else
            {
                kryptonDataGridView1.DataSource = dataTable;  // Ensure DataGridView is bound to the data
                kryptonDataGridView1.Refresh();  // Refresh the DataGridView to reflect data
            }

            con.Close();
        }

        public void LoadData3()
        {
            SqlConnection con = DatabaseConnection.GetConnection();
            DatabaseConnection.OpenConnection();

            // Use SELECT * to get all columns from TABLESS
            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM TABLESS where Category='Seller'", con);
            SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();

            // Fill the DataTable with the data
            dataAdapter.Fill(dataTable);

            if (dataTable.Rows.Count == 0)
            {
                MessageBox.Show("No data found.");
            }
            else
            {
                kryptonDataGridView3.DataSource = dataTable;  // Ensure DataGridView is bound to the data
                kryptonDataGridView3.Refresh();  // Refresh the DataGridView to reflect data
            }

            con.Close();
        }
        private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void kryptonDataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ViewUser_Load(object sender, EventArgs e)
        {

        }

        private void kryptonDataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
