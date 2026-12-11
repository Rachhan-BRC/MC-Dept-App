using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MachineDeptApp.SparePartControll
{
    public partial class AddPrint : Form
    {
        SQLConnect con = new SQLConnect();
        DataTable dtSearch = new DataTable();
        DataGridView dgvPrint;
        string dept = "MC";
        public AddPrint(DataGridView dgvprint)
        {
            dgvPrint = dgvprint;
            this.con.Connection();
            InitializeComponent();
            this.Load += AddPrint_Load;
            this.txtSearch.TextChanged += TxtSearch_TextChanged;
            this.btnMstRM.Click += BtnMstRM_Click;
            this.btnSearch.Click += BtnSearch_Click;
            this.dgvmst.CellClick += Dgvmst_CellClick;
            this.dgvSearch.CellClick += DgvSearch_CellClick;
            this.txtqty.TextChanged += Txtqty_TextChanged;
            this.btnAddtoDgv.Click += BtnAddtoDgv_Click;
            //
            this.txtqty.KeyPress += Txtqty_KeyPress;
            this.txtleadtime.KeyPress += Txtleadtime_KeyPress;
            this.txtmoq.KeyPress += Txtmoq_KeyPress;
            this.txtunitprice.KeyPress += Txtunitprice_KeyPress;
        }

        private void Txtunitprice_KeyPress(object sender, KeyPressEventArgs e)
        {  // Allow control keys (like Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // block non-numeric input
            }
        }

        private void Txtmoq_KeyPress(object sender, KeyPressEventArgs e)
        {  // Allow control keys (like Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // block non-numeric input
            }
        }

        private void Txtleadtime_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // block non-numeric input
            }
        }

        private void Txtqty_KeyPress(object sender, KeyPressEventArgs e)
        {  // Allow control keys (like Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // block non-numeric input
            }
        }

        private void BtnAddtoDgv_Click(object sender, EventArgs e)
        {
            string code = txtcode.Text;
            string partNumber = txtpnumber.Text;
            string partName = txtpname.Text;
            string machineName = txtmachinename.Text;
            string supplier = cbsupplier.Text;
            string maker = cbmaker.Text;
            string leadTime = txtleadtime.Text;
            string unitPrice = txtunitprice.Text;
            string moq = txtmoq.Text;
            string qty = txtqty.Text;
            string eta = dtpeta.Value.ToString("yyyy-MM-dd");
            string amount = txtamount.Text;
            if (!string.IsNullOrWhiteSpace(code) &&
    !string.IsNullOrWhiteSpace(partNumber) &&
    !string.IsNullOrWhiteSpace(partName) &&
    !string.IsNullOrWhiteSpace(machineName) &&
    !string.IsNullOrWhiteSpace(supplier) &&
    !string.IsNullOrWhiteSpace(unitPrice) &&
    !string.IsNullOrWhiteSpace(qty) &&
    !string.IsNullOrWhiteSpace(eta) &&
    !string.IsNullOrWhiteSpace(amount))
            {
                DateTime seteta = Convert.ToDateTime(eta);
                string set = seteta.ToString("MM-yyyy");
                SaveToDb();
                dgvPrint.Rows.Add();
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["Code"].Value = code;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["partno"].Value = partNumber;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["partname"].Value = partName;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["machinename"].Value = machineName;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["supplier"].Value = supplier;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["maker"].Value = maker;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["unitprice"].Value = unitPrice;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["amount"].Value = amount;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["qty"].Value = Convert.ToDouble(qty).ToString("N0");
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["eta"].Value = set;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["leadtime"].Value = leadTime;
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["status"].Value = "Pending";
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["find"].Value = "Not";
                dgvPrint.Rows[dgvPrint.Rows.Count - 1].Cells["seteta"].Value = set;
                txtqty.Text = "";
                txtamount.Text = "";
            }
        }

        private void Txtqty_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtunitprice.Text) &&
    decimal.TryParse(txtunitprice.Text, out decimal unitPrice)&&
    !string.IsNullOrWhiteSpace(txtqty.Text) &&
    decimal.TryParse(txtqty.Text, out decimal qty))
            {
                //amount = qty * unit price, rounded to 2 decimals
                decimal total = Math.Round(unitPrice * qty, 2, MidpointRounding.AwayFromZero);
                string totalFormatted = total.ToString("N2");
                txtamount.Text = totalFormatted;
            }
            else
            {
                txtamount.Text = "";
            }

        }

        private void DgvSearch_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cellValue = dgvSearch.Rows[e.RowIndex].Cells["code"].Value;
                // Same Code can exist for several suppliers: load the exact row that was clicked
                string cellSupplier = dgvSearch.Rows[e.RowIndex].Cells["supplier"].Value?.ToString() ?? "";
                if (cellValue != null)
                {
                    try
                    {
                        con.con.Open();
                        string query = "SELECT * FROM MstMCSparePart WHERE Code = @Code AND ISNULL(Supplier, '') = @Supplier AND Dept = '" + dept +"'";
                        SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                        sda.SelectCommand.Parameters.AddWithValue("@Code", cellValue);
                        sda.SelectCommand.Parameters.AddWithValue("@Supplier", cellSupplier);

                        DataTable dtsearch = new DataTable();
                        sda.Fill(dtsearch);
                        con.con.Close();
                        foreach (DataRow row in dtsearch.Rows)
                        {
                            txtcode.Text = row["Code"].ToString();
                            txtpnumber.Text = row["Part_No"].ToString();
                            txtpname.Text = row["Part_Name"].ToString();
                            txtmachinename.Text = row["Use_For"].ToString();
                            cbsupplier.Text = row["Supplier"].ToString();
                            cbmaker.Text = row["Maker"].ToString();
                            txtleadtime.Text = row["Lead_Time_Week"] != DBNull.Value ? row["Lead_Time_Week"].ToString() : "";
                            txtunitprice.Text = row["Unit_price"] != DBNull.Value ? Convert.ToDouble(row["Unit_Price"]).ToString("N4") : "";
                            txtmoq.Text = row["MOQ"] != DBNull.Value ? row["MOQ"].ToString() : "";
                            double un = 0;
                            if (row["Unit_Price"] != DBNull.Value)
                            {
                                un = Convert.ToDouble(row["Unit_Price"]);
                            }
                            // Safely get lead time in weeks
                            int leadWeeks = 0;
                            if (row["Lead_Time_Week"] != DBNull.Value)
                            {
                                int.TryParse(row["Lead_Time_Week"].ToString(), out leadWeeks);
                            }
                            int months = leadWeeks / 4;
                            DateTime now = DateTime.Now.AddMonths(months);
                            dtpeta.Value = now;



                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void Dgvmst_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Example: get the value of the clicked cell
                var cellValue = dgvmst.Rows[e.RowIndex].Cells["partnumber1"].Value;
                if (cellValue != null)
                {
                    // Hide first so setting the text does not refilter (clear) this grid inside its own click event
                    dgvmst.Visible = false;
                    dgvmst.ClearSelection();
                    txtSearch.Text = cellValue.ToString();
                }
            }
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            dgvSearch.Rows.Clear();
            try
            {
                DataTable dtDgv = new DataTable();
                con.con.Open();
                string query = "SELECT * FROM MstMCSparePart WHERE Dept = '"+dept+"' AND  Part_Name LIKE '%" + txtSearch.Text.Trim() + "%' ORDER BY Code, Supplier";
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                Console.WriteLine(query);
                sda.Fill(dtDgv);
                foreach (DataRow row in dtDgv.Rows)
                {
                    string code = row["Code"].ToString();
                    string partName = row["Part_Name"].ToString();
                    string supplier = row["Supplier"].ToString();
                    dgvSearch.Rows.Add();
                    dgvSearch.Rows[dgvSearch.Rows.Count - 1].Cells["code"].Value = code;
                    dgvSearch.Rows[dgvSearch.Rows.Count - 1].Cells["partname"].Value = partName;
                    dgvSearch.Rows[dgvSearch.Rows.Count - 1].Cells["supplier"].Value = supplier;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error while search data !"+ ex.Message, "Error.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            con.con.Close();
            dgvSearch.ClearSelection();
            Cursor = Cursors.Default;
        }
        private void BtnMstRM_Click(object sender, EventArgs e)
        {
            if (dgvmst.Visible == false)
            {
                dgvmst.Visible = true;
            }
            else
            {
                dgvmst.Visible = false;
                return;
            }
            FillMstList();
        }

        // Fill the master popup, keeping only rows whose Code, Part Name or Supplier contains the search text
        private void FillMstList()
        {
            string filter = txtSearch.Text.Trim();
            try
            {
                dgvmst.Rows.Clear();
                foreach (DataRow row1 in dtSearch.Rows)
                {
                    string code = row1["Code"].ToString();
                    string partName = row1["Part_Name"].ToString();
                    string supplier = row1["Supplier"].ToString();
                    if (filter == "" ||
                        code.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        partName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        supplier.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        dgvmst.Rows.Add(code, partName, supplier);
                    }
                }
            }
            catch
            {
                MessageBox.Show("Error while fill data !", "Error.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            dgvmst.ClearSelection();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dgvmst.Visible)
            {
                FillMstList();
            }
            if (txtSearch.Text.Trim() != "")
            {
                btnSearch.PerformClick();
            }
            else
            {
                dgvSearch.Rows.Clear();
            }
            
        }
        private void AddPrint_Load(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                con.con.Open();
                string query = "SELECT Code, Part_Name, Supplier FROM MstMCSparePart WHERE Dept = '"+dept+"' ORDER BY Code, Supplier";
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtSearch);
            }
            catch
            {
                MessageBox.Show("Error while selecting data !", "Error.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            con.con.Close();

            // Supplier list: the fixed items (IPO, Head office, Local) plus every supplier already used in the master
            SortedSet<string> masterSuppliers = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            if (dtSearch.Columns.Contains("Supplier"))
            {
                foreach (DataRow row in dtSearch.Rows)
                {
                    string sup = row["Supplier"].ToString().Trim();
                    if (sup != "")
                        masterSuppliers.Add(sup);
                }
            }
            foreach (string sup in masterSuppliers)
            {
                if (cbsupplier.FindStringExact(sup) < 0)
                    cbsupplier.Items.Add(sup);
            }
            Cursor = Cursors.Default;
        }
        private void SaveToDb()
        {
            int success = 0;
            DateTime now = DateTime.Now;
            string code = txtcode.Text.Trim();
            double orderqty = Convert.ToDouble(txtqty.Text.Trim());
            double unitprice = Convert.ToDouble(txtunitprice.Text.Trim());
            double amount = Convert.ToDouble(txtamount.Text.Trim());
            int leadtime = Convert.ToInt32(txtleadtime.Text.Trim());
            int leadm = leadtime / 4;
            DateTime eta = DateTime.Now.AddMonths(leadm);
            string partno = txtpnumber.Text.Trim();
            string partname = txtpname.Text.Trim();
            string mcname = txtmachinename.Text.Trim();
            string supplier = cbsupplier.Text.Trim();
            string maker = cbmaker.Text.Trim();
            try
            {
                con.con.Open();
                string query = "INSERT INTO tbPrintPending_temp (Code, PartNo, PartName, MCName, Supplier, Dept, ETA, OrderQty, UnitPrice, Amount, Status, Find, Maker) " +
                                                                            " VALUES (@code, @partno, @partname, @mcname, @supplier, @dept, @eta, @orderqty, @unitprice, @amount, @status, @find, @maker)";
                SqlCommand cmd = new SqlCommand(query, con.con);
                cmd.Parameters.AddWithValue("@code", code);
                cmd.Parameters.AddWithValue("@partno", partno);
                cmd.Parameters.AddWithValue("@partname", partname);
                cmd.Parameters.AddWithValue("@maker", maker);
                cmd.Parameters.AddWithValue("@mcname", mcname);
                cmd.Parameters.AddWithValue("@supplier", supplier);
                cmd.Parameters.AddWithValue("@dept", dept);
                cmd.Parameters.AddWithValue("@eta", leadtime);
                cmd.Parameters.AddWithValue("@orderqty", orderqty);
                cmd.Parameters.AddWithValue("@unitprice", unitprice);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@status", "Pending");
                cmd.Parameters.AddWithValue("@find", "Not");
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                success++;
                MessageBox.Show("Error while inserting pending! " + ex.Message, "Error insert", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
        }
    }
}
