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
    public partial class Profile : UserControl
    {
        public Profile()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Validate if textBox3 (User ID) is not empty
            if (string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please enter a User ID to search.");
                return;
            }

            // Validate if the ID is a numeric value
            if (!int.TryParse(textBox3.Text, out int userId))
            {
                MessageBox.Show("Invalid User ID. Please enter a numeric value.");
                return;
            }

            try
            {
                // Get the database connection
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection(); // Open the connection if it's closed

                // SQL query to select the user based on ID
                SqlCommand cmd = new SqlCommand("SELECT * FROM TABLESS WHERE Id = @Id", con);
                cmd.Parameters.AddWithValue("@Id", userId);

                // Execute the query
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read()) // If data exists
                {
                    textBox7.Text = reader["Name"].ToString(); // Show Name in textBox7
                    comboBox1.Text = reader["Category"].ToString(); // FIXED: Show Category in comboBox1
                    textBox4.Text = reader["Gender"].ToString(); // Show Gender in textBox4
                    dateTimePicker1.Value = Convert.ToDateTime(reader["Dob"]); // Show Date of Birth
                    textBox1.Text = reader["Mobile"].ToString(); // Show Mobile in textBox1
                    textBox2.Text = reader["Email"].ToString(); // Show Email in textBox2
                }
                else
                {
                    MessageBox.Show("User not found.");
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




        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate if User ID is provided
            if (string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("User ID is required.");
                return;
            }

            // Validate if User ID is numeric
            if (!int.TryParse(textBox3.Text, out int userId))
            {
                MessageBox.Show("Invalid User ID. Please enter a numeric value.");
                return;
            }

            try
            {
                // Get database connection
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // Get updated values
                string categoryOption = comboBox1.Text; // Category
                string userName = textBox7.Text; // Name
                string email = textBox2.Text; // Email
                string mobile = textBox1.Text; // Mobile

                // SQL Update Query (ID, Gender, and DOB will NOT be updated)
                SqlCommand cmd = new SqlCommand(@"UPDATE TABLESS 
                                          SET Category = @Category, 
                                              Name = @Name, 
                                              Email = @Email, 
                                              Mobile = @Mobile 
                                          WHERE Id = @Id", con);

                // Add parameters
                cmd.Parameters.AddWithValue("@Id", userId);
                cmd.Parameters.AddWithValue("@Category", categoryOption);
                cmd.Parameters.AddWithValue("@Name", userName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Mobile", mobile);

                // Execute update
                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("User information updated successfully.");
                }
                else
                {
                    MessageBox.Show("Update failed. User not found.");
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

        private void button3_Click(object sender, EventArgs e)
        {
            // Validate if textBox3 (User ID) is not empty
            if (string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please enter a User ID to delete.");
                return;
            }

            // Validate if the ID is a numeric value
            if (!int.TryParse(textBox3.Text, out int userId))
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
                SqlCommand cmd = new SqlCommand("DELETE FROM TABLESS WHERE Id = @Id", con);
                cmd.Parameters.AddWithValue("@Id", userId);

                int rowsAffected = cmd.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("User deleted successfully.");

                    // Clear only the relevant textboxes after deletion
                    textBox3.Clear();  // ID field
                    textBox7.Clear();  // Name field
                    textBox4.Clear();  // Gender field
                    dateTimePicker1.Value = DateTime.Now; // Reset DOB field
                    textBox1.Clear();  // Mobile field
                    textBox2.Clear();  // Email field
                    comboBox1.SelectedIndex = -1;  // Clear the ComboBox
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

        private void Profile_Load(object sender, EventArgs e)
        {

        }
    }
}
