namespace BBMS
{
    partial class Blood_Stock_Form
    {
        private System.ComponentModel.IContainer components = null;

        // Side panels
        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Panel centerPanel;

        // Title
        private System.Windows.Forms.Label lblTitle;

        // Blood Group Cards — Row 1
        private System.Windows.Forms.Panel cardAP;
        private System.Windows.Forms.Panel cardAN;
        private System.Windows.Forms.Panel cardBP;
        private System.Windows.Forms.Panel cardBN;

        // Blood Group Cards — Row 2
        private System.Windows.Forms.Panel cardOP;
        private System.Windows.Forms.Panel cardON;
        private System.Windows.Forms.Panel cardABP;
        private System.Windows.Forms.Panel cardABN;

        // Labels inside cards
        private System.Windows.Forms.Label lblAP;
        private System.Windows.Forms.Label lblAN;
        private System.Windows.Forms.Label lblBP;
        private System.Windows.Forms.Label lblBN;
        private System.Windows.Forms.Label lblOP;
        private System.Windows.Forms.Label lblON;
        private System.Windows.Forms.Label lblABP;
        private System.Windows.Forms.Label lblABN;

        // Units TextBoxes inside cards
        private System.Windows.Forms.TextBox txtAP;
        private System.Windows.Forms.TextBox txtAN;
        private System.Windows.Forms.TextBox txtBP;
        private System.Windows.Forms.TextBox txtBN;
        private System.Windows.Forms.TextBox txtOP;
        private System.Windows.Forms.TextBox txtON;
        private System.Windows.Forms.TextBox txtABP;
        private System.Windows.Forms.TextBox txtABN;

        // Units labels inside cards
        private System.Windows.Forms.Label lblUnitsAP;
        private System.Windows.Forms.Label lblUnitsAN;
        private System.Windows.Forms.Label lblUnitsBP;
        private System.Windows.Forms.Label lblUnitsBN;
        private System.Windows.Forms.Label lblUnitsOP;
        private System.Windows.Forms.Label lblUnitsON;
        private System.Windows.Forms.Label lblUnitsABP;
        private System.Windows.Forms.Label lblUnitsABN;

        // Drop emoji labels
        private System.Windows.Forms.Label lblDropAP;
        private System.Windows.Forms.Label lblDropAN;
        private System.Windows.Forms.Label lblDropBP;
        private System.Windows.Forms.Label lblDropBN;
        private System.Windows.Forms.Label lblDropOP;
        private System.Windows.Forms.Label lblDropON;
        private System.Windows.Forms.Label lblDropABP;
        private System.Windows.Forms.Label lblDropABN;

        // Bottom controls
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblStockID;
        private System.Windows.Forms.TextBox txtStockID;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.DataGridView dgvStock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Instantiate all controls ─────────────────────
            this.leftPanel = new System.Windows.Forms.Panel();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.centerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();

            // Cards
            this.cardAP = new System.Windows.Forms.Panel();
            this.cardAN = new System.Windows.Forms.Panel();
            this.cardBP = new System.Windows.Forms.Panel();
            this.cardBN = new System.Windows.Forms.Panel();
            this.cardOP = new System.Windows.Forms.Panel();
            this.cardON = new System.Windows.Forms.Panel();
            this.cardABP = new System.Windows.Forms.Panel();
            this.cardABN = new System.Windows.Forms.Panel();

            // Group name labels
            this.lblAP = new System.Windows.Forms.Label();
            this.lblAN = new System.Windows.Forms.Label();
            this.lblBP = new System.Windows.Forms.Label();
            this.lblBN = new System.Windows.Forms.Label();
            this.lblOP = new System.Windows.Forms.Label();
            this.lblON = new System.Windows.Forms.Label();
            this.lblABP = new System.Windows.Forms.Label();
            this.lblABN = new System.Windows.Forms.Label();

            // Drop emoji labels
            this.lblDropAP = new System.Windows.Forms.Label();
            this.lblDropAN = new System.Windows.Forms.Label();
            this.lblDropBP = new System.Windows.Forms.Label();
            this.lblDropBN = new System.Windows.Forms.Label();
            this.lblDropOP = new System.Windows.Forms.Label();
            this.lblDropON = new System.Windows.Forms.Label();
            this.lblDropABP = new System.Windows.Forms.Label();
            this.lblDropABN = new System.Windows.Forms.Label();

