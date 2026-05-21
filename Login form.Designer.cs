namespace BBMS
{
    partial class login_form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.TextBox txtUserRole;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblRegisterHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.leftPanel = new System.Windows.Forms.Panel();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtUserRole = new System.Windows.Forms.TextBox();
            this.lblUser = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblPass = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblRegisterHint = new System.Windows.Forms.Label();

            // ── leftPanel ────────────────────────────
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(320, 430);

            // ── rightPanel ───────────────────────────
            this.rightPanel.BackColor = System.Drawing.Color.FromArgb(210, 75, 20);
            this.rightPanel.Location = new System.Drawing.Point(320, 0);
            this.rightPanel.Size = new System.Drawing.Size(380, 430);

            // ── lblTitle ─────────────────────────────
            this.lblTitle.Text = "Blood Bank Management System";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Size = new System.Drawing.Size(350, 55);
            this.lblTitle.Location = new System.Drawing.Point(10, 25);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ── lblRole ──────────────────────────────
            this.lblRole.Text = "User Role:";
            this.lblRole.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.White;
            this.lblRole.Location = new System.Drawing.Point(20, 110);
            this.lblRole.Size = new System.Drawing.Size(100, 25);

            // ── txtUserRole ──────────────────────────
            this.txtUserRole.Location = new System.Drawing.Point(130, 108);
            this.txtUserRole.Size = new System.Drawing.Size(200, 25);

            // ── lblUser ──────────────────────────────
            this.lblUser.Text = "Username:";
            this.lblUser.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.White;
            this.lblUser.Location = new System.Drawing.Point(20, 160);
            this.lblUser.Size = new System.Drawing.Size(100, 25);

            // ── txtUsername ──────────────────────────
            this.txtUsername.Location = new System.Drawing.Point(130, 158);
            this.txtUsername.Size = new System.Drawing.Size(200, 25);

            // ── lblPass ──────────────────────────────
            this.lblPass.Text = "Password:";
            this.lblPass.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.White;
            this.lblPass.Location = new System.Drawing.Point(20, 210);
            this.lblPass.Size = new System.Drawing.Size(100, 25);

            // ── txtPassword ──────────────────────────
            this.txtPassword.Location = new System.Drawing.Point(130, 208);
            this.txtPassword.Size = new System.Drawing.Size(200, 25);
            this.txtPassword.PasswordChar = '*';

            // ── btnExit ──────────────────────────────
            this.btnExit.Text = "Exit";
            this.btnExit.Size = new System.Drawing.Size(80, 35);
            this.btnExit.Location = new System.Drawing.Point(60, 275);
            this.btnExit.BackColor = System.Drawing.Color.White;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // ── btnLogin ─────────────────────────────
            this.btnLogin.Text = "Login";
            this.btnLogin.Size = new System.Drawing.Size(80, 35);
            this.btnLogin.Location = new System.Drawing.Point(200, 275);
            this.btnLogin.BackColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // ── lblRegisterHint ──────────────────────
            this.lblRegisterHint.Text = "Don't have an account?";
            this.lblRegisterHint.ForeColor = System.Drawing.Color.White;
            this.lblRegisterHint.Font = new System.Drawing.Font("Arial", 8F);
            this.lblRegisterHint.Location = new System.Drawing.Point(90, 325);
            this.lblRegisterHint.Size = new System.Drawing.Size(180, 20);

            // ── btnRegister ──────────────────────────
            this.btnRegister.Text = "Register";
            this.btnRegister.Size = new System.Drawing.Size(160, 35);
            this.btnRegister.Location = new System.Drawing.Point(90, 348);
            this.btnRegister.BackColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // ── Add controls to panels ───────────────
            this.rightPanel.Controls.Add(this.lblTitle);
            this.rightPanel.Controls.Add(this.lblRole);
            this.rightPanel.Controls.Add(this.txtUserRole);
            this.rightPanel.Controls.Add(this.lblUser);
            this.rightPanel.Controls.Add(this.txtUsername);
            this.rightPanel.Controls.Add(this.lblPass);
            this.rightPanel.Controls.Add(this.txtPassword);
            this.rightPanel.Controls.Add(this.btnExit);
            this.rightPanel.Controls.Add(this.btnLogin);
            this.rightPanel.Controls.Add(this.lblRegisterHint);
            this.rightPanel.Controls.Add(this.btnRegister);

            // ── Add panels to form ───────────────────
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);

            // ── Form properties ──────────────────────
            this.Text = "Blood Bank Management System - Login";
            this.Size = new System.Drawing.Size(700, 460);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
    }
}