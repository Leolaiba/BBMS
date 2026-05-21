using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace BBMS
{
    public partial class Donor_Registration_form : Form
    {
        public Donor_Registration_form()
        {
            InitializeComponent();
            GenerateDonorID();
        }

        private void GenerateDonorID()
        {
            try
            {
                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(DonorID),0)+1 FROM Donors", con))
                {
                    con.Open();
                    txtDonorID.Text = "D" + cmd.ExecuteScalar()
                        .ToString().PadLeft(4, '0');
                }
            }
            catch { txtDonorID.Text = "D0001"; }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDonorName.Text))
            {
                MessageBox.Show("Enter donor name.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (cboBloodGroup.SelectedIndex < 0)
            {
                MessageBox.Show("Select blood group.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (cboGender.SelectedIndex < 0)
            {
                MessageBox.Show("Select gender.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (string.IsNullOrWhiteSpace(txtContactNo.Text))
            {
                MessageBox.Show("Enter contact number.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            try
            {
                string q = @"INSERT INTO Donors
                    (DonorName,Age,BloodGroup,Gender,ContactNo,Address)
                    VALUES(@Name,@Age,@Blood,@Gender,@Contact,@Address)";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@Name", txtDonorName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", dtpAge.Value.Date);
                    cmd.Parameters.AddWithValue("@Blood", cboBloodGroup.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Gender", cboGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Contact", txtContactNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                // Update blood stock
                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BloodStock SET Units=Units+1 WHERE BloodGroup=@B", con))
                {
                    cmd.Parameters.AddWithValue("@B", cboBloodGroup.SelectedItem.ToString());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblStatus.Text = "✔ Donor registered successfully!";
                txtDonorName.Clear();
                txtContactNo.Clear();
                txtAddress.Clear();
                cboBloodGroup.SelectedIndex = -1;
                cboGender.SelectedIndex = -1;
                GenerateDonorID();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}