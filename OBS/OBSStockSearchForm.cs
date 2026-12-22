using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace MachineDeptApp.OBS
{
    //Cloned from the PP Dept App : OBSData\OBSStockSearchForm (ស្តុក OBS)
    public partial class OBSStockSearchForm : Form
    {
        SQLConnectOBS cnnOBS = new SQLConnectOBS();
        DataTable dtItemType = new DataTable();
        DataTable dtLocCode = new DataTable();
        DataTable dtStock;

        public OBSStockSearchForm()
        {
            InitializeComponent();
            this.cnnOBS.Connection();
            this.Load += OBSStockSearchForm_Load;

            //txtLeave Event
            this.txtItemType.Leave += TxtItemType_Leave;
            this.txtLocCode.Leave += TxtLocCode_Leave;

            //txtTextChange Event
            this.txtLocCode.TextChanged += TxtLocCode_TextChanged;
            this.txtItemCode.TextChanged += TxtItemCode_TextChanged;
            this.txtItemName.TextChanged += TxtItemName_TextChanged;
            this.txtLotNo.TextChanged += TxtLotNo_TextChanged;

            //DgvGotFocus Event
            this.DgvItemType.GotFocus += DgvItemType_GotFocus;
            this.DgvLocCode.GotFocus += DgvLocCode_GotFocus;

            //DgvLostFocus Event
            this.DgvItemType.LostFocus += DgvItemType_LostFocus;
            this.DgvLocCode.LostFocus += DgvLocCode_LostFocus;

            //Button Click
            this.btnShowDgvItemType.Click += BtnShowDgvItemType_Click;
            this.btnShowDgvLocCode.Click += BtnShowDgvLocCode_Click;
            this.btnSearch.Click += BtnSearch_Click;
            this.btnExport.Click += BtnExport_Click;

            //CellClick Event
            this.DgvItemType.CellClick += DgvItemType_CellClick;
            this.DgvLocCode.CellClick += DgvLocCode_CellClick;

        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            DialogResult DLS = MessageBox.Show("តើអ្នកចង់ទាញទិន្នន័យចេញមែន ឬទេ?", "Rachhan System", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DLS == DialogResult.Yes)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV file (*.csv)|*.csv";
                saveDialog.FileName = "OBS_Stock.csv";
                if (saveDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        //Write Column name
                        int columnCount = DgvStock.Columns.Count;
                        string columnNames = "";

                        //String array for Csv
                        string[] outputCsv;
                        outputCsv = new string[DgvStock.Rows.Count + 1];

                        //Set Column Name
                        for (int i = 0; i < columnCount; i++)
                        {
                            if (DgvStock.Columns[i].Visible == true)
                            {
                                columnNames += DgvStock.Columns[i].HeaderText.ToString() + ",";
                            }
                        }
                        outputCsv[0] += columnNames;

                        //Row of data 
                        for (int i = 1; (i - 1) < DgvStock.Rows.Count; i++)
                        {
                            for (int j = 0; j < columnCount; j++)
                            {
                                if (DgvStock.Columns[j].Visible == true)
                                {
                                    string Value = DgvStock.Rows[i - 1].Cells[j].Value.ToString();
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

        //txtLeave Event
        private void TxtLocCode_Leave(object sender, EventArgs e)
        {
            foreach (DataRow row in dtLocCode.Rows)
            {
                if (txtLocCode.Text.ToString().ToLower() == row[1].ToString().ToLower())
                {
                    txtLocCode.Text = row[1].ToString();
                    break;
                }
            }
        }
        private void TxtItemType_Leave(object sender, EventArgs e)
        {
            int Found = 0;
            foreach (DataRow row in dtItemType.Rows)
            {
                if (txtItemType.Text.ToString().ToLower() == row[1].ToString().ToLower())
                {
                    txtItemType.Text = row[1].ToString();
                    Found = Found + 1;
                    ChkItemType.Checked = true;
                    break;
                }
            }
            if (Found == 0 && dtItemType.Rows.Count > 0)
            {
                txtItemType.Text = dtItemType.Rows[0][1].ToString();
                ChkItemType.Checked = false;
            }
        }

        //txtTextChange Event
        private void TxtLotNo_TextChanged(object sender, EventArgs e)
        {
            if (txtLotNo.Text.Trim() != "")
            {
                ChkLotNo.Checked = true;
            }
            else
            {
                ChkLotNo.Checked = false;
            }
        }
        private void TxtItemName_TextChanged(object sender, EventArgs e)
        {
            if (txtItemName.Text.Trim() != "")
            {
                ChkItemName.Checked = true;
            }
            else
            {
                ChkItemName.Checked = false;
            }
        }
        private void TxtItemCode_TextChanged(object sender, EventArgs e)
        {
            if (txtItemCode.Text.Trim() != "")
            {
                ChkItemCode.Checked = true;
            }
            else
            {
                ChkItemCode.Checked = false;
            }
        }
        private void TxtLocCode_TextChanged(object sender, EventArgs e)
        {
            if (txtLocCode.Text.Trim() != "")
            {
                ChkLocCode.Checked = true;
            }
            else
            {
                ChkLocCode.Checked = false;
            }
        }

        //DgvGotFocus Event
        private void DgvLocCode_GotFocus(object sender, EventArgs e)
        {
            this.DgvLocCode.BringToFront();
        }
        private void DgvItemType_GotFocus(object sender, EventArgs e)
        {
            this.DgvItemType.BringToFront();
        }

        //DgvLostFocus Event
        private void DgvLocCode_LostFocus(object sender, EventArgs e)
        {
            this.DgvLocCode.SendToBack();
        }
        private void DgvItemType_LostFocus(object sender, EventArgs e)
        {
            this.DgvItemType.SendToBack();
        }

        //Button Click
        private void BtnShowDgvLocCode_Click(object sender, EventArgs e)
        {
            DgvLocCode.ClearSelection();
            if (txtLocCode.Text.Trim() != "")
            {
                foreach (DataGridViewRow DgvRow in DgvLocCode.Rows)
                {
                    if (DgvRow.Cells[1].Value.ToString().ToLower() == txtLocCode.Text.ToString().ToLower())
                    {
                        DgvRow.Selected = true;
                    }
                }
            }
            else if (DgvLocCode.Rows.Count > 0)
            {
                DgvLocCode.Rows[0].Cells[0].Selected = true;
            }
            DgvLocCode.Focus();
        }
        private void BtnShowDgvItemType_Click(object sender, EventArgs e)
        {
            DgvItemType.ClearSelection();
            if (txtItemType.Text.Trim() != "")
            {
                foreach (DataGridViewRow DgvRow in DgvItemType.Rows)
                {
                    if (DgvRow.Cells[1].Value.ToString().ToLower() == txtItemType.Text.ToString().ToLower())
                    {
                        DgvRow.Selected = true;
                    }
                }
            }
            else if (DgvItemType.Rows.Count > 0)
            {
                DgvItemType.Rows[0].Cells[0].Selected = true;
            }
            DgvItemType.Focus();
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            LbStatus.Text = "កំពុងស្វែងរក . . .";
            LbStatus.Refresh();
            LbStatus.Visible = true;
            DgvStock.Rows.Clear();
            DataTable dtSQLCond = new DataTable();
            dtSQLCond.Columns.Add("Col");
            dtSQLCond.Columns.Add("Val");

            if (ChkItemCode.Checked == true)
            {
                if (txtItemCode.Text.ToString().Contains("*") == true)
                {
                    string SearchValue = SqlText(txtItemCode.Text);
                    SearchValue = SearchValue.Replace("*", "%");
                    dtSQLCond.Rows.Add("T1.ItemCode LIKE ", "'" + SearchValue + "' ");
                }
                else
                {
                    dtSQLCond.Rows.Add("T1.ItemCode = ", "'" + SqlText(txtItemCode.Text) + "' ");
                }
            }
            if (ChkItemName.Checked == true)
            {
                dtSQLCond.Rows.Add("T3.ItemName LIKE ", "'%" + SqlText(txtItemName.Text) + "%' ");
            }
            if (ChkLotNo.Checked == true)
            {
                if (txtLotNo.Text.ToString().Contains("*") == true)
                {
                    string SearchValue = SqlText(txtLotNo.Text);
                    SearchValue = SearchValue.Replace("*", "%");
                    dtSQLCond.Rows.Add("T1.LotNo LIKE ", "'" + SearchValue + "' ");
                }
                else
                {
                    dtSQLCond.Rows.Add("T1.LotNo = ", "'" + SqlText(txtLotNo.Text) + "' ");
                }
            }
            if (ChkItemType.Checked == true)
            {
                dtSQLCond.Rows.Add("T4.ItemTypeName = ", "'" + SqlText(txtItemType.Text) + "' ");
            }
            if (ChkLocCode.Checked == true)
            {
                dtSQLCond.Rows.Add("T2.LocName = ", "'" + SqlText(txtLocCode.Text) + "' ");
            }

            string SQLConds = "";
            foreach (DataRow row in dtSQLCond.Rows)
            {
                if (SQLConds.Trim() == "")
                {
                    SQLConds = "AND " + row[0] + row[1];
                }
                else
                {
                    SQLConds = SQLConds + "AND " + row[0] + row[1];
                }
            }

            try
            {
                cnnOBS.conOBS.Open();
                //Loc & Lot & Box
                if (CboDisplayAs.SelectedIndex == 0)
                {
                    DgvStock.Columns[5].Visible = true;
                    DgvStock.Columns[6].Visible = true;
                    SqlDataAdapter sda = new SqlDataAdapter("SELECT LocCode, LocName, ItemCode, ItemName, ItemTypeName, LotNo, BoxNO, StockQty FROM" +
                                                                                        "(SELECT T1.LocCode, LocName, T1.ItemCode, T3.ItemName, T4.ItemTypeName, T1.LotNo, T1.BoxNO, Quantity-CONCAT(Qty,0) AS StockQty FROM " +
                                                                                        "(SELECT * FROM prgstock WHERE TypeCode=1) T1 " +
                                                                                        "LEFT JOIN " +
                                                                                        "(SELECT LocCode, LocName FROM mstlocation WHERE DelFlag=0) T2 " +
                                                                                        "ON T1.LocCode=T2.LocCode " +
                                                                                        "INNER JOIN " +
                                                                                        "(SELECT ItemCode, ItemName, ItemType FROM mstitem WHERE DelFlag=0) T3 " +
                                                                                        "ON T1.ItemCode=T3.ItemCode " +
                                                                                        "LEFT JOIN " +
                                                                                        "(SELECT ItemType, ItemTypeName FROM mstitemtype WHERE DelFlag=0) T4 " +
                                                                                        "ON T3.ItemType=T4.ItemType " +
                                                                                        "LEFT JOIN  " +
                                                                                        "(SELECT LocCode, ItemCode, LotNo, BoxNO, SUM(RealValueQty) AS Qty FROM prgalltransaction WHERE TypeCode =1  AND TransactionDate>'" + DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59' GROUP BY LocCode, ItemCode, LotNo, BoxNO) T5 " +
                                                                                        "ON T1.LocCode=T5.LocCode AND T1.ItemCode=T5.ItemCode AND T1.LotNo=T5.LotNo AND T1.BoxNO=T5.BoxNO " +
                                                                                        "WHERE Quantity-CONCAT(Qty,0)>0 " + SQLConds + ") TbStock " +
                                                                                        "ORDER BY LocCode ASC, ItemCode ASC, LotNo ASC, BoxNO ASC", cnnOBS.conOBS);

                    dtStock = new DataTable();
                    sda.Fill(dtStock);



                }
                //Loc & Lot
                else if (CboDisplayAs.SelectedIndex == 1)
                {
                    DgvStock.Columns[5].Visible = true;
                    DgvStock.Columns[6].Visible = false;
                    SqlDataAdapter sda = new SqlDataAdapter("SELECT LocCode, LocName, ItemCode, ItemName, ItemTypeName, LotNo,'' AS BoxNO, SUM(StockQty) AS StockQty FROM" +
                                                                                        "(SELECT T1.LocCode, LocName, T1.ItemCode, T3.ItemName, T4.ItemTypeName, T1.LotNo, T1.BoxNO, Quantity-CONCAT(Qty,0) AS StockQty FROM " +
                                                                                        "(SELECT * FROM prgstock WHERE TypeCode=1) T1 " +
                                                                                        "LEFT JOIN " +
                                                                                        "(SELECT LocCode, LocName FROM mstlocation WHERE DelFlag=0) T2 " +
                                                                                        "ON T1.LocCode=T2.LocCode " +
                                                                                        "INNER JOIN " +
                                                                                        "(SELECT ItemCode, ItemName, ItemType FROM mstitem WHERE DelFlag=0) T3 " +
                                                                                        "ON T1.ItemCode=T3.ItemCode " +
                                                                                        "LEFT JOIN " +
                                                                                        "(SELECT ItemType, ItemTypeName FROM mstitemtype WHERE DelFlag=0) T4 " +
                                                                                        "ON T3.ItemType=T4.ItemType " +
                                                                                        "LEFT JOIN  " +
                                                                                        "(SELECT LocCode, ItemCode, LotNo, BoxNO, SUM(RealValueQty) AS Qty FROM prgalltransaction WHERE TypeCode =1  AND TransactionDate>'" + DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59' GROUP BY LocCode, ItemCode, LotNo, BoxNO) T5 " +
                                                                                        "ON T1.LocCode=T5.LocCode AND T1.ItemCode=T5.ItemCode AND T1.LotNo=T5.LotNo AND T1.BoxNO=T5.BoxNO " +
                                                                                        "WHERE Quantity-CONCAT(Qty,0)>0 " + SQLConds + ") TbStock " +
                                                                                        "GROUP BY LocCode, LocName, ItemCode, ItemName, ItemTypeName, LotNo " +
                                                                                        "ORDER BY LocCode ASC, ItemCode ASC, LotNo ASC", cnnOBS.conOBS);

                    dtStock = new DataTable();
                    sda.Fill(dtStock);


                }
                //Loc
                else
                {
                    DgvStock.Columns[5].Visible = false;
                    DgvStock.Columns[6].Visible = false;
                    SqlDataAdapter sda = new SqlDataAdapter("SELECT LocCode, LocName, ItemCode, ItemName, ItemTypeName, '' AS LotNo, '' AS BoxNO, SUM(StockQty) AS StockQty FROM" +
                                                                                        "(SELECT T1.LocCode, LocName, T1.ItemCode, T3.ItemName, T4.ItemTypeName, T1.LotNo, T1.BoxNO, Quantity-CONCAT(Qty,0) AS StockQty FROM " +
                                                                                        "(SELECT * FROM prgstock WHERE TypeCode=1) T1 " +
                                                                                        "LEFT JOIN " +
                                                                                        "(SELECT LocCode, LocName FROM mstlocation WHERE DelFlag=0) T2 " +
                                                                                        "ON T1.LocCode=T2.LocCode " +
                                                                                        "INNER JOIN " +
                                                                                        "(SELECT ItemCode, ItemName, ItemType FROM mstitem WHERE DelFlag=0) T3 " +
                                                                                        "ON T1.ItemCode=T3.ItemCode " +
                                                                                        "LEFT JOIN " +
                                                                                        "(SELECT ItemType, ItemTypeName FROM mstitemtype WHERE DelFlag=0) T4 " +
                                                                                        "ON T3.ItemType=T4.ItemType " +
                                                                                        "LEFT JOIN  " +
                                                                                        "(SELECT LocCode, ItemCode, LotNo, BoxNO, SUM(RealValueQty) AS Qty FROM prgalltransaction WHERE TypeCode =1  AND TransactionDate>'" + DateTime.Now.ToString("yyyy-MM-dd") + " 23:59:59' GROUP BY LocCode, ItemCode, LotNo, BoxNO) T5 " +
                                                                                        "ON T1.LocCode=T5.LocCode AND T1.ItemCode=T5.ItemCode AND T1.LotNo=T5.LotNo AND T1.BoxNO=T5.BoxNO " +
                                                                                        "WHERE Quantity-CONCAT(Qty,0)>0 " + SQLConds + ") TbStock " +
                                                                                        "GROUP BY LocCode, LocName, ItemCode, ItemName, ItemTypeName " +
                                                                                        "ORDER BY LocCode ASC, ItemCode ASC", cnnOBS.conOBS);

                    dtStock = new DataTable();
                    sda.Fill(dtStock);
                }

                if (dtStock.Rows.Count > 0)
                {
                    DataTable dtUP = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter("SELECT TbMstItem.ItemCode, ItemName, ItemType, MstUP, TbSalesPrice.SalesUP, TbPurPrice.PurUP FROM " +
                            "(SELECT ItemCode, ItemName, ItemType, RESV4 AS MstUP FROM mstitem WHERE DelFlag=0 AND ItemType IN (0,1,2)) TbMstItem " +
                            "LEFT JOIN (SELECT T1.* FROM " +
                            "  (SELECT ItemCode, EffDate, UnitPrice AS SalesUP FROM mstsalesprice WHERE DelFlag=0) T1 " +
                            "  INNER JOIN " +
                            "  (SELECT ItemCode, EffDate FROM mstsalesprice WHERE DelFlag=0 GROUP BY ItemCode, EffDate) T2 " +
                            "  ON T1.ItemCode=T2.ItemCode AND T1.EffDate=T2.EffDate) TbSalesPrice " +
                            "ON TbMstItem.ItemCode=TbSalesPrice.ItemCode " +
                            "LEFT JOIN (SELECT T1.* FROM " +
                            "  (SELECT ItemCode, EffDate, UnitPrice AS PurUP FROM mstpurchaseprice WHERE DelFlag=0) T1 " +
                            "  INNER JOIN " +
                            "  (SELECT ItemCode, EffDate FROM mstpurchaseprice WHERE DelFlag=0 GROUP BY ItemCode, EffDate) T2 " +
                            "  ON T1.ItemCode=T2.ItemCode AND T1.EffDate=T2.EffDate) TbPurPrice " +
                            "ON TbMstItem.ItemCode=TbPurPrice.ItemCode " +
                            "GROUP BY TbMstItem.ItemCode, ItemName, ItemType, MstUP, TbSalesPrice.SalesUP, TbPurPrice.PurUP", cnnOBS.conOBS);
                    sda.Fill(dtUP);

                    dtUP.Columns.Add("UP");
                    foreach (DataRow row in dtUP.Rows)
                    {
                        if (row["ItemType"].ToString() == "1")
                        {
                            row["UP"] = row["MstUP"].ToString();
                        }
                        else
                        {
                            if (row["ItemType"].ToString() == "0")
                            {
                                if (row["SalesUP"].ToString().Trim() != "")
                                {
                                    row["UP"] = row["SalesUP"].ToString();
                                }
                                else
                                {
                                    row["UP"] = row["MstUP"].ToString();
                                }
                            }
                            else
                            {
                                if (row["PurUP"].ToString().Trim() != "")
                                {
                                    row["UP"] = row["PurUP"].ToString();
                                }
                                else
                                {
                                    row["UP"] = row["MstUP"].ToString();
                                }
                            }
                        }
                    }
                    //First price of each item, the same one as the PP app (it searched the whole price list again for every stock row)
                    Dictionary<string, string> UPs = new Dictionary<string, string>();
                    foreach (DataRow rowUP in dtUP.Rows)
                    {
                        if (!UPs.ContainsKey(rowUP["ItemCode"].ToString()))
                            UPs.Add(rowUP["ItemCode"].ToString(), rowUP["UP"].ToString());
                    }
                    double SubTotal = 0;
                    double SubTotalAmount = 0;
                    foreach (DataRow row in dtStock.Rows)
                    {
                        double UP = 0;
                        string ItemUP;
                        if (UPs.TryGetValue(row["ItemCode"].ToString(), out ItemUP))
                            UP = Convert.ToDouble(ItemUP);
                        double Amount = Convert.ToDouble(row[7].ToString()) * UP;
                        DgvStock.Rows.Add(row[0], row[1], row[2], row[3], row[4], row[5], row[6], Convert.ToDouble(row[7].ToString()), UP, Amount);
                        SubTotal = SubTotal + Convert.ToDouble(row[7].ToString());
                        SubTotalAmount += Amount;
                    }
                    if (CboDisplayAs.SelectedIndex == 0)
                    {
                        DgvStock.Rows.Add("", "", "", "", "", "", "សរុប", SubTotal, "", SubTotalAmount);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[6].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[6].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[6].Style.ForeColor = Color.Red;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[7].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[7].Style.ForeColor = Color.Red;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[9].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[9].Style.ForeColor = Color.Red;
                    }
                    else if (CboDisplayAs.SelectedIndex == 1)
                    {
                        DgvStock.Rows.Add("", "", "", "", "", "សរុប", "", SubTotal, "", SubTotalAmount);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[5].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[5].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[5].Style.ForeColor = Color.Red;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[7].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[7].Style.ForeColor = Color.Red;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[9].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[9].Style.ForeColor = Color.Red;
                    }
                    else
                    {
                        DgvStock.Rows.Add("", "", "", "", "សរុប", "", "", SubTotal, "", SubTotalAmount);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[4].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[4].Style.ForeColor = Color.Red;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[7].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[7].Style.ForeColor = Color.Red;
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[9].Style.Font = new Font("Khmer OS Battambang", 9, FontStyle.Bold);
                        DgvStock.Rows[DgvStock.Rows.Count - 1].Cells[9].Style.ForeColor = Color.Red;

                    }
                    DgvStock.ClearSelection();
                    LbStatus.Text = "ស្វែងរកឃើញទិន្នន័យ " + (DgvStock.Rows.Count - 1).ToString("N0");
                    LbStatus.Refresh();

                }
                else
                {
                    LbStatus.Text = "ស្វែងរកឃើញទិន្នន័យ 0";
                    LbStatus.Refresh();
                }

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                LbStatus.Text = "មានបញ្ហា!";
                LbStatus.Refresh();
                MessageBox.Show("មានបញ្ហា!\n" + ex.Message, "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cnnOBS.conOBS.Close();

        }


        private static string SqlText(string Text)
        {
            return Text.Replace("'", "''");
        }

        //CellClick Event
        private void DgvLocCode_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtLocCode.Text = DgvLocCode.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtLocCode.Focus();
        }
        private void DgvItemType_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtItemType.Text = DgvItemType.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtItemType.Focus();
        }

        private void OBSStockSearchForm_Load(object sender, EventArgs e)
        {
            CboDisplayAs.SelectedIndex = 2;
            try
            {
                cnnOBS.conOBS.Open();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT ItemType, ItemTypeName  FROM mstitemtype WHERE DelFlag=0 ORDER BY ItemType ASC;", cnnOBS.conOBS);
                SqlDataAdapter sda1 = new SqlDataAdapter("SELECT LocCode, LocName FROM mstlocation  WHERE DelFlag=0;", cnnOBS.conOBS);
                dtItemType = new DataTable();
                dtLocCode = new DataTable();
                sda.Fill(dtItemType);
                sda1.Fill(dtLocCode);
                foreach (DataRow row in dtItemType.Rows)
                {
                    DgvItemType.Rows.Add(row[0], row[1]);
                }
                if (DgvItemType.Rows.Count > 0)
                {
                    DgvItemType.Rows[0].Cells[1].Selected = true;
                    txtItemType.Text = DgvItemType.Rows[0].Cells[1].Value.ToString();
                    DgvItemType.Size = new Size(221, (DgvItemType.RowTemplate.Height * DgvItemType.Rows.Count) + 3);
                }
                ChkItemType.Checked = false;
                string[] ItemTypeSource = dtItemType.AsEnumerable()
                                                                    .Select<System.Data.DataRow, String>(x => x.Field<String>("ItemTypeName"))
                                                                    .ToArray();

                var ItemTsource = new AutoCompleteStringCollection();
                ItemTsource.AddRange(ItemTypeSource);
                txtItemType.AutoCompleteCustomSource = ItemTsource;

                foreach (DataRow row in dtLocCode.Rows)
                {
                    DgvLocCode.Rows.Add(row[0], row[1]);
                }
                string[] LocCodeSource = dtLocCode.AsEnumerable()
                                                                    .Select<System.Data.DataRow, String>(x => x.Field<String>("LocName"))
                                                                    .ToArray();

                var LocCsource = new AutoCompleteStringCollection();
                LocCsource.AddRange(LocCodeSource);
                txtLocCode.AutoCompleteCustomSource = LocCsource;

            }
            catch (Exception ex)
            {
                MessageBox.Show("មានបញ្ហា!\n" + ex.Message, "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cnnOBS.conOBS.Close();
        }

    }
}
