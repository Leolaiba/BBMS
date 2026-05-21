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
    public partial class Patient_Form : Form
    {
        public Patient_Form()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("Enter patient name.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (cboBloodGroup.SelectedIndex < 0)
            {
                MessageBox.Show("Select blood group.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            try
            {
                string q = @"INSERT INTO Patients
                    (PatientName,BloodGroup,ContactNo,Hospital)
                    VALUES(@Name,@Blood,@Contact,@Hospital)";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@Name", txtPatientName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Blood", cboBloodGroup.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Contact", txtContactNo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Hospital", txtHospital.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblStatus.Text = "✔ Patient saved successfully!";
                txtPatientName.Clear();
                txtContactNo.Clear();
                txtHospital.Clear();
                cboBloodGroup.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}