namespace BBMS
{
    partial class Patient_Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.Label lblBloodGroup;
        private System.Windows.Forms.ComboBox cboBloodGroup;
        private System.Windows.Forms.Label lblContact;
        private System.Windows.Forms.TextBox txtContactNo;
        private System.Windows.Forms.Label lblHospital;
        private System.Windows.Forms.TextBox txtHospital;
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
            this.lblPatientName = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.lblBloodGroup = new System.Windows.Forms.Label();
            this.cboBloodGroup = new System.Windows.Forms.ComboBox();
            this.lblContact = new System.Windows.Forms.Label();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.lblHospital = new System.Windows.Forms.Label();
            this.txtHospital = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();

            // leftPanel
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(200, 500);

            // rightPanel
            this.rightPanel.BackColor = System.Drawing.Color.DarkRed;
            this.rightPanel.Location = new System.Drawing.Point(680, 0);
            this.rightPanel.Size = new System.Drawing.Size(220, 500);

            // centerPanel
            this.centerPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.centerPanel.Location = new System.Drawing.Point(200, 0);
            this.centerPanel.Size = new System.Drawing.Size(480, 500);

            // lblTitle
            this.lblTitle.Text = "RECIPIENT DETAILS";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblTitle.Size = new System.Drawing.Size(460, 45);
            this.lblTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblPatientName
            this.lblPatientName.Text = "Patient Name";
            this.lblPatientName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblPatientName.ForeColor = System.Drawing.Color.FromArgb(30, 30, 80);
            this.lblPatientName.Location = new System.Drawing.Point(60, 90);
            this.lblPatientName.Size = new System.Drawing.Size(140, 25);

            // txtPatientName
            this.txtPatientName.Location = new System.Drawing.Point(230, 88);
            this.txtPatientName.Size = new System.Drawing.Size(200, 25);

            // lblBloodGroup
            this.lblBloodGroup.Text = "Blood Group";
            this.lblBloodGroup.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblBloodGroup.Location = new System.Drawing.Point(60, 145);
            this.lblBloodGroup.Size = new System.Drawing.Size(140, 25);

            // cboBloodGroup
            this.cboBloodGroup.Location = new System.Drawing.Point(230, 143);
            this.cboBloodGroup.Size = new System.Drawing.Size(200, 25);
            this.cboBloodGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBloodGroup.Items.AddRange(new object[] {
                "A+","A-","B+","B-","O+","O-","AB+","AB-" });

            // lblContact
            this.lblContact.Text = "Contact No.";
            this.lblContact.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblContact.Location = new System.Drawing.Point(60, 200);
            this.lblContact.Size = new System.Drawing.Size(140, 25);

            // txtContactNo
            this.txtContactNo.Location = new System.Drawing.Point(230, 198);
            this.txtContactNo.Size = new System.Drawing.Size(200, 25);

            // lblHospital
            this.lblHospital.Text = "Hospital";
            this.lblHospital.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblHospital.Location = new System.Drawing.Point(60, 255);
            this.lblHospital.Size = new System.Drawing.Size(140, 25);

            // txtHospital
            this.txtHospital.Location = new System.Drawing.Point(230, 253);
            this.txtHospital.Size = new System.Drawing.Size(200, 25);

            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(60, 305);
            this.lblStatus.Size = new System.Drawing.Size(360, 25);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblStatus.Font = new System.Drawing.Font("Arial", 9F);

            // btnSave
            this.btnSave.Text = "Save";
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.Location = new System.Drawing.Point(185, 340);
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // Add to centerPanel
            this.centerPanel.Controls.Add(this.lblTitle);
            this.centerPanel.Controls.Add(this.lblPatientName);
            this.centerPanel.Controls.Add(this.txtPatientName);
            this.centerPanel.Controls.Add(this.lblBloodGroup);
            this.centerPanel.Controls.Add(this.cboBloodGroup);
            this.centerPanel.Controls.Add(this.lblContact);
            this.centerPanel.Controls.Add(this.txtContactNo);
            this.centerPanel.Controls.Add(this.lblHospital);
            this.centerPanel.Controls.Add(this.txtHospital);
            this.centerPanel.Controls.Add(this.lblStatus);
            this.centerPanel.Controls.Add(this.btnSave);

            // Add to form
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.centerPanel);

            // Form properties
            this.Text = "Patient Form";
            this.Size = new System.Drawing.Size(900, 540);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
    }
}