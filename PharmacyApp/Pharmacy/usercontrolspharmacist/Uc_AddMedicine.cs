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
    public partial class Uc_AddMedicine : UserControl
    {
        public Uc_AddMedicine()
        {
            InitializeComponent();
        }

        private void kryptonLabel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonLabel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void kryptonComboBox1_SelectedIndexChanged(object sender, EventArgs e)
         {

        }

        private void txtMedName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddU_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Validate that all fields are filled
            if (string.IsNullOrEmpty(txtMedName.Text) || string.IsNullOrEmpty(txtMFG.Text) ||
                string.IsNullOrEmpty(txtAddU.Text) || string.IsNullOrEmpty(txtMedID.Text) ||
                string.IsNullOrEmpty(txtAddQ.Text) || comboMedCat.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            // Validate that ID and Quantity are integers
            if (!int.TryParse(txtMedID.Text, out int medID))
            {
                MessageBox.Show("Invalid ID. Please enter a numeric value.");
                return;
            }

            if (!int.TryParse(txtAddQ.Text, out int quantity))
            {
                MessageBox.Show("Invalid Quantity. Please enter a numeric value.");
                return;
            }

            // Validate that Price is a float
            if (!float.TryParse(txtAddU.Text, out float price))
            {
                MessageBox.Show("Invalid Price. Please enter a numeric value.");
                return;
            }

            // Validate that expiry date is not earlier than manufacturing date
            if (dateExpiry.Value < dateMFG.Value)
            {
                MessageBox.Show("Expiry date cannot be earlier than manufacturing date.");
                return;
            }

            // Prepare the SQL insert command
            string category = comboMedCat.SelectedItem.ToString(); // Get selected category
            DateTime mfgDate = dateMFG.Value; // Get manufacturing date
            DateTime expiryDate = dateExpiry.Value; // Get expiry date

            // Get the database connection
            SqlConnection con = DatabaseConnection.GetConnection();
            DatabaseConnection.OpenConnection(); // Open the connection if it's closed

            SqlCommand checkDuplicateCmd = new SqlCommand("SELECT COUNT(*) FROM Medicine WHERE ID = @ID", con);
            checkDuplicateCmd.Parameters.AddWithValue("@ID", medID);

            int existingMedicineCount = (int)checkDuplicateCmd.ExecuteScalar();

            if (existingMedicineCount > 0)
            {
                MessageBox.Show("Medicine ID already exists. Please enter a unique ID.");
                DatabaseConnection.CloseConnection(); // Close the connection
                return;
            }

            // Create the insert SQL command
            SqlCommand sqInsert = new SqlCommand("INSERT INTO Medicine (ID, Name, Manufacturer, Category, Price, Mfg_Date, Exp_Date, Quantity) " +
                                                "VALUES (@ID, @Name, @Manufacturer, @Category, @Price, @MfgDate, @ExpDate, @Quantity)", con);

            // Add the parameters to the SQL command
            sqInsert.Parameters.AddWithValue("@ID", medID);
            sqInsert.Parameters.AddWithValue("@Name", txtMedName.Text);
            sqInsert.Parameters.AddWithValue("@Manufacturer", txtMFG.Text);
            sqInsert.Parameters.AddWithValue("@Category", category);
            sqInsert.Parameters.AddWithValue("@Price", price);
            sqInsert.Parameters.AddWithValue("@MfgDate", mfgDate);
            sqInsert.Parameters.AddWithValue("@ExpDate", expiryDate);
            sqInsert.Parameters.AddWithValue("@Quantity", quantity);

            try
            {
                // Execute the insert command
                sqInsert.ExecuteNonQuery();
                MessageBox.Show("Medicine added successfully.");
                txtMedName.Clear();
                txtMFG.Clear();
                txtAddU.Clear();
                txtMedID.Clear();
                txtAddQ.Clear();
                comboMedCat.SelectedIndex = -1; // Deselect any selected item in combo box
                dateMFG.Value = DateTime.Now; // Reset manufacturing date to default value
                dateExpiry.Value = DateTime.Now; // Reset expiry date to default value
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message); // Handle any SQL errors
            }
            finally
            {
                DatabaseConnection.CloseConnection(); // Close the database connection
            }
        }


        private void txtMFG_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboMedCat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dateMFG_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dateExpiry_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtMedID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddQ_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {

        }
    }
}
