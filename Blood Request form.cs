using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data.SqlClient;

namespace BBMS
{
    public partial class Blood_Request_form : Form
    {
        public Blood_Request_form()
        {
            InitializeComponent();
            GenerateRequestID();
        }

        private void GenerateRequestID()
        {
            try
            {
                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(MAX(RequestID),0)+1 FROM BloodRequests", con))
                {
                    con.Open();
                    txtRequestID.Text = "R" + cmd.ExecuteScalar()
                        .ToString().PadLeft(4, '0');
                }
            }
            catch { txtRequestID.Text = "R0001"; }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("Enter patient name.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (cboBloodRequest.SelectedIndex < 0)
            {
                MessageBox.Show("Select blood group.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (!int.TryParse(txtUnits.Text, out int units) || units <= 0)
            {
                MessageBox.Show("Enter valid units.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (string.IsNullOrWhiteSpace(txtHospitalName.Text))
            {
                MessageBox.Show("Enter hospital name.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            try
            {
                // Check stock
                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Units FROM BloodStock WHERE BloodGroup=@B", con))
                {
                    cmd.Parameters.AddWithValue("@B", cboBloodRequest.SelectedItem.ToString());
                    con.Open();
                    int available = Convert.ToInt32(cmd.ExecuteScalar());
                    if (available < units)
                    {
                        MessageBox.Show("Insufficient stock! Available: " + available,
                            "Stock Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Insert request
                string q = @"INSERT INTO BloodRequests
                    (PatientName,BloodGroup,Units,RequestDate,HospitalName)
                    VALUES(@Name,@Blood,@Units,@Date,@Hospital)";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@Name", txtPatientName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Blood", cboBloodRequest.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Units", units);
                    cmd.Parameters.AddWithValue("@Date", dtpRequestDate.Value.Date);
                    cmd.Parameters.AddWithValue("@Hospital", txtHospitalName.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                // Deduct stock
                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE BloodStock SET Units=Units-@U WHERE BloodGroup=@B", con))
                {
                    cmd.Parameters.AddWithValue("@U", units);
                    cmd.Parameters.AddWithValue("@B", cboBloodRequest.SelectedItem.ToString());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblStatus.Text = "✔ Blood request submitted!";
                txtPatientName.Clear();
                txtUnits.Clear();
                txtHospitalName.Clear();
                cboBloodRequest.SelectedIndex = -1;
                GenerateRequestID();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}