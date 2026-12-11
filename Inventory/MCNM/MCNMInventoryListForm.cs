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
    //រាប់ស្តុក > MCNM Inventory > ទិន្នន័យរាប់ស្តុក (MCNM) : every label counted from one day to another, to find one or print it again.
    //A label is changed or deleted only by scanning its barcode in កែប្រែ/លុបរាប់ស្តុក (MCNM) (not from this list).
    //  - the days (count date From .. To) are read from tbMCNMInventory : date pickers, Refresh or F5
    //  - the search, the type and the status filter those rows here in C# (SQL LIKE is wrong for Khmer text).
    //    A search of several words wants every word somewhere in the label (code, name, maker, type, breakdown, remark, who, Label No)
    //  - a deleted label is grey, its qty struck through, with a red "Deleted" tag instead of the buttons (Status : Deleted / All status)
    //  - Export Excel : the rows the list shows, in its order
    public partial class MCNMInventoryListForm : Form
    {
        const string TypeAll = "All types";
        const int StatusActiveIndex = 0, StatusDeletedIndex = 1;        //cbStatus : Active, Deleted, All status

        readonly MCNMInventoryData DB = new MCNMInventoryData();
        readonly ErrorMsgClass EMsg = new ErrorMsgClass();
        readonly ToolTip Tips = new ToolTip();
        readonly Timer SearchTimer = new Timer { Interval = 250 };      //the list is filtered when the typing stops
        readonly Timer ReloadTimer = new Timer { Interval = 100 };      //the read of ReadAgainIfOld : after the click that activated the form
        DataTable dtAll = new DataTable();          //the labels of the days, Active and Deleted
        DataTable dtShown;                          //what the grid shows : dtAll after the search and the filters
        GridActionButtons Actions;
        Font PillFont;
        Font DeletedQtyFont;
        bool AdjustingDates;
        bool FillingTypes;
        bool Exporting;
        DateTime LastLoad = DateTime.MinValue;

        public MCNMInventoryListForm()
        {
            InitializeComponent();
            InitLook();
            ApplyPermission();
            InitFilters();
            WireEvents();
        }

        #region Setup

        private void InitLook()
        {
            picBadge.Image = InventoryUi.DrawChip(InventoryUi.IconKind.List, Color.Transparent, Color.White);
            txtSearch.IconLeft = InventoryUi.DrawIcon(InventoryUi.IconKind.Search, 32, InventoryUi.MutedFore, 2.2F);
            txtSearch.IconLeftSize = new Size(16, 16);
            InventoryUi.SetButtonIcon(btnExport, InventoryUi.IconKind.Export, InventoryUi.GreenFore);
            InventoryUi.SetButtonIcon(btnRefresh, InventoryUi.IconKind.Refresh, InventoryUi.BlueFore);
            Tips.SetToolTip(btnRefresh, "Read the list again (F5)");
            Tips.SetToolTip(btnExport, "Open the rows of the list in Excel");

            PillFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            DeletedQtyFont = new Font("Segoe UI", 9.5F, FontStyle.Bold | FontStyle.Strikeout);

            InventoryUi.StyleGrid(dgvList, 36);
            InventoryUi.Center(colID);
            InventoryUi.Muted(colID);
            InventoryUi.Muted(colDate);
            InventoryUi.Bold(colCode, InventoryUi.BlueFore);
            InventoryUi.Center(colType);
            InventoryUi.Right(colQty);
            InventoryUi.Bold(colQty, InventoryUi.TextFore);
            InventoryUi.Muted(colBy);
            colActions.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //Print only : Edit / Delete are done by scanning the label in the input form
            Actions = new GridActionButtons(dgvList, colActions, GridActionButtons.PrintButton());
            Actions.RowHasButtons = Index => !IsDeleted(RowAt(Index));      //a deleted label gets the red tag instead
        }

        //Nothing in this list writes to the database : a Read only user sees the same list
        private void ApplyPermission()
        {
            colActions.Width = Math.Max(84, Actions.NeededWidth);      //84 : room for the Deleted tag
        }

        //The list starts with this month, from the 1st to today, without the deleted labels
        private void InitFilters()
        {
            AdjustingDates = true;
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            AdjustingDates = false;

            FillingTypes = true;
            cbType.Items.Clear();
            cbType.Items.Add(TypeAll);
            cbType.SelectedIndex = 0;
            cbStatus.SelectedIndex = StatusActiveIndex;
            FillingTypes = false;
        }

        private void WireEvents()
        {
            this.Load += (s, e) => { PlaceToolbar(); LoadList(false); };
            //The tab stays open while labels are counted in another tab : read again when it is shown (not twice in a row)
            this.Activated += (s, e) => ReadAgainIfOld();
            ReloadTimer.Tick += ReloadTimer_Tick;
            this.KeyDown += Form_KeyDown;
            this.FormClosed += (s, e) => DisposeImages();

            txtSearch.TextChanged += (s, e) => { SearchTimer.Stop(); SearchTimer.Start(); };
            txtSearch.KeyDown += TxtSearch_KeyDown;
            SearchTimer.Tick += (s, e) => { SearchTimer.Stop(); RefreshView(); };
            cbType.SelectedIndexChanged += (s, e) => { if (!FillingTypes) RefreshView(); };
            cbStatus.SelectedIndexChanged += (s, e) => { if (!FillingTypes) RefreshView(); };
            dtpFrom.ValueChanged += (s, e) => DateRangeChanged(true);
            dtpTo.ValueChanged += (s, e) => DateRangeChanged(false);
            btnRefresh.Click += (s, e) => LoadList(false);
            btnExport.Click += (s, e) => ExportExcel();
            pnlToolbar.Resize += (s, e) => PlaceToolbar();

            dgvList.CellFormatting += DgvList_CellFormatting;
            dgvList.CellPainting += DgvList_CellPainting;
            dgvList.CellToolTipTextNeeded += DgvList_CellToolTipTextNeeded;
            dgvList.Resize += (s, e) => InventoryUi.PlaceEmptyLabel(lblEmpty, dgvList);
            Actions.Clicked += Actions_Clicked;
        }

        private void DisposeImages()
        {
            SearchTimer.Dispose();
            ReloadTimer.Dispose();
            Tips.Dispose();
            picBadge.Image?.Dispose();
            txtSearch.IconLeft?.Dispose();
            btnExport.Image?.Dispose();
            btnRefresh.Image?.Dispose();
            PillFont?.Dispose();
            DeletedQtyFont?.Dispose();
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                e.SuppressKeyPress = true;
                LoadList(false);
            }
            else if (e.KeyCode == Keys.F && e.Control)
            {
                e.SuppressKeyPress = true;
                txtSearch.Focus();
                txtSearch.SelectAll();
            }
        }

        //Enter : filter now (a scanner ends with Enter). Esc : empty the search.
        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SearchTimer.Stop();
                RefreshView();
                txtSearch.SelectAll();
            }
            else if (e.KeyCode == Keys.Escape && txtSearch.Text.Length > 0)
            {
                e.SuppressKeyPress = true;
                txtSearch.Text = "";
                SearchTimer.Stop();
                RefreshView();
            }
        }

        //Search box, then Type, Status and the count tag at the right : the search box takes what is left
        private void PlaceToolbar()
        {
            int Width = TextRenderer.MeasureText(lblCount.Text, lblCount.Font).Width + 24;
            pnlCount.Width = Math.Max(84, Width);
            pnlCount.Left = pnlToolbar.Width - pnlCount.Width;
            cbStatus.Left = pnlCount.Left - 10 - cbStatus.Width;
            cbType.Left = cbStatus.Left - 8 - cbType.Width;
            txtSearch.Width = Math.Max(160, cbType.Left - 8 - txtSearch.Left);
        }

        #endregion

        #region Data

        //Silent : no message (the form was only shown again; a message box would activate it and load again)
        private void LoadList(bool Silent)
        {
            ReloadTimer.Stop();             //this read is the one ReadAgainIfOld was waiting for
            string Error;
            Cursor = Cursors.WaitCursor;
            DataTable dt = DB.Load(dtpFrom.Value.Date, dtpTo.Value.Date, true, out Error);
            Cursor = Cursors.Default;
            LastLoad = DateTime.Now;

            if (Error != "")
            {
                //What is on screen stays : an empty list would look like "nothing counted" when the problem is the database
                if (dtShown == null || dtShown.Rows.Count == 0)
                    ShowEmpty("The list could not be read.\r\nCheck the network, then press F5.");
                if (!Silent)
                {
                    EMsg.AlertText = Error;
                    EMsg.ShowingMsg();
                    LastLoad = DateTime.Now;
                }
                return;
            }

            dtAll = dt;
            FillTypes();
            RefreshView();
        }

        //The form is shown again (another tab, another program, a dialog closed) : the labels counted meanwhile, here or on another PC, are read.
        //Not at once : when a click on the grid is what activated the form, new labels (newest first) would come in at the top before
        //that click, the rows would move under the mouse and the Print of a row would print another label. The timer waits for the click.
        private void ReadAgainIfOld()
        {
            if ((DateTime.Now - LastLoad).TotalSeconds > 2)
                ReloadTimer.Start();
        }

        //A timer tick comes only when no mouse message is waiting : the click (and its Print) is done unless the button is still down
        private void ReloadTimer_Tick(object sender, EventArgs e)
        {
            if (Control.MouseButtons != MouseButtons.None)
                return;
            LoadList(true);
        }

        //The types of the labels read (Terminal, Wire ...). The type chosen stays chosen.
        private void FillTypes()
        {
            string Current = cbType.SelectedIndex > 0 ? cbType.SelectedItem as string : null;
            SortedSet<string> Types = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow Row in dtAll.Rows)
            {
                string Type = Str(Row["Type"]);
                if (Type.Length > 0)
                    Types.Add(Type);
            }
            if (Current != null)
                Types.Add(Current);

            FillingTypes = true;
            cbType.BeginUpdate();
            cbType.Items.Clear();
            cbType.Items.Add(TypeAll);
            int Selected = 0;
            foreach (string Type in Types)
            {
                int Index = cbType.Items.Add(Type);
                if (Current != null && string.Equals(Type, Current, StringComparison.OrdinalIgnoreCase))
                    Selected = Index;
            }
            cbType.SelectedIndex = Selected;
            cbType.EndUpdate();
            FillingTypes = false;
        }

        //Filters dtAll into the grid. The row that was selected, the scroll and the sort of the grid are kept.
        private void RefreshView()
        {
            if (dtAll.Columns.Count == 0)
                return;

            int KeepID = SelectedID();
            int KeepTop = dgvList.FirstDisplayedScrollingRowIndex;
            DataGridViewColumn SortColumn = dgvList.SortedColumn;
            ListSortDirection SortDirection = dgvList.SortOrder == SortOrder.Descending ? ListSortDirection.Descending : ListSortDirection.Ascending;

            string[] Words = SearchWords();
            string Type = cbType.SelectedIndex > 0 ? cbType.SelectedItem as string : null;
            int Status = cbStatus.SelectedIndex;

            DataTable dt = dtAll.Clone();
            dt.BeginLoadData();
            foreach (DataRow Row in dtAll.Rows)
            {
                if (Matches(Row, Words, Type, Status))
                    dt.ImportRow(Row);
            }
            dt.EndLoadData();

            dtShown = dt;
            dgvList.DataSource = dtShown;
            if (SortColumn != null)
                dgvList.Sort(SortColumn, SortDirection);
            dgvList.ClearSelection();
            if (KeepTop >= 0)
                ScrollTo(Math.Min(KeepTop, dgvList.RowCount - 1));
            if (KeepID > 0)
                SelectRow(KeepID, false);

            int Count = dtShown.Rows.Count;
            lblCount.Text = Count.ToString("#,##0", CultureInfo.InvariantCulture) + (Count == 1 ? " label" : " labels");
            PlaceToolbar();
            btnExport.Enabled = Count > 0;
            if (Count == 0)
                ShowEmpty(dtAll.Rows.Count == 0 ? "Nothing counted in these days.\r\nChange the dates, or press F5 to read again."
                                                : "No label matches the search or the filters.");
            else
                lblEmpty.Visible = false;
        }

        private static bool Matches(DataRow Row, string[] Words, string Type, int Status)
        {
            bool Deleted = IsDeleted(Row);
            if (Status == StatusActiveIndex && Deleted || Status == StatusDeletedIndex && !Deleted)
                return false;
            if (Type != null && !string.Equals(Str(Row["Type"]), Type, StringComparison.OrdinalIgnoreCase))
                return false;
            if (Words.Length == 0)
                return true;

            string Text = MCNMInventoryData.LabelText(Row["ID"]) + "\n" + Str(Row["ID"]) + "\n" + Str(Row["Code"]) + "\n" + Str(Row["Name"]) + "\n" + Str(Row["Maker"]) + "\n" +
                          Str(Row["Type"]) + "\n" + Str(Row["Unit"]) + "\n" + Str(Row["Summary"]) + "\n" + Str(Row["Remark"]) + "\n" +
                          Str(Row["RegBy"]) + "\n" + Str(Row["UpdateBy"]);
            foreach (string Word in Words)
            {
                if (Text.IndexOf(Word, StringComparison.OrdinalIgnoreCase) < 0)
                    return false;
            }
            return true;
        }

        //The words of the search box; the * around a scanned Code 39 barcode are dropped
        private string[] SearchWords()
        {
            List<string> Words = new List<string>();
            foreach (string Part in txtSearch.Text.Split(new[] { ' ', '\t', '　' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string Word = Part.Trim('*');
                if (Word.Length > 0)
                    Words.Add(Word);
            }
            return Words.ToArray();
        }

        //The count date range can't be backwards : the picker that was not touched follows the other one
        private void DateRangeChanged(bool FromChanged)
        {
            if (AdjustingDates)
                return;
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                AdjustingDates = true;
                if (FromChanged)
                    dtpTo.Value = dtpFrom.Value;
                else
                    dtpFrom.Value = dtpTo.Value;
                AdjustingDates = false;
            }
            LoadList(false);
        }

        private void ShowEmpty(string Text)
        {
            lblEmpty.Text = Text;
            lblEmpty.Visible = true;
            InventoryUi.PlaceEmptyLabel(lblEmpty, dgvList);
            lblEmpty.BringToFront();
        }

        #endregion

        #region Grid

        private DataRow RowAt(int Index)
        {
            DataRowView Item = Index >= 0 && Index < dgvList.Rows.Count ? dgvList.Rows[Index].DataBoundItem as DataRowView : null;
            return Item?.Row;
        }

        private int SelectedID()
        {
            if (dgvList.SelectedRows.Count == 0)
                return 0;
            DataRow Row = RowAt(dgvList.SelectedRows[0].Index);
            return Row == null ? 0 : Convert.ToInt32(Row["ID"]);
        }

        private void SelectRow(int ID, bool Show)
        {
            foreach (DataGridViewRow GridRow in dgvList.Rows)
            {
                DataRow Row = RowAt(GridRow.Index);
                if (Row != null && Convert.ToInt32(Row["ID"]) == ID)
                {
                    dgvList.ClearSelection();
                    GridRow.Selected = true;
                    if (Show && !GridRow.Displayed)
                        ScrollTo(GridRow.Index);
                    return;
                }
            }
        }

        private void ScrollTo(int Index)
        {
            if (Index < 0 || Index >= dgvList.RowCount)
                return;
            try
            {
                dgvList.FirstDisplayedScrollingRowIndex = Index;
            }
            catch (InvalidOperationException)
            {
                //the grid is not shown yet (form still loading) : nothing to scroll
            }
        }

        private void DgvList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            DataRow Row = RowAt(e.RowIndex);
            if (Row == null)
                return;

            if (e.ColumnIndex == colID.Index)
            {
                e.Value = MCNMInventoryData.LabelText(Row["ID"]);
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colQty.Index)
            {
                e.Value = MCNMInventoryData.FormatQty(Row["Qty"]) + " " + Str(Row["Unit"]);
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colDate.Index && Row["RegDate"] is DateTime)
            {
                e.Value = ((DateTime)Row["RegDate"]).ToString("dd-MMM HH:mm", CultureInfo.InvariantCulture);
                e.FormattingApplied = true;
            }

            if (IsDeleted(Row))
            {
                e.CellStyle.ForeColor = InventoryUi.FaintFore;
                e.CellStyle.SelectionForeColor = InventoryUi.MutedFore;
                if (e.ColumnIndex == colQty.Index)
                    e.CellStyle.Font = DeletedQtyFont;
            }
        }

        //Type : a coloured tag. Action column of a deleted label : the red Deleted tag (the buttons are not painted on it).
        private void DgvList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == colType.Index)
            {
                DataRow Row = RowAt(e.RowIndex);
                if (Row == null)
                    return;
                e.Paint(e.CellBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
                string Type = Str(Row["Type"]);
                if (Type.Length > 0)
                {
                    InventoryUi.TypeLook Look = IsDeleted(Row)
                        ? new InventoryUi.TypeLook { Fill = Color.FromArgb(241, 245, 249), Fore = InventoryUi.FaintFore }
                        : InventoryUi.TypeColors(Type);
                    InventoryUi.DrawPill(e.Graphics, e.CellBounds, Type, PillFont, Look.Fill, Look.Fore);
                }
                e.Handled = true;
            }
            else if (e.ColumnIndex == colActions.Index && IsDeleted(RowAt(e.RowIndex)))
            {
                //GridActionButtons painted the background (it runs first) and no button
                InventoryUi.DrawPill(e.Graphics, e.CellBounds, "Deleted", PillFont, InventoryUi.RedFill, InventoryUi.RedFore);
                e.Handled = true;
            }
        }

        //The whole label on hover : name, breakdown, remark, who counted, the last change
        private void DgvList_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex == colActions.Index)
                return;
            DataRow Row = RowAt(e.RowIndex);
            if (Row == null)
                return;

            StringBuilder Sb = new StringBuilder();
            Sb.Append("Label ").Append(MCNMInventoryData.LabelText(Row["ID"])).Append("  ·  ").Append(Str(Row["Code"]));
            if (Str(Row["Type"]).Length > 0)
                Sb.Append("  ·  ").Append(Str(Row["Type"]));
            Sb.AppendLine();
            Sb.AppendLine(Str(Row["Name"]) + (Str(Row["Maker"]).Length > 0 ? "  (" + Str(Row["Maker"]) + ")" : ""));
            Sb.AppendLine("Count : " + Str(Row["Summary"]) + " = " + MCNMInventoryData.FormatQty(Row["Qty"]) + " " + Str(Row["Unit"]));
            if (Str(Row["Remark"]).Length > 0)
                Sb.AppendLine("Remark : " + Str(Row["Remark"]));
            Sb.Append("Counted by " + Str(Row["RegBy"]) + "  ·  " + DateText(Row["RegDate"]));

            bool Deleted = IsDeleted(Row);
            if (Deleted || Changed(Row))
                Sb.AppendLine().Append((Deleted ? "Deleted by " : "Changed by ") + Str(Row["UpdateBy"]) + "  ·  " + DateText(Row["UpdateDate"]));
            if (!Deleted)
                Sb.AppendLine().AppendLine().Append("To change or delete it : scan its label in កែប្រែ/លុបរាប់ស្តុក (MCNM)");
            e.ToolTipText = Sb.ToString();
        }

        private void Actions_Clicked(int RowIndex, string Key)
        {
            DataRow Row = RowAt(RowIndex);
            if (Row == null || IsDeleted(Row))
                return;
            if (Key == "Print")
                InventoryRowActions.TryPrint(this, InventoryRowActions.LabelOf(Row), true);
        }

        #endregion

        #region Export Excel

        private void ExportExcel()
        {
            if (Exporting || dtShown == null || dtShown.Rows.Count == 0)
                return;

            List<DataRow> Rows = new List<DataRow>(dgvList.RowCount);
            foreach (DataGridViewRow GridRow in dgvList.Rows)
            {
                DataRow Row = RowAt(GridRow.Index);
                if (Row != null)
                    Rows.Add(Row);
            }

            List<string> Info = new List<string>();
            Info.Add(Rows.Count + (Rows.Count == 1 ? " label" : " labels"));
            Info.Add("count date " + dtpFrom.Value.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture) +
                     " to " + dtpTo.Value.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture));
            if (cbType.SelectedIndex > 0)
                Info.Add("Type: " + cbType.Text);
            Info.Add("Status: " + cbStatus.Text);
            if (txtSearch.Text.Trim().Length > 0)
                Info.Add("Search: \"" + txtSearch.Text.Trim() + "\"");
            Info.Add("exported " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture) +
                     (MCNMInventoryData.CurrentUser().Length > 0 ? " by " + MCNMInventoryData.CurrentUser() : ""));

            Exporting = true;
            Cursor = Cursors.WaitCursor;        //Excel takes a few seconds to start
            try
            {
                InventoryExcel.Open("MCNM Stock Count List " + DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    new[] { InventoryExcel.LabelsSheet("Labels", "MCNM Stock Count List", string.Join("  ·  ", Info), Rows) });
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

        #endregion

        #region Helpers

        private static bool IsDeleted(DataRow Row)
        {
            return Row != null && string.Equals(Str(Row["Status"]), MCNMInventoryData.StatusDeleted, StringComparison.OrdinalIgnoreCase);
        }

        //Edited after it was saved (Insert writes the same time in RegDate and UpdateDate)
        private static bool Changed(DataRow Row)
        {
            return Row["RegDate"] is DateTime && Row["UpdateDate"] is DateTime &&
                   ((DateTime)Row["UpdateDate"] - (DateTime)Row["RegDate"]).TotalSeconds > 5;
        }

        private static string DateText(object Value)
        {
            return Value is DateTime ? ((DateTime)Value).ToString("dd-MMM-yyyy HH:mm", CultureInfo.InvariantCulture) : "";
        }

        private static string Str(object Value)
        {
            return Value == null || Value is DBNull ? "" : Convert.ToString(Value, CultureInfo.InvariantCulture).Trim();
        }

        #endregion
    }
}
