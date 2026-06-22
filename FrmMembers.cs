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

namespace SmartSystemLibrary
{
    public partial class FrmMembers : Form
    {
        SqlConnection con = new SqlConnection(
                "Server=localhost\\SQLEXPRESS01;Database=LibraryDB;Trusted_Connection=True;");
        public FrmMembers()
        {
            InitializeComponent();
        }

        private void FrmMembers_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                "INSERT INTO Members (AdmissionNo, StudentName) VALUES (@AdmissionNo, @StudentName)", con);

                cmd.Parameters.AddWithValue("@AdmissionNo", txtAdmissionNo.Text);
                cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Member Registered Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                con.Close();
            }
        }
    }
}
