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

namespace Pharmacy
{
    public partial class Seller_AddCustomer : Form
    {
        public Seller_AddCustomer()
        {
            InitializeComponent();
        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            try
            {
                // Get values from textboxes
                string phoneNumber = kryptonTextBox1.Text.Trim();
                string customerName = kryptonTextBox2.Text.Trim();

                // Validate phone number pattern (starts with 013-019 and must be 11 digits)
                if (!Regex.IsMatch(phoneNumber, @"^(013|014|015|016|017|018|019)\d{8}$"))
                {
                    MessageBox.Show("Invalid phone number! It must start with 013-019 and be exactly 11 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate name input
                if (string.IsNullOrEmpty(customerName))
                {
                    MessageBox.Show("Please enter the customer name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if the phone number already exists
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                string checkQuery = "SELECT COUNT(*) FROM Customer WHERE Number = @Number";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@Number", phoneNumber);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                {
                    MessageBox.Show("This phone number is already registered.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insert into database
                string insertQuery = "INSERT INTO Customer (Number, Name) VALUES (@Number, @Name)";
                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@Number", phoneNumber);
                cmd.Parameters.AddWithValue("@Name", customerName);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear input fields
                kryptonTextBox1.Clear();
                kryptonTextBox2.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }

    }
}
