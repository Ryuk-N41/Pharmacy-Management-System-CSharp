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

namespace Pharmacy.usercontrolspharmacist
{
    public partial class UC_ViewMed : UserControl
    {
        public UC_ViewMed()
        {
            InitializeComponent();
        }

        private void UC_ViewMed_Load(object sender, EventArgs e)
        {

        }

        public void LoadDataMed()
        {
            SqlConnection con = DatabaseConnection.GetConnection();
            DatabaseConnection.OpenConnection();

            // Use SELECT * to get all columns from TABLESS
            SqlCommand sqlCommand = new SqlCommand("SELECT * FROM MEDICINE", con);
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
                medDataGrid.DataSource = dataTable;  // Ensure DataGridView is bound to the data
                medDataGrid.Refresh();  // Refresh the DataGridView to reflect data
            }

            con.Close();
        }
    }
}
