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

using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BBMS
{
    public partial class Register_form : Form
    {
        public Register_form()
        {
            InitializeComponent();
        }

        // ── Create Account button ─────────────────────────────
        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            { ShowStatus("❌ Please enter your full name.", false); return; }

            if (cboUserRole.SelectedIndex < 0)
            { ShowStatus("❌ Please select a user role.", false); return; }

            if (string.IsNullOrWhiteSpace(txtUsername.Text)
                || txtUsername.Text.Trim().Length < 4)
            { ShowStatus("❌ Username must be at least 4 characters.", false); return; }

            if (string.IsNullOrWhiteSpace(txtPassword.Text)
                || txtPassword.Text.Length < 6)
            { ShowStatus("❌ Password must be at least 6 characters.", false); return; }

            if (txtPassword.Text != txtConfirmPassword.Text)
            { ShowStatus("❌ Passwords do not match!", false); return; }

            try
            {
                // Check if username already exists
                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username = @U", con))
                {
                    cmd.Parameters.AddWithValue("@U", txtUsername.Text.Trim());
                    con.Open();
                    if ((int)cmd.ExecuteScalar() > 0)
                    {
                        ShowStatus("❌ Username already taken. Choose another.", false);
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

                ShowStatus("✔ Account created successfully!", true);

                MessageBox.Show(
                    "Account created!\n\n" +
                    "Role     : " + cboUserRole.SelectedItem + "\n" +
                    "Username : " + txtUsername.Text.Trim(),
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Back button ───────────────────────────────────────
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ── Helper — show status message ──────────────────────
        private void ShowStatus(string message, bool success)
        {
            lblStatus.ForeColor = success
                ? System.Drawing.Color.DarkGreen
                : System.Drawing.Color.DarkRed;
            lblStatus.Text = message;
        }

        // ── Helper — clear all fields ─────────────────────────
        private void ClearForm()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            cboUserRole.SelectedIndex = -1;
        }
    }
}