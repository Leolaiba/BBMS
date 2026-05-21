using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.Data.SqlClient;

namespace BBMS
{
    public partial class Blood_Stock_Form : Form
    {
        // Map blood group → its TextBox on the card
        private Dictionary<string, TextBox> unitBoxes;

        public Blood_Stock_Form()
        {
            InitializeComponent();
            MapUnitBoxes();
            LoadStock();
        }

        // ── Connect each blood group to its TextBox ───────────
        private void MapUnitBoxes()
        {
            unitBoxes = new Dictionary<string, TextBox>
            {
                { "A+",  txtAP  },
                { "A-",  txtAN  },
                { "B+",  txtBP  },
                { "B-",  txtBN  },
                { "O+",  txtOP  },
                { "O-",  txtON  },
                { "AB+", txtABP },
                { "AB-", txtABN }
            };
        }

        // ── Load stock from database into cards + grid ────────
        private void LoadStock()
        {
            try
            {
                DataTable dt = DBHelper.ExecuteQuery(
                    "SELECT StockID, BloodGroup, Units " +
                    "FROM BloodStock ORDER BY BloodGroup");

                dgvStock.DataSource = dt;

                // Fill each card's TextBox
                foreach (DataRow row in dt.Rows)
                {
                    string bg = row["BloodGroup"].ToString();
                    string units = row["Units"].ToString();
                    if (unitBoxes.ContainsKey(bg))
                        unitBoxes[bg].Text = units;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Add button — manually increase stock ──────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStockID.Text))
            {
                MessageBox.Show("Enter Stock ID to add units.",
                    "Validation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStockID.Text, out int sid))
            {
                MessageBox.Show("Enter a valid numeric Stock ID.",
                    "Validation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get blood group for this stock ID
                string getQ = "SELECT BloodGroup FROM BloodStock " +
                              "WHERE StockID = @ID";
                string bg = "";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(getQ, con))
                {
                    cmd.Parameters.AddWithValue("@ID", sid);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("Stock ID not found.",
                            "Not Found", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                    bg = result.ToString();
                }

                // Add 1 unit
                string addQ = "UPDATE BloodStock SET Units = Units + 1 " +
                              "WHERE StockID = @ID";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(addQ, con))
                {
                    cmd.Parameters.AddWithValue("@ID", sid);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("1 unit added to " + bg + " successfully!",
                    "Success", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Update button — set specific unit count ───────────
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStockID.Text, out int sid))
            {
                MessageBox.Show("Enter a valid Stock ID.",
                    "Validation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Find which card is selected
            if (dgvStock.CurrentRow == null)
            {
                MessageBox.Show("Select a row from the grid first.",
                    "Validation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string bg = dgvStock.CurrentRow
                .Cells["BloodGroup"].Value.ToString();

            if (!unitBoxes.ContainsKey(bg))
                return;

            if (!int.TryParse(unitBoxes[bg].Text, out int newUnits)
                || newUnits < 0)
            {
                MessageBox.Show("Invalid units value.",
                    "Validation", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string q = "UPDATE BloodStock SET Units = @U " +
                           "WHERE StockID = @ID";

                using (SqlConnection con = DBHelper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@U", newUnits);
                    cmd.Parameters.AddWithValue("@ID", sid);
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();

                    MessageBox.Show(
                        rows > 0 ? "Stock updated successfully!"
                                 : "Stock ID not found.",
                        "Result",
                        MessageBoxButtons.OK,
                        rows > 0 ? MessageBoxIcon.Information
                                 : MessageBoxIcon.Warning);
                }

                LoadStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Grid click — fill Stock ID textbox ───────────────
        private void dgvStock_CellClick(object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtStockID.Text = dgvStock
                .Rows[e.RowIndex]
                .Cells["StockID"]
                .Value.ToString();
        }
    }
}