namespace BBMS
{
    partial class Search_Donor_form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSearchBlood;
        private System.Windows.Forms.ComboBox cboSearchBlood;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvDonors;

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
            this.lblSearchBlood = new System.Windows.Forms.Label();
            this.cboSearchBlood = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dgvDonors = new System.Windows.Forms.DataGridView();

            // leftPanel
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(200, 560);

            // rightPanel
            this.rightPanel.BackColor = System.Drawing.Color.DarkRed;
            this.rightPanel.Location = new System.Drawing.Point(850, 0);
            this.rightPanel.Size = new System.Drawing.Size(200, 560);

            // centerPanel
            this.centerPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.centerPanel.Location = new System.Drawing.Point(200, 0);
            this.centerPanel.Size = new System.Drawing.Size(650, 560);

            // lblTitle
            this.lblTitle.Text = "SEARCH DONOR";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Size = new System.Drawing.Size(630, 45);
            this.lblTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSearchBlood
            this.lblSearchBlood.Text = "Search Blood:";
            this.lblSearchBlood.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.lblSearchBlood.Location = new System.Drawing.Point(40, 85);
            this.lblSearchBlood.Size = new System.Drawing.Size(130, 28);

            // cboSearchBlood
            this.cboSearchBlood.Location = new System.Drawing.Point(180, 83);
            this.cboSearchBlood.Size = new System.Drawing.Size(180, 28);
            this.cboSearchBlood.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSearchBlood.Items.AddRange(new object[] {
                "All","A+","A-","B+","B-","O+","O-","AB+","AB-" });
            this.cboSearchBlood.SelectedIndex = 0;

            // btnSearch
            this.btnSearch.Text = "Search";
            this.btnSearch.Size = new System.Drawing.Size(90, 30);
            this.btnSearch.Location = new System.Drawing.Point(390, 82);
            this.btnSearch.BackColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // dgvDonors
            this.dgvDonors.Location = new System.Drawing.Point(15, 135);
            this.dgvDonors.Size = new System.Drawing.Size(620, 390);
            this.dgvDonors.ReadOnly = true;
            this.dgvDonors.AllowUserToAddRows = false;
            this.dgvDonors.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonors.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Add to centerPanel
            this.centerPanel.Controls.Add(this.lblTitle);
            this.centerPanel.Controls.Add(this.lblSearchBlood);
            this.centerPanel.Controls.Add(this.cboSearchBlood);
            this.centerPanel.Controls.Add(this.btnSearch);
            this.centerPanel.Controls.Add(this.dgvDonors);

            // Add to form
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.centerPanel);

            // Form properties
            this.Text = "Search Donor";
            this.Size = new System.Drawing.Size(1050, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
    }
}