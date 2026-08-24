using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Pharmacy;

namespace FirstForm.UserControls
{
    public partial class UC_Home : UserControl
    {

        // Public properties to store user data
        public string UserName { get; set; }
        public string UserID { get; set; }
        public string UserMobile { get; set; }
        public string UserDOB { get; set; }
        public string UserEmail { get; set; }

        public UC_Home()
        {
            InitializeComponent();
        }


        
        public void LoadUserData()
        {
            // Assuming you have TextBox or Label controls to display the data in the UC_Home
            kryptonTextBox1.Text = UserName;
            kryptonTextBox5.Text = UserID;
            kryptonTextBox2.Text = UserMobile;
            kryptonTextBox4.Text = UserDOB;
            kryptonTextBox3.Text = UserEmail;
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void UC_Home_Load(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private string GetLoggedInPharmaName()
        {
            return SessionManager.PharmaUserName; // Ensure SessionManager is properly storing username
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            string loggedInUser = GetLoggedInPharmaName(); // Fetch the logged-in user
            if (string.IsNullOrEmpty(loggedInUser))
            {
                MessageBox.Show("No user is logged in!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UpdatePassword updatePasswordForm = new UpdatePassword(loggedInUser);
            updatePasswordForm.ShowDialog();
        }

       
      

    }
}
