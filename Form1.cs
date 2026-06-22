using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SmartSystemLibrary
{
    public partial class FrmBooks : Form
    {
        SqlConnection con = new SqlConnection(
            "Server=localhost\\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;");

        public FrmBooks()
        {
            InitializeComponent();
        }

        private void FrmBooks_Load(object sender, EventArgs e)
        {
            LoadBooks();
        }

        // =========================
        // ADD BOOK
        // =========================
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Books (Title, Author, Quantity) VALUES (@Title, @Author, @Quantity)", con);

                cmd.Parameters.AddWithValue("@Title", txtBookTitle.Text);
                cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
                cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Book Added Successfully");
                txtBookID.Clear();
                txtBookTitle.Clear();
                txtAuthor.Clear();
                txtQuantity.Clear();

                

                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }

        // =========================
        // VIEW BOOKS
        // =========================
        private void btnViewBooks_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }


        // =========================
        // LOAD DATA INTO GRID
        // =========================
        private void LoadBooks()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Books", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBooks.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}