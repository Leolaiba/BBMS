using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Data.SqlClient;
namespace BBMS
{
    public partial class Search_Donor_form : Form
    {
        public Search_Donor_form()
        {
            InitializeComponent();
            LoadDonors("All");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadDonors(cboSearchBlood.SelectedItem?.ToString() ?? "All");
        }

        private void LoadDonors(string bloodGroup)
        {
            try
            {
                string q = bloodGroup == "All"
                    ? "SELECT DonorID,DonorName,BloodGroup,Gender,ContactNo,Address FROM Donors"
                    : "SELECT DonorID,DonorName,BloodGroup,Gender,ContactNo,Address FROM Donors WHERE BloodGroup=@B";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    if (bloodGroup != "All")
                        cmd.Parameters.AddWithValue("@B", bloodGroup);
                    con.Open();
                    System.Data.SqlClient.SqlDataAdapter da =
                        new System.Data.SqlClient.SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDonors.DataSource = dt;
                }

                if (dgvDonors.Rows.Count == 0)
                    MessageBox.Show("No donors found.", "Search Result",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}