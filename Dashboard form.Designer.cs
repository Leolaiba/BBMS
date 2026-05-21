namespace BBMS
{
    partial class Dashboard_form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnDonor;
        private System.Windows.Forms.Button btnPatient;
        private System.Windows.Forms.Button btnRequest;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnLogout;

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
            this.centerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnDonor = new System.Windows.Forms.Button();
            this.btnPatient = new System.Windows.Forms.Button();
            this.btnRequest = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();

            // leftPanel
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(200, 520);

            // rightPanel
            this.rightPanel.BackColor = System.Drawing.Color.DarkRed;
            this.rightPanel.Location = new System.Drawing.Point(700, 0);
            this.rightPanel.Size = new System.Drawing.Size(200, 520);

            // centerPanel
            this.centerPanel.BackColor = System.Drawing.Color.FromArgb(210, 75, 20);
            this.centerPanel.Location = new System.Drawing.Point(200, 0);
            this.centerPanel.Size = new System.Drawing.Size(500, 520);

            // lblTitle
            this.lblTitle.Text = "DASHBOARD";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Size = new System.Drawing.Size(480, 55);
            this.lblTitle.Location = new System.Drawing.Point(10, 20);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnDonor
            this.btnDonor.Text = "Register\nDonor";
            this.btnDonor.Size = new System.Drawing.Size(105, 70);
            this.btnDonor.Location = new System.Drawing.Point(30, 110);
            this.btnDonor.BackColor = System.Drawing.Color.White;
            this.btnDonor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonor.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnDonor.Click += new System.EventHandler(this.btnDonor_Click);

            // btnPatient
            this.btnPatient.Text = "Register\nPatient";
            this.btnPatient.Size = new System.Drawing.Size(105, 70);
            this.btnPatient.Location = new System.Drawing.Point(150, 110);
            this.btnPatient.BackColor = System.Drawing.Color.White;
            this.btnPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatient.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnPatient.Click += new System.EventHandler(this.btnPatient_Click);

            // btnRequest
            this.btnRequest.Text = "Request\nBlood";
            this.btnRequest.Size = new System.Drawing.Size(105, 70);
            this.btnRequest.Location = new System.Drawing.Point(270, 110);
            this.btnRequest.BackColor = System.Drawing.Color.White;
            this.btnRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequest.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnRequest.Click += new System.EventHandler(this.btnRequest_Click);

            // btnReports
            this.btnReports.Text = "Reports";
            this.btnReports.Size = new System.Drawing.Size(105, 70);
            this.btnReports.Location = new System.Drawing.Point(390, 110);
            this.btnReports.BackColor = System.Drawing.Color.White;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // btnStock
            this.btnStock.Text = "Blood\nStock";
            this.btnStock.Size = new System.Drawing.Size(105, 70);
            this.btnStock.Location = new System.Drawing.Point(80, 250);
            this.btnStock.BackColor = System.Drawing.Color.White;
            this.btnStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStock.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);

            // btnSearch
            this.btnSearch.Text = "Search\nDonor";
            this.btnSearch.Size = new System.Drawing.Size(105, 70);
            this.btnSearch.Location = new System.Drawing.Point(210, 250);
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // btnAddUser
            this.btnAddUser.Text = "Add\nUser";
            this.btnAddUser.Size = new System.Drawing.Size(105, 70);
            this.btnAddUser.Location = new System.Drawing.Point(330, 250);
            this.btnAddUser.BackColor = System.Drawing.Color.White;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);

            // btnLogout
            this.btnLogout.Text = "Logout";
            this.btnLogout.Size = new System.Drawing.Size(105, 70);
            this.btnLogout.Location = new System.Drawing.Point(210, 380);
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // Add to centerPanel
            this.centerPanel.Controls.Add(this.lblTitle);
            this.centerPanel.Controls.Add(this.btnDonor);
            this.centerPanel.Controls.Add(this.btnPatient);
            this.centerPanel.Controls.Add(this.btnRequest);
            this.centerPanel.Controls.Add(this.btnReports);
            this.centerPanel.Controls.Add(this.btnStock);
            this.centerPanel.Controls.Add(this.btnSearch);
            this.centerPanel.Controls.Add(this.btnAddUser);
            this.centerPanel.Controls.Add(this.btnLogout);

            // Add to form
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.centerPanel);

            // Form properties
            this.Text = "Dashboard";
            this.Size = new System.Drawing.Size(900, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
    }
}