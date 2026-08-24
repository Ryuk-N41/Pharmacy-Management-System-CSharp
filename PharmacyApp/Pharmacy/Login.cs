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
using FirstForm.UserControls;

namespace Pharmacy
{
    public partial class Login : Form
    {
        SqlConnection con;
        public void dbcon()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
        }
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        /*private void button1_Click(object sender, EventArgs e)
        {
            // Create an instance of the Admin_Dashboard form
            Admin_Dashboard adminDashboardForm = new Admin_Dashboard();

            // Show the Admin_Dashboard form
            adminDashboardForm.Show();

            // Optionally, hide the current form if you want to keep it from being visible
            this.Hide();
        }*/
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim(); // Get username from textBox1
            string password = textBox2.Text.Trim(); // Get password from textBox2

            // Validate input
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            // Establish database connection
            dbcon();

            // Query to check if the username and password exist in the database (with case-sensitive password check)
            SqlCommand sq1 = new SqlCommand("SELECT CATEGORY FROM TableSS WHERE USERNAME=@USERNAME AND PASSWORD=@PASSWORD COLLATE SQL_Latin1_General_CP1_CS_AS", con);
            sq1.Parameters.AddWithValue("@USERNAME", username);
            sq1.Parameters.AddWithValue("@PASSWORD", password);

            try
            {
                // Execute the query and get the result
                object result = sq1.ExecuteScalar();

                if (result != null) // If a match is found
                {
                    string category = result.ToString(); // Get the CATEGORY value

                    if (category == "Admin") // Check if the user is an admin
                    {
                        
                        Admin_Dashboard adminDashboard = new Admin_Dashboard(); // Open Admin Dashboard
                        adminDashboard.Show();
                        this.Hide(); // 
                    }
                    else if (category == "Pharmacist") // Check if the user is pharmacist
                    {
                        

                        // Create instance of Pharmacist form
                        Pharmacist pharma = new Pharmacist();

                        SqlCommand fetchUserDataCmd = new SqlCommand("SELECT Username, Name, ID, Mobile, DOB, Email FROM TableSS WHERE USERNAME = @USERNAME", con);
                        fetchUserDataCmd.Parameters.AddWithValue("@USERNAME", username);
                        SqlDataReader reader = fetchUserDataCmd.ExecuteReader();

                        if (reader.Read()) // If user data is found
                        {

                            SessionManager.PharmaUserName = reader["Username"].ToString();
                            // Pass the data to the Pharmacist form
                            pharma.UserName = reader["Name"].ToString();
                            pharma.UserID = reader["ID"].ToString();
                            pharma.UserMobile = reader["Mobile"].ToString();
                            pharma.UserDOB = Convert.ToDateTime(reader["DOB"]).ToString("yyyy-MM-dd"); // Format DOB
                            pharma.UserEmail = reader["Email"].ToString();

                            reader.Close(); // Close reader after use

                            // Create and configure the UC_Home user control
                            UC_Home ucHome = new UC_Home();
                            ucHome.UserName = pharma.UserName;
                            ucHome.UserID = pharma.UserID;
                            ucHome.UserMobile = pharma.UserMobile;
                            ucHome.UserDOB = pharma.UserDOB;
                            ucHome.UserEmail = pharma.UserEmail;

                            // Pass the UC_Home instance to the Pharmacist form
                            pharma.HomeControl = ucHome;

                            // Show the Pharmacist form
                            pharma.Show();
                            Application.DoEvents();  // Force the form to be fully loaded and rendered

                            // Load UC_Home into panel3 of the Pharmacist form
                            pharma.LoadHomeControl(ucHome);

                            ucHome.LoadUserData();

                            // Optionally hide the current form (login form)
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Error loading user data.");
                        }
                    }
                    else if (category == "Seller") // Check if the user is a seller
                    {
                        // Fetch Seller ID and Name from TableSS
                        SqlCommand fetchSellerCmd = new SqlCommand("SELECT ID, Name FROM TableSS WHERE USERNAME = @USERNAME", con);
                        fetchSellerCmd.Parameters.AddWithValue("@USERNAME", username);

                        SqlDataReader reader = fetchSellerCmd.ExecuteReader();

                        if (reader.Read()) // If seller exists
                        {
                            SessionManager.SellerID = reader["ID"].ToString();   // Store SellerID
                            SessionManager.Username = username;                 // Store Username
                            SessionManager.Name = reader["Name"].ToString();    // Store Seller's Full Name

                            reader.Close(); // Close the reader before opening the next form

                            
                            Seller_Dashboard seller = new Seller_Dashboard();
                            seller.Show();
                            this.Hide();
                        }
                        else
                        {
                            reader.Close();
                            MessageBox.Show("Error retrieving Seller information.");
                        }
                    }

                }
                else // If no match is found
                {
                    MessageBox.Show("Invalid username or password.");
                }
            }
            catch (Exception ex) // Handle exceptions
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally // Close the database connection
            {
                con.Close();
            }
        }



        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ForgetPass forgetPassForm = new ForgetPass();
            forgetPassForm.ShowDialog(); // Open ForgetPass as a modal dialog
        }

        // Toggle password visibility when clicking PictureBox
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (textBox2.PasswordChar == '●') // If the password is hidden
            {
                textBox2.PasswordChar = '\0';  // Show the password (no masking character)
                pictureBox3.Image = Properties.Resources.eye_open; // Change the PictureBox image to "eye open"
            }
            else // If the password is visible
            {
                textBox2.PasswordChar = '●';  // Hide the password again
                pictureBox3.Image = Properties.Resources.eye_closed; // Change the PictureBox image to "eye closed"
            }
        }

    }
}