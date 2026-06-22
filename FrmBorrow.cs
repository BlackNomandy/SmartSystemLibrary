using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartSystemLibrary
{
    public partial class FrmBorrow : Form
    {
        // Centralized Connection String
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;");

        public FrmBorrow()
        {
            InitializeComponent();
        }

        private void FrmBorrow_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadMembers();

            // EXAM REQUIREMENT: Set up dates dynamically with the 7-day rule
            dtpBorrowDate.Value = DateTime.Today;
            dtpReturnDate.Value = DateTime.Today.AddDays(7);
        }

        // ==========================================================
        // DATA POPULATION METHODS
        // ==========================================================
        private void LoadBooks()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Title FROM Books", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboBook.DataSource = dt;
                cboBook.DisplayMember = "Title";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMembers()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT AdmissionNo FROM Members", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cboMember.DataSource = dt;
                cboMember.DisplayMember = "AdmissionNo";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==========================================================
        // BORROW TRANSACTION LOGIC
        // ==========================================================
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            // Simple validation to check that an issuer name was provided
            if (string.IsNullOrWhiteSpace(txtIssuer.Text))
            {
                MessageBox.Show("Please enter the Name of the Issuer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int qty = 0;

                // 1. Check current book quantity
                SqlCommand cmdCheck = new SqlCommand("SELECT Quantity FROM Books WHERE Title=@Title", con);
                cmdCheck.Parameters.AddWithValue("@Title", cboBook.Text);

                con.Open();
                object result = cmdCheck.ExecuteScalar();
                if (result != null)
                {
                    qty = Convert.ToInt32(result);
                }
                con.Close();

                // 2. TASK 5 CONTROL STRUCTURE: If...Else for stock availability
                if (qty > 0)
                {
                    // FIXED: Dynamic real-time system time capture right as the button is clicked!
                    string realTimeSystemNow = DateTime.Now.ToString("HH:mm:ss");

                    // 3. Insert transaction into the history table ledger
                    SqlCommand cmdBorrow = new SqlCommand(@"
                        INSERT INTO BorrowedBooks (BookID, AdmissionNo, Issuer, BorrowDate, ReturnDate, TimeBorrowed, Returned)
                        VALUES (
                            (SELECT BookID FROM Books WHERE Title=@Title),
                            @AdmissionNo,
                            @Issuer,
                            @BorrowDate,
                            @ReturnDate,
                            @TimeBorrowed,
                            0
                        )", con);

                    cmdBorrow.Parameters.AddWithValue("@Title", cboBook.Text);
                    cmdBorrow.Parameters.AddWithValue("@AdmissionNo", cboMember.Text);
                    cmdBorrow.Parameters.AddWithValue("@Issuer", txtIssuer.Text.Trim());
                    cmdBorrow.Parameters.AddWithValue("@BorrowDate", dtpBorrowDate.Value);
                    cmdBorrow.Parameters.AddWithValue("@ReturnDate", dtpReturnDate.Value);
                    cmdBorrow.Parameters.AddWithValue("@TimeBorrowed", realTimeSystemNow);

                    con.Open();
                    cmdBorrow.ExecuteNonQuery();
                    con.Close();

                    // 4. Update core inventory stock counts
                    SqlCommand cmdUpdate = new SqlCommand(@"
                        UPDATE Books
                        SET Quantity = Quantity - 1
                        WHERE Title=@Title", con);

                    cmdUpdate.Parameters.AddWithValue("@Title", cboBook.Text);

                    con.Open();
                    cmdUpdate.ExecuteNonQuery();
                    con.Close();

                    // Task 2 requirement: Confirmation message
                    MessageBox.Show("Book Borrowed Successfully!", "Transaction Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear fields or refresh to prevent double clicks
                    txtIssuer.Clear();
                }
                else
                {
                    // Task 2 requirement: Display error if book quantity is 0 or unavailable
                    MessageBox.Show("This book is currently out of stock and unavailable.", "Inventory Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transaction Failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Safety valve closure to guarantee the database disconnects if a query crashes mid-execution
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}