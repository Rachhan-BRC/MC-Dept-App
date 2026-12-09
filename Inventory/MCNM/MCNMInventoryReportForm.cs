using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MachineDeptApp.MsgClass;

namespace MachineDeptApp.Inventory.MCNM
{
    //រាប់ស្តុក > MCNM Inventory > របាយការណ៍រាប់ស្តុក (MCNM) (Inventory Report), made like the Inventory Report of the RM warehouse (RM-WH-System) :
    //every Active label added up per material code, compared with the OBS stock of MCNM (MC None Movement, MCNMInventoryData.CompareLocation).
    //  - Search Conditions : Item Code and Item Name (any part of them), RM Type
    //  - 4 tiles : Total RM, Matching (GAP 0), Over (GAP > 0), Minus (GAP < 0) with their share of the total.
    //    A click on a tile shows only those materials, a second click (or Total RM) shows all again.
    //  - ទិន្នន័យសរុប (Combine Data) : one row per code : Inventory Qty (its labels added up), OBS Qty, GAP = Inventory - OBS.
    //    A code that OBS has in MCNM but nobody counted is a row too, with an empty Inventory Qty. Hover : its labels.
    //  - ទិន្នន័យឡាប៊ែល (Label Data) : every label of the codes shown, the deleted ones too (pink). Print label reprints the chosen one.
    //  - Export Excel : the template Template\MCNMInventoryReportTemplate.xlsx, made like this form (InventoryReportExcel) :
    //    "Inv vs OBS" (the tiles and every code) and "All-Inventory Data" (every label)
    //The view MCA_DB.dbo.vw_GetMC_MCNMInventoryVsOBS (Inventory\MCNM\MCNMInventory_CreateView.sql) gives the same numbers. As in the RM report there is
    //no date range : every Active label counts, so the labels of an old stock count must be deleted before a new one.
    //RM Type = PEDeptDB.dbo.tbRawMaterial.Type (as the RM report), else the type on the label / in OBS.
    //OBS stock is "now"; it is read again by Calculate / F5, and when the tab is shown again after 2 minutes.
    public partial class MCNMInventoryReportForm : Form
    {
        const double ObsReuseMinutes = 2;
        const string AllTypes = "ALL";
        const string Matching = "Matching", Over = "Over", Minus = "Minus";

        static readonly Color OverFore = Color.FromArgb(234, 88, 12);
        static readonly Color DeletedBack = Color.FromArgb(255, 228, 230);
        static readonly Color DeletedSelection = Color.FromArgb(254, 205, 211);

        //One material code of the report : its Active labels and what OBS has in MCNM
        class MaterialTotal
        {
            public string Key, Code, Name, Maker, Type;
            public int Labels;
            public decimal Qty;
            public decimal? Obs;                                    //null : OBS has none in MCNM
            public readonly List<DataRow> Rows = new List<DataRow>();
        }

        readonly MCNMInventoryData DB = new MCNMInventoryData();
        readonly ErrorMsgClass EMsg = new ErrorMsgClass();
        readonly ToolTip Tips = new ToolTip();
        DataTable dtLabels = new DataTable();                       //every label, the deleted ones too, newest first, as read
        readonly List<MaterialTotal> Materials = new List<MaterialTotal>();
        readonly Dictionary<string, MaterialTotal> MaterialOfKey = new Dictionary<string, MaterialTotal>(StringComparer.OrdinalIgnoreCase);
        DataTable dtCompareAll;                                     //one row per code (Combine Data before the search)
        Dictionary<string, MCNMInventoryData.StockInfo> ObsStock;     //null : OBS could not be read (ObsError says why)
        string ObsError = "";
        DateTime ObsRead = DateTime.MinValue;
        Dictionary<string, string> RmTypes;                         //null : PEDeptDB could not be read
        DateTime RmTypesRead = DateTime.MinValue;
        string Filter = "";                                         //the tile clicked : "" (all), Matching, Over or Minus
        bool ShowingLabels;
        bool FillingTypes;
        bool Exporting;
        bool LoadFailed;
        DateTime CalculatedAt = DateTime.MinValue;
        DateTime LastLoad = DateTime.MinValue;
        Font HeaderFont, BoldFont;

        public MCNMInventoryReportForm()
        {
            InitializeComponent();
            InitLook();
            WireEvents();
            ShowTab(false);
        }

        #region Setup

