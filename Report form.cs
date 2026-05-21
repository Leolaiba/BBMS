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
using System.IO;

namespace BBMS
{
    public partial class Report_form : Form
    {
        public Report_form()
        {
            InitializeComponent();
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                dgvDonors.DataSource = DBHelper.ExecuteQuery(
                    "SELECT DonorID,DonorName,BloodGroup,Gender,ContactNo FROM Donors");
                dgvRequests.DataSource = DBHelper.ExecuteQuery(
                    "SELECT RequestID,PatientName,BloodGroup,Units,RequestDate,HospitalName FROM BloodRequests");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            DataGridView grid = tabControl.SelectedIndex == 0
                ? dgvDonors : dgvRequests;

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV Files (*.csv)|*.csv";
            sfd.FileName = tabControl.SelectedIndex == 0
                ? "DonorReport" : "RequestReport";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                foreach (DataGridViewColumn col in grid.Columns)
                    sb.Append(col.HeaderText + ",");
                sb.AppendLine();
                foreach (DataGridViewRow row in grid.Rows)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                        sb.Append((cell.Value?.ToString() ?? "") + ",");
                    sb.AppendLine();
                }
                File.WriteAllText(sfd.FileName, sb.ToString());
                MessageBox.Show("Exported successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print feature: Connect a PrintDocument to print the grid.",
                "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}