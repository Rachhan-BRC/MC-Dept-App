using MachineDeptApp.Inventory.MC_SD;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.TextFormatting;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp
{
    public partial class MCSDCountingForm : Form
    {
        SQLConnect con = new SQLConnect();
        //The Code that the name and Label No on tab 'បញ្ចូលកូដ' belong to ("" = nothing loaded by Enter yet)
        string loadedCode = "";
        public MCSDCountingForm()
        {
            con.Connection();
            InitializeComponent();
            this.Shown += MCSDCountingForm_Shown;
            this.cbPic.DropDown += CbPic_DropDown;
            this.txtscan.KeyDown += Txtscan_KeyDown;
            this.btnOk.Click += BtnOk_Click;
            this.btnChange.Click += BtnChange_Click;
            this.cbPic.TextChanged += CbPic_TextChanged;
            this.txtttllenght.TextChanged += Txtttllenght_TextChanged;
            this.btnSave.Click += BtnSave_Click;
            this.txtcode.KeyDown += Txtcode_KeyDown;
            this.txtremainL.TextChanged += TxtremainL_TextChanged;
            this.txtses.TextChanged += Txtses_TextChanged;
            this.txtbobin.TextChanged += Txtbobin_TextChanged;
            this.btnPrint.Click += BtnPrint_Click;

        }

        private void Txtbobin_TextChanged(object sender, EventArgs e)
        {
            double remainL;
            double bobin;
            int ses;
            int count;
            if (!double.TryParse(txtremainL.Text.Trim(), out remainL))
                remainL = 0; // or handle invalid input

            if (!double.TryParse(txtbobin.Text.Trim(), out bobin))
                bobin = 0;

            if (!int.TryParse(txtses.Text.Trim(), out ses))
                ses = 0;

            if (!int.TryParse(txtcount.Text.Trim(), out count))
                count = 0;

            double qty = 0;
            qty = (remainL * bobin) + ses;
            double ttl = Convert.ToDouble(txtttllenght.Text.Trim());
            txtremainL2.Text = qty.ToString("N3");
            txtremainL3.Text = (qty + ttl).ToString("N3");
            txtcount.Text = (count + bobin).ToString();
        }
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tablabel)
            {
                for (int i = 0; i < numPrintQty.Value; i++)
                {
                    // Open Excel template
                    Excel.Application excelApp = new Excel.Application();
                    Excel.Workbook xlWorkBook = excelApp.Workbooks.Open(
                             Path.Combine(Environment.CurrentDirectory, @"Template\LabelSDInventory.xlsx"), Editable: false);
                    Excel.Worksheet worksheet = (Excel.Worksheet)xlWorkBook.Sheets[1];
                    // Ensure folder exists
                    string SavePath = Path.Combine(Environment.CurrentDirectory, @"Report\LabelSDInventory");
                    Directory.CreateDirectory(SavePath);
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        worksheet.Cells[1, 2] = "Date : " + DateTime.Now.Date.ToString("dd-MM-yyyy");
                        worksheet.Cells[2, 3] = txtlabel.Text;
                        worksheet.Cells[4, 1] = "*"+txtsysno.Text+"*";
                        worksheet.Cells[6, 2] = txtcodeun.Text;
                        worksheet.Cells[7, 2] = txtname.Text;
                        worksheet.Cells[8, 2] = txtttllenght.Text;
                        worksheet.Cells[9, 2] = txtcount.Text;
                        worksheet.Cells[14, 6] = cbPic.Text;
                        // Save Excel

                        string DateExcel = DateTime.Now.ToString("yyMMdd");
                        string fileName = "LabelSDInventory" + DateTime.Now.ToString("yyyy-MM-dd HHmmss") + ".xlsx";

                        string fullPath = Path.Combine(SavePath, fileName);
                        xlWorkBook.SaveAs(fullPath);

                       worksheet.PrintOutEx(); // Print the worksheet
                        // Cleanup
                        excelApp.DisplayAlerts = false;
                        xlWorkBook.Close();
                        excelApp.Quit();
                        excelApp.DisplayAlerts = true;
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
                    Cursor = Cursors.Default;
                }
            }
            if (tabControl1.SelectedTab == tabcode)
            {
                if (!CodeIsLoaded())
                {
                    return;
                }
                for (int i = 0; i < numPrintQty.Value; i++)
                {
                    Excel.Application excelApp = new Excel.Application();
                    Excel.Workbook xlWorkBook = excelApp.Workbooks.Open(
                             Path.Combine(Environment.CurrentDirectory, @"Template\LabelSDInventory.xlsx"), Editable: false);
                    Excel.Worksheet worksheet = (Excel.Worksheet)xlWorkBook.Sheets[1];
                    // Ensure folder exists
                    string SavePath = Path.Combine(Environment.CurrentDirectory, @"Report\LabelSDInventory");
                    Directory.CreateDirectory(SavePath);
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        worksheet.Cells[1, 2] = "Date : " + DateTime.Now.Date.ToString("dd-MM-yyyy");
                        worksheet.Cells[2, 3] = txtlabel.Text;
                        worksheet.Cells[4, 1] = "*" + txtlabel.Text + "*";

                        worksheet.Cells[6, 2] = txtcode.Text;
                        worksheet.Cells[7, 2] = txtrmname2.Text;
                        worksheet.Cells[8, 2] = txtttllenght.Text;
                        worksheet.Cells[9, 2] = txtcount.Text;
                        worksheet.Cells[14, 6] = cbPic.Text;
                        // Save Excel
                        string DateExcel = DateTime.Now.ToString("yyMMdd");
                        string fileName = "LabelSDInventory" + DateTime.Now.ToString("yyyy-MM-dd HHmmss") + ".xlsx";

                        string fullPath = Path.Combine(SavePath, fileName);
                        xlWorkBook.SaveAs(fullPath);

                        worksheet.PrintOutEx(); // Print the worksheet
                        // Cleanup
                        excelApp.DisplayAlerts = false;
                        xlWorkBook.Close();
                        excelApp.Quit();
                        excelApp.DisplayAlerts = true;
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
                    Cursor = Cursors.Default;
                }
            }

        }
        private void Txtses_TextChanged(object sender, EventArgs e)
        {
            if (txtses.Text.Trim() != "")
            {
                double remainL;
                double bobin;
                int ses;
                int count;
                int ttl;
                if (!double.TryParse(txtremainL.Text.Trim(), out remainL))
                    remainL = 0; // or handle invalid input

                if (!double.TryParse(txtbobin.Text.Trim(), out bobin))
                    bobin = 0;

                if (!int.TryParse(txtses.Text.Trim(), out ses))
                    ses = 0;

                if (!int.TryParse(txtcount.Text.Trim(), out count))
                    count = 0;

                if (!int.TryParse(txtttllenght.Text.Trim(), out ttl))
                    ttl = 0;

                double qty = 0;
                qty = remainL * bobin + ses;
                txtremainL2.Text = qty.ToString("N3");
                txtremainL3.Text = (qty + ttl).ToString("N3");
            }
        }
        private void TxtremainL_TextChanged(object sender, EventArgs e)
        {
            if (txtremainL.Text.Trim() != "" && txtbobin.Text.Trim() != "")
            {

                double remainL;
                double bobin;
                int ses;
                int count;
                int ttl;
                if (!double.TryParse(txtremainL.Text.Trim(), out remainL))
                    remainL = 0; // or handle invalid input

                if (!double.TryParse(txtbobin.Text.Trim(), out bobin))
                    bobin = 0;

                if (!int.TryParse(txtses.Text.Trim(), out ses))
                    ses = 0;

                if (!int.TryParse(txtcount.Text.Trim(), out count))
                    count = 0;

                if (!int.TryParse(txtttllenght.Text.Trim(), out ttl))
                    ttl = 0;

                double qty = 0;
                qty = remainL * bobin + ses;
                txtremainL2.Text = qty.ToString("N3");
                txtremainL3.Text = (qty + ttl).ToString("N3");

            }
        }
        private void Txtcode_KeyDown(object sender, KeyEventArgs e)
        {
            string txtpic = cbPic.Text.Trim();
            Cursor = Cursors.WaitCursor;
            if (e.KeyCode == Keys.Enter)
            {
                if (cbPic.Text.Trim() == "")
                {
                    MessageBox.Show("សូមជ្រើសរើសអ្នករាប់ មុននឹងប្រើប្រាស់ !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Cursor = Cursors.Default;
                    return;
                }
                if (btnOk.Enabled == true)
                {
                    Cursor = Cursors.Default;
                    MessageBox.Show("សូមចុចរក្សាទុក មុននឹងប្រើប្រាស់ !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string input = txtcode.Text.Trim();
                if (!string.IsNullOrEmpty(input))
                {
                    loadedCode = "";
                    //Compare Code
                    DataTable dtcompare = new DataTable();
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        con.con.Open();
                        string queryCompare = "SELECT * FROM tbMasterItem  WHERE ItemType='Material' AND (RMTypeName IS NOT NULL AND RMTypeName <> 'Connector') AND ItemCode = '"+input.Trim() +"' ORDER BY ItemCode ";
                        SqlDataAdapter sdaCompare = new SqlDataAdapter(queryCompare, con.con);
                        sdaCompare.Fill(dtcompare);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 9 !" + ex.Message, "Error CodeTextdown", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    con.con.Close();
                    if (dtcompare.Rows.Count <= 0)
                    {
                        string soundPath = Path.Combine(Environment.CurrentDirectory, @"Sound\NoCode.wav");
                        SoundPlayer player = new SoundPlayer(soundPath);
                        player.Play();
                        MessageBox.Show("មិនមានកូដប្រភេទនេះទេ !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Cursor = Cursors.Default;
                        return;
                    }
                    //Label No: same as before for this PIC + Code, or the next one of this PIC
                    int labelNo = GetLabelNo(txtpic, input);
                    if (labelNo == 0)
                    {
                        Cursor = Cursors.Default;
                        return;
                    }
                    //Get Stock from tbSDMCAllTransaction
                    DataTable dtstock = new DataTable();
                    try
                    {
                        con.con.Open();
                        string queryStock = "SELECT SUM(StockValue) AS StockRemain FROM [MachineDB].[dbo].[tbSDMCAllTransaction] " +
                            "WHERE LocCode = 'WIR1' AND CancelStatus = 0  AND Code ='" + input + "'";
                        Console.WriteLine("queryStock" + queryStock);
                        SqlDataAdapter sdastock = new SqlDataAdapter(queryStock, con.con);
                        sdastock.Fill(dtstock);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 11 !" + ex.Message, "ErrorScantextdown", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Cursor = Cursors.Default;
                        return;
                    }
                    con.con.Close();
                    //StockAlreadyCount 
                    DataTable dtCount = new DataTable();
                    try
                    {
                        con.con.Open();
                        string queryCount = " SELECT SUM(Qty) AS StockCount FROM [MachineDB].[dbo].[tbSDMCStockInventory] WHERE Code = '" + input + "' AND Status = 'Active'";
                        SqlDataAdapter sdacount = new SqlDataAdapter(queryCount, con.con);
                        sdacount.Fill(dtCount);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 12 !" + ex.Message, "ErrorScantextdown", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Cursor = Cursors.Default;
                        return;
                    }
                    con.con.Close();
                    if (dtCount.Rows[0]["StockCount"] == DBNull.Value)
                    {
                        txtttllenght.Text = "0";
                    }
                    else
                    {
                        double stoccount = Convert.ToDouble(dtCount.Rows[0]["StockCount"]);
                        txtttllenght.Text = stoccount.ToString("N2");
                    }
                    con.con.Close();
                   
                    //fill data grid
                    ClearFields();
                    txtrmname2.Text = dtcompare.Rows[0]["ItemName"].ToString();
                    txtremainL.Text = "0";
                    txtbobin.Text = "1";
                    txtses.Text = "0";
                    txtremainL2.Text = "0";
                    txtremainL3.Text = "0";
                    int count = 0;
                    if (dgvSd.Rows.Count > 0)
                    {
                        foreach (DataGridViewRow row in dgvSd.Rows)
                        {
                            if (row.Cells["code"].Value.ToString() == txtcode.Text.Trim())
                            {
                                count += Convert.ToInt32(row.Cells["bbqty"].Value);
                            }
                        }
                    }

                    txtcount.Text = count.ToString();
                    txtstockcard.Text = dtstock.Rows[0]["StockRemain"].ToString();
                    txtlabel.Text = labelNo.ToString("D4");
                    loadedCode = input;
                    txtremainL.Focus();
                }

            }
            Cursor = Cursors.Default;
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!CodeIsLoaded())
            {
                return;
            }
            Cursor = Cursors.WaitCursor;
            if (!string.IsNullOrWhiteSpace(txtrmname2.Text) &&
                !string.IsNullOrWhiteSpace(txtremainL.Text) &&
                !string.IsNullOrWhiteSpace(txtbobin.Text) &&
                !string.IsNullOrWhiteSpace(txtses.Text) &&
                !string.IsNullOrWhiteSpace(txtremainL2.Text) &&
                !string.IsNullOrWhiteSpace(txtlabel.Text))
            {
                //Counted total must not go over the stock card
                double newQty;
                if (!double.TryParse(txtremainL2.Text.Trim(), out newQty))
                {
                    newQty = 0;
                }
                if (!CheckOverStockCard(txtcode.Text.Trim(), newQty))
                {
                    Cursor = Cursors.Default;
                    return;
                }
                int success = 0;
                try
                {
                    con.con.Open();
                    string queryInsert = "INSERT INTO tbSDMCStockInventory (SysNo, Code, RMName, TotalWeight, BobinWeight, Qty, BobbinQty, LabelNo, PIC, Status, RegBy, RegDate, Updateby, UpdateDate) " +
                           "VALUES (@SysNo, @Code, @RMName, @TotalWeight, @BobinWeight, @Qty, @BobbinQty, @LabelNo, @PIC, @st, @Regby, @Regdate, @UpdateBy, @UpdateDate)";
                    SqlCommand cmdInsert = new SqlCommand(queryInsert, con.con);
                    cmdInsert.Parameters.AddWithValue("@SysNo", "");
                    cmdInsert.Parameters.AddWithValue("@Code", txtcode.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@RMName", txtrmname2.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@TotalWeight", Convert.ToDouble(0));
                    cmdInsert.Parameters.AddWithValue("@BobinWeight", Convert.ToDouble(0));
                    cmdInsert.Parameters.AddWithValue("@Qty", Convert.ToDouble(txtremainL2.Text.Trim()));
                    cmdInsert.Parameters.AddWithValue("@BobbinQty", Convert.ToDouble(txtbobin.Text.Trim()));
                    cmdInsert.Parameters.AddWithValue("@LabelNo", Convert.ToDouble(txtlabel.Text.Trim()));
                    cmdInsert.Parameters.AddWithValue("@PIC", cbPic.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@st", "Active");
                    cmdInsert.Parameters.AddWithValue("@Regby", MenuFormV2.UserForNextForm);
                    cmdInsert.Parameters.AddWithValue("@Regdate", DateTime.Now);
                    cmdInsert.Parameters.AddWithValue("@UpdateBy", MenuFormV2.UserForNextForm);
                    cmdInsert.Parameters.AddWithValue("@UpdateDate", DateTime.Now);
                    cmdInsert.ExecuteNonQuery();
                    success++;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 13 !" + ex.Message, "ErrorSave", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                con.con.Close();

                if (success > 0)
                {
                    SelectData();
                    labelstatus.Text = "OK";
                    Panelstatus.BackColor = Color.LimeGreen;
                    string soundPath = Path.Combine(Environment.CurrentDirectory, @"Sound\OK.wav");
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Play();
                    //Bobbin count of this Code (not the grid row count) + total after this save >> printed on the label
                    if (RefreshCodeTotals(txtcode.Text.Trim()) && chkauto.Checked == true)
                    {
                        btnPrint.PerformClick();
                    }
                }
            }
            Cursor = Cursors.Default;
        }
        private void MCSDCountingForm_Shown(object sender, EventArgs e)
        {
            btnChange.Enabled = false;
            MessageBox.Show("សូមជ្រើសរើសអ្នករាប់ មុននឹងប្រើប្រាស់ !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Txtttllenght_TextChanged(object sender, EventArgs e)
        {
            if (txtttllenght.Text.Trim() != "" && txtstockcard.Text.Trim() != "")
            {
                double ttlL = Convert.ToDouble(txtttllenght.Text.Trim());
                double stockcard = Convert.ToDouble(txtstockcard.Text.Trim());

                if (ttlL == stockcard)
                {
                    labelstatus.Text = "Complete";
                    Panelstatus.BackColor = Color.LimeGreen;
                    string soundPath = Path.Combine(Environment.CurrentDirectory, @"Sound\Complete.wav");
                    SoundPlayer player = new SoundPlayer(soundPath);
                    player.Play();
                }
            }
        }
        private void CbPic_TextChanged(object sender, EventArgs e)
        {
            string selectedPic = cbPic.Text.Trim();
            if (!string.IsNullOrEmpty(selectedPic))
            {
                DataTable dt = new DataTable();
                try
                {
                    con.con.Open();
                    string query = "SELECT  LabelNoStart, LabelNoEnd FROM tbMstInventoryPic WHERE PIC = '" + selectedPic+"'";
                    SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                    sda.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        string lbS = dt.Rows[0]["LabelNoStart"].ToString();
                        string lbE = dt.Rows[0]["LabelNoEnd"].ToString();
                        lbstart.Text = lbS;
                        lbend.Text = lbE;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("មានបញ្ហាបច្ចេកទេស សូមទាក់ទងទៅ IT (Phanun) 2" + ex.Message, "Error CbTextChange", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                con.con.Close();
            }
        }
        private void BtnChange_Click(object sender, EventArgs e)
        {
            cbPic.Enabled = true;
            btnChange.Enabled = false;
            btnOk.Enabled = true;
            btnOk.BringToFront();
        }
        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (cbPic.Text.Trim() != "" && lbstart.Text.Trim() != "" && lbend.Text.Trim() != "")
            {
                btnOk.Enabled = false;
                btnChange.Enabled = true;
                cbPic.Enabled = false;
                btnChange.BringToFront();
                SelectData();
                ClearFields();
                txtscan.Focus();
            }
        }
        private void Txtscan_KeyDown(object sender, KeyEventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            if (e.KeyCode == Keys.Enter)
            {
                if (cbPic.Text.Trim() == "")
                {
                    MessageBox.Show("សូមជ្រើសរើសអ្នករាប់ មុននឹងប្រើប្រាស់ !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Cursor = Cursors.Default;
                    return;
                }
                if (btnOk.Enabled == true)
                {
                    Cursor = Cursors.Default;
                    MessageBox.Show("សូមចុចរក្សាទុក មុននឹងប្រើប្រាស់ !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string input = txtscan.Text.Trim();
               
                if (!string.IsNullOrEmpty(input))
                {
                    string txtpic = cbPic.Text.Trim();
                    //Compare SysNo
                    DataTable dtcompare = new DataTable();
                    try
                    {
                        con.con.Open();
                        string queryCompare = "SELECT SysNo FROM tbSDMCStockInventory WHERE SysNo = '" + input.Trim() + "' AND Status = 'Active'";
                        SqlDataAdapter sdaCompare = new SqlDataAdapter(queryCompare, con.con);
                        sdaCompare.Fill(dtcompare);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 8 !" + ex.Message, "Error Scantextdown", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    con.con.Close();
                    if (dtcompare.Rows.Count > 0)
                    {
                        labelstatus.Text = "Error";
                        Panelstatus.BackColor = Color.Red;
                        string soundPath = Path.Combine(Environment.CurrentDirectory, @"Sound\AlreadyScan.wav");
                        SoundPlayer player = new SoundPlayer(soundPath);
                        player.Play();
                        MessageBox.Show("ឡាប៊ែលនេះស្កេនរួចហើយ !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Cursor = Cursors.Default;
                        return;
                    }
                    //Get Data from tbMstRMRegister
                    DataTable datafill = new DataTable();
                    try
                    {
                        con.con.Open();
                        string queryfill = "SELECT [tbMstRMRegister].*, [tbMasterItem].[ItemName] FROM [tbMstRMRegister] " +
                            "JOIN [tbMasterItem] " +
                            "ON [tbMstRMRegister].RMCode = [tbMasterItem].ItemCode " +
                            "WHERE [BobbinSysNo] = '" + input + "' AND Status = 'Active'";
                        SqlDataAdapter sdafill = new SqlDataAdapter(queryfill, con.con);
                        Console.WriteLine(datafill.Rows.Count);
                        sdafill.Fill(datafill);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 3 !" + ex.Message, "Error Scantextdown", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    con.con.Close();
                    if (datafill.Rows.Count <= 0)
                    {
                        labelstatus.Text = "Error";
                        Panelstatus.BackColor = Color.Red;
                        string soundPath = Path.Combine(Environment.CurrentDirectory, @"Sound\WrongSysNo.wav");
                        SoundPlayer player = new SoundPlayer(soundPath);
                        player.Play();
                        MessageBox.Show("មិនមានឡាប៊ែលប្រភេទនេះទេ !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        Cursor = Cursors.Default;
                        return;
                    }
                    string code = datafill.Rows[0]["RMCode"].ToString();
                    //Label No: same as before for this PIC + Code, or the next one of this PIC
                    int labelNo = GetLabelNo(txtpic, code);
                    if (labelNo == 0)
                    {
                        Cursor = Cursors.Default;
                        return;
                    }
                    //Get Stock from tbSDMCAllTransaction
                    DataTable dtstock = new DataTable();
                    try
                    {
                        con.con.Open();
                        string queryStock = "SELECT SUM(StockValue) AS StockRemain FROM [MachineDB].[dbo].[tbSDMCAllTransaction] " +
                            "WHERE LocCode = 'WIR1' AND CancelStatus = 0  AND Code ='" + code.Trim() + "'";
                        SqlDataAdapter sdastock = new SqlDataAdapter(queryStock, con.con);
                        sdastock.Fill(dtstock);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 4 !" + ex.Message, "ErrorScantextdown", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Cursor = Cursors.Default;
                        return;
                    }

                    con.con.Close();
                    txtcode.Clear();
                    ClearFields();
                    string sysno = datafill.Rows[0]["BobbinSysNo"].ToString();
                    string type = datafill.Rows[0]["RMType"].ToString();
                    double bobinw = Convert.ToDouble(datafill.Rows[0]["BobbinW"].ToString());
                    double moqw = Convert.ToDouble(datafill.Rows[0]["MOQ_W"].ToString());
                    double moql = Convert.ToDouble(datafill.Rows[0]["MOQ_L"].ToString());
                    double remainw = Convert.ToDouble(datafill.Rows[0]["Remain_W"].ToString());
                    double remainl = Convert.ToDouble(datafill.Rows[0]["Remain_L"].ToString());
                    double perunit = Convert.ToDouble(datafill.Rows[0]["Per_Unit"].ToString());
                    string itemname = datafill.Rows[0]["ItemName"].ToString();
                    txtsysno.Text = sysno;
                    txtname.Text = itemname;
                    txtremainw.Text = remainw.ToString("N2");
                    txtbobinw.Text = bobinw.ToString("N2");
                    txtttlremain.Text = remainl.ToString("N2");
                    txtremainL3.Text = remainl.ToString("N2");
                    txtstockcard.Text = dtstock.Rows[0]["StockRemain"].ToString();
                    txtlabel.Text = labelNo.ToString("D4");
                    txtcodeun.Text = code;

                    txtscan.Text = "";
                    //Counted total must not go over the stock card
                    if (!CheckOverStockCard(code, Convert.ToDouble(txtremainL3.Text.Trim()), txtsysno.Text.Trim()))
                    {
                        Cursor = Cursors.Default;
                        return;
                    }
                    //Insert data to tbSDMCStockInventory
                    int success = 0;
                    try
                    {
                        con.con.Open();
                        string queryinsert = "INSERT INTO tbSDMCStockInventory (SysNo, Code, RMName, TotalWeight, BobinWeight, Qty, BobbinQty, LabelNo, PIC, Status, RegBy, RegDate, Updateby, UpdateDate) " +
                            "VALUES (@SysNo, @Code, @RMName, @TotalWeight, @BobinWeight, @Qty, @BobbinQty, @LabelNo, @PIC, @st, @Regby, @Regdate, @UpdateBy, @UpdateDate)";
                        SqlCommand cmdinsert = new SqlCommand(queryinsert, con.con);
                        cmdinsert.Parameters.AddWithValue("@SysNo", txtsysno.Text.Trim());
                        cmdinsert.Parameters.AddWithValue("@Code", code );
                        cmdinsert.Parameters.AddWithValue("@RMName", txtname.Text.Trim());
                        cmdinsert.Parameters.AddWithValue("@TotalWeight", Convert.ToDouble(txtremainw.Text.Trim()));
                        cmdinsert.Parameters.AddWithValue("@BobinWeight", Convert.ToDouble(txtbobinw.Text.Trim()));
                        cmdinsert.Parameters.AddWithValue("@Qty", Convert.ToDouble(txtremainL3.Text.Trim()));
                        cmdinsert.Parameters.AddWithValue("@BobbinQty", 1);
                        cmdinsert.Parameters.AddWithValue("@LabelNo", Convert.ToInt32(txtlabel.Text.Trim()));
                        cmdinsert.Parameters.AddWithValue("@PIC", cbPic.Text.Trim());
                        cmdinsert.Parameters.AddWithValue("@st", "Active");
                        cmdinsert.Parameters.AddWithValue("@Regby", MenuFormV2.UserForNextForm);
                        cmdinsert.Parameters.AddWithValue("@Regdate", DateTime.Now);
                        cmdinsert.Parameters.AddWithValue("@UpdateBy", MenuFormV2.UserForNextForm);
                        cmdinsert.Parameters.AddWithValue("@UpdateDate", DateTime.Now);
                        cmdinsert.ExecuteNonQuery();
                        success++;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 7 !" + ex.Message, "Error Insert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    con.con.Close();
                    if (success > 0)
                    {
                        SelectData();
                        labelstatus.Text = "OK";
                        Panelstatus.BackColor = Color.LimeGreen;
                        string soundPath = Path.Combine(Environment.CurrentDirectory, @"Sound\OK.wav");
                        SoundPlayer player = new SoundPlayer(soundPath);
                        player.Play();

                        //Bobbin count + total counted Qty of this Code (printed on the label)
                        if (!RefreshCodeTotals(code))
                        {
                            Cursor = Cursors.Default;
                            return;
                        }
                        //Print only after the scan is saved and the totals are up to date
                        if (chkauto.Checked == true)
                        {
                            btnPrint.PerformClick();
                        }
                    }
                    else
                    {
                        labelstatus.Text = "Error";
                        Panelstatus.BackColor = Color.Red;
                    }
                    Cursor = Cursors.Default;
                }
            }
            Cursor = Cursors.Default;
        }
        private void CbPic_DropDown(object sender, EventArgs e)
        {
            cbPic.Items.Clear();
            DataTable dt = new DataTable();
            try
            {
                con.con.Open();
                string query = "SELECT * FROM tbMstInventoryPic";
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    string picName = row["PIC"].ToString();
                    cbPic.Items.Add("  " + picName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("មានបញ្ហាបច្ចេកទេស សូមទាក់ទងទៅ IT (Phanun) 1" + ex.Message, "Error CbDropDown", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
        }
       private void SelectData()
        {
            dgvSd.Rows.Clear();
            string txtpic = cbPic.Text.Trim();
            DataTable dtdgv = new DataTable();
            try
            {
                con.con.Open();
                string querydgv = "SELECT * FROM tbSDMCStockInventory WHERE PIC = '"+txtpic+"' AND Status = 'Active'";
                SqlDataAdapter sdadgv = new SqlDataAdapter(querydgv, con.con);
                sdadgv.Fill(dtdgv);
            }
            catch (Exception ex)
            {
                MessageBox.Show("មានបញ្ហាបច្ចេកទេស​ សូមទាក់ទងទៅ​ IT ​(Phanun) 6 !" + ex.Message, "Error Method", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
             foreach (DataRow row in dtdgv.Rows)
            {
                dgvSd.Rows.Add();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["sysno"].Value = row["SysNo"].ToString();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["code"].Value = row["Code"].ToString();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["rmname"].Value = row["RMName"].ToString();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["ttlw"].Value = row["TotalWeight"].ToString();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["bbw"].Value = row["BobinWeight"].ToString();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["Qty"].Value = row["Qty"].ToString();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["bbqty"].Value = row["BobbinQty"].ToString();
                dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["lbno"].Value = row["LabelNo"].ToString();
               dgvSd.Rows[dgvSd.Rows.Count - 1].Cells["pic"].Value = row["PIC"].ToString();
            }
        }
        //Label No of this PIC + Code: counted before >> the same Label No,
        //new Code >> last Label No of this PIC + 1 (first label of the PIC = LabelNoStart), must not go over LabelNoEnd
        //Returns 0 when there is a problem (message already shown)
        private int GetLabelNo(string pic, string code)
        {
            object sameCodeLabel = DBNull.Value;
            object lastLabel = DBNull.Value;
            try
            {
                con.con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(LabelNo) FROM tbSDMCStockInventory WHERE PIC = @PIC AND Code = @Code", con.con);
                cmd.Parameters.AddWithValue("@PIC", pic);
                cmd.Parameters.AddWithValue("@Code", code);
                sameCodeLabel = cmd.ExecuteScalar();
                if (sameCodeLabel == null || sameCodeLabel == DBNull.Value)
                {
                    cmd = new SqlCommand("SELECT MAX(LabelNo) FROM tbSDMCStockInventory WHERE PIC = @PIC", con.con);
                    cmd.Parameters.AddWithValue("@PIC", pic);
                    lastLabel = cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                con.con.Close();
                Cursor = Cursors.Default;
                MessageBox.Show("មានបញ្ហាបច្ចេកទេស សូមទាក់ទងទៅ IT (Phanun) 5 !" + ex.Message, "Error LabelNo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            con.con.Close();

            if (sameCodeLabel != null && sameCodeLabel != DBNull.Value)
                return Convert.ToInt32(sameCodeLabel);

            int labelNo = (lastLabel == null || lastLabel == DBNull.Value) ? Convert.ToInt32(lbstart.Text.Trim()) : Convert.ToInt32(lastLabel) + 1;
            int labelEnd;
            if (int.TryParse(lbend.Text.Trim(), out labelEnd) && labelNo > labelEnd)
            {
                Cursor = Cursors.Default;
                labelstatus.Text = "Error";
                Panelstatus.BackColor = Color.Red;
                MessageBox.Show("លេខឡាប៊ែល " + labelNo.ToString("D4") + " លើសពីចន្លោះរបស់អ្នករាប់នេះ (" + lbstart.Text.Trim() + " ~ " + lbend.Text.Trim() + ") !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return 0;
            }
            return labelNo;
        }

        //After saving: bobbin count of this Code (this PIC's grid) + total counted Qty of this Code >> printed on the label
        //Returns false when the total could not be read (message already shown)
        private bool RefreshCodeTotals(string code)
        {
            int count = 0;
            foreach (DataGridViewRow row in dgvSd.Rows)
            {
                if (row.Cells["code"].Value.ToString() == code)
                {
                    count += Convert.ToInt32(row.Cells["bbqty"].Value);
                }
            }
            txtcount.Text = count.ToString();

            DataTable dtCount = new DataTable();
            try
            {
                con.con.Open();
                SqlDataAdapter sdacount = new SqlDataAdapter("SELECT SUM(Qty) AS StockCount FROM [MachineDB].[dbo].[tbSDMCStockInventory] WHERE Code = @Code AND Status = 'Active'", con.con);
                sdacount.SelectCommand.Parameters.AddWithValue("@Code", code);
                sdacount.Fill(dtCount);
            }
            catch (Exception ex)
            {
                con.con.Close();
                MessageBox.Show("មានបញ្ហាបច្ចេកទេស សូមទាក់ទងទៅ IT (Phanun) 4 !" + ex.Message, "ErrorScantextdown", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            con.con.Close();
            double stockcount = (dtCount.Rows.Count > 0 && dtCount.Rows[0]["StockCount"] != DBNull.Value) ? Convert.ToDouble(dtCount.Rows[0]["StockCount"]) : 0;
            txtttllenght.Text = stockcount.ToString("N2");
            return true;
        }

        //Before saving: counted total of this Code (all PIC, already saved + this one) must not be bigger than the stock card (SD MC = WIR1)
        //Reads both from the database (other PIC may count the same Code at the same time)
        //sysNo = scanned label (tab 'ឡាប៊ែល'), "" for tab 'បញ្ចូលកូដ' (no label) >> shown in the message when there is one
        //Returns false when it cannot be saved (message already shown)
        private bool CheckOverStockCard(string code, double newQty, string sysNo = "")
        {
            double stockCard = 0;
            double counted = 0;
            try
            {
                con.con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(StockValue), 0) FROM [MachineDB].[dbo].[tbSDMCAllTransaction] WHERE LocCode = 'WIR1' AND CancelStatus = 0 AND Code = @Code", con.con);
                cmd.Parameters.AddWithValue("@Code", code);
                stockCard = Convert.ToDouble(cmd.ExecuteScalar());
                cmd = new SqlCommand("SELECT ISNULL(SUM(Qty), 0) FROM [MachineDB].[dbo].[tbSDMCStockInventory] WHERE Code = @Code AND Status = 'Active'", con.con);
                cmd.Parameters.AddWithValue("@Code", code);
                counted = Convert.ToDouble(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                con.con.Close();
                Cursor = Cursors.Default;
                MessageBox.Show("មានបញ្ហាបច្ចេកទេស សូមទាក់ទងទៅ IT (Phanun) 14 !" + ex.Message, "Error CheckStockCard", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            con.con.Close();

            double total = counted + newQty;
            //Compare only the number before "." (1030534.060 vs 1030534.000 >> OK, 1030535.000 vs 1030534.000 >> over)
            //Round to 3 first so a value like 1030534.9999999 is not cut down to 1030534
            if (Math.Truncate(Math.Round(total, 3)) > Math.Truncate(Math.Round(stockCard, 3)))
            {
                Cursor = Cursors.Default;
                labelstatus.Text = "Error";
                Panelstatus.BackColor = Color.Red;
                MessageBox.Show("ចំនួនរាប់ស្តុក លើសពីចំនួនស្តុកកាត មិនអាចរក្សាទុកបានទេ !\n\n" +
                    (sysNo != "" ? "លេខឡាប៊ែល : " + sysNo + "\n" : "") +
                    "លេខកូដ : " + code + "\n" +
                    "ចំនួនរាប់រួច : " + counted.ToString("N3") + "\n" +
                    "ចំនួនរាប់លើកនេះ : " + newQty.ToString("N3") + "\n" +
                    "ចំនួនរាប់សរុប : " + total.ToString("N3") + "\n" +
                    "ចំនួនស្តុកកាត : " + stockCard.ToString("N3"),
                    "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        //The name and Label No are read only when Enter is pressed in txtcode : a Code changed after that
        //would be saved / printed with the name and Label No of the Code before it
        //Returns false when Enter must be pressed first (message already shown)
        private bool CodeIsLoaded()
        {
            if (loadedCode != "" && txtcode.Text.Trim() == loadedCode)
            {
                return true;
            }
            MessageBox.Show("សូមចុច Enter លើលេខកូដ ដើម្បីទាញឈ្មោះ និងលេខឡាប៊ែលជាមុនសិន !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtcode.Focus();
            txtcode.SelectAll();
            return false;
        }

        private void ClearFields()
        {
            loadedCode = "";
            txtname.Clear();
            txtremainw.Clear();
            txtbobinw.Clear();
            txtttlremain.Clear();
            txtremainL3.Clear();
            txtstockcard.Clear();
            txtlabel.Clear();
            txtcount.Clear();
            txtsysno.Clear();
        }
    }
}