        private void InitLook()
        {
            picBadge.Image = InventoryUi.DrawChip(InventoryUi.IconKind.Chart, Color.Transparent, Color.White);
            InventoryUi.SetButtonIcon(btnCalculate, InventoryUi.IconKind.Calculator, InventoryUi.BlueFore);
            InventoryUi.SetButtonIcon(btnPrint, InventoryUi.IconKind.Print, InventoryUi.VioletFore);
            InventoryUi.SetButtonIcon(btnExport, InventoryUi.IconKind.Export, InventoryUi.GreenFore);
            btnTabCompare.Image = InventoryUi.DrawIcon(InventoryUi.IconKind.Layers, 32, InventoryUi.BlueFore, 2.4F);
            btnTabLabel.Image = InventoryUi.DrawIcon(InventoryUi.IconKind.Tag, 32, InventoryUi.BlueFore, 2.4F);
            foreach (Guna.UI2.WinForms.Guna2TextBox Box in new[] { txtItemCode, txtItemName })
            {
                Box.IconLeft = InventoryUi.DrawIcon(InventoryUi.IconKind.Search, 32, InventoryUi.MutedFore, 2.2F);
                Box.IconLeftSize = new Size(14, 14);
            }

            string Loc = MCNMInventoryData.CompareLocation;
            Tips.SetToolTip(btnCalculate, "Read the labels and the OBS stock of " + Loc + " again (F5)");
            Tips.SetToolTip(btnPrint, "Reprint the label chosen in ទិន្នន័យឡាប៊ែល (Label Data)");
            Tips.SetToolTip(btnExport, "Open the report in Excel, as on screen : the tiles, every code (Inv vs OBS) and every label");
            Tips.SetToolTip(txtItemCode, "Any part of the code (Ctrl+F)  ·  Esc clears");
            Tips.SetToolTip(txtItemName, "Any part of the name  ·  Esc clears");

            HeaderFont = new Font("Khmer OS Battambang", 8.25F, FontStyle.Bold);
            BoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            StyleReportGrid(dgvCompare);
            InventoryUi.Center(colCmpNo);
            InventoryUi.Muted(colCmpNo);
            InventoryUi.Bold(colCmpCode, InventoryUi.BlueFore);
            InventoryUi.Right(colCmpInv);
            InventoryUi.Bold(colCmpInv, InventoryUi.TextFore);
            InventoryUi.Right(colCmpObs);
            InventoryUi.Right(colCmpGap);

            StyleReportGrid(dgvLabel);
            InventoryUi.Center(colLblNo);
            InventoryUi.Muted(colLblNo);
            InventoryUi.Center(colLblLabel);
            InventoryUi.Bold(colLblCode, InventoryUi.BlueFore);
            InventoryUi.Right(colLblQty);
            InventoryUi.Bold(colLblQty, InventoryUi.TextFore);
            InventoryUi.Center(colLblCode);
            InventoryUi.Center(colLblStatus);
            InventoryUi.Center(colLblRegDate);
            InventoryUi.Center(colLblUpdDate);
            InventoryUi.Muted(colLblRegDate);
            InventoryUi.Muted(colLblUpdDate);
        }

        //The grid look of the Inventory forms, with the two-line Khmer / English column titles of the RM report
        private void StyleReportGrid(Guna.UI2.WinForms.Guna2DataGridView Grid)
        {
            InventoryUi.StyleGrid(Grid, 32);
            Grid.ColumnHeadersHeight = 50;
            Grid.ThemeStyle.HeaderStyle.Height = 50;
            Grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            Grid.ThemeStyle.HeaderStyle.Font = HeaderFont;
            Grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 0, 0);     //the Khmer words need the room
        }

