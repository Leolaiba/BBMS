namespace BBMS
{
    partial class Donor_Registration_form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDonorID;
        private System.Windows.Forms.TextBox txtDonorID;
        private System.Windows.Forms.Label lblDonorName;
        private System.Windows.Forms.TextBox txtDonorName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.DateTimePicker dtpAge;
        private System.Windows.Forms.Label lblBloodGroup;
        private System.Windows.Forms.ComboBox cboBloodGroup;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.ComboBox cboGender;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContactNo;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblStatus;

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
            this.lblDonorID = new System.Windows.Forms.Label();
            this.txtDonorID = new System.Windows.Forms.TextBox();
            this.lblDonorName = new System.Windows.Forms.Label();
            this.txtDonorName = new System.Windows.Forms.TextBox();
            this.lblAge = new System.Windows.Forms.Label();
            this.dtpAge = new System.Windows.Forms.DateTimePicker();
            this.lblBloodGroup = new System.Windows.Forms.Label();
            this.cboBloodGroup = new System.Windows.Forms.ComboBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.cboGender = new System.Windows.Forms.ComboBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();

            // leftPanel
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(200, 600);

            // rightPanel
            this.rightPanel.BackColor = System.Drawing.Color.DarkRed;
            this.rightPanel.Location = new System.Drawing.Point(700, 0);
            this.rightPanel.Size = new System.Drawing.Size(200, 600);

            // centerPanel
            this.centerPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.centerPanel.Location = new System.Drawing.Point(200, 0);
            this.centerPanel.Size = new System.Drawing.Size(500, 600);

            // lblTitle
            this.lblTitle.Text = "DONOR REGISTRATION FORM";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblTitle.Size = new System.Drawing.Size(480, 45);
            this.lblTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblDonorID
            this.lblDonorID.Text = "Donor ID:";
            this.lblDonorID.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblDonorID.Location = new System.Drawing.Point(60, 80);
            this.lblDonorID.Size = new System.Drawing.Size(130, 25);

            // txtDonorID
            this.txtDonorID.Location = new System.Drawing.Point(220, 78);
            this.txtDonorID.Size = new System.Drawing.Size(200, 25);
            this.txtDonorID.ReadOnly = true;

            // lblDonorName
            this.lblDonorName.Text = "Donor Name:";
            this.lblDonorName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblDonorName.Location = new System.Drawing.Point(60, 130);
            this.lblDonorName.Size = new System.Drawing.Size(130, 25);

            // txtDonorName
            this.txtDonorName.Location = new System.Drawing.Point(220, 128);
            this.txtDonorName.Size = new System.Drawing.Size(200, 25);

            // lblAge
            this.lblAge.Text = "Age (DOB):";
            this.lblAge.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAge.Location = new System.Drawing.Point(60, 180);
            this.lblAge.Size = new System.Drawing.Size(130, 25);

            // dtpAge
            this.dtpAge.Location = new System.Drawing.Point(220, 178);
            this.dtpAge.Size = new System.Drawing.Size(200, 25);
            this.dtpAge.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpAge.MaxDate = System.DateTime.Today;

            // lblBloodGroup
            this.lblBloodGroup.Text = "Blood Group:";
            this.lblBloodGroup.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblBloodGroup.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblBloodGroup.Location = new System.Drawing.Point(60, 230);
            this.lblBloodGroup.Size = new System.Drawing.Size(130, 25);

            // cboBloodGroup
            this.cboBloodGroup.Location = new System.Drawing.Point(220, 228);
            this.cboBloodGroup.Size = new System.Drawing.Size(200, 25);
            this.cboBloodGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBloodGroup.Items.AddRange(new object[] {
                "A+","A-","B+","B-","O+","O-","AB+","AB-" });

            // lblGender
            this.lblGender.Text = "Gender:";
            this.lblGender.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblGender.Location = new System.Drawing.Point(60, 280);
            this.lblGender.Size = new System.Drawing.Size(130, 25);

            // cboGender
            this.cboGender.Location = new System.Drawing.Point(220, 278);
            this.cboGender.Size = new System.Drawing.Size(200, 25);
            this.cboGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGender.Items.AddRange(new object[] { "Male", "Female", "Other" });

            // lblContact
            this.lblContact.Text = "Contact No.:";
            this.lblContact.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblContact.Location = new System.Drawing.Point(60, 330);
            this.lblContact.Size = new System.Drawing.Size(130, 25);

            // txtContactNo
            this.txtContactNo.Location = new System.Drawing.Point(220, 328);
            this.txtContactNo.Size = new System.Drawing.Size(200, 25);

            // lblAddress
            this.lblAddress.Text = "Address:";
            this.lblAddress.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblAddress.Location = new System.Drawing.Point(60, 380);
            this.lblAddress.Size = new System.Drawing.Size(130, 25);

            // txtAddress
            this.txtAddress.Location = new System.Drawing.Point(220, 378);
            this.txtAddress.Size = new System.Drawing.Size(200, 55);
            this.txtAddress.Multiline = true;
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(60, 448);
            this.lblStatus.Size = new System.Drawing.Size(380, 25);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatus.Font = new System.Drawing.Font("Arial", 9F);

            // btnSave
            this.btnSave.Text = "Save";
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.Location = new System.Drawing.Point(195, 480);
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // Add to centerPanel
            this.centerPanel.Controls.Add(this.lblTitle);
            this.centerPanel.Controls.Add(this.lblDonorID);
            this.centerPanel.Controls.Add(this.txtDonorID);
            this.centerPanel.Controls.Add(this.lblDonorName);
            this.centerPanel.Controls.Add(this.txtDonorName);
            this.centerPanel.Controls.Add(this.lblAge);
            this.centerPanel.Controls.Add(this.dtpAge);
            this.centerPanel.Controls.Add(this.lblBloodGroup);
            this.centerPanel.Controls.Add(this.cboBloodGroup);
            this.centerPanel.Controls.Add(this.lblGender);
            this.centerPanel.Controls.Add(this.cboGender);
            this.centerPanel.Controls.Add(this.lblContact);
            this.centerPanel.Controls.Add(this.txtContactNo);
            this.centerPanel.Controls.Add(this.lblAddress);
            this.centerPanel.Controls.Add(this.txtAddress);
            this.centerPanel.Controls.Add(this.lblStatus);
            this.centerPanel.Controls.Add(this.btnSave);

            // Add to form
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.centerPanel);

            // Form properties
            this.Text = "Donor Registration";
            this.Size = new System.Drawing.Size(900, 640);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
    }
}