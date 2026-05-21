using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBMS
{
    partial class AddUser_form : Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDivider;
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.ComboBox cboUserRole;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDivider = new System.Windows.Forms.Label();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.cboUserRole = new System.Windows.Forms.ComboBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            // lblTitle
            this.lblTitle.Text = "ADD NEW USER";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 14F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(210, 75, 20);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Size = new System.Drawing.Size(380, 40);
            this.lblTitle.Location = new System.Drawing.Point(10, 15);

            // lblDivider
            this.lblDivider.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDivider.Size = new System.Drawing.Size(370, 2);
            this.lblDivider.Location = new System.Drawing.Point(15, 60);

            // lblUserRole
            this.lblUserRole.Text = "User Role:";
            this.lblUserRole.Font = new System.Drawing.Font("Arial", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblUserRole.Location = new System.Drawing.Point(30, 80);
            this.lblUserRole.Size = new System.Drawing.Size(110, 25);

            // cboUserRole
            this.cboUserRole.Location = new System.Drawing.Point(160, 78);
            this.cboUserRole.Size = new System.Drawing.Size(200, 25);
            this.cboUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUserRole.Font = new System.Drawing.Font("Arial", 10F);
            this.cboUserRole.Items.AddRange(new object[] {
                "Admin", "Doctor", "Nurse", "Staff" });

            // lblUsername
            this.lblUsername.Text = "Username:";
            this.lblUsername.Font = new System.Drawing.Font("Arial", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(30, 130);
            this.lblUsername.Size = new System.Drawing.Size(110, 25);

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(160, 128);
            this.txtUsername.Size = new System.Drawing.Size(200, 25);
            this.txtUsername.Font = new System.Drawing.Font("Arial", 10F);

            // lblPassword
            this.lblPassword.Text = "Password:";
            this.lblPassword.Font = new System.Drawing.Font("Arial", 10F,
                System.Drawing.FontStyle.Bold);
            this.lblPassword.Location = new System.Drawing.Point(30, 180);
            this.lblPassword.Size = new System.Drawing.Size(110, 25);

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(160, 178);
            this.txtPassword.Size = new System.Drawing.Size(200, 25);
            this.txtPassword.Font = new System.Drawing.Font("Arial", 10F);
            this.txtPassword.PasswordChar = '*';

            // btnSave
            this.btnSave.Text = "Save User";
            this.btnSave.Size = new System.Drawing.Size(120, 38);
            this.btnSave.Location = new System.Drawing.Point(50, 235);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(210, 75, 20);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Arial", 10F,
                System.Drawing.FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnClose
            this.btnClose.Text = "Close";
            this.btnClose.Size = new System.Drawing.Size(120, 38);
            this.btnClose.Location = new System.Drawing.Point(220, 235);
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Arial", 10F);
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Add to form
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDivider);
            this.Controls.Add(this.lblUserRole);
            this.Controls.Add(this.cboUserRole);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);

            // Form properties
            this.Text = "Add New User";
            this.Size = new System.Drawing.Size(420, 330);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
        }
    }
}