        private void WireEvents()
        {
            this.Load += (s, e) => Calculate(false);
            //The tab stays open while labels are counted in another tab : read again when it is shown (not twice in a row)
            this.Activated += (s, e) => { if ((DateTime.Now - LastLoad).TotalSeconds > 2) Calculate(true); };
            this.KeyDown += Form_KeyDown;
            this.FormClosed += (s, e) => DisposeImages();

            btnCalculate.Click += (s, e) => Calculate(false);
            btnPrint.Click += (s, e) => PrintLabel();
            btnExport.Click += (s, e) => ExportExcel();
            btnTabCompare.Click += (s, e) => ShowTab(false);
            btnTabLabel.Click += (s, e) => ShowTab(true);

            foreach (Guna.UI2.WinForms.Guna2TextBox Box in new[] { txtItemCode, txtItemName })
            {
                Guna.UI2.WinForms.Guna2TextBox This = Box;
                This.TextChanged += (s, e) => ShowGrids();
                This.KeyDown += (s, e) =>
                {
                    if (e.KeyCode == Keys.Escape && This.Text.Length > 0)
                    {
                        e.SuppressKeyPress = true;
                        This.Text = "";
                    }
                    else if (e.KeyCode == Keys.Enter)
                        e.SuppressKeyPress = true;          //no beep
                };
            }
            cboRMType.SelectedIndexChanged += (s, e) => { if (!FillingTypes) ShowGrids(); };

            WireTile(pnlTileTotal, "", "Every material : counted, in OBS " + MCNMInventoryData.CompareLocation + ", or both");
            WireTile(pnlTileMatching, Matching, "Click : only the materials whose count is the OBS stock (GAP 0)");
            WireTile(pnlTileOver, Over, "Click : only the materials counted more than the OBS stock (GAP above 0)");
            WireTile(pnlTileMinus, Minus, "Click : only the materials counted less than the OBS stock, or not counted (GAP below 0)");

            dgvCompare.CellFormatting += DgvCompare_CellFormatting;
            dgvCompare.CellToolTipTextNeeded += DgvCompare_CellToolTipTextNeeded;
            dgvLabel.CellFormatting += DgvLabel_CellFormatting;
            dgvLabel.SelectionChanged += (s, e) => ShowPrintState();
            dgvLabel.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) PrintLabel(); };
            dgvCompare.Resize += (s, e) => PlaceEmpty();
            dgvLabel.Resize += (s, e) => PlaceEmpty();
        }

        //The tile and everything on it can be clicked
        private void WireTile(Control Tile, string Which, string Tip)
        {
            Tile.Click += (s, e) => TileClicked(Which);
            Tips.SetToolTip(Tile, Tip);
            foreach (Control C in Tile.Controls)
            {
                C.Click += (s, e) => TileClicked(Which);
                C.Cursor = Cursors.Hand;
                Tips.SetToolTip(C, Tip);
            }
        }

        private void DisposeImages()
        {
            Tips.Dispose();
            picBadge.Image?.Dispose();
            foreach (Guna.UI2.WinForms.Guna2GradientButton Btn in new[] { btnCalculate, btnPrint, btnExport })
                Btn.Image?.Dispose();
            btnTabCompare.Image?.Dispose();
            btnTabLabel.Image?.Dispose();
            txtItemCode.IconLeft?.Dispose();
            txtItemName.IconLeft?.Dispose();
            HeaderFont?.Dispose();
            BoldFont?.Dispose();
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                e.SuppressKeyPress = true;
                Calculate(false);
            }
            else if (e.KeyCode == Keys.F && e.Control)
            {
                e.SuppressKeyPress = true;
                txtItemCode.Focus();
                txtItemCode.SelectAll();
            }
        }

        #endregion

        #region Data

        //Silent : the tab was only shown again : no message (a message box would activate it and load again),
        //and the OBS stock read less than 2 minutes ago is used again
        private void Calculate(bool Silent)
        {
            string Error;
            Cursor = Cursors.WaitCursor;
            DataTable dt = DB.LoadAll(out Error);
            if (!Silent || (DateTime.Now - ObsRead).TotalMinutes >= ObsReuseMinutes)
                ReadObsStock();
            if (!Silent || RmTypes == null && (DateTime.Now - RmTypesRead).TotalMinutes >= ObsReuseMinutes)
            {
                string RmError;
                Dictionary<string, string> Types = DB.LoadRmTypes(out RmError);
                RmTypesRead = DateTime.Now;
                if (Types != null)
                    RmTypes = Types;
            }
            Cursor = Cursors.Default;
            LastLoad = DateTime.Now;

            if (Error != "")
            {
                //What is on screen stays : an empty report would look like "nothing counted" when the problem is the database
                if (!Silent)
                {
                    EMsg.AlertText = Error;
                    EMsg.ShowingMsg();
                    LastLoad = DateTime.Now;
                }
                if (dtLabels.Rows.Count == 0)
                {
                    LoadFailed = true;
                    ShowEmpty();
                }
                return;
            }

            LoadFailed = false;
            dtLabels = dt;
            CalculatedAt = DateTime.Now;
            Totalize();
            FillTypeChoices();
            ShowTiles();
            ShowSubtitle();
            ShowGrids();
            btnExport.Enabled = Materials.Count > 0 || dtLabels.Rows.Count > 0;
        }

        //OBS is another server : when it can't be read the report still shows the count, without OBS Qty and GAP
        private void ReadObsStock()
        {
            string Error;
            ObsStock = DB.LoadObsStock(MCNMInventoryData.CompareLocation, out Error);
            ObsError = Error;
            ObsRead = DateTime.Now;
        }

        //The Active labels added up per code, then the OBS stock of MCNM beside each code (or a row of its own)
        private void Totalize()
        {
            Materials.Clear();
            MaterialOfKey.Clear();

            foreach (DataRow Row in dtLabels.Rows)
            {
                if (!IsActive(Row))
                    continue;
                string Key = MCNMInventoryData.CleanCode(Str(Row["Code"]));
                MaterialTotal M;
                if (!MaterialOfKey.TryGetValue(Key, out M))
                {
                    //The rows come newest first : the name / maker / type of the newest label is kept
                    M = new MaterialTotal { Key = Key, Code = Str(Row["Code"]), Name = Str(Row["Name"]), Maker = Str(Row["Maker"]), Type = Str(Row["Type"]) };
                    MaterialOfKey.Add(Key, M);
                    Materials.Add(M);
                }
                M.Labels++;
                M.Qty += Row["Qty"] is DBNull ? 0 : Convert.ToDecimal(Row["Qty"], CultureInfo.InvariantCulture);
                M.Rows.Add(Row);
            }

            if (ObsStock != null)
            {
                foreach (KeyValuePair<string, MCNMInventoryData.StockInfo> Item in ObsStock)
                {
                    MCNMInventoryData.StockInfo S = Item.Value;
                    MaterialTotal M;
                    if (!MaterialOfKey.TryGetValue(Item.Key, out M))
                    {
                        M = new MaterialTotal { Key = Item.Key, Code = S.Code, Name = S.Name, Maker = S.Maker, Type = S.Type };
                        MaterialOfKey.Add(Item.Key, M);
                        Materials.Add(M);
                    }
                    M.Obs = (M.Obs ?? 0) + S.Qty;
                }
            }

            foreach (MaterialTotal M in Materials)
            {
                string PeType;
                if (RmTypes != null && RmTypes.TryGetValue(M.Key, out PeType))
                    M.Type = PeType;
            }
            Materials.Sort((a, b) => string.Compare(a.Code, b.Code, StringComparison.OrdinalIgnoreCase));

            DataTable dt = new DataTable();
            dt.Columns.Add("Key", typeof(string));
            dt.Columns.Add("ItemCode", typeof(string));
            dt.Columns.Add("ItemName", typeof(string));
            dt.Columns.Add("Maker", typeof(string));
            dt.Columns.Add("RMType", typeof(string));
            dt.Columns.Add("InventoryQty", typeof(decimal));
            dt.Columns.Add("ObsQty", typeof(decimal));
            dt.Columns.Add("Gap", typeof(decimal));
            dt.Columns.Add("Result", typeof(string));
            dt.BeginLoadData();
            foreach (MaterialTotal M in Materials)
            {
                object Inventory = M.Labels > 0 ? (object)M.Qty : DBNull.Value;
                object Obs = ObsStock != null && M.Obs.HasValue ? (object)Math.Round(M.Obs.Value, 2) : DBNull.Value;
                object Gap = DBNull.Value;
                string Result = "";
                if (ObsStock != null)
                {
                    decimal G = Math.Round((M.Labels > 0 ? M.Qty : 0) - (M.Obs ?? 0), 2);
                    Gap = G;
                    Result = G == 0 ? Matching : G > 0 ? Over : Minus;
                }
                dt.Rows.Add(M.Key, M.Code, M.Name, M.Maker, M.Type, Inventory, Obs, Gap, Result);
            }
            dt.EndLoadData();
            dtCompareAll = dt;
        }

        //RM Type : ALL and the types of the report, the one chosen is kept
        private void FillTypeChoices()
        {
            string Old = cboRMType.SelectedItem as string ?? AllTypes;
            SortedSet<string> Types = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (MaterialTotal M in Materials)
            {
                if (M.Type.Length > 0)
                    Types.Add(M.Type);
            }

            FillingTypes = true;
            cboRMType.BeginUpdate();
            cboRMType.Items.Clear();
            cboRMType.Items.Add(AllTypes);
            int Chosen = 0;
            foreach (string Type in Types)
            {
                cboRMType.Items.Add(Type);
                if (string.Equals(Type, Old, StringComparison.OrdinalIgnoreCase))
                    Chosen = cboRMType.Items.Count - 1;
            }
            cboRMType.SelectedIndex = Chosen;
            cboRMType.EndUpdate();
            FillingTypes = false;
        }

        #endregion

        #region Tiles and filters

        //Total RM, Matching, Over, Minus : the count and the share of the total (of every code, before the search)
        private void ShowTiles()
        {
            int Total = Materials.Count, Counted = 0, Match = 0, More = 0, Less = 0;
            foreach (MaterialTotal M in Materials)
            {
                if (M.Labels > 0)
                    Counted++;
            }
            foreach (DataRow Row in dtCompareAll.Rows)
            {
                string Result = Convert.ToString(Row["Result"]);
                if (Result == Matching)
                    Match++;
                else if (Result == Over)
                    More++;
                else if (Result == Minus)
                    Less++;
            }

            lblTotalValue.Text = Total.ToString("#,##0", CultureInfo.InvariantCulture);
            lblTotalRate.Text = Counted.ToString("#,##0", CultureInfo.InvariantCulture) + " counted";
            ShowTile(lblMatchingValue, lblMatchingRate, Match, Total);
            ShowTile(lblOverValue, lblOverRate, More, Total);
            ShowTile(lblMinusValue, lblMinusRate, Less, Total);

            //The tile of the filter has a white ring
            pnlTileTotal.BorderThickness = Filter == "" ? 3 : 0;
            pnlTileMatching.BorderThickness = Filter == Matching ? 3 : 0;
            pnlTileOver.BorderThickness = Filter == Over ? 3 : 0;
            pnlTileMinus.BorderThickness = Filter == Minus ? 3 : 0;
            foreach (Control Tile in new Control[] { pnlTileTotal, pnlTileMatching, pnlTileOver, pnlTileMinus })
                Tile.Invalidate();
        }

        private void ShowTile(Label Value, Label Rate, int Count, int Total)
        {
            if (ObsStock == null)
            {
                Value.Text = "?";
                Rate.Text = "";
                return;
            }
            Value.Text = Count.ToString("#,##0", CultureInfo.InvariantCulture);
            Rate.Text = (Total == 0 ? 0 : Count * 100.0 / Total).ToString("0.00", CultureInfo.InvariantCulture) + "%";
        }

        //A tile shows only its materials; a second click on it (or Total RM) shows all again
        private void TileClicked(string Which)
        {
            if (Which != "" && ObsStock == null)
                return;
            Filter = Which == Filter ? "" : Which;
            ShowTiles();
            ShowGrids();
        }

        //Date & Time of the calculation, or that OBS could not be read
        private void ShowSubtitle()
        {
            string Loc = MCNMInventoryData.CompareLocation;
            int Active = 0;
            foreach (DataRow Row in dtLabels.Rows)
            {
                if (IsActive(Row))
                    Active++;
            }
            string When = "Date & Time : " + CalculatedAt.ToString("dd-MM-yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
            if (ObsStock == null)
            {
                lblSubtitle.Text = When + "  ·  OBS stock of " + Loc + " could not be read : no GAP  ·  F5 to try again";
                lblSubtitle.ForeColor = InventoryUi.RedFore;
                Tips.SetToolTip(lblSubtitle, ObsError);
            }
            else
            {
                lblSubtitle.Text = When + "  ·  " + Active + (Active == 1 ? " label" : " labels") + " vs OBS " + Loc + " (" + MCNMInventoryData.CompareLocationName + ")";
                lblSubtitle.ForeColor = InventoryUi.MutedFore;
                Tips.SetToolTip(lblSubtitle, "Inventory Qty = the Active labels added up (deleted labels are left out).\r\n" +
                                             "OBS Qty = the stock of " + Loc + " today, read " + ObsRead.ToString("HH:mm", CultureInfo.InvariantCulture) +
                                             ".\r\nGAP = Inventory Qty - OBS Qty." +
                                             (RmTypes == null ? "\r\nRM Type : PEDeptDB could not be read, the type of the label / of OBS is shown." : ""));
            }
        }

        //Both grids after the search and the tile : the codes that match, and every label of those codes. The sort of each grid is kept.
        private void ShowGrids()
        {
            if (dtCompareAll == null)
                return;
            string Code = txtItemCode.Text.Trim();
            string Name = txtItemName.Text.Trim();
            string Type = cboRMType.SelectedItem as string ?? AllTypes;

            DataTable Compare = dtCompareAll.Clone();
            HashSet<string> Keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Compare.BeginLoadData();
            foreach (DataRow Row in dtCompareAll.Rows)
            {
                if (Filter != "" && Convert.ToString(Row["Result"]) != Filter)
                    continue;
                if (Code.Length > 0 && Convert.ToString(Row["ItemCode"]).IndexOf(Code, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                if (Name.Length > 0 && Convert.ToString(Row["ItemName"]).IndexOf(Name, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                if (Type != AllTypes && !string.Equals(Convert.ToString(Row["RMType"]), Type, StringComparison.OrdinalIgnoreCase))
                    continue;
                Compare.ImportRow(Row);
                Keys.Add(Convert.ToString(Row["Key"]));
            }
            Compare.EndLoadData();

            List<DataRow> Rows = new List<DataRow>();
            foreach (DataRow Row in dtLabels.Rows)
            {
                if (Keys.Contains(MCNMInventoryData.CleanCode(Str(Row["Code"]))))
                    Rows.Add(Row);
            }
            Rows.Sort((a, b) =>
            {
                int ByCode = string.Compare(Str(a["Code"]), Str(b["Code"]), StringComparison.OrdinalIgnoreCase);
                return ByCode != 0 ? ByCode : Convert.ToInt32(a["ID"]).CompareTo(Convert.ToInt32(b["ID"]));
            });
            DataTable Labels = dtLabels.Clone();
            Labels.BeginLoadData();
            foreach (DataRow Row in Rows)
                Labels.ImportRow(Row);
            Labels.EndLoadData();

            Bind(dgvCompare, Compare);
            Bind(dgvLabel, Labels);

            btnTabCompare.Text = "ទិន្នន័យសរុប  (Combine Data)  " + Compare.Rows.Count.ToString("#,##0", CultureInfo.InvariantCulture);
            btnTabLabel.Text = "ទិន្នន័យឡាប៊ែល  (Label Data)  " + Labels.Rows.Count.ToString("#,##0", CultureInfo.InvariantCulture);
            if (Filter == "")
            {
                lblTabHint.Text = "GAP = Inventory Qty - OBS Qty  ·  click a tile to filter";
                lblTabHint.ForeColor = InventoryUi.MutedFore;
            }
            else
            {
                lblTabHint.Text = "Showing " + Filter + " only  ·  click the tile again to show all";
                lblTabHint.ForeColor = Filter == Matching ? InventoryUi.GreenFore : Filter == Over ? OverFore : InventoryUi.RedFore;
            }
            ShowEmpty();
            ShowPrintState();
        }

        private static void Bind(DataGridView Grid, DataTable Table)
        {
            DataGridViewColumn SortColumn = Grid.SortedColumn;
            ListSortDirection SortDirection = Grid.SortOrder == SortOrder.Descending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            Grid.DataSource = Table;
            if (SortColumn != null)
                Grid.Sort(SortColumn, SortDirection);
            Grid.ClearSelection();
        }

        #endregion

        #region Tabs and grids

        private void ShowTab(bool Labels)
        {
            ShowingLabels = Labels;
            dgvCompare.Visible = !Labels;
            dgvLabel.Visible = Labels;
            StyleTab(btnTabCompare, !Labels);
            StyleTab(btnTabLabel, Labels);
            ShowEmpty();
            ShowPrintState();
        }

        private static void StyleTab(Guna.UI2.WinForms.Guna2Button Tab, bool Chosen)
        {
            Tab.FillColor = Chosen ? Color.White : Color.FromArgb(236, 247, 240);
            Tab.ForeColor = Chosen ? InventoryUi.BlueFore : InventoryUi.MutedFore;
            Tab.BorderColor = Chosen ? Color.FromArgb(147, 197, 253) : Color.FromArgb(205, 234, 217);
        }

        private void ShowEmpty()
        {
            DataGridView Grid = ShowingLabels ? dgvLabel : dgvCompare;
            bool Empty = Grid.Rows.Count == 0;
            lblEmpty.Visible = Empty;
            if (!Empty)
                return;
            if (LoadFailed)
                lblEmpty.Text = "The report could not be read.\r\nCheck the network, then press F5.";
            else if (Materials.Count == 0)
                lblEmpty.Text = "Nothing counted and nothing in OBS " + MCNMInventoryData.CompareLocation + ".";
            else if (Filter != "" && txtItemCode.Text.Trim().Length == 0 && txtItemName.Text.Trim().Length == 0 && cboRMType.SelectedIndex <= 0)
                lblEmpty.Text = "No material is " + Filter + ".";
            else
                lblEmpty.Text = "No material matches the search.";
            PlaceEmpty();
            lblEmpty.BringToFront();
        }

        private void PlaceEmpty()
        {
            InventoryUi.PlaceEmptyLabel(lblEmpty, ShowingLabels ? dgvLabel : dgvCompare);
        }

        private DataRow RowOf(DataGridView Grid, int Index)
        {
            DataRowView Item = Index >= 0 && Index < Grid.Rows.Count ? Grid.Rows[Index].DataBoundItem as DataRowView : null;
            return Item?.Row;
        }

        //No : the place in the list. Qty : 1,234.5, empty when there is none. GAP : green 0, orange above 0, red below 0.
        private void DgvCompare_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == colCmpNo.Index)
            {
                e.Value = (e.RowIndex + 1).ToString(CultureInfo.InvariantCulture);
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colCmpInv.Index || e.ColumnIndex == colCmpObs.Index)
            {
                if (e.ColumnIndex == colCmpObs.Index && ObsStock == null)
                {
                    e.Value = "?";
                    e.CellStyle.ForeColor = InventoryUi.FaintFore;
                }
                else
                    e.Value = MCNMInventoryData.FormatQty(e.Value);
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colCmpGap.Index)
            {
                if (e.Value is decimal)
                {
                    decimal Gap = (decimal)e.Value;
                    Color Fore = Gap == 0 ? InventoryUi.GreenFore : Gap > 0 ? OverFore : InventoryUi.RedFore;
                    e.Value = MCNMInventoryData.FormatQty(Gap);
                    e.CellStyle.ForeColor = Fore;
                    e.CellStyle.SelectionForeColor = Fore;
                    e.CellStyle.Font = BoldFont;
                }
                else
                {
                    e.Value = "-";
                    e.CellStyle.ForeColor = InventoryUi.FaintFore;
                }
                e.FormattingApplied = true;
            }
        }

        //Hover on a code : its gap and its labels with how each one was counted
        private void DgvCompare_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            DataRow Row = RowOf(dgvCompare, e.RowIndex);
            MaterialTotal M;
            if (Row == null || !MaterialOfKey.TryGetValue(Convert.ToString(Row["Key"]), out M))
                return;
            const int MaxLines = 12;
            StringBuilder Sb = new StringBuilder();
            Sb.AppendLine(M.Code + "  ·  " + M.Name + (M.Maker.Length > 0 ? "  (" + M.Maker + ")" : ""));
            if (ObsStock != null)
                Sb.AppendLine("Inventory " + MCNMInventoryData.FormatQty(M.Labels > 0 ? M.Qty : 0) + "  -  OBS " + MCNMInventoryData.CompareLocation + " " +
                              MCNMInventoryData.FormatQty(M.Obs ?? 0) + "  =  GAP " + MCNMInventoryData.FormatQty(Row["Gap"]));
            if (M.Labels == 0)
                Sb.AppendLine("Not counted (no Active label).");
            else
                Sb.AppendLine(M.Labels + (M.Labels == 1 ? " label" : " labels") + "  ·  total " + MCNMInventoryData.FormatQty(M.Qty));
            for (int i = 0; i < M.Rows.Count && i < MaxLines; i++)
            {
                DataRow L = M.Rows[i];
                Sb.AppendLine(MCNMInventoryData.LabelText(L["ID"]) + "  :  " + SummaryText(L["Summary"]) + " = " + MCNMInventoryData.FormatQty(L["Qty"]) +
                              "   (" + Str(L["RegBy"]) + ", " + DateText(L["RegDate"]) + ")");
            }
            if (M.Rows.Count > MaxLines)
                Sb.AppendLine("... and " + (M.Rows.Count - MaxLines) + " more (see ទិន្នន័យឡាប៊ែល)");
            e.ToolTipText = Sb.ToString().TrimEnd();
        }

        //Label No as printed (NM003), the breakdown with x, dates, Status; a deleted label is pink
        private void DgvLabel_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            DataRow Row = RowOf(dgvLabel, e.RowIndex);
            if (Row == null)
                return;
            bool Deleted = !IsActive(Row);
            if (Deleted)
            {
                e.CellStyle.BackColor = DeletedBack;
                e.CellStyle.SelectionBackColor = DeletedSelection;
            }

            if (e.ColumnIndex == colLblNo.Index)
                e.Value = (e.RowIndex + 1).ToString(CultureInfo.InvariantCulture);
            else if (e.ColumnIndex == colLblLabel.Index)
                e.Value = MCNMInventoryData.LabelText(Row["ID"]);
            else if (e.ColumnIndex == colLblQty.Index)
                e.Value = MCNMInventoryData.FormatQty(Row["Qty"]);
            else if (e.ColumnIndex == colLblSummary.Index)
                e.Value = SummaryText(Row["Summary"]);
            else if (e.ColumnIndex == colLblRegDate.Index || e.ColumnIndex == colLblUpdDate.Index)
                e.Value = e.Value is DateTime ? ((DateTime)e.Value).ToString("dd-MM-yy HH:mm", CultureInfo.InvariantCulture) : "";
            else if (e.ColumnIndex == colLblStatus.Index)
            {
                Color Fore = Deleted ? InventoryUi.RedFore : InventoryUi.GreenFore;
                e.CellStyle.ForeColor = Fore;
                e.CellStyle.SelectionForeColor = Fore;
                e.CellStyle.Font = BoldFont;
                return;
            }
            else
                return;
            e.FormattingApplied = true;
        }

        #endregion

        #region Print and Export

        //Print label : only on Label Data, for an Active label
        private void ShowPrintState()
        {
            DataRow Row = ShowingLabels ? SelectedLabel() : null;
            btnPrint.Enabled = Row != null && IsActive(Row);
        }

        private DataRow SelectedLabel()
        {
            return dgvLabel.SelectedRows.Count == 0 ? null : RowOf(dgvLabel, dgvLabel.SelectedRows[0].Index);
        }

        private void PrintLabel()
        {
            DataRow Row = ShowingLabels ? SelectedLabel() : null;
            if (Row == null || !IsActive(Row))
                return;
            InventoryRowActions.TryPrint(this, InventoryRowActions.LabelOf(Row), true);
            LastLoad = DateTime.Now;            //the printer dialog activates the form again when it closes : no need to read again
        }

        //Like the RM report, into the template Template\MCNMInventoryReportTemplate.xlsx made like this form :
        //every code (not only the ones of the search / tile) and every label, the deleted ones too
        private void ExportExcel()
        {
            if (Exporting || dtCompareAll == null)
                return;

            Exporting = true;
            Cursor = Cursors.WaitCursor;        //Excel takes a few seconds to start
            try
            {
                InventoryReportExcel.Open(ExcelReport(), "MCNM Inventory Report " + DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            }
            catch (Exception ex)
            {
                EMsg.AlertText = "Export : Excel could not be opened.\n" + ex.Message;
                EMsg.ShowingMsg();
            }
            finally
            {
                Cursor = Cursors.Default;
                Application.DoEvents();         //clicks made while Excel was starting are dropped here, they must not open it again
                Exporting = false;
                LastLoad = DateTime.Now;        //coming back from Excel activates the form : no need to read again
            }
        }

        //What the Excel report shows : the Date & Time line as on the form, the rows of ទិន្នន័យសរុប, every label by code
        private InventoryReportExcel.Report ExcelReport()
        {
            string Loc = MCNMInventoryData.CompareLocation;
            string By = MCNMInventoryData.CurrentUser();
            InventoryReportExcel.Report R = new InventoryReportExcel.Report { ObsRead = ObsStock != null };
            string When = "Date & Time : " + CalculatedAt.ToString("dd-MM-yyyy hh:mm:ss tt", CultureInfo.InvariantCulture);
            string Exported = "  ·  exported " + DateTime.Now.ToString("dd-MM-yyyy hh:mm tt", CultureInfo.InvariantCulture) + (By.Length > 0 ? " by " + By : "");

            int Active = 0, Deleted = 0;
            foreach (DataRow Row in dtLabels.Rows)
            {
                if (IsActive(Row))
                    Active++;
                else
                    Deleted++;
                R.Labels.Add(Row);
            }
            R.Labels.Sort((a, b) =>
            {
                int ByCode = string.Compare(Str(a["Code"]), Str(b["Code"]), StringComparison.OrdinalIgnoreCase);
                return ByCode != 0 ? ByCode : Convert.ToInt32(a["ID"]).CompareTo(Convert.ToInt32(b["ID"]));
            });

            R.Info = When + "  ·  " + Active + (Active == 1 ? " label" : " labels") + " vs OBS " + Loc + " (" + MCNMInventoryData.CompareLocationName + ")" +
                     (ObsStock == null ? " : the OBS stock could not be read, no GAP"
                                       : ", read " + ObsRead.ToString("hh:mm tt", CultureInfo.InvariantCulture) + "  ·  GAP = Inventory Qty - OBS Qty") +
                     Exported;
            R.LabelInfo = When + "  ·  " + (Active + Deleted) + (Active + Deleted == 1 ? " label" : " labels") +
                          (Deleted > 0 ? ", " + Deleted + " deleted (pink, not added up)" : "") + Exported;

            foreach (DataRow Row in dtCompareAll.Rows)
            {
                R.Compare.Add(new object[]
                {
                    Row["ItemCode"], Row["ItemName"], Row["Maker"], Row["RMType"], Nullable(Row["InventoryQty"]), Nullable(Row["ObsQty"]), Nullable(Row["Gap"])
                });
            }
            return R;
        }

        #endregion

        #region Helpers

        private static bool IsActive(DataRow Row)
        {
            return string.Equals(Str(Row["Status"]), MCNMInventoryData.StatusActive, StringComparison.OrdinalIgnoreCase);
        }

        //12*500+36 is written 12x500+36, as on the RM report
        private static string SummaryText(object Value)
        {
            return Str(Value).Replace("*", "x");
        }

        private static object Nullable(object Value)
        {
            return Value is DBNull ? null : Value;
        }

        private static string DateText(object Value)
        {
            return Value is DateTime ? ((DateTime)Value).ToString("dd-MMM HH:mm", CultureInfo.InvariantCulture) : "";
        }

        private static string Str(object Value)
        {
            return Value == null || Value is DBNull ? "" : Convert.ToString(Value, CultureInfo.InvariantCulture).Trim();
        }

        #endregion
    }
}