            // "Units:" labels
            this.lblUnitsAP = new System.Windows.Forms.Label();
            this.lblUnitsAN = new System.Windows.Forms.Label();
            this.lblUnitsBP = new System.Windows.Forms.Label();
            this.lblUnitsBN = new System.Windows.Forms.Label();
            this.lblUnitsOP = new System.Windows.Forms.Label();
            this.lblUnitsON = new System.Windows.Forms.Label();
            this.lblUnitsABP = new System.Windows.Forms.Label();
            this.lblUnitsABN = new System.Windows.Forms.Label();

            // Units textboxes
            this.txtAP = new System.Windows.Forms.TextBox();
            this.txtAN = new System.Windows.Forms.TextBox();
            this.txtBP = new System.Windows.Forms.TextBox();
            this.txtBN = new System.Windows.Forms.TextBox();
            this.txtOP = new System.Windows.Forms.TextBox();
            this.txtON = new System.Windows.Forms.TextBox();
            this.txtABP = new System.Windows.Forms.TextBox();
            this.txtABN = new System.Windows.Forms.TextBox();

            // Bottom row
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblStockID = new System.Windows.Forms.Label();
            this.txtStockID = new System.Windows.Forms.TextBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.dgvStock = new System.Windows.Forms.DataGridView();

            // ── leftPanel ────────────────────────────────────
            this.leftPanel.BackColor = System.Drawing.Color.DarkRed;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Size = new System.Drawing.Size(190, 680);

            // ── rightPanel ───────────────────────────────────
            this.rightPanel.BackColor = System.Drawing.Color.DarkRed;
            this.rightPanel.Location = new System.Drawing.Point(910, 0);
            this.rightPanel.Size = new System.Drawing.Size(190, 680);

            // ── centerPanel ──────────────────────────────────
            this.centerPanel.BackColor = System.Drawing.Color.FromArgb(180, 180, 180);
            this.centerPanel.Location = new System.Drawing.Point(190, 0);
            this.centerPanel.Size = new System.Drawing.Size(720, 680);

            // ── lblTitle ─────────────────────────────────────
            this.lblTitle.Text = "BLOOD STOCK";
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Size = new System.Drawing.Size(700, 45);
            this.lblTitle.Location = new System.Drawing.Point(10, 10);

            // ── Helper: Build one card ────────────────────────
            // Row 1: y=65,  Row 2: y=210
            // Cols:  x = 30, 195, 360, 525
            BuildCard(this.cardAP, this.lblAP, "A+", this.lblDropAP,
                      this.lblUnitsAP, this.txtAP,
                      new System.Drawing.Point(30, 65));

            BuildCard(this.cardAN, this.lblAN, "A-", this.lblDropAN,
                      this.lblUnitsAN, this.txtAN,
                      new System.Drawing.Point(195, 65));

            BuildCard(this.cardBP, this.lblBP, "B+", this.lblDropBP,
                      this.lblUnitsBP, this.txtBP,
                      new System.Drawing.Point(360, 65));

            BuildCard(this.cardBN, this.lblBN, "B-", this.lblDropBN,
                      this.lblUnitsBN, this.txtBN,
                      new System.Drawing.Point(525, 65));

            BuildCard(this.cardOP, this.lblOP, "O+", this.lblDropOP,
                      this.lblUnitsOP, this.txtOP,
                      new System.Drawing.Point(30, 215));

            BuildCard(this.cardON, this.lblON, "O-", this.lblDropON,
                      this.lblUnitsON, this.txtON,
                      new System.Drawing.Point(195, 215));

            BuildCard(this.cardABP, this.lblABP, "AB+", this.lblDropABP,
                      this.lblUnitsABP, this.txtABP,
                      new System.Drawing.Point(360, 215));

            BuildCard(this.cardABN, this.lblABN, "AB-", this.lblDropABN,
                      this.lblUnitsABN, this.txtABN,
                      new System.Drawing.Point(525, 215));

