using System.Windows.Forms;

namespace BBMS
{
    partial class Register_form : Form
    {
        private System.ComponentModel.IContainer components = null;

        // Header panel
        private System.Windows.Forms.Panel headerPanel;

        // Title
        private System.Windows.Forms.Label lblTitle;

        // Divider
        private System.Windows.Forms.Label lblDivider;

        // Full Name
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;

        // User Role
        private System.Windows.Forms.Label lblUserRole;
        private System.Windows.Forms.ComboBox cboUserRole;

        // Username
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;

        // Password
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;

        // Confirm Password
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;

        // Hint & Status
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblStatus;

        // Buttons
        private System.Windows.Forms.Button btnCreateAccount;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Instantiate ──────────────────────────────────
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDivider = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblUserRole = new System.Windows.Forms.Label();
            this.cboUserRole = new System.Windows.Forms.ComboBox();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnCreateAccount = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            // ── headerPanel ──────────────────────────────────
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(210, 75, 20);
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(450, 75);

            // ── lblTitle ─────────────────────────────────────
            this.lblTitle.Text = "CREATE NEW ACCOUNT";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Size = new System.Drawing.Size(440, 55);
            this.lblTitle.Location = new System.Drawing.Point(5, 10);

            // ── lblDivider ───────────────────────────────────
            this.lblDivider.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDivider.Size = new System.Drawing.Size(410, 2);
            this.lblDivider.Location = new System.Drawing.Point(20, 88);

            // ── Full Name ─────────────────────────────────────
            this.lblFullName.Text = "Full Name:";
            this.lblFullName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblFullName.Location = new System.Drawing.Point(30, 105);
            this.lblFullName.Size = new System.Drawing.Size(155, 25);

            this.txtFullName.Location = new System.Drawing.Point(200, 103);
            this.txtFullName.Size = new System.Drawing.Size(210, 25);
            this.txtFullName.Font = new System.Drawing.Font("Arial", 10F);

            // ── User Role ─────────────────────────────────────
            this.lblUserRole.Text = "User Role:";
            this.lblUserRole.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblUserRole.Location = new System.Drawing.Point(30, 155);
            this.lblUserRole.Size = new System.Drawing.Size(155, 25);

            this.cboUserRole.Location = new System.Drawing.Point(200, 153);
            this.cboUserRole.Size = new System.Drawing.Size(210, 25);
            this.cboUserRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUserRole.Font = new System.Drawing.Font("Arial", 10F);
            this.cboUserRole.Items.AddRange(new object[] {
                "Admin", "Doctor", "Nurse", "Staff" });

            // ── Username ──────────────────────────────────────
            this.lblUsername.Text = "Username:";
            this.lblUsername.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsername.Location = new System.Drawing.Point(30, 205);
            this.lblUsername.Size = new System.Drawing.Size(155, 25);

            this.txtUsername.Location = new System.Drawing.Point(200, 203);
            this.txtUsername.Size = new System.Drawing.Size(210, 25);
            this.txtUsername.Font = new System.Drawing.Font("Arial", 10F);

            // ── Password ──────────────────────────────────────
            this.lblPassword.Text = "Password:";
            this.lblPassword.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.Location = new System.Drawing.Point(30, 255);
            this.lblPassword.Size = new System.Drawing.Size(155, 25);

            this.txtPassword.Location = new System.Drawing.Point(200, 253);
            this.txtPassword.Size = new System.Drawing.Size(210, 25);
            this.txtPassword.Font = new System.Drawing.Font("Arial", 10F);
            this.txtPassword.PasswordChar = '*';

            // ── Confirm Password ──────────────────────────────
            this.lblConfirmPassword.Text = "Confirm Password:";
            this.lblConfirmPassword.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.Location = new System.Drawing.Point(30, 305);
            this.lblConfirmPassword.Size = new System.Drawing.Size(155, 25);

            this.txtConfirmPassword.Location = new System.Drawing.Point(200, 303);
            this.txtConfirmPassword.Size = new System.Drawing.Size(210, 25);
            this.txtConfirmPassword.Font = new System.Drawing.Font("Arial", 10F);
            this.txtConfirmPassword.PasswordChar = '*';

            // ── lblHint ───────────────────────────────────────
            this.lblHint.Text = "⚠ Password must be at least 6 characters";
            this.lblHint.Font = new System.Drawing.Font("Arial", 8F);
            this.lblHint.ForeColor = System.Drawing.Color.Gray;
            this.lblHint.Location = new System.Drawing.Point(200, 333);
            this.lblHint.Size = new System.Drawing.Size(240, 18);

            // ── lblStatus ─────────────────────────────────────
            this.lblStatus.Location = new System.Drawing.Point(30, 360);
            this.lblStatus.Size = new System.Drawing.Size(390, 22);
            this.lblStatus.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;

            // ── btnCreateAccount ──────────────────────────────
            this.btnCreateAccount.Text = "Create Account";
            this.btnCreateAccount.Size = new System.Drawing.Size(150, 40);
            this.btnCreateAccount.Location = new System.Drawing.Point(50, 395);
            this.btnCreateAccount.BackColor = System.Drawing.Color.FromArgb(210, 75, 20);
            this.btnCreateAccount.ForeColor = System.Drawing.Color.White;
            this.btnCreateAccount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateAccount.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateAccount.Click += new System.EventHandler(this.btnCreateAccount_Click);

            // ── btnBack ───────────────────────────────────────
            this.btnBack.Text = "Back to Login";
            this.btnBack.Size = new System.Drawing.Size(135, 40);
            this.btnBack.Location = new System.Drawing.Point(255, 395);
            this.btnBack.BackColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Arial", 10F);
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // ── Add lblTitle to headerPanel ───────────────────
            this.headerPanel.Controls.Add(this.lblTitle);

            // ── Add all to form ───────────────────────────────
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.lblDivider);
            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblUserRole);
            this.Controls.Add(this.cboUserRole);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmPassword);
            this.Controls.Add(this.txtConfirmPassword);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnCreateAccount);
            this.Controls.Add(this.btnBack);

            // ── Form properties ───────────────────────────────
            this.Text = "Register New Account";
            this.Size = new System.Drawing.Size(470, 490);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
        }
    }
}