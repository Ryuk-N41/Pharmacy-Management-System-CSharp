using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pharmacy
{
    public partial class Sell_Medicine : UserControl
    {
        public Sell_Medicine()
        {
            InitializeComponent();
        }
        public string GetLoggedInSellerID()
        {
            return SessionManager.SellerID; // Retrieves SellerID from session storage
        }

        private void LoadMedicineNames()
        {
            try
            {
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                string query = "SELECT Name FROM Medicine";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                kryptonComboBox1.Items.Clear(); // Clear previous items
                AutoCompleteStringCollection autoCompleteData = new AutoCompleteStringCollection();

                while (reader.Read())
                {
                    string medicineName = reader["Name"].ToString();
                    kryptonComboBox1.Items.Add(medicineName); // Add to combobox list
                    autoCompleteData.Add(medicineName); // Add to autocomplete list
                }

                reader.Close();

                // Enable autocomplete mode
                kryptonComboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                kryptonComboBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
                kryptonComboBox1.AutoCompleteCustomSource = autoCompleteData;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading medicine names: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }

        





        private void Sell_Medicine_Load(object sender, EventArgs e)
        {
            LoadMedicineNames();
        }

        /*private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {

        }*/

        private void kryptonTextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Get the selected medicine name from the comboBox
            string selectedMedicine = kryptonComboBox1.SelectedItem.ToString();

            // Retrieve the ID and Unit Price from the Medicine table based on the selected medicine
            try
            {
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // Query to get the medicine ID and unit price
                string query = "SELECT ID, Price FROM Medicine WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", selectedMedicine);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    // Set the Medicine ID and Unit Price
                    int medicineId = Convert.ToInt32(reader["ID"]);
                    decimal unitPrice = Convert.ToDecimal(reader["Price"]);

                    // Set the unit price in the text box
                    kryptonTextBox4.Text = unitPrice.ToString("F2"); // Display price with 2 decimal points
                }
                reader.Close(); // Close the reader
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error fetching medicine details: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.CloseConnection(); // Ensure connection is closed
            }
        }

        private void kryptonTextBox2_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(kryptonTextBox2.Text, out int enteredQuantity))
            {
                // Check if the entered quantity exceeds available stock
                string selectedMedicine = kryptonComboBox1.SelectedItem.ToString();
                try
                {
                    SqlConnection con = DatabaseConnection.GetConnection();
                    DatabaseConnection.OpenConnection();

                    // Query to get the available stock for the selected medicine
                    string query = "SELECT Quantity FROM Medicine WHERE Name = @Name";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Name", selectedMedicine);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int availableStock = Convert.ToInt32(reader["Quantity"]);

                        // Check if entered quantity exceeds available stock
                        if (enteredQuantity > availableStock)
                        {
                            MessageBox.Show("Entered quantity exceeds available stock.");
                            kryptonTextBox2.Clear(); // Clear invalid input
                        }
                        else
                        {
                            // Calculate the total price
                            decimal unitPrice = Convert.ToDecimal(kryptonTextBox4.Text);
                            decimal totalPrice = unitPrice * enteredQuantity;
                            kryptonTextBox1.Text = totalPrice.ToString("F2"); // Display total price
                        }
                    }
                    reader.Close(); // Close the reader
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error checking stock: " + ex.Message);
                }
                finally
                {
                    DatabaseConnection.CloseConnection(); // Ensure connection is closed
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid quantity.");
            }
        }
        private int currentInvoiceNumber = -1;  // -1 means no invoice is created yet


        private void kryptonButton_NewOrder_Click_1(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // Insert a new row into Invoice table (InvoiceNumber auto-generates due to identity property)
                string query = "INSERT INTO Invoice (Date, TotalPrice) OUTPUT INSERTED.InvoiceNumber VALUES (@Date, @TotalPrice)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now);  // Current date
                cmd.Parameters.AddWithValue("@TotalPrice", 0);       // Initialize with zero, update later

                // Get the auto-generated InvoiceNumber
                currentInvoiceNumber = (int)cmd.ExecuteScalar();

                MessageBox.Show("New Invoice Created. Invoice Number: " + currentInvoiceNumber);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error creating new invoice: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }


        private void kryptonButton4_Click(object sender, EventArgs e)
        {
            // Check if an invoice has been created
            if (currentInvoiceNumber == -1)
            {
                MessageBox.Show("Please create a new order first.");
                return;
            }

            try
            {
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // Get selected medicine name
                string selectedMedicine = kryptonComboBox1.SelectedItem.ToString();

                // Fetch the Medicine ID based on selected name
                string medQuery = "SELECT ID, Price, Quantity FROM Medicine WHERE Name = @Name";
                SqlCommand medCmd = new SqlCommand(medQuery, con);
                medCmd.Parameters.AddWithValue("@Name", selectedMedicine);

                SqlDataReader reader = medCmd.ExecuteReader();
                int medicineID = 0;
                float unitPrice = 0;
                int availableStock = 0;

                if (reader.Read())
                {
                    medicineID = Convert.ToInt32(reader["ID"]);
                    unitPrice = Convert.ToSingle(reader["Price"]);
                    availableStock = Convert.ToInt32(reader["Quantity"]);
                }
                reader.Close();

                // Validate Quantity
                int enteredQuantity;
                if (!int.TryParse(kryptonTextBox2.Text, out enteredQuantity) || enteredQuantity <= 0)
                {
                    MessageBox.Show("Enter correct quantity.");
                    return;
                }

                if (enteredQuantity > availableStock)
                {
                    MessageBox.Show("Entered amount exceeds available stock.");
                    return;
                }

                // Calculate total price for this medicine
                float totalPrice = enteredQuantity * unitPrice;

                // Insert into InvoiceDetails table
                string insertQuery = "INSERT INTO InvoiceDetails (InvoiceNumber, MedicineID, Medicine_Name, Quantity, Unit_Price, Total_Price) VALUES (@InvoiceNumber, @MedicineID,@MedicineName, @Quantity, @UnitPrice, @TotalPrice)";
                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@InvoiceNumber", currentInvoiceNumber);
                cmd.Parameters.AddWithValue("@MedicineID", medicineID);
                cmd.Parameters.AddWithValue("@Quantity", enteredQuantity);
                cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);
                cmd.Parameters.AddWithValue("@MedicineName", selectedMedicine);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Medicine added to cart.");
                LoadInvoiceDetails();  // Refresh grid view

            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error adding medicine: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }

        private void LoadInvoiceDetails()
        {
            try
            {
                if (currentInvoiceNumber == -1)
                {
                    MessageBox.Show("No active invoice to display.");
                    return;
                }

                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // Corrected Query: Filtering by current invoice number
                string query = "SELECT * FROM InvoiceDetails WHERE InvoiceNumber = @InvoiceNumber";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@InvoiceNumber", currentInvoiceNumber);  // Ensure the variable is declared before execution

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Bind DataTable to DataGridView
                kryptonDataGridView1.DataSource = dt;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading invoice details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }



        private void GeneratePDFInvoice(int invoiceNumber, float totalAmount)
        {
            try
            {
                string filePath = $"Invoice_{invoiceNumber}.pdf";
                Document document = new Document(PageSize.A4, 50, 50, 25, 25);
                PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();


                // Fetch Seller ID and Customer Number
                string sellerID = "";
                string customerNumber = "";

                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                string invoiceQuery = "SELECT Seller, C_Number FROM Invoice WHERE InvoiceNumber = @InvoiceNumber";
                SqlCommand invoiceCmd = new SqlCommand(invoiceQuery, con);
                invoiceCmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                SqlDataReader invoiceReader = invoiceCmd.ExecuteReader();

                if (invoiceReader.Read())
                {
                    sellerID = invoiceReader["Seller"].ToString();
                    customerNumber = invoiceReader["C_Number"].ToString();
                }
                invoiceReader.Close();

                // Title
                Paragraph title = new Paragraph("INVOICE");
                title.Alignment = Element.ALIGN_CENTER;
                document.Add(title);
                document.Add(new Paragraph("\n"));

                // Invoice Details
                document.Add(new Paragraph(" "));
                document.Add(new Paragraph("Invoice Number: " + invoiceNumber));
                document.Add(new Paragraph("Date: " + DateTime.Now.ToString("yyyy-MM-dd")));
                document.Add(new Paragraph("Seller ID: " + sellerID));
                document.Add(new Paragraph("Customer Number: " + customerNumber));
                
                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph("\n"));


                // Table Header
                PdfPTable table = new PdfPTable(4);
                table.WidthPercentage = 100;
                table.SetWidths(new float[] { 2, 1, 1, 1 });

                table.AddCell("Medicine Name");
                table.AddCell("Quantity");
                table.AddCell("Unit Price");
                table.AddCell("Total Price");

                // Fetch Data
                
                string query = "SELECT Medicine_Name, Quantity, Unit_Price, Total_Price FROM InvoiceDetails WHERE InvoiceNumber = @InvoiceNumber";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    table.AddCell(reader["Medicine_Name"].ToString());
                    table.AddCell(reader["Quantity"].ToString());
                    table.AddCell("৳" + reader["Unit_Price"].ToString());
                    table.AddCell("৳" + reader["Total_Price"].ToString());
                }
                reader.Close();
                document.Add(table);
                document.Add(new Paragraph("\n"));

                // Total Amount Section
                Paragraph totalParagraph = new Paragraph("Total Amount: $" + totalAmount);
                totalParagraph.Alignment = Element.ALIGN_RIGHT;
                document.Add(totalParagraph);
                document.Add(new Paragraph("\n"));

                // Footer
                Paragraph footer = new Paragraph("Thank you for your purchase!\nFor any queries, contact support.");
                footer.Alignment = Element.ALIGN_CENTER;
                document.Add(footer);

                document.Close();
                DatabaseConnection.CloseConnection();

                MessageBox.Show("Invoice PDF Generated: " + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating PDF: " + ex.Message);
            }
        }


        



        private void kryptonButton_Checkout_Click_1(object sender, EventArgs e)
        {
            if (currentInvoiceNumber == -1)
            {
                MessageBox.Show("No active invoice to update.");
                return;
            }

            string customerNumber = kryptonTextBox3.Text.Trim();
            if (string.IsNullOrEmpty(customerNumber))
            {
                MessageBox.Show("Customer number is required before checkout.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // Step 1: Calculate total price
                string query = "SELECT SUM(Total_Price) FROM InvoiceDetails WHERE InvoiceNumber = @InvoiceNumber";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@InvoiceNumber", currentInvoiceNumber);
                object result = cmd.ExecuteScalar();
                float finalTotal = result != DBNull.Value ? Convert.ToSingle(result) : 0;

                // Step 2: Get the logged-in SellerID
                string sellerID = GetLoggedInSellerID();
                if (string.IsNullOrEmpty(sellerID))
                {
                    MessageBox.Show("Error: No Seller ID found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Step 3: Insert Seller if not exists
                string checkSellerQuery = "SELECT COUNT(*) FROM Seller WHERE SellerID = @SellerID";
                SqlCommand checkSellerCmd = new SqlCommand(checkSellerQuery, con);
                checkSellerCmd.Parameters.AddWithValue("@SellerID", sellerID);
                int sellerExists = (int)checkSellerCmd.ExecuteScalar();

                if (sellerExists == 0) // If Seller doesn't exist, insert with empty name
                {
                    string insertSellerQuery = "INSERT INTO Seller (SellerID, Name, Commission) VALUES (@SellerID, '', 0)";
                    SqlCommand insertSellerCmd = new SqlCommand(insertSellerQuery, con);
                    insertSellerCmd.Parameters.AddWithValue("@SellerID", sellerID);
                    insertSellerCmd.ExecuteNonQuery();
                }

                // Step 4: Update Invoice table with SellerID
                string updateInvoiceQuery = "UPDATE Invoice SET TotalPrice = @TotalPrice, C_Number = @CNumber, Seller = @SellerID WHERE InvoiceNumber = @InvoiceNumber";
                SqlCommand updateInvoiceCmd = new SqlCommand(updateInvoiceQuery, con);
                updateInvoiceCmd.Parameters.AddWithValue("@TotalPrice", finalTotal);
                updateInvoiceCmd.Parameters.AddWithValue("@CNumber", customerNumber);
                updateInvoiceCmd.Parameters.AddWithValue("@SellerID", sellerID);
                updateInvoiceCmd.Parameters.AddWithValue("@InvoiceNumber", currentInvoiceNumber);
                updateInvoiceCmd.ExecuteNonQuery();

                // Step 5: Update Seller's commission (5% of total price)
                float commission = finalTotal * 0.05f;
                string updateSellerQuery = "UPDATE Seller SET Commission = Commission + @Commission WHERE SellerID = @SellerID";
                SqlCommand updateSellerCmd = new SqlCommand(updateSellerQuery, con);
                updateSellerCmd.Parameters.AddWithValue("@Commission", commission);
                updateSellerCmd.Parameters.AddWithValue("@SellerID", sellerID);
                updateSellerCmd.ExecuteNonQuery();

                GeneratePDFInvoice(currentInvoiceNumber, finalTotal);

                MessageBox.Show($"Order Completed. Total Price: {finalTotal}\nCommission Added: {commission}", "Checkout Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset for new order
                currentInvoiceNumber = -1;
                kryptonTextBox3.Clear();
                kryptonTextBox1.Clear();
                kryptonTextBox2.Clear();
                kryptonTextBox4.Clear();
                kryptonTextBox5.Clear();


            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error updating invoice: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }



        private void kryptonDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void kryptonTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

       

        private void kryptonTextBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void kryptonButton5_Click(object sender, EventArgs e)
        {
            try
            {
                // Get customer number from kryptonTextBox3
                string customerNumber = kryptonTextBox3.Text.Trim();

                // Validate input
                if (string.IsNullOrEmpty(customerNumber))
                {
                    MessageBox.Show("Please enter a customer number.");
                    return;
                }

                // Connect to database
                SqlConnection con = DatabaseConnection.GetConnection();
                DatabaseConnection.OpenConnection();

                // Query to fetch customer name
                string query = "SELECT Name FROM Customer WHERE Number = @PhoneNumber";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@PhoneNumber", customerNumber);

                object result = cmd.ExecuteScalar(); // Get single value

                if (result != null) // Customer found
                {
                    kryptonTextBox5.Text = result.ToString(); // Show name in kryptonTextBox5
                }
                else // Customer not found
                {
                    DialogResult dialogResult = MessageBox.Show(
                        "Customer not found. Do you want to add the user?",
                        "User Not Found",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (dialogResult == DialogResult.Yes)
                    {
                        // Open Seller_AddCustomer form without closing current form
                        Seller_AddCustomer addCustomerForm = new Seller_AddCustomer();
                        addCustomerForm.Show();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
            finally
            {
                DatabaseConnection.CloseConnection();
            }
        }

        private void kryptonComboBox1_TextUpdate(object sender, EventArgs e)
        {
           
        }

        private void kryptonLabel2_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel5_Click(object sender, EventArgs e)
        {

        }

        private void kryptonLabel6_Click(object sender, EventArgs e)
        {

        }

        private void kryptonButton3_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if a row is selected in DataGridView (assuming it's named dgvCart)
                if (kryptonDataGridView1.SelectedRows.Count > 0)
                {
                    // Get the selected row's InvoiceNumber and Medicine_Name
                    int invoiceNumber = Convert.ToInt32(kryptonDataGridView1.SelectedRows[0].Cells["InvoiceNumber"].Value);
                    string medicineName = kryptonDataGridView1.SelectedRows[0].Cells["Medicine_Name"].Value.ToString();

                    // Confirmation message before deletion
                    DialogResult result = MessageBox.Show("Are you sure you want to remove this item?",
                                                          "Confirm Deletion",
                                                          MessageBoxButtons.YesNo,
                                                          MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        // Delete from database
                        using (SqlConnection con = DatabaseConnection.GetConnection())
                        {
                            DatabaseConnection.OpenConnection();
                            string query = "DELETE FROM InvoiceDetails WHERE InvoiceNumber = @InvoiceNumber AND Medicine_Name = @MedicineName";
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@InvoiceNumber", invoiceNumber);
                                cmd.Parameters.AddWithValue("@MedicineName", medicineName);
                                cmd.ExecuteNonQuery();
                            }
                            DatabaseConnection.CloseConnection();
                        }

                        // Remove row from DataGridView
                        kryptonDataGridView1.Rows.RemoveAt(kryptonDataGridView1.SelectedRows[0].Index);

                        MessageBox.Show("Item removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item to remove.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // Clear the ComboBox and TextBox
            kryptonComboBox1.SelectedIndex = -1; // To clear the selected item in ComboBox
            kryptonTextBox2.Clear(); // To clear the text in TextBox
        }

        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            // Check if the current invoice number is set
            if (currentInvoiceNumber == -1)
            {
                MessageBox.Show("No active invoice found.");
                return;
            }

            string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\legio\Downloads\Last Update\ProjectLATEST\DB\Pharma.mdf;Integrated Security=True;Connect Timeout=30";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Delete items from InvoiceDetails based on the current invoice number
                    string query = "DELETE FROM InvoiceDetails WHERE InvoiceNumber = @InvoiceNumber";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceNumber", currentInvoiceNumber);
                        cmd.ExecuteNonQuery();
                    }

                    // Reload the data into the DataGridView
                    string reloadQuery = "SELECT Medicine_Name, Quantity, Unit_Price, Total_Price FROM InvoiceDetails WHERE InvoiceNumber = @InvoiceNumber";
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(reloadQuery, con);
                    dataAdapter.SelectCommand.Parameters.AddWithValue("@InvoiceNumber", currentInvoiceNumber);
                    DataTable dt = new DataTable();
                    dataAdapter.Fill(dt);

                    kryptonDataGridView1.DataSource = dt;  // Refresh the DataGridView with the new data

                    MessageBox.Show("All items from the cart have been removed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void kryptonButton6_Click(object sender, EventArgs e)
        {
            
            kryptonTextBox3.Clear(); // To clear the text in TextBox
            kryptonTextBox5.Clear(); // To clear the text in TextBox
        }
    }
}
