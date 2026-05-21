using BBMS;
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

namespace BBMS
{
    public partial class Dashboard_form : Form
    {
        public Dashboard_form()
        {
            InitializeComponent();
        }

        private void btnDonor_Click(object sender, EventArgs e)
        {
            new Donor_Registration_form().Show();
        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            new Patient_Form().Show();
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            new Blood_Request_form().Show();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            new Report_form().Show();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            new Blood_Stock_Form().Show();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            new Search_Donor_form().Show();
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            new AddUser_form().Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new login_form().Show();
                this.Close();
            }
        }
    }
}