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
using FirstForm.UserControls;
using Pharmacy;
using Pharmacy.usercontrolspharmacist;

namespace FirstForm
{
    public partial class Pharmacist : Form


    {
        // Properties to store user data
        public string UserName { get; set; }
        public string UserID { get; set; }
        public string UserMobile { get; set; }
        public string UserDOB { get; set; }
        public string UserEmail { get; set; }
        private UC_Home _homeControl;
        public UC_Home HomeControl
        {
            get { return _homeControl; }
            set { _homeControl = value; }
        }

        public Pharmacist()
        {
            InitializeComponent();
       


        }

        public void LoadHomeControl(UserControl uc)
        {

            panel3.Controls.Clear(); // Clear any previous controls
            uc.Dock = DockStyle.Fill; // Ensure it fills the entire panel
            panel3.Controls.Add(uc);  // Add the UC_Home user control to panel3
            uc.BringToFront();
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Check if homeControl is already created
            if (_homeControl == null)
            {
                _homeControl = new UC_Home();
            }

            // Pass the user data to UC_Home (if not already done)
            _homeControl.UserName = this.UserName;
            _homeControl.UserID = this.UserID;
            _homeControl.UserMobile = this.UserMobile;
            _homeControl.UserDOB = this.UserDOB;
            _homeControl.UserEmail = this.UserEmail;

            // Load the user data into UC_Home
            _homeControl.LoadUserData();

            // Load the UC_Home control into panel3
            LoadHomeControl(_homeControl);
        }




        private void btnAddM_Click(object sender, EventArgs e)
        {
            Uc_AddMedicine homeControl = new Uc_AddMedicine();

            // Set the homeControl properties, like Dock style
            homeControl.Dock = DockStyle.Fill;  // Makes it fill the entire panel

            // Clear any existing controls in panel3
            panel3.Controls.Clear();

            // Add the UC_Home control to panel3
            panel3.Controls.Add(homeControl);

            // Make the panel visible to display the UC_Home on top of the current form
            panel3.Visible = true;
        }


        





        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            // Your custom painting code goes here (if needed)
        }

        private void btnUpMed_Click(object sender, EventArgs e)
        {
            UC_UpdateMed homeControl = new UC_UpdateMed();

            // Set the homeControl properties, like Dock style
            homeControl.Dock = DockStyle.Fill;  // Makes it fill the entire panel

            // Clear any existing controls in panel3
            panel3.Controls.Clear();

            // Add the UC_Home control to panel3
            panel3.Controls.Add(homeControl);

            // Make the panel visible to display the UC_Home on top of the current form
            panel3.Visible = true;
        }

        private void btnViewMed_Click(object sender, EventArgs e)
        {
            UC_ViewMed viewMed = new UC_ViewMed();

            // Set the homeControl properties, like Dock style
            viewMed.Dock = DockStyle.Fill;  // Makes it fill the entire panel

            // Clear any existing controls in panel3
            panel3.Controls.Clear();

            // Add the UC_Home control to panel3
            panel3.Controls.Add(viewMed);
            viewMed.LoadDataMed();

            // Make the panel visible to display the UC_Home on top of the current form
            panel3.Visible = true;
        }

        private void btnPharmLogout_Click(object sender, EventArgs e)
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
    }
}