            // ── btnAdd ───────────────────────────────────────
            this.btnAdd.Text = "Add";
            this.btnAdd.Size = new System.Drawing.Size(90, 35);
            this.btnAdd.Location = new System.Drawing.Point(30, 385);
            this.btnAdd.BackColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // ── lblStockID ───────────────────────────────────
            this.lblStockID.Text = "Stock ID:";
            this.lblStockID.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblStockID.ForeColor = System.Drawing.Color.White;
            this.lblStockID.Location = new System.Drawing.Point(240, 390);
            this.lblStockID.Size = new System.Drawing.Size(80, 25);

            // ── txtStockID ───────────────────────────────────
            this.txtStockID.Location = new System.Drawing.Point(330, 388);
            this.txtStockID.Size = new System.Drawing.Size(110, 25);

            // ── btnUpdate ────────────────────────────────────
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Size = new System.Drawing.Size(90, 35);
            this.btnUpdate.Location = new System.Drawing.Point(600, 385);
            this.btnUpdate.BackColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // ── dgvStock ─────────────────────────────────────
            this.dgvStock.Location = new System.Drawing.Point(15, 435);
            this.dgvStock.Size = new System.Drawing.Size(690, 220);
            this.dgvStock.ReadOnly = true;
            this.dgvStock.AllowUserToAddRows = false;
            this.dgvStock.BackgroundColor = System.Drawing.Color.White;
            this.dgvStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStock.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvStock.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStock_CellClick);

            // ── Add cards to centerPanel ──────────────────────
            this.centerPanel.Controls.Add(this.lblTitle);
            this.centerPanel.Controls.Add(this.cardAP);
            this.centerPanel.Controls.Add(this.cardAN);
            this.centerPanel.Controls.Add(this.cardBP);
            this.centerPanel.Controls.Add(this.cardBN);
            this.centerPanel.Controls.Add(this.cardOP);
            this.centerPanel.Controls.Add(this.cardON);
            this.centerPanel.Controls.Add(this.cardABP);
            this.centerPanel.Controls.Add(this.cardABN);
            this.centerPanel.Controls.Add(this.btnAdd);
            this.centerPanel.Controls.Add(this.lblStockID);
            this.centerPanel.Controls.Add(this.txtStockID);
            this.centerPanel.Controls.Add(this.btnUpdate);
            this.centerPanel.Controls.Add(this.dgvStock);

            // ── Add to form ───────────────────────────────────
            this.Controls.Add(this.leftPanel);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.centerPanel);

            // ── Form properties ───────────────────────────────
            this.Text = "Blood Stock";
            this.Size = new System.Drawing.Size(1100, 720);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
        }

        // ── Helper method — builds one blood group card ───────
        private void BuildCard(
            System.Windows.Forms.Panel card,
            System.Windows.Forms.Label lblName,
            string groupText,
            System.Windows.Forms.Label lblDrop,
            System.Windows.Forms.Label lblUnits,
            System.Windows.Forms.TextBox tbUnits,
            System.Drawing.Point location)
        {
            // Card panel
            card.Size = new System.Drawing.Size(150, 120);
            card.Location = location;
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // Blood group name label
            lblName.Text = groupText;
            lblName.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            lblName.Location = new System.Drawing.Point(8, 8);
            lblName.Size = new System.Drawing.Size(70, 30);

            // Blood drop emoji
            lblDrop.Text = "🩸";
            lblDrop.Font = new System.Drawing.Font("Segoe UI Emoji", 16F);
            lblDrop.Location = new System.Drawing.Point(95, 2);
            lblDrop.Size = new System.Drawing.Size(45, 40);

            // "Units:" label
            lblUnits.Text = "Units:";
            lblUnits.Font = new System.Drawing.Font("Arial", 9F);
            lblUnits.Location = new System.Drawing.Point(8, 65);
            lblUnits.Size = new System.Drawing.Size(45, 20);

            // Units value textbox
            tbUnits.Location = new System.Drawing.Point(58, 63);
            tbUnits.Size = new System.Drawing.Size(80, 20);
            tbUnits.ReadOnly = true;
            tbUnits.BackColor = System.Drawing.Color.WhiteSmoke;
            tbUnits.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);

            // Add to card
            card.Controls.Add(lblName);
            card.Controls.Add(lblDrop);
            card.Controls.Add(lblUnits);
            card.Controls.Add(tbUnits);
        }
    }
}