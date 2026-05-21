using BBMS;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBMS
{
    public partial class login_form : Form
    {
        public login_form()
        {
            InitializeComponent();  // ✅ now works because Designer.cs has it
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string role = txtUserRole.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(role) ||
                string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"SELECT COUNT(*) FROM Users 
                                 WHERE UserRole=@Role 
                                 AND Username=@User 
                                 AND Password=@Pass";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Role", role);
                    cmd.Parameters.AddWithValue("@User", username);
                    cmd.Parameters.AddWithValue("@Pass", password);
                    con.Open();

                    if ((int)cmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Welcome, " + username + "!",
                            "Login Successful",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        new Dashboard_form().Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid credentials.", "Login Failed",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            new Register_form().Show();
        }
    }
}