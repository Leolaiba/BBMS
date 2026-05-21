namespace BBMS
{
    partial class Report_form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDonors;
        private System.Windows.Forms.TabPage tabRequests;
        private System.Windows.Forms.DataGridView dgvDonors;
        private System.Windows.Forms.DataGridView dgvRequests;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnPrint;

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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDonors = new System.Windows.Forms.TabPage();
            this.tabRequests = new System.Windows.Forms.TabPage();
            this.dgvDonors = new System.Windows.Forms.DataGridView();
            this.dgvRequests = new System.Windows.Forms.DataGridView();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();

            // leftPanel
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(200, 660);

            // rightPanel
            this.rightPanel.BackColor = System.Drawing.Color.DarkRed;
            this.rightPanel.Location = new System.Drawing.Point(900, 0);
            this.rightPanel.Size = new System.Drawing.Size(200, 660);

            // centerPanel
            this.centerPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.centerPanel.Location = new System.Drawing.Point(200, 0);
            this.centerPanel.Size = new System.Drawing.Size(700, 660);

            // lblTitle
            this.lblTitle.Text = "REPORTS";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Size = new System.Drawing.Size(680, 45);
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // dgvDonors
            this.dgvDonors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonors.ReadOnly = true;
            this.dgvDonors.AllowUserToAddRows = false;
            this.dgvDonors.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // dgvRequests
            this.dgvRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // tabDonors
            this.tabDonors.Text = "Donor Report";
            this.tabDonors.Controls.Add(this.dgvDonors);

            // tabRequests
            this.tabRequests.Text = "Blood Request Report";
            this.tabRequests.Controls.Add(this.dgvRequests);

            // tabControl
            this.tabControl.Location = new System.Drawing.Point(10, 60);
            this.tabControl.Size = new System.Drawing.Size(680, 530);
            this.tabControl.Font = new System.Drawing.Font("Arial", 10F);
            this.tabControl.TabPages.Add(this.tabDonors);
            this.tabControl.TabPages.Add(this.tabRequests);

            // btnExport
            this.btnExport.Text = "Export";
            this.btnExport.Size = new System.Drawing.Size(110, 38);
            this.btnExport.Location = new System.Drawing.Point(150, 605);
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // btnPrint
            this.btnPrint.Text = "Print";
            this.btnPrint.Size = new System.Drawing.Size(110, 38);
            this.btnPrint.Location = new System.Drawing.Point(440, 605);
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);

            // Add to centerPanel
            this.centerPanel.Controls.Add(this.lblTitle);
            this.centerPanel.Controls.Add(this.tabControl);
            this.centerPanel.Controls.Add(this.btnExport);
            this.centerPanel.Controls.Add(this.btnPrint);

            // Add to form
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.centerPanel);

            // Form properties
            this.Text = "Reports";
            this.Size = new System.Drawing.Size(1100, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
    }
}