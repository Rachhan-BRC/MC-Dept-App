using MachineDeptApp.Inventory.MCNM;
using MachineDeptApp.OtherClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace MachineDeptApp.MCPlans
{
    //Report MC Plan : the plan screen of the tablet app (គម្រោងផលិត), read only
    //Same POS as the tablet : printed, has a sequence No and not completed yet (PosCStatus <> 2)
    //PREPARED / WAITING RUN are not here : they are only in the memory of each tablet, not in the database (blank status here)
    public partial class ReportMCPlanForm : Form
    {
        const string MsgTitle = "System Alert";
        const string AllItems = "All";

        SQLConnect cnn = new SQLConnect();
        ExportAsCSVClass CSV = new ExportAsCSVClass();

        //MCType + MCName of tbMasterMCType : the machine list follows the chosen MC type
        DataTable dtMachine = new DataTable();
        //True while the code fills the filters >> do not search for every item
        bool FillingFilters = false;
        Font GridHeaderFont;

        //Wire colours, the same as the tablet : text in the wire name, text colour, back colour (the last match is used)
        static readonly string[][] WireColors =
        {
            new[] { "RED", "White", "Red" },
            new[] { "BLK", "White", "Black" },
            new[] { "PINK", "Black", "Pink" },
            new[] { "YEL", "Black", "Yellow" },
            new[] { "BLU", "White", "Blue" },
            new[] { "BRN", "White", "Brown" },
            new[] { "G/Y", "Black", "GreenYellow" },
            new[] { "GRN", "White", "Green" },
            new[] { "GRY", "White", "Gray" },
            new[] { "ORG", "Black", "Orange" },
            new[] { "PNK", "Black", "Pink" },
            new[] { "SKY", "Black", "SkyBlue" },
            new[] { "VLT", "White", "Purple" },
            new[] { "WHT", "Black", "White" }
        };

        public ReportMCPlanForm()
        {
            InitializeComponent();
            this.cnn.Connection();
            InitLook();

            this.Shown += ReportMCPlanForm_Shown;
            this.FormClosed += (s, e) => DisposeLook();
            this.btnRefresh.Click += (s, e) => LoadPlan();
            this.btnExport.Click += BtnExport_Click;
            this.CboMCNo.SelectedIndexChanged += Filter_Changed;
            this.CboMCType.SelectedIndexChanged += CboMCType_SelectedIndexChanged;
            this.CboMCName.SelectedIndexChanged += Filter_Changed;
            this.CboStatus.SelectedIndexChanged += Filter_Changed;
            this.pnlGridCard.Resize += (s, e) => InventoryUi.PlaceEmptyLabel(lblEmpty, dgvPlan);
            //Before the docked panels are placed : the card already has the height of its rows
            this.pnlBackground.Layout += (s, e) => FitSearchCard();
        }

        #region Look

        private void InitLook()
        {
            picBadge.Image = InventoryUi.DrawChip(InventoryUi.IconKind.Calendar, Color.Transparent, Color.White);
            InventoryUi.SetButtonIcon(btnRefresh, InventoryUi.IconKind.Refresh, InventoryUi.BlueFore);
            InventoryUi.SetButtonIcon(btnExport, InventoryUi.IconKind.Export, InventoryUi.GreenFore);

            GridHeaderFont = new Font("Khmer OS Battambang", 9F, FontStyle.Bold);
            InventoryUi.StyleGrid(dgvPlan, 36);
            dgvPlan.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
            dgvPlan.ThemeStyle.HeaderStyle.Font = GridHeaderFont;
            foreach (DataGridViewColumn Col in dgvPlan.Columns)
            {
                //The title of a column sits like its values (centred / right)
                if (Col is DataGridViewCheckBoxColumn || Col.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleCenter)
                    InventoryUi.Center(Col);
                else if (Col.DefaultCellStyle.Alignment == DataGridViewContentAlignment.MiddleRight)
                    InventoryUi.Right(Col);
                //Wide enough for its Khmer title + the sort arrow
                int TitleWidth = TextRenderer.MeasureText(Col.HeaderText, GridHeaderFont).Width + 28;
                if (Col.Width < TitleWidth)
                    Col.Width = TitleWidth;
            }
            InventoryUi.Bold(colPOSNo, InventoryUi.BlueFore);
        }

        private void DisposeLook()
        {
            picBadge.Image?.Dispose();
            btnRefresh.Image?.Dispose();
            btnExport.Image?.Dispose();
            GridHeaderFont?.Dispose();
        }

        //The filters go on a second row when the form is narrow : the card grows with them
        private void FitSearchCard()
        {
            int FlowWidth = pnlBackground.ClientSize.Width - pnlBackground.Padding.Horizontal - pnlSearch.Padding.Horizontal;
            if (FlowWidth < 200)
                return;
            int Height = flpSearch.GetPreferredSize(new Size(FlowWidth, 0)).Height + pnlSearch.Padding.Vertical;
            if (pnlSearch.Height != Height)
                pnlSearch.Height = Height;
        }

        //The same colours as the tablet : STOP green, RUN orange, FINISH red
        private void SetRowColor(DataGridViewRow dgvRow)
        {
            string Wire = dgvRow.Cells[colWire.Index].Value.ToString();
            foreach (string[] W in WireColors)
            {
                if (Wire.Contains(W[0]))
                {
                    dgvRow.Cells[colWire.Index].Style.ForeColor = Color.FromName(W[1]);
                    dgvRow.Cells[colWire.Index].Style.BackColor = Color.FromName(W[2]);
                }
            }

            Color Fore, Back;
            switch (dgvRow.Cells[colStatus.Index].Value.ToString())
            {
                case "STOP": Fore = Color.Black; Back = Color.Green; break;
                case "RUN": Fore = Color.Black; Back = Color.Orange; break;
                case "FINISH": Fore = Color.White; Back = Color.Red; break;
                default: return;
            }
            foreach (DataGridViewColumn Col in new DataGridViewColumn[] { colSeqNo, colStatus })
            {
                DataGridViewCellStyle Style = dgvRow.Cells[Col.Index].Style;
                Style.ForeColor = Fore;
                Style.BackColor = Back;
                Style.SelectionForeColor = Fore;
                Style.SelectionBackColor = Back;
            }
        }

        #endregion

        private void ReportMCPlanForm_Shown(object sender, EventArgs e)
        {
            FitSearchCard();
            LoadFilters();
            LoadPlan();
        }

        //Default : MC1, every type, every machine, RUN (the tablet also opens with Run)
        private void LoadFilters()
        {
            DataTable dtType = new DataTable();
            string LoadError = "";
            try
            {
                cnn.con.Open();
                new SqlDataAdapter("SELECT DISTINCT MCType FROM tbMasterItemPlan2 WHERE ISNULL(MCType, '') <> '' ORDER BY MCType", cnn.con).Fill(dtType);
                new SqlDataAdapter("SELECT DISTINCT MCType, MCName FROM tbMasterMCType WHERE ISNULL(MCName, '') <> '' ORDER BY MCName", cnn.con).Fill(dtMachine);
            }
            catch (Exception ex)
            {
                LoadError = ex.Message;
            }
            cnn.con.Close();

            FillingFilters = true;
            CboMCType.Items.Add(AllItems);
            foreach (DataRow row in dtType.Rows)
                CboMCType.Items.Add(row["MCType"].ToString());
            CboMCNo.SelectedIndex = 0;
            CboMCType.SelectedIndex = 0;
            CboStatus.SelectedItem = "Run";
            FillMachineNames();
            FillingFilters = false;

            if (LoadError != "")
                MessageBox.Show("Something went wrong while reading the machine list!\n" + LoadError, MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        //Machine names of the chosen MC type
        private void FillMachineNames()
        {
            List<string> Names = new List<string>();
            foreach (DataRow row in dtMachine.Rows)
            {
                string Name = row["MCName"].ToString();
                if ((CboMCType.Text == AllItems || row["MCType"].ToString() == CboMCType.Text) && !Names.Contains(Name))
                    Names.Add(Name);
            }
            CboMCName.Items.Clear();
            CboMCName.Items.Add(AllItems);
            CboMCName.Items.AddRange(Names.ToArray());
            CboMCName.SelectedIndex = 0;
        }

        private void CboMCType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (FillingFilters)
                return;
            FillingFilters = true;
            FillMachineNames();
            FillingFilters = false;
            LoadPlan();
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!FillingFilters)
                LoadPlan();
        }

        private void LoadPlan()
        {
            Cursor = Cursors.WaitCursor;
            lblSubtitle.Text = "Loading . . .";
            lblSubtitle.Refresh();
            dgvPlan.Rows.Clear();

            DataTable dtPlan = new DataTable();
            string ErrorText = "";
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = PlanCommand())
                {
                    new SqlDataAdapter(cmd).Fill(dtPlan);
                }
            }
            catch (Exception ex)
            {
                ErrorText = ex.Message;
            }
            cnn.con.Close();

            double TotalQty = 0;
            double TotalDone = 0;
            HashSet<string> Shown = new HashSet<string>();
            foreach (DataRow row in dtPlan.Rows)
            {
                //1 row per POS, like the tablet
                if (!Shown.Add(row["PosCNo"].ToString()))
                    continue;
                double Qty = ToDouble(row["PosCQty"]);
                double Done = ToDouble(row["DoneQty"]);
                TotalQty += Qty;
                TotalDone += Done;
                int i = dgvPlan.Rows.Add(
                    row["MCName"].ToString(),
                    Convert.ToInt32(row["IPQC"]) == 1,
                    ToDouble(row["PlanSeqNo"]),
                    DBNullToNull(row["PosPDelDate"]),
                    row["WIPCode"].ToString(),
                    row["ItemName"].ToString(),
                    row["PosCNo"].ToString(),
                    row["Remarks1"].ToString(),
                    row["Remarks2"].ToString(),
                    row["Remarks3"].ToString(),
                    ToDouble(row["SemiQty"]),
                    Qty,
                    row["Remarks"].ToString(),
                    row["Status"].ToString(),
                    DBNullToNull(row["ETA"]),
                    Done,
                    Convert.ToInt32(row["KIT"]) == 1,
                    Convert.ToInt32(row["NG"]) == 1);
                SetRowColor(dgvPlan.Rows[i]);
            }
            //Pin, wire and length can be long : the row grows with its text
            dgvPlan.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
            dgvPlan.ClearSelection();

            btnExport.Enabled = dgvPlan.Rows.Count > 0;
            lblEmpty.Text = ErrorText == "" ? "No plan matches the filters." : "The plan could not be read.\r\nCheck the network, then press Refresh.";
            lblEmpty.Visible = dgvPlan.Rows.Count == 0;
            InventoryUi.PlaceEmptyLabel(lblEmpty, dgvPlan);
            lblEmpty.BringToFront();
            lblSubtitle.Text = "Date & Time : " + DateTime.Now.ToString("dd-MM-yyyy HH:mm") +
                               (ErrorText == "" ? "   |   " + dgvPlan.Rows.Count.ToString("N0") + " POS   |   Plan Qty : " + TotalQty.ToString("N0") + "   |   Produced Qty : " + TotalDone.ToString("N0") : "");
            Cursor = Cursors.Default;

            if (ErrorText != "")
                MessageBox.Show("Something went wrong!\n" + ErrorText, MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private SqlCommand PlanCommand()
        {
            //MC1 / MC2 / MC3 : fixed items of the combo box, so it is safe as a part of the column names
            string MC = CboMCNo.Text;
            string SQLConds = "";
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = cnn.con;
            cmd.CommandTimeout = 60;
            if (CboMCType.Text != AllItems)
            {
                SQLConds += "AND ISNULL(P." + MC + "Type, M." + MC + "Type) = @MCType ";
                cmd.Parameters.Add("@MCType", SqlDbType.NVarChar, 100).Value = CboMCType.Text;
            }
            else
            {
                //Every type : only the POS that use this MC No
                SQLConds += "AND ISNULL(ISNULL(P." + MC + "Type, M." + MC + "Type), '') <> '' ";
            }
            if (CboMCName.Text != AllItems)
            {
                SQLConds += "AND P." + MC + "Name = @MCName ";
                cmd.Parameters.Add("@MCName", SqlDbType.NVarChar, 200).Value = CboMCName.Text;
            }
            if (CboStatus.Text != AllItems)
            {
                SQLConds += "AND P." + MC + "Status = @Status ";
                cmd.Parameters.Add("@Status", SqlDbType.Int).Value = CboStatus.Text == "Stop" ? 0 : CboStatus.Text == "Run" ? 1 : 2;
            }

            //Produced Qty : only Status = 1 (a row deleted in 'MC Complete Qty' has Status = 0)
            //KIT / NG are joined, not EXISTS : EXISTS read tbSDMCAllTransaction again for every POS (44 s instead of 0.4 s)
            cmd.CommandText = @"SELECT P." + MC + @"Name AS MCName, CASE WHEN ISNULL(P.IPQCCheck, 0) = 0 THEN 0 ELSE 1 END AS IPQC,
                                    P.PlanSeqNo, P.PosPDelDate, P.WIPCode, I.ItemName, P.PosCNo, I.Remarks1, I.Remarks2, I.Remarks3, P.SemiQty, P.PosCQty, P.Remarks,
                                    CASE WHEN P." + MC + @"Status IS NULL THEN '' WHEN P." + MC + @"Status = 0 THEN 'STOP' WHEN P." + MC + @"Status = 1 THEN 'RUN' ELSE 'FINISH' END AS Status,
                                    P." + MC + @"ETA AS ETA, ISNULL(Q.Qty, 0) AS DoneQty,
                                    CASE WHEN K.POSNo IS NULL THEN 0 ELSE 1 END AS KIT, CASE WHEN N.PosCNo IS NULL THEN 0 ELSE 1 END AS NG
                                FROM tbPOSDetailofMC P
                                LEFT JOIN tbMasterItem I ON I.ItemCode = P.WIPCode AND LEN(I.ItemCode) > 4
                                LEFT JOIN tbMasterItemPlan M ON M.ItemCode = I.ItemCode
                                LEFT JOIN (SELECT PO, ItemCode, SUM(Qty) AS Qty FROM tbPlanMCCompleteQty WHERE Status = 1 GROUP BY PO, ItemCode) Q ON Q.PO = P.PosCNo AND Q.ItemCode = P.WIPCode
                                LEFT JOIN (SELECT DISTINCT POSNo FROM tbSDMCAllTransaction WHERE CancelStatus = 0 AND LocCode = 'KIT3' AND Funct = 2) K ON K.POSNo = P.PosCNo
                                LEFT JOIN (SELECT DISTINCT PosCNo FROM tbNGInprocess WHERE MCSeqNo = '" + MC + @"') N ON N.PosCNo = P.PosCNo
                                WHERE NOT P.PosCStatus = 2 AND P.PrintStatus = 1 AND P.PlanSeqNo IS NOT NULL " + SQLConds + @"
                                ORDER BY P.PlanSeqNo, MCName, P.PosCNo";
            return cmd;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvPlan.Rows.Count == 0)
                return;
            if (MessageBox.Show("Do you want to export this report?", MsgTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            CSV.CSVErrorT = "";
            CSV.ExportAsCSV(dgvPlan, "Report MC Plan - " + DateTime.Now.ToString("yyyyMMdd HH_mm"), 0);
            if (CSV.CSVErrorT.Trim() == "OK")
                MessageBox.Show("Export successfully.", MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            else if (CSV.CSVErrorT.Trim() != "")
                MessageBox.Show("Something went wrong!\n" + CSV.CSVErrorT, MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private static double ToDouble(object value)
        {
            return value == DBNull.Value ? 0 : Convert.ToDouble(value);
        }

        private static object DBNullToNull(object value)
        {
            return value == DBNull.Value ? null : value;
        }
    }
}
