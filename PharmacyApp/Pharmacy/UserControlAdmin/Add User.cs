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
    public partial class Add_User : UserControl
    {

        SqlConnection con;
        public void dbcon()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30");
            con.Open();
        }
        public Add_User()
        {
            InitializeComponent();
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            string email = textBox4.Text;

            // Define the regex pattern for email format validation
            string mailpattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            // Validate if the email matches the pattern
            if (Regex.IsMatch(email, mailpattern))
            {
                // Extract the domain part of the email (after '@')
                string domain = email.Split('@')[1].ToLower();

                // Check if the domain is in the list of supported domains
                if (domain == "gmail.com" || domain == "yahoo.com" || domain == "outlook.com")
                {
                    labelEmailValidation.Text = "Valid email.";
                    labelEmailValidation.ForeColor = Color.Green;
                }
                else
                {
                    labelEmailValidation.Text = "Only gmail.com, yahoo.com, and outlook.com are supported.";
                    labelEmailValidation.ForeColor = Color.Red;
                }
            }
            else
            {
                labelEmailValidation.Text = "Invalid email format.";
                labelEmailValidation.ForeColor = Color.Red;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string password = textBox1.Text;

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
            lblPassStrength.Text = $"Password Strength: {strengthMessage}";

            // Update label color based on strength
            if (strengthMessage == "Strong")
            {
                lblPassStrength.ForeColor = Color.Green;
            }
            else if (strengthMessage == "Medium")
            {
                lblPassStrength.ForeColor = Color.Orange;
            }
            else
            {
                lblPassStrength.ForeColor = Color.Red;
            }
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            string mobile = textBox6.Text;

            // Define the regex pattern for mobile number validation
            string mobilepattern = @"^01[3-9][0-9]{8}$";  // Mobile number contains 11 digits

            // Validate if the mobile number matches the pattern
            if (Regex.IsMatch(mobile, mobilepattern))
            {
                labelMobileValidation.Text = "Valid mobile number.";
                labelMobileValidation.ForeColor = Color.Green;
            }
            else
            {
                labelMobileValidation.Text = "Mobile number must be 11 digits long.";
                labelMobileValidation.ForeColor = Color.Red;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }


        private void button1_Click(object sender, EventArgs e)
        {
            dbcon(); // Call dbcon() to initialize and open the connection

            // Get all input values
            string userId = textBox2.Text;  // ID field
            string categoryOption = comboBox1.SelectedItem?.ToString(); // Category (from ComboBox)
            string userName = textBox3.Text; // Username
            string password = textBox1.Text; // Password
            string email = textBox4.Text; // Email
            string mobile = textBox6.Text; // Mobile number
            DateTime dob = dateTimePicker1.Value; // Date of Birth

            string mobilePattern = @"^01[3-9][0-9]{8}$";

            if (!Regex.IsMatch(mobile, mobilePattern))
            {
                MessageBox.Show("Invalid mobile number. It must start with 013, 014, 015, 016, 017, 018, or 019 and be 11 digits long.");
                return;
            }

            // Define the regex pattern for password validation
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\w\d\s]).{8,}$"; // Ensures uppercase, lowercase, number, special character, and at least 8 characters

            // Validate the password
            if (!Regex.IsMatch(password, pattern))
            {
                MessageBox.Show("Password must be at least 8 characters long, contain uppercase, lowercase, and a special character.");
                return;
            }

            

            // Define the regex pattern for email format validation
            string mailpattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";

            // Validate the email format
            if (!Regex.IsMatch(email, mailpattern))
            {
                MessageBox.Show("Invalid email format.");
                return;
            }

            // Extract the domain part of the email (after '@')
            string domain = email.Split('@')[1].ToLower();

            // Check if the domain is in the allowed domains
            if (domain != "gmail.com" && domain != "yahoo.com" && domain != "outlook.com")
            {
                MessageBox.Show("Only gmail.com, yahoo.com, and outlook.com are supported.");
                return;
            }


            // Determine selected gender
            string gender = "";
            if (radioButton1.Checked)
            {
                gender = "Male";
            }
            else if (radioButton2.Checked)
            {
                gender = "Female";
            }

            // Validate that all fields are filled
            if (string.IsNullOrEmpty(categoryOption) || string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(mobile) || string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            // Validate that the ID is numeric and not null
            if (!int.TryParse(userId, out int parsedId))
            {
                MessageBox.Show("Invalid ID. Please enter a numeric value.");
                return;
            }

            // Calculate age based on the DOB
            int age = DateTime.Now.Year - dob.Year;

            // Adjust if the birth date hasn't occurred yet this year
            if (dob.Date > DateTime.Now.AddYears(-age))
            {
                age--;
            }

            // Check if age is less than 18
            if (age < 18)
            {
                MessageBox.Show("You must be at least 18 years old to sign up.");
                return; // Prevent further processing
            }

            // Check if username already exists
            SqlCommand checkUsernameCmd = new SqlCommand("SELECT COUNT(*) FROM TABLESS WHERE Username = @Username", con);
            checkUsernameCmd.Parameters.AddWithValue("@Username", userName);
            int usernameCount = (int)checkUsernameCmd.ExecuteScalar();
            if (usernameCount > 0)
            {
                MessageBox.Show("Username already exists. Please choose a different username.");
                return;
            }

            // Check if email already exists
            SqlCommand checkEmailCmd = new SqlCommand("SELECT COUNT(*) FROM TABLESS WHERE Email = @Email", con);
            checkEmailCmd.Parameters.AddWithValue("@Email", email);
            int emailCount = (int)checkEmailCmd.ExecuteScalar();
            if (emailCount > 0)
            {
                MessageBox.Show("Email already exists. Please choose a different email.", "Warning",MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            // Check if ID already exists
            SqlCommand checkIdCmd = new SqlCommand("SELECT COUNT(*) FROM TABLESS WHERE Id = @Id", con);
            checkIdCmd.Parameters.AddWithValue("@Id", parsedId);
            int idCount = (int)checkIdCmd.ExecuteScalar();
            if (idCount > 0)
            {
                MessageBox.Show("ID already exists. Please choose a different ID.");
                return;
            }

            // Check if mobile number already exists
            SqlCommand checkMobileCmd = new SqlCommand("SELECT COUNT(*) FROM TABLESS WHERE Mobile = @Mobile", con);
            checkMobileCmd.Parameters.AddWithValue("@Mobile", mobile);
            int mobileCount = (int)checkMobileCmd.ExecuteScalar();
            if (mobileCount > 0)
            {
                MessageBox.Show("Mobile number already exists. Please choose a different mobile number.");
                return;
            }


            // Create the SQL insert command
            SqlCommand sqInsert = new SqlCommand("INSERT INTO TABLESS (Id, Category, Name, Username, Password, Email, Mobile, Dob, Gender) " +
                                                "VALUES (@Id, @Category, @Name, @Username, @Password, @Email, @Mobile, @Dob, @Gender)", con);

            // Add the parameters for the SQL command
            sqInsert.Parameters.AddWithValue("@Id", parsedId);
            sqInsert.Parameters.AddWithValue("@Category", categoryOption);
            sqInsert.Parameters.AddWithValue("@Name", userName);
            sqInsert.Parameters.AddWithValue("@Username", userName);
            sqInsert.Parameters.AddWithValue("@Password", password);
            sqInsert.Parameters.AddWithValue("@Email", email);
            sqInsert.Parameters.AddWithValue("@Mobile", mobile);
            sqInsert.Parameters.AddWithValue("@Dob", dob); // Date of Birth as DateTime
            sqInsert.Parameters.AddWithValue("@Gender", gender); // Gender field

            try
            {
                sqInsert.ExecuteNonQuery();  // Execute the insert
                MessageBox.Show("Data inserted successfully.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error: " + ex.Message); // Handle any errors
            }
            finally
            {
                con.Close(); // Close the database connection
            }
        }





        private void Add_User_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        


        


        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Clear();  // ID field
            comboBox1.SelectedIndex = -1; // Category (from ComboBox)
            textBox3.Clear(); // Username
             textBox1.Clear(); // Password
            textBox4.Clear(); // Email
            textBox6.Clear(); // Mobile number
            dateTimePicker1.Value = DateTime.Now; // Date of Birth
            textBox7.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

        private void lblPassStrength_Click(object sender, EventArgs e)
        {

        }
    }
}
