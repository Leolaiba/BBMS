using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace BBMS
{
    public partial class AddUser_form : Form
    {
        public AddUser_form()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cboUserRole.SelectedIndex < 0)
            {
                MessageBox.Show("Select a user role.", "Validation",
                MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text)
                || txtUsername.Text.Trim().Length < 4)
            {
                MessageBox.Show("Username must be at least 4 characters.",
                "Validation", MessageBoxButtons.OK,
                MessageBoxIcon.Warning); return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text)
                || txtPassword.Text.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters.",
                "Validation", MessageBoxButtons.OK,
                MessageBoxIcon.Warning); return;
            }

            try
            {
                // Check duplicate username
                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=@U", con))
                {
                    cmd.Parameters.AddWithValue("@U", txtUsername.Text.Trim());
                    con.Open();
                    if ((int)cmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Username already exists!",
                            "Duplicate", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Insert new user
                string q = @"INSERT INTO Users (UserRole, Username, Password)
                             VALUES (@Role, @User, @Pass)";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@Role", cboUserRole.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@User", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Pass", txtPassword.Text.Trim());
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("User added successfully!",
                    "Success", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                cboUserRole.SelectedIndex = -1;
                txtUsername.Clear();
                txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
