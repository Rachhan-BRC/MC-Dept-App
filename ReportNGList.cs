using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Animation;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp
{
    public partial class ReportNGList : Form
    {
        SQLConnect con = new SQLConnect();
        // DB collation SQL_Latin1_General_CP1_CI_AS treats all Khmer names as equal; this one compares them properly
        const string KhmerCollate = " COLLATE Latin1_General_100_CI_AS";
        // Machine = name saved by the tablet; records saved without it (since 14-Nov-2026) take the machine of the POS plan
        const string MachineJoin = " LEFT JOIN (SELECT PosCNo, MC1Name, MC2Name, MC3Name FROM tbPOSDetailofMC) tbPlan ON tbNG.POSC = tbPlan.PosCNo";
        const string MachineName = "COALESCE(NULLIF(tbNG.MCName, ''), CASE tbNG.MC WHEN 'MC1' THEN tbPlan.MC1Name WHEN 'MC2' THEN tbPlan.MC2Name WHEN 'MC3' THEN tbPlan.MC3Name END, '')";
        public ReportNGList()
        {
            InitializeComponent();
            this.con.Connection();
            this.Shown += ReportNGList_Shown;
            this.btnSearchExport.Click += BtnSearchExport_Click;
            this.btnSearchExport.MouseEnter += BtnSearchExport_MouseEnter;
            this.btnSearchExport.MouseLeave += BtnSearchExport_MouseLeave;
            this.picadd.MouseEnter +=BtnSearchExport_MouseEnter;
            this.picadd.MouseLeave += BtnSearchExport_MouseLeave;
            this.picsearch.MouseEnter += BtnSearchExport_MouseEnter;
            this.picsearch.MouseLeave += BtnSearchExport_MouseLeave;
            this.btnSwitch.Click += BtnSwitch_Click;
            this.picsearch.Click += BtnSearchExport_Click;
            this.picadd.Click += BtnSearchExport_Click;
            this.btnExport.Click += BtnExport_Click;
            this.dgvList.CellClick += DgvList_CellClick;
            this.dgvList.CellEndEdit += DgvList_CellEndEdit;
            this.txtpic.Click += Txtpic_Click;
            this.dgvpic.CellClick += Dgvpic_CellClick;
        }


        private void Dgvpic_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >=0)
            {
                txtpic.Text = dgvpic.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString()??"";
                dgvpic.Visible = false;
                dgvpic.SendToBack();
            }
        }

        private void Txtpic_Click(object sender, EventArgs e)
        {
            if (dgvpic.Visible == false)
            {
                dgvpic.Visible = true;
                dgvpic.BringToFront();
            }
            else
            {
                dgvpic.SendToBack();
                dgvpic.Visible = false;
            }
        }
        private void DgvList_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvList.Columns[e.ColumnIndex].Name;
            if (colName != "staffcomment") return;

            object sysnoValue = dgvList.Rows[e.RowIndex].Cells["sysno"].Value;
            if (sysnoValue == null || sysnoValue.ToString() == "") return;
            string sysno = sysnoValue.ToString();
            string staffComment = dgvList.Rows[e.RowIndex].Cells["staffcomment"].Value?.ToString() ?? "";
            string staffName = staffComment == "" ? "" : MenuFormV2.UserForNextForm;
            dgvList.Rows[e.RowIndex].Cells["staffname"].Value = staffName;

            con.con.Open();
            try
            {
                string query = "UPDATE tbNGTypeDetails SET StaffComment = @StaffComment, StaffName = @StaffName WHERE SysNo = @SysNo";
                SqlCommand cmd = new SqlCommand(query, con.con);
                cmd.Parameters.AddWithValue("@StaffComment", staffComment);
                cmd.Parameters.AddWithValue("@StaffName", staffName);
                cmd.Parameters.AddWithValue("@SysNo", sysno);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong! Please contact Phanun \n" + ex.Message, "Something went wrong.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
        }

        private void DgvList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvList.Columns.Count-1)
            {
                dgvList.ClearSelection();
                DialogResult ask = MessageBox.Show("Are you sure you want to delete this ?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (ask == DialogResult.Yes)
                {
                    con.con.Open();
                    string sysno = dgvList.Rows[e.RowIndex].Cells["sysno"].Value.ToString();
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        string querydelete = "DELETE FROM tbNGTypeDetails WHERE SysNo = '"+sysno+"'";
                        SqlCommand cmd = new SqlCommand(querydelete, con.con);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Deleted successfully !", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Something went wrong! Please contact Phanun \n" + ex.Message, "Something went wrong.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    con.con.Close();
                    Cursor = Cursors.Default;
                    search();
                }
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            DialogResult DLS = MessageBox.Show("Are you sure you want to export the data?", "Confirm export", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DLS == DialogResult.Yes)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV file (*.csv)|*.csv";
                saveDialog.FileName = "ReportNG " + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv";
                if (saveDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        //Write Column name
                        int columnCount = 0;
                        foreach (DataGridViewColumn DgvCol in dgvList.Columns)
                        {
                            if (DgvCol.Visible == true)
                            {
                                columnCount = columnCount + 1;
                            }
                        }
                        string columnNames = "";

                        //String array for Csv
                        string[] outputCsv;
                        outputCsv = new string[dgvList.Rows.Count + 1];

                        //Set Column Name
                        for (int i = 0; i < columnCount; i++)
                        {
                            if (dgvList.Columns[i].Visible == true)
                            {
                                columnNames += dgvList.Columns[i].HeaderText.ToString() + ",";
                            }
                        }
                        outputCsv[0] += columnNames;

                        //Row of data 
                        for (int i = 1; (i - 1) < dgvList.Rows.Count; i++)
                        {
                            for (int j = 0; j < columnCount; j++)
                            {
                                if (dgvList.Columns[j].Visible == true)
                                {
                                    string Value = "";
                                    if (dgvList.Rows[i - 1].Cells[j].Value != null)
                                    {
                                        Value = dgvList.Rows[i - 1].Cells[j].Value.ToString();
                                    }
                                    //Fix don't separate if it contain '\n' or ','
                                    Value = "\"" + Value.Replace("\"", "\"\"") + "\"";
                                    outputCsv[i] += Value + ",";
                                }
                            }
                        }

                        File.WriteAllLines(saveDialog.FileName, outputCsv, Encoding.UTF8);
                        string file = saveDialog.FileName;
                        Cursor = Cursors.Default;
                        MessageBox.Show("ទាញទិន្នន័យចេញរួចរាល់!", "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Process.Start(file);
                    }
                    catch (Exception ex)
                    {
                        Cursor = Cursors.Default;
                        MessageBox.Show("មានបញ្ហា!\n" + ex.Message, "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void ReportNGList_Shown(object sender, EventArgs e)
        {
            try
            {
                //type
                DataTable dttype = new DataTable();
                string querytype = "SELECT * FROM tbNGTypeMst WHERE Funct <> 3";
                SqlDataAdapter sda = new SqlDataAdapter(querytype, con.con);
                sda.Fill(dttype);

                //type
                DataTable dtpic = new DataTable();
                string querypic = "SELECT * FROM tbNGTypeMst WHERE Funct = 3";
                SqlDataAdapter sdapic = new SqlDataAdapter(querypic, con.con);
                sdapic.Fill(dtpic);

                if (dttype.Rows.Count > 0)
                {
                    foreach (DataRow row in dttype.Rows)
                    {
                        searchcbng.Items.Add(row["Name"].ToString());
                    }
                }

                //machine (grouped distinct values of the same column shown in dgvList's Machine column)
                DataTable dtmc = new DataTable();
                string querymc = "SELECT DISTINCT " + MachineName + " AS Machine FROM tbNGTypeDetails tbNG" + MachineJoin + " WHERE " + MachineName + " <> '' ORDER BY Machine";
                SqlDataAdapter sdamc = new SqlDataAdapter(querymc, con.con);
                sdamc.Fill(dtmc);
                if (dtmc.Rows.Count > 0)
                {
                    foreach (DataRow row in dtmc.Rows)
                    {
                        searchcbmachine.Items.Add(row["Machine"].ToString());
                    }
                }

                lbttlqty.Text = "0";
                lbsubprice.Text = "0";
                lbRMqty.Text = "0";
                lbcostNG.Text = "0";
               if (dtpic.Rows.Count > 0)
                {
                    dgvpic.Rows.Add();
                    foreach (DataRow row in dtpic.Rows)
                    {
                        if (row["Name"] != DBNull.Value)
                        {
                            var picValue = row["Name"].ToString();

                            bool exists = dgvpic.Rows.Cast<DataGridViewRow>()
                                            .Any(r => r.Cells[0].Value?.ToString() == picValue);

                            if (!exists) // nothave condition
                            {
                                dgvpic.Rows.Add(picValue);
                            }
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong! Please contact Phanun" + ex.Message, "Something went wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnSwitch_Click(object sender, EventArgs e)
        {
            if (btnSearchExport.Text == "ស្វែងរក / Search")
            {
                picadd.BringToFront();
                btnSearchExport.Text = "ព្រីនចេញ / Print";
            }
            else
            {
                picsearch.BringToFront();
                btnSearchExport.Text = "ស្វែងរក / Search";
            }
        }
        private void BtnSearchExport_MouseLeave(object sender, EventArgs e)
        {
            picsearch.BackColor = Color.White;
            btnSearchExport.BackColor = Color.White;
            picadd.BackColor = Color.White;
        }
        private void BtnSearchExport_MouseEnter(object sender, EventArgs e)
        {
            picsearch.BackColor = Color.SkyBlue;
            btnSearchExport.BackColor = Color.SkyBlue;
            picadd.BackColor = Color.SkyBlue;

        }
        private void BtnSearchExport_Click(object sender, EventArgs e)
        {
            if (btnSearchExport.Text == "ស្វែងរក / Search")
            {
                Cursor = Cursors.WaitCursor;
                search();
                Cursor = Cursors.Default;
            }
            else
            {
                if (dgvList.Rows.Count > 0)
                {
                    DialogResult DLS = MessageBox.Show("Are you sure you want to print the data?", "Confirm print", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (DLS == DialogResult.Yes)
                    {
                        Cursor = Cursors.WaitCursor;
                        Excel.Application excelApp = new Excel.Application();
                        Excel.Workbook xlWorkBook = excelApp.Workbooks.Open(
                                 Path.Combine(Environment.CurrentDirectory, @"Template\ReportNGTemplate.xlsx"), Editable: false);
                        Excel.Worksheet worksheetSubpart = (Excel.Worksheet)xlWorkBook.Sheets[1];
                        Excel.Worksheet worksheetRM = (Excel.Worksheet)xlWorkBook.Sheets[2];
                        // Ensure folder exists
                        string SavePath = Path.Combine(Environment.CurrentDirectory, @"Report\ReportNGList");
                        Directory.CreateDirectory(SavePath);
                        int startrow = 9;
                        try
                        {
                            //value subpart
                            try
                            {
                                for (int i = 0; i < dgvList.Rows.Count; i++)
                                {
                                    if (i > 0)
                                    {
                                        // Insert new row with same format
                                        Excel.Range sourceRow = worksheetSubpart.Rows[startrow];
                                        sourceRow.Copy();

                                        Excel.Range insertRow = worksheetSubpart.Rows[startrow + i];
                                        insertRow.Insert(Excel.XlInsertShiftDirection.xlShiftDown);
                                    }
                                    worksheetSubpart.Cells[startrow + i, 1] = dgvList.Rows[i].Cells["posc"].Value.ToString();
                                    worksheetSubpart.Cells[startrow + i, 2] = dgvList.Rows[i].Cells["code"].Value.ToString();
                                    worksheetSubpart.Cells[startrow + i, 3] = dgvList.Rows[i].Cells["type"].Value.ToString();
                                    worksheetSubpart.Cells[startrow + i, 4] = dgvList.Rows[i].Cells["stopinfo"].Value.ToString();
                                    worksheetSubpart.Cells[startrow + i, 5] = dgvList.Rows[i].Cells["qty"].Value.ToString();
                                    worksheetSubpart.Cells[startrow + i, 6] = dgvList.Rows[i].Cells["price"].Value.ToString();
                                    worksheetSubpart.Cells[startrow + i, 7] = dgvList.Rows[i].Cells["pic"].Value.ToString();

                                }
                                string date = "Date : All ~ " + DateTime.Now.ToString("dd-MMMM-yyyy");
                                if (chkdate.Checked == true)
                                {
                                    date = "Date : " + dtpfrom.Value.ToString("dd-MMMM-yyyy") + " ~ " + dtpto.Value.ToString("dd-MMMM-yyyy");
                                }
                                worksheetSubpart.Cells[2, 10] = date;
                                worksheetSubpart.Cells[2, 9] = lbttlqty.Text;
                                worksheetSubpart.Cells[3, 9] = lbRMqty.Text;
                                worksheetSubpart.Cells[4, 9] = lbsubprice.Text;
                                worksheetSubpart.Cells[5, 9] = lbcostNG.Text;

                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error print sub part ! "+ ex.Message, "Contact to Phanun", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            //RM
                            try
                            {
                                for (int i = 0; i < dgvCost.Rows.Count; i++)
                                {
                                    if (i > 0)
                                    {
                                        // Insert new row with same format
                                        Excel.Range sourceRow = worksheetRM.Rows[startrow];
                                        sourceRow.Copy();

                                        Excel.Range insertRow = worksheetRM.Rows[startrow + i];
                                        insertRow.Insert(Excel.XlInsertShiftDirection.xlShiftDown);
                                    }
                                    worksheetRM.Cells[startrow + i, 1] = dgvCost.Rows[i].Cells["posc2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 2] = dgvCost.Rows[i].Cells["itemcode2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 3] = dgvCost.Rows[i].Cells["rmcode2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 4] = dgvCost.Rows[i].Cells["rmname2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 5] = dgvCost.Rows[i].Cells["type2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 6] = dgvCost.Rows[i].Cells["stopinfo2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 7] = dgvCost.Rows[i].Cells["qty2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 8] = dgvCost.Rows[i].Cells["price2"].Value.ToString();
                                    worksheetRM.Cells[startrow + i, 9] = dgvCost.Rows[i].Cells["pic2"].Value.ToString();
                                }
                                string date = "Date : All ~ " + DateTime.Now.ToString("dd-MMMM-yyyy");
                                if (chkdate.Checked == true)
                                {
                                    date = "Date : " + dtpfrom.Value.ToString("dd-MMMM-yyyy") + " ~ " + dtpto.Value.ToString("dd-MMMM-yyyy");
                                }
                                worksheetRM.Cells[2, 12] = date;
                                worksheetRM.Cells[2, 11] = lbttlqty.Text;
                                worksheetRM.Cells[3, 11] = lbRMqty.Text;
                                worksheetRM.Cells[4, 11] = lbsubprice.Text;
                                worksheetRM.Cells[5, 11] = lbcostNG.Text;

                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show("Error print RM  ! " +ex.Message , "Contact to Phanun", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            //Close 
                            string DateExcel = DateTime.Now.ToString("yyMMdd");
                            string fileName = "Report NG List" + DateTime.Now.ToString("yyyy-MM-dd HHmmss") + ".xlsx";

                            string fullPath = Path.Combine(SavePath, fileName);
                            xlWorkBook.SaveAs(fullPath);
                            excelApp.DisplayAlerts = false;
                            xlWorkBook.Close();
                            excelApp.Quit();
                            excelApp.DisplayAlerts = true;
                            MessageBox.Show("Print sucessfully !", "Done.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Cursor = Cursors.Default;
                            Process.Start(fullPath);
                        }
                        catch (Exception ex)
                        {
                            excelApp.DisplayAlerts = false;
                            xlWorkBook.Close();
                            excelApp.Quit();
                            excelApp.DisplayAlerts = true;
                            Cursor = Cursors.Default;
                            MessageBox.Show("File excel នេះកំពុងបើក, សូមបិទជាមុនសិន​ រួច Print ម្ដងទៀត!" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }
            }
        }
        private void search()
        {
            DataTable dtconds = new DataTable();
            dtconds.Columns.Add("Val");
            if (chkdate.Checked == true)
            {
                dtconds.Rows.Add("tbNG.RegDate BETWEEN '" + dtpfrom.Value.ToString("yyyy-MM-dd 00:00:00.000") + "' AND '" + dtpto.Value.ToString("yyyy-MM-dd 23:59:59.000") + "'");
            }
            if (searchcode.Text.Trim() != "")
            {
                dtconds.Rows.Add("tbNG.ItemCode LIKE '%" + searchcode.Text.Trim() + "%'");
            }
            if (searchposc.Text.Trim() != "")
            {
                dtconds.Rows.Add("tbNG.POSC LIKE '%" + searchposc.Text.Trim() + "%'");
            }
            // Khmer text: N'' keeps the Unicode, and KhmerCollate stops different Khmer names comparing as equal
            if (searchcbstop.Text.Trim() != "")
            {
                dtconds.Rows.Add("tbNG.StopInfo = N'" + searchcbstop.Text.Trim() + "'" + KhmerCollate);
            }
            if (searchcbng.Text.Trim() != "")
            {
                dtconds.Rows.Add("tbNG.Type = N'" + searchcbng.Text.Trim() + "'" + KhmerCollate);
            }
            if (searchcbmachine.Text.Trim() != "")
            {
                dtconds.Rows.Add(MachineName + " = N'" + searchcbmachine.Text.Trim() + "'" + KhmerCollate);
            }
            if (txtpic.Text.Trim() != "")
            {
                dtconds.Rows.Add("tbNG.PIC = N'" + txtpic.Text.Trim() + "'" + KhmerCollate);
            }
            if (cbshift.Text.Trim() != "")
            {
                string shift = cbshift.Text.Trim();
                if (shift == "D")
                {
                    dtconds.Rows.Add("CAST(RegDate AS time) BETWEEN '07:30:00' AND '19:30:00'");
                }
                else
                {
                    dtconds.Rows.Add("(CAST(RegDate AS time) >= '19:30:00' OR CAST(RegDate AS time) < '07:30:00')");
                }

            }

            string where = "";
            foreach (DataRow row in dtconds.Rows)
            {
                if (where == "")
                {
                    where = " WHERE " + row["Val"].ToString();
                }
                else
                {
                    where += " AND " + row["Val"].ToString();
                }
            }
            con.con.Open();
            try
            {
                dgvList.Rows.Clear();
                dgvCost.Rows.Clear();
                DataTable dtsearch = new DataTable();
                string query = "SELECT *, " + MachineName + " AS Machine FROM tbNGTypeDetails tbNG " + 
                    "LEFT JOIN (SELECT Type AS Position, Name FROM tbNGTypeMst) tbpo ON tbNG.PIC = tbpo.Name" + KhmerCollate + " " +
                    "LEFT JOIN (SELECT ItemCode, Resv4 FROM [192.168.1.21].[Marunix].[dbo].[mstitem] WHERE ItemType = 1) tbp ON tbNG.ItemCode = tbp.ItemCode" + MachineJoin + where + " ORDER BY tbNG.ItemCode";
                Console.WriteLine(query);
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtsearch);

                // RM: one BOM line per NG record, using the same filters as the Sub Part list
                DataTable dtsearch2 = new DataTable();
                string query2 = "SELECT tbNG.*, tbBom.LowItemCode, tbBom.LowQty, tbP.RMName, tbP.UnitPrice FROM tbNGTypeDetails tbNG " +
                    "LEFT JOIN (SELECT Type AS Position, Name FROM tbNGTypeMst) tbpo ON tbNG.PIC = tbpo.Name" + KhmerCollate + " " +
                    "INNER JOIN (SELECT UpItemCode, LowItemCode, LowQty FROM MstBOM) tbBom ON tbNG.ItemCode = tbBom.UpItemCode " +
                    "LEFT JOIN (SELECT RMCode, RMName, UnitPrice FROM [RawMaterialWHDB].[dbo].[tbMstUnitPrice]) tbP ON tbBom.LowItemCode = tbP.RMCode" + MachineJoin + where + " ORDER BY tbNG.ItemCode";
                SqlDataAdapter sda2 = new SqlDataAdapter(query2, con.con);
                sda2.Fill(dtsearch2);

                double totalqty = 0, ttlCostNG = 0, totalsubprice = 0, totalrm = 0;

                foreach (DataRow row in dtsearch.Rows)
                {
                    double qty = ToDouble(row["Qty"]), price = ToDouble(row["Resv4"]);
                    double subprice = qty * price;
                    string stopinfo = row["StopInfo"].ToString();
                    string cellValue = stopinfo;
                    // split into lines
                    string[] parts = cellValue.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                    // Khmer (first line)
                    string khmer = parts.Length > 0 ? parts[0] : string.Empty;
                    // Name/English (second line)
                    string name = parts.Length > 1 ? parts[1] : string.Empty;
                    if (stopinfo != "")
                    {
                        stopinfo = name + " ( " + khmer + " )";
                    }
                    string type = row["Type"].ToString();
                    string text = type;

                    string part1 = text.Split(' ')[0];
                    string part2 = string.Join(" ", text.Split(' ').Skip(1));
                    type = part2 + " ( " + part1 + " )";
                    DateTime now = Convert.ToDateTime(row["RegDate"]);
                    TimeSpan dayStart = new TimeSpan(7, 30, 0);  // 7:30 AM
                    TimeSpan dayEnd = new TimeSpan(19, 30, 0); // 7:30 PM

                    TimeSpan current = now.TimeOfDay;

                    string period = (current >= dayStart && current < dayEnd) ? "D" : "N";
                    dgvList.Rows.Add();
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["sysno"].Value = row["SysNo"].ToString();
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["posc"].Value = row["POSC"].ToString();
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["code"].Value = row["ItemCode"].ToString();
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["stopinfo"].Value = stopinfo;
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["type"].Value = type;
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["qty"].Value = qty;
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["price"].Value = subprice;
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["pic"].Value = row["PIC"].ToString();
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["position"].Value = row["Position"].ToString();
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["machine"].Value = row["Machine"].ToString();
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["shift"].Value = period;
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["regdate"].Value = Convert.ToDateTime(row["RegDate"]);
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["regby"].Value = row["RegBy"].ToString();
                    bool ended = IsEnded(row["RegDate"], row["UpdateDate"]);
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["update"].Value = ended ? Convert.ToDateTime(row["UpdateDate"]) : (object)null;
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["duration"].Value = ended ? FormatDuration(row["RegDate"], row["UpdateDate"]) : "";
                    dgvList.Rows[dgvList.Rows.Count - 1].Cells["upby"].Value = ended ? row["UpdateBy"].ToString() : "";
                    if (dtsearch.Columns.Contains("StaffComment"))
                    {
                        dgvList.Rows[dgvList.Rows.Count - 1].Cells["staffcomment"].Value = row["StaffComment"] == DBNull.Value ? "" : row["StaffComment"].ToString();
                    }
                    if (dtsearch.Columns.Contains("StaffName"))
                    {
                        dgvList.Rows[dgvList.Rows.Count - 1].Cells["staffname"].Value = row["StaffName"] == DBNull.Value ? "" : row["StaffName"].ToString();
                    }
                    totalqty += qty;
                    totalsubprice += subprice;
                }
                foreach (DataRow row in dtsearch2.Rows)
                {
                    // UnitPrice is NULL when the RM code is missing from tbMstUnitPrice -> cost 0
                    double lowqty = ToDouble(row["LowQty"]), price = ToDouble(row["UnitPrice"]), qty = ToDouble(row["Qty"]);
                    double ttlqty = lowqty * qty;
                    double costNG = ttlqty * price;
                    string stopinfo = row["StopInfo"].ToString();
                    string cellValue = stopinfo;
                    // split into lines
                    string[] parts = cellValue.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
                    // Khmer (first line)
                    string khmer = parts.Length > 0 ? parts[0] : string.Empty;
                    // Name/English (second line)
                    string name = parts.Length > 1 ? parts[1] : string.Empty;
                    if (stopinfo != "")
                    {
                        stopinfo = name + " ( " + khmer + " )";
                    }
                    string type = row["Type"].ToString();
                    string text = type;

                    string part1 = text.Split(' ')[0];

                    string part2 = string.Join(" ", text.Split(' ').Skip(1));
                    type = part2 + " ( " + part1 + " )";
                    dgvCost.Rows.Add();
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["posc2"].Value = row["POSC"].ToString();
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["itemcode2"].Value = row["ItemCode"].ToString();
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["rmcode2"].Value = row["LowItemCode"].ToString();
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["rmname2"].Value = row["RMName"].ToString();
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["stopinfo2"].Value = stopinfo;
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["type2"].Value = type;
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["qty2"].Value = ttlqty;
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["price2"].Value = costNG;
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["pic2"].Value = row["PIC"].ToString();
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["regdate2"].Value = Convert.ToDateTime(row["RegDate"]);
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["regby2"].Value = row["RegBy"].ToString();
                    bool ended = IsEnded(row["RegDate"], row["UpdateDate"]);
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["updatedate2"].Value = ended ? Convert.ToDateTime(row["UpdateDate"]) : (object)null;
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["duration2"].Value = ended ? FormatDuration(row["RegDate"], row["UpdateDate"]) : "";
                    dgvCost.Rows[dgvCost.Rows.Count - 1].Cells["updateby2"].Value = ended ? row["UpdateBy"].ToString() : "";
                    ttlCostNG += costNG;
                    totalrm += ttlqty;
                }
                lbttlqty.Text = totalqty.ToString("#,##0.####");
                lbsubprice.Text = totalsubprice.ToString("N4");
                lbcostNG.Text = ttlCostNG.ToString("N4");
                lbRMqty.Text = totalrm.ToString("#,##0.####");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Something went wrong! Please contact Phanun\n" + ex.Message, "Something went wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
            dgvList.ClearSelection();
            dgvCost.ClearSelection();
        }

        // NULL / empty / non-numeric -> 0 (Convert.ToDouble throws on DBNull)
        private double ToDouble(object value)
        {
            if (value == null || value == DBNull.Value) return 0;
            double result;
            return double.TryParse(value.ToString(), out result) ? result : 0;
        }

        // The tablet saves a new record with UpdateDate = RegDate: same time = not ended yet -> End Time / Durations / End By stay blank
        private bool IsEnded(object start, object end)
        {
            if (start == DBNull.Value || end == DBNull.Value) return false;
            return Convert.ToDateTime(end) != Convert.ToDateTime(start);
        }

        // Duration = End Time (UpdateDate) - Start Time (RegDate), shown as HH:mm:ss (hours can exceed 24)
        private string FormatDuration(object start, object end)
        {
            if (start == DBNull.Value || end == DBNull.Value) return "";
            TimeSpan ts = Convert.ToDateTime(end) - Convert.ToDateTime(start);
            if (ts < TimeSpan.Zero) return "";
            return ((int)ts.TotalHours).ToString("00") + ":" + ts.Minutes.ToString("00") + ":" + ts.Seconds.ToString("00");
        }

    }
}
