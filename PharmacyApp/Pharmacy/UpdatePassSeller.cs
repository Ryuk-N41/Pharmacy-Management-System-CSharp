using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Pharmacy
{
    public partial class UpdatePassSeller : Form
    {
        public UpdatePassSeller()
        {
            InitializeComponent();
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            string currentPassword = kryptonTextBox1.Text;
            string newPassword = kryptonTextBox2.Text;



            if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
            {
                MessageBox.Show("Both fields are required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!IsValidPassword(newPassword))
            {
                MessageBox.Show("New password must have at least 8 characters, including uppercase, lowercase, number, and symbol.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Manually define the connection string
            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30";

            // Create a new SqlConnection with the connection string
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    // Open the connection
                    con.Open();

                    // Query to check if the current password matches
                    string query = "SELECT Password FROM TableSS WHERE ID = @SellerID"; // Use SellerID to identify the user
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@SellerID", SessionManager.SellerID); // Using SellerID to fetch the password
                        string dbPassword = cmd.ExecuteScalar()?.ToString();

                        if (dbPassword == null || dbPassword != currentPassword)
                        {
                            MessageBox.Show("Current password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // If the current password is correct, update the password
                        string updateQuery = "UPDATE TableSS SET Password = @NewPassword WHERE ID = @SellerID"; // Use SellerID for updating
                        using (SqlCommand updateCmd = new SqlCommand(updateQuery, con))
                        {
                            updateCmd.Parameters.AddWithValue("@NewPassword", newPassword);
                            updateCmd.Parameters.AddWithValue("@SellerID", SessionManager.SellerID); // Use SellerID for updating

                            int rowsAffected = updateCmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Password updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Close(); // Close form after success
                            }
                            else
                            {
                                MessageBox.Show("Error updating password. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error connecting to the database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool IsValidPassword(string password)
        {
            // Regex to check if password has at least 8 characters, one uppercase, one lowercase, one number, and one special character
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$";
            return Regex.IsMatch(password, pattern);
        }

        private void UpdatePassSeller_Load(object sender, EventArgs e)
        {
            // Optional: Additional code for form load if needed
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {
            string password = kryptonTextBox2.Text;
            // Define the regex pattern to validate the password
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w\d\s]).{8,}$"; // Checks for at least 8 characters, 1 uppercase, 1 lowercase, 1 special character

            // Use Regex to validate the password
            bool isValid = Regex.IsMatch(password, pattern);

            // Update the label based on password strength
            string strengthMessage = "Weak";

            if (isValid)
            {
                strengthMessage = "Strong";
            }
            else if (password.Length >= 8)
            {
                strengthMessage = "Medium";
            }

            // Display the password strength in the label
            label3.Text = $"Password Strength: {strengthMessage}";

            // Update label color based on strength
            if (strengthMessage == "Strong")
            {
                label3.ForeColor = Color.Green;
            }
            else if (strengthMessage == "Medium")
            {
                label3.ForeColor = Color.Orange;
            }
            else
            {
                label3.ForeColor = Color.Red;
            }
        }
    }
}