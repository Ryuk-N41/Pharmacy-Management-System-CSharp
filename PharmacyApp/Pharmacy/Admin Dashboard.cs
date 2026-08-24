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
using FirstForm;

namespace Pharmacy
{
    public partial class Admin_Dashboard : Form
    {
        public Admin_Dashboard()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Create an instance of the Pharmacist form
            Pharmacist pharmacistForm = new Pharmacist();

            // Show the Pharmacist form
            pharmacistForm.Show();

            // Optionally, hide the current form if you don't want to keep it visible
            this.Hide();
        }

        /*private void LoadAdminCount()
        {
            int adminCount = 0;

            // Use a new SqlConnection directly in a using block for automatic disposal
            using (SqlConnection con = DatabaseConnection.GetConnection())
            {
                try
                {
                    con.Open(); // Open the connection directly here

                    // Query to count admins based on category
                    string query = "SELECT COUNT(*) FROM TableSS WHERE Category = 'Admin'";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        adminCount = (int)cmd.ExecuteScalar();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database connection error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                // No need for 'finally' to close connection, as it's automatically managed
            }

            // Display the admin count in kryptonTextBox1
            kryptonTextBox1.Text = adminCount.ToString();
        }*/




        private void Admin_Dashboard_Load(object sender, EventArgs e)
        {

          
        }

        private void panel2Admin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Bring panel2Admin to the front
            panel2Admin.BringToFront();

            // Clear previous controls to avoid duplicates
            panel2Admin.Controls.Clear();

            // Create an instance of Add_User UserControl
            Add_User addUserUC = new Add_User();

            // Set Dock to Fill (Optional: Makes it adjust to panel size)
            addUserUC.Dock = DockStyle.Fill;

            // Add Add_User UserControl to panel2Admin
            panel2Admin.Controls.Add(addUserUC);

            // Bring Add_User to the front within the panel
            addUserUC.BringToFront();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Create an instance of ViewUser UC
            ViewUser viewUserUC = new ViewUser();

            // Call LoadUserData to load data into the DataGridView
            viewUserUC.LoadData();
            viewUserUC.LoadData2();
            viewUserUC.LoadData3();

            // Clear any previous controls in the panel
            panel2Admin.Controls.Clear();

            // Add the ViewUser UC to the panel
            panel2Admin.Controls.Add(viewUserUC);

            // Bring the panel to front if necessary
            panel2Admin.BringToFront();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Create an instance of Profile UC
            Profile profileUC = new Profile();

            // Clear any previous controls in the panel
            panel2Admin.Controls.Clear();

            // Add the Profile UC to the panel
            panel2Admin.Controls.Add(profileUC);

            // Set the UC to dock inside the panel (optional, but useful)
            profileUC.Dock = DockStyle.Fill;

            // Bring the panel to the front if necessary
            panel2Admin.BringToFront();
        }

        private void button5_Click(object sender, EventArgs e)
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Create an instance of the Seller_Dashboard form
            Seller_Dashboard sellerDashboardForm = new Seller_Dashboard();

            // Show the Seller_Dashboard form
            sellerDashboardForm.Show();

            // Close the current form
            this.Close();
        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Clear all controls inside panel2Admin (including user controls)
            panel2Admin.Controls.Clear();


            

            // Create a new instance of the Admin_Dashboard form
            Admin_Dashboard newForm = new Admin_Dashboard();

            // Show the new instance of the Admin_Dashboard form
            newForm.Show();

            // Optionally hide the current instance of the form if you want to close it
            this.Hide();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
