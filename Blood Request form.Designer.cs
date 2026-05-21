namespace BBMS
{
    partial class Blood_Request_form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel centerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRequestID;
        private System.Windows.Forms.TextBox txtRequestID;
        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.Label lblBloodRequest;
        private System.Windows.Forms.ComboBox cboBloodRequest;
        private System.Windows.Forms.Label lblUnits;
        private System.Windows.Forms.TextBox txtUnits;
        private System.Windows.Forms.Label lblRequestDate;
        private System.Windows.Forms.DateTimePicker dtpRequestDate;
        private System.Windows.Forms.Label lblHospital;
        private System.Windows.Forms.TextBox txtHospitalName;
        private System.Windows.Forms.Button btnSubmit;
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
            this.lblRequestID = new System.Windows.Forms.Label();
            this.txtRequestID = new System.Windows.Forms.TextBox();
            this.lblPatientName = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.lblBloodRequest = new System.Windows.Forms.Label();
            this.cboBloodRequest = new System.Windows.Forms.ComboBox();
            this.lblUnits = new System.Windows.Forms.Label();
            this.txtUnits = new System.Windows.Forms.TextBox();
            this.lblRequestDate = new System.Windows.Forms.Label();
            this.dtpRequestDate = new System.Windows.Forms.DateTimePicker();
            this.lblHospital = new System.Windows.Forms.Label();
            this.txtHospitalName = new System.Windows.Forms.TextBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();

            // leftPanel
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(200, 580);

            // rightPanel
            this.rightPanel.BackColor = System.Drawing.Color.DarkRed;
            this.rightPanel.Location = new System.Drawing.Point(680, 0);
            this.rightPanel.Size = new System.Drawing.Size(220, 580);

            // centerPanel
            this.centerPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.centerPanel.Location = new System.Drawing.Point(200, 0);
            this.centerPanel.Size = new System.Drawing.Size(480, 580);

            // lblTitle
            this.lblTitle.Text = "REQUEST DETAILS";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Size = new System.Drawing.Size(460, 45);
            this.lblTitle.Location = new System.Drawing.Point(10, 15);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblRequestID
            this.lblRequestID.Text = "Request ID:";
            this.lblRequestID.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblRequestID.Location = new System.Drawing.Point(60, 80);
            this.lblRequestID.Size = new System.Drawing.Size(140, 25);

            // txtRequestID
            this.txtRequestID.Location = new System.Drawing.Point(230, 78);
            this.txtRequestID.Size = new System.Drawing.Size(200, 25);
            this.txtRequestID.ReadOnly = true;

            // lblPatientName
            this.lblPatientName.Text = "Patient Name:";
            this.lblPatientName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblPatientName.Location = new System.Drawing.Point(60, 130);
            this.lblPatientName.Size = new System.Drawing.Size(140, 25);

            // txtPatientName
            this.txtPatientName.Location = new System.Drawing.Point(230, 128);
            this.txtPatientName.Size = new System.Drawing.Size(200, 25);

            // lblBloodRequest
            this.lblBloodRequest.Text = "Blood Request:";
            this.lblBloodRequest.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblBloodRequest.Location = new System.Drawing.Point(60, 180);
            this.lblBloodRequest.Size = new System.Drawing.Size(140, 25);

            // cboBloodRequest
            this.cboBloodRequest.Location = new System.Drawing.Point(230, 178);
            this.cboBloodRequest.Size = new System.Drawing.Size(200, 25);
            this.cboBloodRequest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBloodRequest.Items.AddRange(new object[] {
                "A+","A-","B+","B-","O+","O-","AB+","AB-" });

            // lblUnits
            this.lblUnits.Text = "Units:";
            this.lblUnits.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblUnits.Location = new System.Drawing.Point(60, 230);
            this.lblUnits.Size = new System.Drawing.Size(140, 25);

            // txtUnits
            this.txtUnits.Location = new System.Drawing.Point(230, 228);
            this.txtUnits.Size = new System.Drawing.Size(200, 25);

            // lblRequestDate
            this.lblRequestDate.Text = "Request Date:";
            this.lblRequestDate.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblRequestDate.Location = new System.Drawing.Point(60, 280);
            this.lblRequestDate.Size = new System.Drawing.Size(140, 25);

            // dtpRequestDate
            this.dtpRequestDate.Location = new System.Drawing.Point(230, 278);
            this.dtpRequestDate.Size = new System.Drawing.Size(200, 25);
            this.dtpRequestDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // lblHospital
            this.lblHospital.Text = "Hospital Name:";
            this.lblHospital.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblHospital.Location = new System.Drawing.Point(60, 330);
            this.lblHospital.Size = new System.Drawing.Size(140, 25);

            // txtHospitalName
            this.txtHospitalName.Location = new System.Drawing.Point(230, 328);
            this.txtHospitalName.Size = new System.Drawing.Size(200, 25);

            // lblStatus
            this.lblStatus.Location = new System.Drawing.Point(60, 380);
            this.lblStatus.Size = new System.Drawing.Size(360, 25);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkGreen;

            // btnSubmit
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.Size = new System.Drawing.Size(110, 38);
            this.btnSubmit.Location = new System.Drawing.Point(185, 415);
            this.btnSubmit.BackColor = System.Drawing.Color.White;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // Add to centerPanel
            this.centerPanel.Controls.Add(this.lblTitle);
            this.centerPanel.Controls.Add(this.lblRequestID);
            this.centerPanel.Controls.Add(this.txtRequestID);
            this.centerPanel.Controls.Add(this.lblPatientName);
            this.centerPanel.Controls.Add(this.txtPatientName);
            this.centerPanel.Controls.Add(this.lblBloodRequest);
            this.centerPanel.Controls.Add(this.cboBloodRequest);
            this.centerPanel.Controls.Add(this.lblUnits);
            this.centerPanel.Controls.Add(this.txtUnits);
            this.centerPanel.Controls.Add(this.lblRequestDate);
            this.centerPanel.Controls.Add(this.dtpRequestDate);
            this.centerPanel.Controls.Add(this.lblHospital);
            this.centerPanel.Controls.Add(this.txtHospitalName);
            this.centerPanel.Controls.Add(this.lblStatus);
            this.centerPanel.Controls.Add(this.btnSubmit);

            // Add to form
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.centerPanel);

            // Form properties
            this.Text = "Blood Request";
            this.Size = new System.Drawing.Size(900, 620);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }
    }
}