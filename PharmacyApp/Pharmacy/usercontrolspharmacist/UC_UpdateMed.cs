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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pharmacy.usercontrolspharmacist
{
    public partial class UC_UpdateMed : UserControl
    {
        public UC_UpdateMed()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            // Validate if fields are filled
            if (string.IsNullOrEmpty(txtMedIDSearch.Text) || string.IsNullOrEmpty(txtBtnMedName.Text) ||
                string.IsNullOrEmpty(kryptonTextBox4.Text) || string.IsNullOrEmpty(kryptonTextBox2.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            // Validate if ID and Price are valid
            if (!int.TryParse(txtMedIDSearch.Text, out int medID))
            {
                MessageBox.Show("Invalid Medicine ID. Please enter a numeric value.");
                return;
            }

            if (!float.TryParse(kryptonTextBox4.Text, out float price))
            {
                MessageBox.Show("Invalid Price. Please enter a numeric value.");
                return;
            }

            if (!int.TryParse(kryptonTextBox2.Text, out int quantity))
            {
                MessageBox.Show("Invalid Quantity. Please enter a numeric value.");
                return;
            }

            // Initialize extraQuantity as 0 (default value) if it's empty
            int extraQuantity = 0;
            if (!string.IsNullOrEmpty(kryptonTextBox3.Text) && !int.TryParse(kryptonTextBox3.Text, out extraQuantity))
            {
                MessageBox.Show("Invalid Extra Quantity. Please enter a numeric value.");
                return;
            }

            // If extra quantity is provided, add it to the current quantity
            quantity += extraQuantity;

            // Prepare the SQL update command (only updating Price, Mfg_Date, Exp_Date, and Quantity)
            DateTime mfgDate = kryptonDateTimePicker1.Value; // Get manufacturing date
            DateTime expiryDate = kryptonDateTimePicker2.Value; // Get expiry date

            try
            {
                // Get the database connection
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection(); // Open the connection if it's closed

                // Create the update SQL command (do not update Name, Category, or Quantity directly)
                SqlCommand sqUpdate = new SqlCommand("UPDATE Medicine SET Price = @Price, Mfg_Date = @MfgDate, Exp_Date = @ExpDate, Quantity = @Quantity WHERE ID = @ID", con);

                // Add the parameters to the SQL command
                sqUpdate.Parameters.AddWithValue("@ID", medID);
                sqUpdate.Parameters.AddWithValue("@Price", price);
                sqUpdate.Parameters.AddWithValue("@MfgDate", mfgDate);
                sqUpdate.Parameters.AddWithValue("@ExpDate", expiryDate);
                sqUpdate.Parameters.AddWithValue("@Quantity", quantity);

                // Execute the update command
                sqUpdate.ExecuteNonQuery();
                MessageBox.Show("Medicine updated successfully.");
                // Clear only the relevant textboxes after deletion
                txtMedIDSearch.Clear();  // ID field
                txtBtnMedName.Clear();  // Name field
                kryptonTextBox1.Clear();  // Gender field
                kryptonDateTimePicker1.Value = DateTime.Now; // Reset DOB field
                kryptonDateTimePicker2.Value = DateTime.Now; // Reset DOB field
                kryptonTextBox4.Clear();  // Mobile field
                kryptonTextBox2.Clear();  // Email field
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


        private void txtMedIDSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Validate if txtMedIDSearch (Medicine ID) is not empty
            if (string.IsNullOrEmpty(txtMedIDSearch.Text))
            {
                MessageBox.Show("Please enter a Medicine ID to search.");
                return;
            }

            // Validate if the ID is numeric
            if (!int.TryParse(txtMedIDSearch.Text, out int medID))
            {
                MessageBox.Show("Invalid Medicine ID. Please enter a numeric value.");
                return;
            }

            try
            {
                // Get the database connection
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection(); // Open the connection if it's closed

                // SQL query to select the medicine by ID
                SqlCommand cmd = new SqlCommand("SELECT * FROM Medicine WHERE ID = @ID", con);
                cmd.Parameters.AddWithValue("@ID", medID);

                // Execute the query
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read()) // If data exists
                {
                    // Populate fields with retrieved data
                    txtBtnMedName.Text = reader["Name"].ToString();
                    kryptonTextBox1.Text = reader["Category"].ToString();
                    kryptonTextBox4.Text = reader["Price"].ToString();
                    kryptonDateTimePicker1.Value = Convert.ToDateTime(reader["Mfg_Date"]);
                    kryptonDateTimePicker2.Value = Convert.ToDateTime(reader["Exp_Date"]);
                    kryptonTextBox2.Text = reader["Quantity"].ToString();
                }
                else
                {
                    MessageBox.Show("Medicine not found.");
                }

                reader.Close(); // Close the reader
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

        private void txtBtnMedName_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonDateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void kryptonDateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

       

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Validate if textBox3 (User ID) is not empty
            if (string.IsNullOrEmpty(txtMedIDSearch.Text))
            {
                MessageBox.Show("Please enter a User ID to delete.");
                return;
            }

            // Validate if the ID is a numeric value
            if (!int.TryParse(txtMedIDSearch.Text, out int medId))
            {
                MessageBox.Show("Invalid User ID. Please enter a numeric value.");
                return;
            }

            try
            {
                // Get the database connection
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // SQL command to delete the row with the given ID
                SqlCommand cmd = new SqlCommand("DELETE FROM Medicine WHERE Id = @Id", con);
                cmd.Parameters.AddWithValue("@Id", medId);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("User deleted successfully.");

                    // Clear only the relevant textboxes after deletion
                    txtMedIDSearch.Clear();  // ID field
                    txtBtnMedName.Clear();  // Name field
                    kryptonTextBox1.Clear();  // Gender field
                    kryptonDateTimePicker1.Value = DateTime.Now; // Reset DOB field
                    kryptonDateTimePicker2.Value = DateTime.Now; // Reset DOB field
                    kryptonTextBox4.Clear();  // Mobile field
                    kryptonTextBox2.Clear();  // Email field
                    
                }
                else
                {
                    MessageBox.Show("User not found.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }
    }
}
