using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using MachineDeptApp.Inventory.MCNM;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp.Inventory.KIT
{
    public partial class KITInventoryDataForm : Form
    {
        SQLConnect cnn = new SQLConnect();
        SQLConnectOBS cnnOBS = new SQLConnectOBS();
        string ErrorText;

        public KITInventoryDataForm()
        {
            InitializeComponent();
            this.cnn.Connection();
            this.cnnOBS.Connection(); 
            this.Load += KITInventoryDataForm_Load;
            this.btnSearch.Click += BtnSearch_Click;
            this.btnPrint.Click += BtnPrint_Click;
            this.dgvSearchResult.CellFormatting += DgvSearchResult_CellFormatting;
            this.dgvSearchResult.SelectionChanged += DgvSearchResult_SelectionChanged;
            this.btnExport.Click += BtnExport_Click;
            this.btnTabDetail.Click += (s, e) => ShowTab(false);
            this.btnTabVerify.Click += (s, e) => ShowTab(true);
            this.tilesVerify.FilterChanged += TilesVerify_FilterChanged;
            //Before the docked panels are placed : the card already has the height of its rows
            this.pnlBackground.Layout += (s, e) => FitSearchCard();
            this.FormClosed += (s, e) => DisposeLook();
            InitLook();
            //The tiles are at the top of the form : fill them as soon as it opens
            this.Shown += (s, e) =>
            {
                FitSearchCard();
                btnSearch.PerformClick();
            };
        }

        #region Look (the same as 'របាយការណ៍រាប់ស្តុក MCNM')

        const string DetailCaption = "ទិន្នន័យឡាប៊ែល  (Label Data)";
        const string VerifyCaption = "ផ្ទៀងផ្ទាត់  (Verify)";
        Font GridHeaderFont;

        //Tab shown in the grid card : false = 'ទិន្នន័យឡាប៊ែល' (every label), true = 'ផ្ទៀងផ្ទាត់' (per Code : stock vs counted)
        bool ShowingVerify;

        private void InitLook()
        {
            picBadge.Image = InventoryUi.DrawChip(InventoryUi.IconKind.Chart, Color.Transparent, Color.White);
            InventoryUi.SetButtonIcon(btnSearch, InventoryUi.IconKind.Search, InventoryUi.BlueFore);
            InventoryUi.SetButtonIcon(btnPrint, InventoryUi.IconKind.Print, InventoryUi.BlueFore);
            InventoryUi.SetButtonIcon(btnExport, InventoryUi.IconKind.Export, InventoryUi.GreenFore);
            btnTabDetail.Image = InventoryUi.DrawIcon(InventoryUi.IconKind.Tag, 32, InventoryUi.BlueFore, 2.4F);
            btnTabVerify.Image = InventoryUi.DrawIcon(InventoryUi.IconKind.Layers, 32, InventoryUi.BlueFore, 2.4F);
            foreach (Guna.UI2.WinForms.Guna2TextBox Box in new[] { txtCode, txtName, txtLabelNo, txtRemarks })
            {
                Box.IconLeft = InventoryUi.DrawIcon(InventoryUi.IconKind.Search, 32, InventoryUi.MutedFore, 2.2F);
                Box.IconLeftSize = new Size(14, 14);
            }

            //The grid colours of the MCNM report, with the Khmer column titles in a Khmer font
            GridHeaderFont = new Font("Khmer OS Battambang", 9F, FontStyle.Bold);
            foreach (Guna.UI2.WinForms.Guna2DataGridView Grid in new[] { dgvSearchResult, dgvVerify })
            {
                InventoryUi.StyleGrid(Grid, 30);
                Grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
                Grid.ThemeStyle.HeaderStyle.Font = GridHeaderFont;
                //The title of a column sits like its values (centred / right)
                foreach (DataGridViewColumn Col in Grid.Columns)
                {
                    if (Col.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleCenter)
                        InventoryUi.Center(Col);
                    else if (Col.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight)
                        InventoryUi.Right(Col);
                    //Wide enough for its Khmer title
                    int TitleWidth = TextRenderer.MeasureText(Col.HeaderText, GridHeaderFont).Width + 24;
                    if (Col.AutoSizeMode != DataGridViewAutoSizeColumnMode.Fill && Col.Width < TitleWidth)
                        Col.Width = TitleWidth;
                }
            }
            InventoryUi.Bold(Column1, InventoryUi.BlueFore);
            InventoryUi.Bold(vcode, InventoryUi.BlueFore);
            SetTab(false);
        }

        private void DisposeLook()
        {
            picBadge.Image?.Dispose();
            foreach (Guna.UI2.WinForms.Guna2GradientButton Btn in new[] { btnSearch, btnPrint, btnExport })
                Btn.Image?.Dispose();
            btnTabDetail.Image?.Dispose();
            btnTabVerify.Image?.Dispose();
            foreach (Guna.UI2.WinForms.Guna2TextBox Box in new[] { txtCode, txtName, txtLabelNo, txtRemarks })
                Box.IconLeft?.Dispose();
            GridHeaderFont?.Dispose();
        }

        //The search conditions go on a second row when the form is narrow : the card grows with them
        private void FitSearchCard()
        {
            int FlowWidth = pnlBackground.ClientSize.Width - pnlBackground.Padding.Horizontal - pnlSearch.Padding.Horizontal;
            if (FlowWidth < 200)
                return;
            int Height = flpSearch.GetPreferredSize(new Size(FlowWidth, 0)).Height + pnlSearch.Padding.Vertical;
            if (pnlSearch.Height != Height)
                pnlSearch.Height = Height;
        }

        //A tab pill clicked : show its grid, read the labels again when they are opened
        private void ShowTab(bool Verify)
        {
            SetTab(Verify);
            if (Verify)
                ShowVerify();
            else
                LoadDetail();
            CheckBtnPrint();
        }

        private void SetTab(bool Verify)
        {
            ShowingVerify = Verify;
            dgvVerify.Visible = Verify;
            dgvSearchResult.Visible = !Verify;
            StyleTab(btnTabVerify, Verify);
            StyleTab(btnTabDetail, !Verify);
            //Label No, Sub location, Remarks and Status are the labels' : only on tab 'ទិន្នន័យឡាប៊ែល'
            txtLabelNo.Enabled = !Verify;
            CboSubLocation.Enabled = !Verify;
            txtRemarks.Enabled = !Verify;
            CboStatus.Enabled = !Verify;
        }

        private static void StyleTab(Guna.UI2.WinForms.Guna2Button Tab, bool Chosen)
        {
            Tab.FillColor = Chosen ? Color.White : Color.FromArgb(235, 238, 252);
            Tab.ForeColor = Chosen ? InventoryUi.BlueFore : InventoryUi.MutedFore;
            Tab.BorderColor = Chosen ? Color.FromArgb(147, 197, 253) : Color.FromArgb(200, 208, 240);
        }

        #endregion

        //Tab 'ផ្ទៀងផ្ទាត់' and the tiles at the top : every Code of the last search (before the filter of the tiles) and the counts of the tiles
        DataTable dtVerifyAll = new DataTable();
        int VerifyTotal, VerifyCounted, VerifyMatching, VerifyOver, VerifyMinus;
        Dictionary<string, string> ObsNames;            //OBS RM names, read once (null : not read yet / OBS could not be read)

        //A tile clicked : its Codes are shown in tab 'ផ្ទៀងផ្ទាត់'
        private void TilesVerify_FilterChanged(object sender, EventArgs e)
        {
            if (!ShowingVerify)
            {
                ShowTab(true);
            }
            else
            {
                ShowVerify();
            }
        }

        //Tab 'ផ្ទៀងផ្ទាត់' : per Code, stock in system (KIT3, same as 'ទិន្នន័យស្តុក MC' >> KIT) vs counted Qty (Active labels of KIT3)
        private void LoadVerify()
        {
            ErrorText = "";
            dgvVerify.Rows.Clear();
            Cursor = Cursors.WaitCursor;
            LbStatus.Text = "កំពុងស្វែងរក . . .";
            LbStatus.Refresh();
            DataTable dtVerify = new DataTable();
            try
            {
                string query = "SELECT COALESCE(c.Code, s.Code) AS Code, ISNULL(s.RMDes, '') AS RMName, " +
                    "ISNULL(s.StockQty, 0) AS StockQty, ISNULL(c.CountQty, 0) AS CountQty, " +
                    "CASE WHEN c.Code IS NULL THEN 0 ELSE 1 END AS Counted " +
                    "FROM (SELECT Code, MAX(RMDes) AS RMDes, SUM(StockValue) AS StockQty FROM tbSDMCAllTransaction " +
                    "      WHERE LocCode = 'KIT3' AND CancelStatus = 0 " +
                    "      AND CAST(RegDate AS date) BETWEEN '2023-11-01' AND CAST(GETDATE() AS date) GROUP BY Code) s " +
                    "FULL OUTER JOIN (SELECT ItemCode AS Code, SUM(Qty) AS CountQty FROM tbInventory " +
                    "      WHERE LocCode = 'KIT3' AND CancelStatus = 0 GROUP BY ItemCode) c ON s.Code = c.Code " +
                    "WHERE (s.StockQty > 0 OR c.Code IS NOT NULL) " +
                    "AND COALESCE(c.Code, s.Code) LIKE @Code " +
                    "ORDER BY COALESCE(c.Code, s.Code)";
                SqlDataAdapter sda = new SqlDataAdapter(query, cnn.con);
                sda.SelectCommand.Parameters.AddWithValue("@Code", "%" + txtCode.Text.Trim() + "%");
                sda.Fill(dtVerify);
            }
            catch (Exception ex)
            {
                ErrorText = ex.Message;
            }
            cnn.con.Close();

            //Name of the OBS RM master (as tab 'លម្អិត'), read once : every search fills the tiles, so it is not read again each time.
            //The name of the stock transaction when OBS can't be read.
            if (ErrorText == "" && dtVerify.Rows.Count > 0)
            {
                if (ObsNames == null)
                {
                    try
                    {
                        DataTable dtOBS = new DataTable();
                        SqlDataAdapter sda = new SqlDataAdapter("SELECT ItemCode, ItemName FROM mstitem WHERE ItemType = 2 AND DelFlag=0", cnnOBS.conOBS);
                        sda.Fill(dtOBS);
                        Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                        foreach (DataRow row in dtOBS.Rows)
                        {
                            Names[row["ItemCode"].ToString()] = row["ItemName"].ToString();
                        }
                        ObsNames = Names;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("KIT verify OBS names : " + ex.Message);
                    }
                    cnnOBS.conOBS.Close();
                }
                if (ObsNames != null)
                {
                    foreach (DataRow row in dtVerify.Rows)
                    {
                        string Name;
                        if (ObsNames.TryGetValue(row["Code"].ToString(), out Name) && Name.Trim() != "")
                        {
                            row["RMName"] = Name;
                        }
                    }
                }
            }
            Cursor = Cursors.Default;

            //Name filter, Diff and Result of every Code, then the counts of the tiles (before the filter of the tiles)
            DataTable dtShown = dtVerify.Clone();
            dtShown.Columns.Add("Diff", typeof(double));
            dtShown.Columns.Add("Result", typeof(string));
            VerifyTotal = VerifyCounted = VerifyMatching = VerifyOver = VerifyMinus = 0;
            foreach (DataRow row in dtVerify.Rows)
            {
                if (txtName.Text.Trim() != "" && row["RMName"].ToString().ToLower().Contains(txtName.Text.Trim().ToLower()) == false)
                {
                    continue;
                }
                double diff = Math.Round(Convert.ToDouble(row["CountQty"]) - Convert.ToDouble(row["StockQty"]), 2);
                string result = InventoryRateTiles.ResultOf(diff);
                DataRow newRow = dtShown.Rows.Add(row.ItemArray);
                newRow["Diff"] = diff;
                newRow["Result"] = result;
                VerifyTotal++;
                if (Convert.ToInt32(row["Counted"]) == 1)
                    VerifyCounted++;
                if (result == InventoryRateTiles.Matching)
                    VerifyMatching++;
                else if (result == InventoryRateTiles.Over)
                    VerifyOver++;
                else
                    VerifyMinus++;
            }
            dtVerifyAll = dtShown;

            if (ErrorText != "")
            {
                tilesVerify.ShowNothing();
                LbStatus.Text = "មានបញ្ហា!";
                LbStatus.Refresh();
                MessageBox.Show("មានបញ្ហា!\n" + ErrorText, "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            tilesVerify.ShowCounts(VerifyTotal, VerifyCounted, VerifyMatching, VerifyOver, VerifyMinus);
            ShowVerify();
        }

        //The Codes read by LoadVerify that pass the tile clicked (Matching / Over / Minus, or all)
        private void ShowVerify()
        {
            string Filter = tilesVerify.Filter;
            dgvVerify.SuspendLayout();
            dgvVerify.Rows.Clear();
            foreach (DataRow row in dtVerifyAll.Rows)
            {
                string result = row["Result"].ToString();
                if (Filter != InventoryRateTiles.All && result != Filter)
                {
                    continue;
                }
                DataGridViewRow dgvRow = dgvVerify.Rows[dgvVerify.Rows.Add()];
                dgvRow.Cells["vcode"].Value = row["Code"].ToString();
                dgvRow.Cells["vname"].Value = row["RMName"].ToString();
                dgvRow.Cells["vstock"].Value = Convert.ToDouble(row["StockQty"]);
                dgvRow.Cells["vcount"].Value = Convert.ToDouble(row["CountQty"]);
                dgvRow.Cells["vdiff"].Value = Convert.ToDouble(row["Diff"]);
                dgvRow.Cells["vresult"].Value = result;
                //Green / orange / red like the tiles
                Color Fore = InventoryRateTiles.ColorOf(result);
                dgvRow.Cells["vdiff"].Style.ForeColor = Fore;
                dgvRow.Cells["vresult"].Style.ForeColor = Fore;
            }
            dgvVerify.ResumeLayout();
            dgvVerify.ClearSelection();
            btnTabVerify.Text = VerifyCaption + "  " + dgvVerify.Rows.Count.ToString("#,##0", CultureInfo.InvariantCulture);
            LbStatus.Text = "រកឃើញទិន្នន័យ " + dgvVerify.Rows.Count.ToString("N0") +
                "  |  Matching : " + VerifyMatching.ToString("N0") +
                "  |  Over : " + VerifyOver.ToString("N0") +
                "  |  Minus : " + VerifyMinus.ToString("N0");
            LbStatus.Refresh();
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            //Export the grid of the tab shown
            bool Verify = ShowingVerify;
            DataGridView dgv = Verify ? dgvVerify : dgvSearchResult;
            if (dgv.Rows.Count > 0)
            {
                DialogResult DLS = MessageBox.Show("តើអ្នកចង់ទាញទិន្នន័យចេញមែន ឬទេ?", "Rachhan System", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (DLS == DialogResult.Yes)
                {
                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.Filter = "CSV file (*.csv)|*.csv";
                    saveDialog.FileName = (Verify ? "KIT_Inventory_Verify" : "KIT_Inventory") + DateTime.Now.ToString("yyyyMMddHHmmss") + ".csv";
                    if (saveDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        Cursor = Cursors.WaitCursor;
                        try
                        {
                            //Write Column name
                            int columnCount = 0;
                            foreach (DataGridViewColumn DgvCol in dgv.Columns)
                            {
                                if (DgvCol.Visible == true)
                                {
                                    columnCount = columnCount + 1;
                                }
                            }
                            string columnNames = "";

                            //String array for Csv
                            string[] outputCsv;
                            outputCsv = new string[dgv.Rows.Count + 1];

                            //Set Column Name
                            for (int i = 0; i < columnCount; i++)
                            {
                                if (dgv.Columns[i].Visible == true)
                                {
                                    columnNames += dgv.Columns[i].HeaderText.ToString() + ",";
                                }
                            }
                            outputCsv[0] += columnNames;

                            //Row of data
                            for (int i = 1; (i - 1) < dgv.Rows.Count; i++)
                            {
                                for (int j = 0; j < columnCount; j++)
                                {
                                    if (dgv.Columns[j].Visible == true)
                                    {
                                        string Value = "";
                                        if (dgv.Rows[i - 1].Cells[j].Value != null)
                                        {
                                            Value = dgv.Rows[i - 1].Cells[j].Value.ToString();
                                        }
                                        //Fix don't separate if it contain '\n' or ','
                                        Value = "\"" + Value.Replace("\"", "\"\"") + "\"";
                                        outputCsv[i] += Value + ",";
                                    }
                                }
                            }

                            File.WriteAllLines(saveDialog.FileName, outputCsv, Encoding.UTF8);
                            Cursor = Cursors.Default;
                            MessageBox.Show("ទាញទិន្នន័យចេញរួចរាល់!", "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            Cursor = Cursors.Default;
                            MessageBox.Show("មានបញ្ហា!\n" + ex.Message, "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void DgvSearchResult_SelectionChanged(object sender, EventArgs e)
        {
            CheckBtnPrint();
        }
        private void DgvSearchResult_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvSearchResult.Rows[e.RowIndex].Cells[10].Value.ToString() == "Deleted")
            {
                dgvSearchResult.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Pink;
            }
        }
        private void BtnPrint_Click(object sender, EventArgs e)
        {
            if (dgvSearchResult.SelectedCells.Count > 0)
            {
                if (dgvSearchResult.CurrentCell.RowIndex > -1)
                {
                    DialogResult DSL = MessageBox.Show("តើអ្នកចង់ព្រីនឡាប៊ែលនេះមែនឬទេ?", "Rachhan System", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (DSL == DialogResult.Yes)
                    {
                        string LabelNo = Convert.ToInt32(dgvSearchResult.Rows[dgvSearchResult.CurrentCell.RowIndex].Cells[1].Value.ToString()).ToString();
                        Cursor = Cursors.WaitCursor;
                        DataTable  dtInventory = new DataTable();
                        DataTable dtOBSItems = new DataTable();
                        DataTable dtOBSHeader = new DataTable();
                        ErrorText = "";

                        //Take inventory label
                        try
                        {
                            cnn.con.Open();
                            SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM tbInventory WHERE LocCode='KIT3' AND LabelNo = " + LabelNo, cnn.con);
                            sda.Fill(dtInventory);
                        }
                        catch(Exception ex)
                        {
                            if (ErrorText.Trim() == "")
                            {
                                ErrorText = ex.Message;
                            }
                            else
                            {
                                ErrorText = ErrorText + "\n" + ex.Message;
                            }
                        }
                        cnn.con.Close();

                        if (ErrorText.Trim() == "")
                        {
                            //Take OBS data
                            if (dtInventory.Rows.Count > 0)
                            {
                                if (dtInventory.Rows[0]["CountingMethod"].ToString() == "POS")
                                {
                                    try
                                    {
                                        cnnOBS.conOBS.Open();
                                        string CodeIN = "";
                                        foreach (DataRow row in dtInventory.Rows)
                                        {
                                            if (CodeIN.Trim() == "")
                                            {
                                                CodeIN = " '" + row["ItemCode"].ToString() +"' ";
                                            }
                                            else
                                            {
                                                CodeIN = CodeIN + ", '" + row["ItemCode"].ToString() + "' ";
                                            }
                                        }
                                        SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM mstitem WHERE ItemType = 2 AND DelFlag=0 AND ItemCode IN ("+CodeIN+")", cnnOBS.conOBS);
                                        sda.Fill(dtOBSItems);
                                        SqlDataAdapter sda1 = new SqlDataAdapter("SELECT DONo, PlanDate, T1.ItemCode, ItemName, PlanQty, POSDeliveryDate  FROM " +
                                            "(SELECT * FROM prgproductionorder) T1 " +
                                            "LEFT JOIN " +
                                            "(SELECT * FROM mstitem WHERE DelFlag=0 AND ItemType=1) T2 " +
                                            "ON T1.ItemCode=T2.ItemCode " +
                                            "WHERE DONo='"+ dtInventory.Rows[0]["QtyDetails"].ToString() + "' ", cnnOBS.conOBS);
                                        sda1.Fill(dtOBSHeader);
                                    }
                                    catch (Exception ex)
                                    {
                                        if (ErrorText.Trim() == "")
                                        {
                                            ErrorText = ex.Message;
                                        }
                                        else
                                        {
                                            ErrorText = ErrorText + "\n" + ex.Message;
                                        }
                                    }
                                    cnnOBS.conOBS.Close();
                                }
                                else
                                {
                                    //Take OBS 
                                    try
                                    {
                                        cnnOBS.conOBS.Open();                                        
                                        SqlDataAdapter sda = new SqlDataAdapter("SELECT ItemCode, ItemName, MatTypeName, Resv1 FROM " +
                                            "(SELECT * FROM mstitem WHERE ItemType = 2 AND DelFlag=0) T1 " +
                                            "INNER JOIN " +
                                            "(SELECT * FROM MstMatType WHERE DelFlag=0) T2 " +
                                            "ON T1.MatTypeCode=T2.MatTypeCode " +
                                            "WHERE ItemCode = '" + dtInventory.Rows[0]["ItemCode"].ToString() +"' ", cnnOBS.conOBS);
                                        sda.Fill(dtOBSItems);
                                        
                                    }
                                    catch (Exception ex)
                                    {
                                        if (ErrorText.Trim() == "")
                                        {
                                            ErrorText = ex.Message;
                                        }
                                        else
                                        {
                                            ErrorText = ErrorText + "\n" + ex.Message;
                                        }
                                    }
                                    cnnOBS.conOBS.Close();
                                }
                            }
                            else
                            {
                                if (ErrorText.Trim() == "")
                                {
                                    ErrorText = "គ្មានទិន្នន័យនេះទេ!";
                                }
                                else
                                {
                                    ErrorText = ErrorText + "\n" + "គ្មានទិន្នន័យនេះទេ!";
                                }
                            }

                            //Print
                            if (ErrorText.Trim() == "")
                            {
                                //ឆែករកមើល Folder បើគ្មាន => បង្កើត
                                string SavePath = (Environment.CurrentDirectory).ToString() + @"\Report\InventoryLable\KIT3";
                                if (!Directory.Exists(SavePath))
                                {
                                    Directory.CreateDirectory(SavePath);
                                }

                                //សរសេរចូល Excel
                                var CDirectory = Environment.CurrentDirectory;
                                Excel.Application excelApp = new Excel.Application();
                                Excel.Workbook xlWorkBook = excelApp.Workbooks.Open(Filename: CDirectory.ToString() + @"\Template\InventoryLabel_KIT_Template.xlsx", Editable: true);

                                if (dtInventory.Rows[0]["CountingMethod"].ToString() == "POS")
                                {
                                    Excel.Worksheet wsBarcode = (Excel.Worksheet)xlWorkBook.Sheets["POS"];
                                    //ក្បាលលើ
                                    wsBarcode.Cells[2, 3] = LabelNo.ToString();
                                    wsBarcode.Cells[3, 1] = "*" + LabelNo.ToString() + "*";
                                    wsBarcode.Cells[2, 4] = "ម៉ាស៊ីនឃីត (ជាន់លើ)";
                                    wsBarcode.Cells[4, 3] = dtOBSHeader.Rows[0]["DONo"].ToString();
                                    wsBarcode.Cells[5, 3] = dtOBSHeader.Rows[0]["ItemName"].ToString();
                                    wsBarcode.Cells[6, 3] = dtOBSHeader.Rows[0]["PlanQty"].ToString();

                                    // Material List
                                    for (int i = 0; i < dtInventory.Rows.Count; i++)
                                    {
                                        string RMName = "";
                                        foreach (DataRow row in dtOBSItems.Rows)
                                        {
                                            if (dtInventory.Rows[i]["ItemCode"].ToString() == row["ItemCode"].ToString())
                                            {
                                                RMName = row["ItemName"].ToString();
                                            }
                                        }
                                        wsBarcode.Cells[i + 10, 1] = dtInventory.Rows[i]["ItemCode"].ToString();
                                        wsBarcode.Cells[i + 10, 2] = RMName;
                                        wsBarcode.Cells[i + 10, 5] = dtInventory.Rows[i]["Qty"].ToString();

                                    }

                                    //លុប Manual worksheet
                                    Excel.Worksheet wsManual = (Excel.Worksheet)xlWorkBook.Sheets["Fraction"];
                                    excelApp.DisplayAlerts = false;
                                    wsManual.Delete();
                                    excelApp.DisplayAlerts = true;
                                    //ព្រីនចេញ
                                    wsBarcode.PrintOut();


                                    //Save Excel ទុក
                                    string fName = "";
                                    string date = DateTime.Now.ToString("dd-MM-yyyy HH_mm_ss");
                                    string file = LabelNo.ToString();
                                    wsBarcode.Name = "RachhanSystem";
                                    fName = file + "-Reprint( " + date + " )";
                                    wsBarcode.SaveAs(SavePath + @"\" + fName + ".xlsx");
                                    xlWorkBook.Save();
                                    xlWorkBook.Close();
                                    excelApp.Quit();
                                    //Kill all Excel background process
                                    var processes = from p in Process.GetProcessesByName("EXCEL")
                                                    select p;
                                    foreach (var process in processes)
                                    {
                                        if (process.MainWindowTitle.ToString().Trim() == "")
                                            process.Kill();
                                    }
                                }
                                else
                                {
                                    Excel.Worksheet wsBarcode = (Excel.Worksheet)xlWorkBook.Sheets["Fraction"];
                                    //ក្បាលលើ
                                    wsBarcode.Cells[2, 4] = LabelNo.ToString();
                                    wsBarcode.Cells[3, 1] = "*" + LabelNo.ToString() + "*";
                                    wsBarcode.Cells[2, 6] = "ម៉ាស៊ីនឃីត (ជាន់លើ)";

                                    // Material
                                    wsBarcode.Cells[7, 4] = dtOBSItems.Rows[0]["ItemCode"].ToString();
                                    wsBarcode.Cells[9, 4] = dtOBSItems.Rows[0]["ItemName"].ToString();
                                    wsBarcode.Cells[11, 4] = dtOBSItems.Rows[0]["MatTypeName"].ToString();
                                    wsBarcode.Cells[13, 4] = dtOBSItems.Rows[0]["Resv1"].ToString();
                                    wsBarcode.Cells[16, 4] = dtInventory.Rows[0]["Qty"].ToString();
                                    wsBarcode.Cells[16, 6] = "( "+ dtInventory.Rows[0]["QtyDetails"].ToString() + " )";

                                    //លុប Manual worksheet
                                    Excel.Worksheet wsManual = (Excel.Worksheet)xlWorkBook.Sheets["POS"];
                                    excelApp.DisplayAlerts = false;
                                    wsManual.Delete();
                                    excelApp.DisplayAlerts = true;
                                    //ព្រីនចេញ
                                    wsBarcode.PrintOut();


                                    //Save Excel ទុក
                                    string fName = "";
                                    string date = DateTime.Now.ToString("dd-MM-yyyy HH_mm_ss");
                                    string file = LabelNo.ToString();
                                    wsBarcode.Name = "RachhanSystem";
                                    fName = file + "-Reprint( " + date + " )";
                                    wsBarcode.SaveAs(SavePath + @"\" + fName + ".xlsx");
                                    xlWorkBook.Save();
                                    xlWorkBook.Close();
                                    excelApp.Quit();
                                    //Kill all Excel background process
                                    var processes = from p in Process.GetProcessesByName("EXCEL")
                                                    select p;
                                    foreach (var process in processes)
                                    {
                                        if (process.MainWindowTitle.ToString().Trim() == "")
                                            process.Kill();
                                    }
                                }
                                
                            }
                        }
                        else
                        {
                            MessageBox.Show("មានបញ្ហា!\n"+ErrorText,"Rachhan System",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        }

                        Cursor = Cursors.Default;

                    }
                }
            }
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            //The tiles at the top count every search, whichever tab is shown
            LoadVerify();
            lblSubtitle.Text = "Date & Time : " + DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt", CultureInfo.InvariantCulture) +
                "  ·  Counted labels vs MC stock of KIT3  ·  Diff = Count - Stock";
            if (ShowingVerify)
            {
                //The labels are read again when their tab is opened : no count until then
                btnTabDetail.Text = DetailCaption;
            }
            else
            {
                LoadDetail();
            }
        }

        //Tab 'ទិន្នន័យឡាប៊ែល' : every label of KIT3 that passes the search
        private void LoadDetail()
        {
            ErrorText = "";
            dgvSearchResult.Rows.Clear();
            DataTable dtSearchResult = new DataTable();
            Cursor = Cursors.WaitCursor;
            LbStatus.Text = "កំពុងស្វែងរក . . .";
            LbStatus.Refresh();

            DataTable dtSQLConds = new DataTable();
            dtSQLConds.Columns.Add("Columns");
            dtSQLConds.Columns.Add("Values");
            if (txtLabelNo.Text.Trim() != "")
            {
                dtSQLConds.Rows.Add("LabelNo = ", +Convert.ToDouble(txtLabelNo.Text)+" ");
            }
            if (CboSubLocation.Text.Trim() != "")
            {
                dtSQLConds.Rows.Add("SubLoc = ", "'"+CboSubLocation.Text+"' ");
            }
            if (txtRemarks.Text.Trim() != "")
            {
                string SearchValue = txtRemarks.Text;
                if (SearchValue.Contains("*") == true)
                {
                    SearchValue = SearchValue.Replace("*","%");
                    dtSQLConds.Rows.Add("QtyDetails LIKE ", "'" + SearchValue + "' ");
                }
                else
                {
                    dtSQLConds.Rows.Add("QtyDetails = ", "'" + SearchValue + "' ");
                }
            }
            if (CboStatus.Text.Trim() != "")
            {
                if (CboStatus.Text.ToString() == "លុប")
                {
                    dtSQLConds.Rows.Add("CancelStatus = ", "1 ");
                }
                else
                {
                    dtSQLConds.Rows.Add("CancelStatus = ", "0 ");
                }
            }
            if (txtCode.Text.Trim() != "")
            {
                dtSQLConds.Rows.Add("ItemCode =", "'" + txtCode.Text + "' ");
            }

            string SQLConds = "";
            foreach (DataRow row in dtSQLConds.Rows)
            {
                if (SQLConds.Trim() == "")
                {
                    SQLConds = "AND " + row[0].ToString() + row[1].ToString();
                }
                else
                {
                    SQLConds = SQLConds + "AND "+ row[0].ToString() + row[1].ToString();
                }
            }

            //Take Inventory Data
            try
            {
                cnn.con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT SubLoc, LabelNo, ItemCode, '' AS ItemName, Qty, QtyDetails, RegDate, RegBy, UpdateDate, UpdateBy, " +
                                            "CASE " +
                                            "  WHEN CancelStatus=1 THEN 'Deleted' " +
                                            "  ELSE 'Active' " +
                                            "END AS Status FROM tbInventory WHERE LocCode='KIT3' "+SQLConds+ " ORDER BY RegDate ASC, SeqNo ASC", cnn.con);
                sda.Fill(dtSearchResult);

            }
            catch (Exception ex) 
            {
                if (ErrorText.Trim() == "")
                {
                    ErrorText = ex.Message;
                }
                else
                {
                    ErrorText = ErrorText + "\n" + ex.Message;
                }
            }
            cnn.con.Close();

            //Take OBS RM Master
            DataTable dtRMDetailOBS = new DataTable();
            if (dtSearchResult.Rows.Count > 0)
            {
                try
                {
                    cnnOBS.conOBS.Open();
                    SqlDataAdapter sda = new SqlDataAdapter("SELECT ItemCode, ItemName, Resv1 FROM mstitem WHERE ItemType = 2 AND DelFlag=0", cnnOBS.conOBS);
                    sda.Fill(dtRMDetailOBS);
                }
                catch (Exception ex)
                {
                    if (ErrorText.Trim() == "")
                    {
                        ErrorText = ex.Message;
                    }
                    else
                    {
                        ErrorText = ErrorText + "\n" + ex.Message;
                    }
                }
                cnnOBS.conOBS.Close();
            }

            //Set Itemname to dtSearchResult
            foreach (DataRow row in dtSearchResult.Rows)
            {
                foreach (DataRow rowOBS in dtRMDetailOBS.Rows)
                {
                    if (row[2].ToString() == rowOBS[0].ToString())
                    {
                        row[3] = rowOBS[1].ToString();
                        dtSearchResult.AcceptChanges();
                        break;
                    }
                }
            }

            Cursor = Cursors.Default;
            if (ErrorText.Trim() == "")
            {
                foreach (DataRow row in dtSearchResult.Rows)
                {
                    int RowHeader = dgvSearchResult.Rows.Count+1;
                    string SubLoc = row[0].ToString();
                    int LabelNo = Convert.ToInt32(row[1].ToString());
                    string ItemCode = row[2].ToString();
                    string ItemName = row[3].ToString();
                    double Qty = Convert.ToDouble(row[4].ToString());
                    string Remarks = row[5].ToString();
                    DateTime RegDate = Convert.ToDateTime(row[6].ToString());
                    string RegBy = row[7].ToString();
                    DateTime UpdateDate = Convert.ToDateTime(row[8].ToString());
                    string UpdateBy = row[9].ToString();
                    string Status = row[10].ToString();

                    if (txtName.Text.Trim() != "")
                    {
                        if (ItemName.ToLower().Contains(txtName.Text.ToLower()) == true)
                        {
                            dgvSearchResult.Rows.Add(SubLoc, LabelNo, ItemCode, ItemName, Qty, Remarks, RegDate, RegBy, UpdateDate, UpdateBy, Status);
                        }
                    }
                    else
                    {
                        dgvSearchResult.Rows.Add(SubLoc, LabelNo, ItemCode, ItemName, Qty, Remarks, RegDate, RegBy, UpdateDate, UpdateBy, Status);
                    }
                }
                dgvSearchResult.ClearSelection();
                btnTabDetail.Text = DetailCaption + "  " + dgvSearchResult.Rows.Count.ToString("#,##0", CultureInfo.InvariantCulture);
                LbStatus.Text = "រកឃើញទិន្នន័យ " + dgvSearchResult.Rows.Count.ToString("N0");
                LbStatus.Refresh();
                CheckBtnPrint();
            }
            else
            {
                LbStatus.Text = "មានបញ្ហា!";
                LbStatus.Refresh();
                MessageBox.Show("មានបញ្ហា!\n"+ErrorText,"Rachhan System",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
        private void KITInventoryDataForm_Load(object sender, EventArgs e)
        {
            ErrorText = "";
            string[] Status = new string[] { "", "មិនទាន់លុប", "លុប" }; 
            for (int i = 0; i < Status.Length; i++)
            {
                CboStatus.Items.Add(Status[i].ToString());
            }
            CboStatus.SelectedIndex = 0;

            DataTable dtSubLoc = new DataTable();
            try
            {
                cnn.con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT SubLoc FROM tbInventory WHERE LocCode='KIT3' GROUP BY SubLoc ORDER BY SubLoc DESC", cnn.con);
                sda.Fill(dtSubLoc);
            }
            catch(Exception ex)
            {
                if (ErrorText.Trim() == "")
                {
                    ErrorText = ex.Message;
                }
                else
                {
                    ErrorText = ErrorText +"\n"+ ex.Message;
                }
            }
            cnn.con.Close();

            if (ErrorText.Trim() == "")
            {
                CboSubLocation.Items.Add("");
                foreach (DataRow row in dtSubLoc.Rows)
                {
                    CboSubLocation.Items.Add(row[0].ToString());
                }
                CboSubLocation.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("មានបញ្ហា!\n"+ErrorText,"Rachhan System",MessageBoxButtons.OK,MessageBoxIcon.Error);
                this.Close();
            }

        }

        private void CheckBtnPrint()
        {
            //Print : only a label of tab 'ទិន្នន័យឡាប៊ែល' that is not Deleted
            bool CanPrint = false;
            if (!ShowingVerify && dgvSearchResult.SelectedCells.Count > 0 && dgvSearchResult.CurrentCell != null && dgvSearchResult.CurrentCell.RowIndex > -1)
            {
                CanPrint = dgvSearchResult.Rows[dgvSearchResult.CurrentCell.RowIndex].Cells[10].Value.ToString() != "Deleted";
            }
            btnPrint.Enabled = CanPrint;
        }

    }
}
