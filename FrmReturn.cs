using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartSystemLibrary
{
    public partial class FrmReturn : Form
    {
        // Connection management
        SqlConnection con = new SqlConnection("Server=localhost\\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;");

        // Global track parameters to comply with operational workflow
        int currentBookId = 0;
        DateTime borrowDate;
        DateTime returnDeadline;

        public FrmReturn()
        {
            InitializeComponent();
        }

        private void FrmReturn_Load(object sender, EventArgs e)
        {
            ClearLabels();
        }

        // ==========================================================
        // TASK 5 REQUIRED FUNCTION: REUSABLE LOGIC CORE
        // ==========================================================
        /// <summary>
        /// Complies with Task 5: "Create a function to calculate days, fines, and return status."
        /// </summary>
        private string CalculateBorrowingMetrics(DateTime bDate, DateTime deadline, out int daysBorrowed, out int overdueDays, out int fineAmount)
        {
            // 1. Calculate number of days between borrow date and current date
            daysBorrowed = (DateTime.Today - bDate).Days;

            // 2. Calculate the number of days past the deadline using If...Else control structures
            overdueDays = (DateTime.Today - deadline).Days;

            if (overdueDays > 0)
            {
                // 3. Calculate fine based on days overdue (Ksh. 10 per day overdue)
                fineAmount = overdueDays * 10;
                return "Overdue"; // Returns status message required by Task 5
            }
            else
            {
                overdueDays = 0;
                fineAmount = 0;
                return "On Time"; // Returns status message required by Task 5
            }
        }

        // ==========================================================
        // SEARCH OPERATION (UI & DATA PARSING)
        // ==========================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdmissionNo.Text) || string.IsNullOrWhiteSpace(txtBookID.Text))
            {
                MessageBox.Show("Please enter both Admission Number and Book ID to search.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT b.Title, br.BookID, br.BorrowDate, br.ReturnDate
                    FROM BorrowedBooks br
                    INNER JOIN Books b ON br.BookID = b.BookID
                    WHERE br.AdmissionNo = @AdmissionNo 
                      AND br.BookID = @BookID 
                      AND br.Returned = 0", con);

                cmd.Parameters.AddWithValue("@AdmissionNo", txtAdmissionNo.Text.Trim());
                cmd.Parameters.AddWithValue("@BookID", txtBookID.Text.Trim());

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    currentBookId = Convert.ToInt32(reader["BookID"]);
                    borrowDate = Convert.ToDateTime(reader["BorrowDate"]);
                    returnDeadline = Convert.ToDateTime(reader["ReturnDate"]);

                    // Update Base Info Fields
                    lblBook.Text = reader["Title"].ToString();
                    lblBorrowDate.Text = borrowDate.ToShortDateString();
                    lblReturnDeadline.Text = returnDeadline.ToShortDateString();

                    // EXECUTE TASK 5 FUNCTION
                    int daysBorrowed, overdueDays, fine;
                    string status = CalculateBorrowingMetrics(borrowDate, returnDeadline, out daysBorrowed, out overdueDays, out fine);

                    // Bind Output Parameters to UI Elements
                    lblDaysBorrowed.Text = daysBorrowed.ToString();
                    lblDaysOverdue.Text = overdueDays.ToString();
                    lblFine.Text = "Ksh " + fine;

                    // Display Status Notification
                    if (status == "Overdue")
                    {
                        MessageBox.Show($"This book is OVERDUE by {overdueDays} days! Fine incurred: Ksh {fine}.", "Overdue Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("No active borrowing record found.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearLabels();
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Exception: " + ex.Message, "Fatal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ==========================================================
        // TRANSACTIONAL PROCESSING: RETURN BOOK
        // ==========================================================
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (currentBookId == 0)
            {
                MessageBox.Show("Please execute a valid query before attempting a return operation.", "Process Blocked", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }

            try
            {
                con.Open();

                // 1. Transaction execution: Update relational ledger
                SqlCommand cmd1 = new SqlCommand(@"
                    UPDATE BorrowedBooks
                    SET Returned = 1
                    WHERE AdmissionNo = @AdmissionNo 
                      AND BookID = @BookID 
                      AND Returned = 0", con);

                cmd1.Parameters.AddWithValue("@AdmissionNo", txtAdmissionNo.Text.Trim());
                cmd1.Parameters.AddWithValue("@BookID", currentBookId);
                cmd1.ExecuteNonQuery();

                // 2. Adjust physical resource values (Restore Inventory Count)
                SqlCommand cmd2 = new SqlCommand(@"
                    UPDATE Books
                    SET Quantity = Quantity + 1
                    WHERE BookID = @BookID", con);

                cmd2.Parameters.AddWithValue("@BookID", currentBookId);
                cmd2.ExecuteNonQuery();

                // Task 2/5 Requirement: Confirmatory system message alert
                MessageBox.Show("Book Returned Successfully! Inventory state synchronized.", "Success Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtBookID.Clear();
                ClearLabels();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transaction Failed: " + ex.Message, "Execution Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        // ==========================================================
        // UI HELPERS
        // ==========================================================
        private void ClearLabels()
        {
            lblBook.Text = "";
            lblBorrowDate.Text = "";
            lblReturnDeadline.Text = "";
            lblDaysBorrowed.Text = "";
            lblDaysOverdue.Text = "";
            lblFine.Text = "";

            currentBookId = 0;
        }
        

        private void btnGenerateReport_Click_1(object sender, EventArgs e)
        {
            // Variables to aggregate stats using loops as required by Task 5
            int totalFinesAccumulated = 0;
            int totalDaysBorrowedAllStudents = 0;
            int totalReturnedRecordsCount = 0;

            try
            {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT BorrowDate, ReturnDate, Returned 
                    FROM BorrowedBooks", con);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    DateTime bDate = Convert.ToDateTime(reader["BorrowDate"]);
                    DateTime deadline = Convert.ToDateTime(reader["ReturnDate"]);
                    int isReturned = Convert.ToInt32(reader["Returned"]);

                    int overdueDays = (DateTime.Today - deadline).Days;
                    if (overdueDays > 0 && isReturned == 0)
                    {
                        totalFinesAccumulated += (overdueDays * 10);
                    }

                    int daysBorrowed = (DateTime.Today - bDate).Days;
                    if (daysBorrowed > 0)
                    {
                        totalDaysBorrowedAllStudents += daysBorrowed;
                        totalReturnedRecordsCount++;
                    }
                }
                reader.Close();
                con.Close();

                double averageBorrowingTime = 0;
                if (totalReturnedRecordsCount > 0)
                {
                    averageBorrowingTime = (double)totalDaysBorrowedAllStudents / totalReturnedRecordsCount;
                }

                lblTotalFines.Text = "Ksh " + totalFinesAccumulated;
                lblAvgBorrowTime.Text = averageBorrowingTime.ToString("F1") + " Days";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report generation failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }

        }
    }
}