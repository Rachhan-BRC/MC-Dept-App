using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MachineDeptApp.MsgClass;

namespace MachineDeptApp.Inventory.MCNM
{
    //រាប់ស្តុក > MCNM Inventory > បញ្ចូលរាប់ស្តុក (MCNM) : the MCNM stock count.
    //  1. type the material code, Enter : Name / Maker / Type / Unit come from OBS (MCNMInventoryData.FindMaterial)
    //     or a part of a code / name (e005) : the matching OBS materials drop under the box (MaterialSuggestBox), pick one
    //  2. type how it was counted (សម្រាយចំនួន : 4804+25000, 12*500+36 ...) : the total shows while typing
    //  3. Enter or F2 (or the Save button) : one label is saved in tbMCNMInventory, and printed when "ព្រីនឡាប៊ែល" is ticked
    //The right side lists what was counted today (everybody), with Print on each row. Esc clears the input.
    //A label is changed or deleted only by scanning it in រាប់ស្តុក > MCNM Inventory > កែប្រែ/លុបរាប់ស្តុក (MCNM) (MCNMInventoryScanEditForm).
    public partial class MCNMInventoryInputForm : Form
    {

        //The "ព្រីនឡាប៊ែល" tick (on when the program starts) and how many copies (2 when the program starts) : kept while the program runs
        static bool PrintChoice = true;
        static int CopiesChoice = InventoryLabelPrinter.DefaultCopies;

        readonly MCNMInventoryData DB = new MCNMInventoryData();
        readonly ErrorMsgClass EMsg = new ErrorMsgClass();
        readonly InformationMsgClass IMsg = new InformationMsgClass();
        MCNMInventoryData.MaterialInfo Material;      //the material of the code in the box (null : not looked up / not found)
        bool ShowingMaterial;                       //the code box is being filled by the program : don't forget the material
        bool Saving;
        DataTable dtToday = new DataTable();
        GridActionButtons Actions;
        MaterialSuggestBox Suggest;                 //the list under the code box while typing

        public MCNMInventoryInputForm()
        {
            InitializeComponent();
            InitLook();
            ApplyPermission();
            WireEvents();
        }

        #region Setup

        private void InitLook()
        {
            picBadge.Image = InventoryUi.DrawChip(InventoryUi.IconKind.Box, Color.Transparent, Color.White);
            txtSummary.IconLeft = InventoryUi.DrawIcon(InventoryUi.IconKind.Calculator, 32, InventoryUi.MutedFore, 2.2F);
            txtSummary.IconLeftSize = new Size(20, 20);
            InventoryUi.SetButtonIcon(btnSave, InventoryUi.IconKind.Save, Color.White);

            InventoryUi.StyleGrid(dgvToday, 36);
            InventoryUi.Center(colTodayID);
            InventoryUi.Muted(colTodayID);
            InventoryUi.Bold(colTodayCode, InventoryUi.BlueFore);
            InventoryUi.Right(colTodayQty);
            InventoryUi.Bold(colTodayQty, InventoryUi.TextFore);
            colTodayActions.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //Print only : a label is changed or deleted by scanning it in កែប្រែ/លុបរាប់ស្តុក (MCNM)
            Actions = new GridActionButtons(dgvToday, colTodayActions, GridActionButtons.PrintButton());

            lblUser.Text = "Counted by  " + (string.IsNullOrEmpty(MCNMInventoryData.CurrentUser()) ? "-" : MCNMInventoryData.CurrentUser());
            chkPrint.Checked = PrintChoice;
            nudCopies.Maximum = InventoryLabelPrinter.MaxCopies;
            nudCopies.Value = Math.Max(1, Math.Min(InventoryLabelPrinter.MaxCopies, CopiesChoice));
            InfoTip.SetToolTip(chkPrint, "Print label : the label is printed when it is saved");
            InfoTip.SetToolTip(nudCopies, "How many labels are printed for each save");
            ShowCopies();
            ShowMaterial(null);
            SetLookupText(ReadyText, InventoryUi.MutedFore);
            UpdateTotal();
        }

        //The MC app has no Read only permission (the QC app's Admin > Permission) : whoever sees the menu can count
        private void ApplyPermission()
        {
            ShowCopies();
            colTodayActions.Width = Math.Max(40, Actions.NeededWidth);
        }

        private void WireEvents()
        {
            Suggest = new MaterialSuggestBox(txtCode);
            Suggest.Picked += Suggest_Picked;

            this.Load += (s, e) =>
            {
                LoadToday();
                MaterialSuggestBox.EnsureLoaded();          //the material list, read in the background
            };
            this.Shown += (s, e) => txtCode.Focus();
            this.KeyDown += Form_KeyDown;
            this.FormClosed += (s, e) => DisposeImages();

            txtCode.KeyDown += TxtCode_KeyDown;
            txtCode.TextChanged += TxtCode_TextChanged;
            txtSummary.TextChanged += (s, e) => UpdateTotal();
            txtSummary.KeyDown += SaveOnEnter;
            txtRemark.KeyDown += SaveOnEnter;
            btnSave.Click += (s, e) => Save();
            chkPrint.CheckedChanged += (s, e) => { PrintChoice = chkPrint.Checked; ShowCopies(); };
            nudCopies.ValueChanged += (s, e) => CopiesChoice = (int)nudCopies.Value;
            pnlTotal.Resize += (s, e) => PlaceUnit();

            dgvToday.CellFormatting += DgvToday_CellFormatting;
            dgvToday.Resize += (s, e) => InventoryUi.PlaceEmptyLabel(lblTodayEmpty, dgvToday);
            Actions.Clicked += Actions_Clicked;
        }

        private void DisposeImages()
        {
            picBadge.Image?.Dispose();
            txtSummary.IconLeft?.Dispose();
            btnSave.Image?.Dispose();
        }

        //The copies box : only when the label is printed (and the user may print)
        private void ShowCopies()
        {
            bool On = chkPrint.Checked && chkPrint.Enabled;
            nudCopies.Enabled = On;
            lblCopies.ForeColor = On ? Color.FromArgb(91, 33, 182) : InventoryUi.FaintFore;
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                e.SuppressKeyPress = true;
                Save();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                if (Suggest.Visible)
                    Suggest.Hide();                 //the first Esc only closes the list
                else
                    ClearInput(true);
            }
            else if (e.KeyCode == Keys.F5)
            {
                e.SuppressKeyPress = true;
                LoadToday();
            }
        }

        #endregion

        #region Code and material

        private void TxtCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (Suggest.HandleKey(e))           //Up / Down in the list, Enter on a highlighted material
                return;
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;          //no beep
            if (!LabelInCodeBox())
                LookUp();
        }

        //A material chosen in the list : its code goes in the box and is looked up like a typed code
        private void Suggest_Picked(MCNMInventoryData.MaterialInfo M)
        {
            ShowingMaterial = true;
            txtCode.Text = M.Code;
            ShowingMaterial = false;
            txtCode.Focus();
            LookUp();
        }

        //A label barcode (NM015/0324) scanned here by mistake : it is not a material, it is changed / deleted in the other form
        private bool LabelInCodeBox()
        {
            int LabelNo;
            string LabelCode;
            if (!MCNMInventoryData.TryParseLabelBarcode(txtCode.Text, out LabelNo, out LabelCode))
                return false;
            ClearInput(false);
            SetLookupText("That is label " + MCNMInventoryData.LabelText(LabelNo) + ". To change or delete it, scan it in កែប្រែ/លុបរាប់ស្តុក (MCNM).", InventoryUi.AmberFore);
            System.Media.SystemSounds.Beep.Play();
            return true;
        }

        //A new code typed over the old one : the material shown is not the one of the box any more
        private void TxtCode_TextChanged(object sender, EventArgs e)
        {
            if (ShowingMaterial)
                return;
            Suggest.TextChanged();
            if (Material == null)
                return;
            if (MCNMInventoryData.CleanCode(txtCode.Text) != Material.Code.ToUpperInvariant())
            {
                ShowMaterial(null);
                SetLookupText("Press Enter to find the new code.", InventoryUi.MutedFore);
            }
        }

        //Finds the code of the box in OBS. True when it is found (the cursor then goes to the count).
        private bool LookUp()
        {
            string Code = MCNMInventoryData.CleanCode(txtCode.Text);
            if (Code.Length == 0)
            {
                SetLookupText("Type a material code first.", InventoryUi.AmberFore);
                txtCode.Focus();
                return false;
            }

            Cursor = Cursors.WaitCursor;
            string Error;
            MCNMInventoryData.MaterialInfo Found = DB.FindMaterial(Code, out Error);
            Cursor = Cursors.Default;

            if (Error != "")
            {
                ShowMaterial(null);
                SetLookupText("OBS could not be read. Check the network, then press Enter again.", InventoryUi.RedFore);
                EMsg.AlertText = Error;
                EMsg.ShowingMsg();
                txtCode.Focus();
                txtCode.SelectAll();
                return false;
            }
            if (Found == null)
            {
                ShowMaterial(null);
                //Not a whole code, but a part of some codes / names : choose one of them in the list
                txtCode.Focus();
                if (Suggest.ShowForChoice())
                {
                    SetLookupText("\"" + Code + "\" is not a whole code : pick the material in the list (↑ ↓ then Enter, or click it).", InventoryUi.AmberFore);
                    return false;
                }
                SetLookupText("Code \"" + Code + "\" is not in OBS. Check the code and type it again.", InventoryUi.RedFore);
                System.Media.SystemSounds.Beep.Play();
                txtCode.Focus();
                txtCode.SelectAll();
                return false;
            }

            ShowMaterial(Found);

            //Counted already today ? (the same lot must not be counted twice)
            int Labels = 0;
            decimal Qty = 0;
            foreach (DataRow Row in dtToday.Rows)
            {
                if (string.Equals(Convert.ToString(Row["Code"]).Trim(), Found.Code, StringComparison.OrdinalIgnoreCase))
                {
                    Labels++;
                    Qty += Convert.ToDecimal(Row["Qty"], CultureInfo.InvariantCulture);
                }
            }
            if (Labels > 0)
                SetLookupText("Found in OBS  ·  already counted today : " + Labels + (Labels == 1 ? " label, " : " labels, ") +
                              MCNMInventoryData.FormatQty(Qty) + " " + Found.Unit, InventoryUi.AmberFore);
            else
                SetLookupText("Found in OBS  ·  unit " + (Found.Unit.Length > 0 ? Found.Unit : "-"), InventoryUi.GreenFore);

            txtSummary.Focus();
            txtSummary.SelectAll();
            return true;
        }

        private void ShowMaterial(MCNMInventoryData.MaterialInfo M)
        {
            Material = M;
            SetInfo(lblInfoCodeValue, M == null ? "" : M.Code);
            SetInfo(lblInfoNameValue, M == null ? "" : M.Name);
            SetInfo(lblInfoMakerValue, M == null ? "" : M.Maker);
            SetInfo(lblInfoTypeValue, M == null ? "" : M.Type);
            if (M != null && MCNMInventoryData.CleanCode(txtCode.Text) != M.Code)
            {
                ShowingMaterial = true;
                txtCode.Text = M.Code;
                ShowingMaterial = false;
            }
            UpdateTotal();
        }

        private readonly ToolTip InfoTip = new ToolTip();

        private void SetInfo(Label Value, string Text)
        {
            Value.Text = string.IsNullOrEmpty(Text) ? "-" : Text;
            Value.ForeColor = string.IsNullOrEmpty(Text) ? InventoryUi.FaintFore : InventoryUi.TextFore;
            InfoTip.SetToolTip(Value, string.IsNullOrEmpty(Text) ? "" : Text);       //a long name is cut with ... : the whole name on hover
        }

        private void SetLookupText(string Text, Color Fore)
        {
            lblLookup.Text = Text;
            lblLookup.ForeColor = Fore;
        }

        #endregion

        #region Count and Save

        private void UpdateTotal()
        {
            string Text = txtSummary.Text;
            decimal Total;
            string Error;
            if (Text.Trim().Length == 0)
            {
                lblTotalValue.Text = "0";
                lblTotalValue.ForeColor = InventoryUi.FaintFore;
                lblTotalUnit.Text = Material == null ? "" : Material.Unit;
                lblTotalUnit.ForeColor = InventoryUi.MutedFore;
            }
            else if (MCNMInventoryData.TryEvaluate(Text, out Total, out Error))
            {
                lblTotalValue.Text = MCNMInventoryData.FormatQty(Total);
                lblTotalValue.ForeColor = InventoryUi.TextFore;
                lblTotalUnit.Text = Material == null ? "" : Material.Unit;
                lblTotalUnit.ForeColor = InventoryUi.MutedFore;
            }
            else
            {
                lblTotalValue.Text = "?";
                lblTotalValue.ForeColor = InventoryUi.RedFore;
                lblTotalUnit.Text = Error;
                lblTotalUnit.ForeColor = InventoryUi.RedFore;
            }
            PlaceUnit();
        }

        //The unit (or the error) right after the number
        private void PlaceUnit()
        {
            lblTotalUnit.Left = lblTotalValue.Right + 2;
            lblTotalUnit.Width = Math.Max(20, pnlTotal.Width - lblTotalUnit.Left - 10);
        }

        private void SaveOnEnter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            Save();
        }

        private void Save()
        {
            if (Saving || !btnSave.Enabled)
                return;
            Suggest.Hide();

            //A label barcode in the code box : not a material to count
            if (LabelInCodeBox())
                return;

            //The code : looked up now when Enter was not pressed after it
            if (Material == null || MCNMInventoryData.CleanCode(txtCode.Text) != Material.Code.ToUpperInvariant())
            {
                if (MCNMInventoryData.CleanCode(txtCode.Text).Length == 0)
                {
                    IMsg.InfoText = "សូមបញ្ចូលលេខកូដវត្ថុធាតុដើម រួចចុច Enter។\n(Type the material code, then press Enter.)";
                    IMsg.ShowingMsg();
                    txtCode.Focus();
                    return;
                }
                if (!LookUp())
                    return;
            }

            decimal Qty;
            string Error;
            if (!MCNMInventoryData.TryEvaluate(txtSummary.Text, out Qty, out Error))
            {
                IMsg.InfoText = "សូមបញ្ចូលសម្រាយចំនួនឲ្យបានត្រឹមត្រូវ។\n(Check the count breakdown : " + Error + ")";
                IMsg.ShowingMsg();
                txtSummary.Focus();
                txtSummary.SelectAll();
                return;
            }

            Saving = true;
            try
            {
                string Summary = MCNMInventoryData.NormalizeSummary(txtSummary.Text);
                Cursor = Cursors.WaitCursor;
                int NewID = DB.Insert(Material, Summary, Qty, txtRemark.Text, out Error);
                Cursor = Cursors.Default;
                if (NewID == 0)
                {
                    EMsg.AlertText = Error;
                    EMsg.ShowingMsg();
                    return;
                }

                string Saved = "Saved label " + MCNMInventoryData.LabelText(NewID) + "  ·  " + Material.Code + "  ·  " + MCNMInventoryData.FormatQty(Qty) + " " + Material.Unit;
                if (chkPrint.Checked)
                {
                    InventoryLabelPrinter.LabelInfo Label = new InventoryLabelPrinter.LabelInfo
                    {
                        LabelNo = NewID, Code = Material.Code, Name = Material.Name, Maker = Material.Maker, Type = Material.Type,
                        Unit = Material.Unit, Summary = Summary, Qty = Qty, CountedBy = MCNMInventoryData.CurrentUser(), CountDate = DateTime.Now
                    };
                    if (InventoryRowActions.TryPrint(this, Label, false, CopiesChoice))
                        Saved += "  ·  " + CopiesChoice + (CopiesChoice == 1 ? " label printed" : " labels printed");
                    else
                        Saved += "  ·  the label was NOT printed";
                }

                ClearInput(false);
                SetLookupText(Saved, InventoryUi.GreenFore);
                LoadToday();
                SelectRow(NewID);
            }
            finally
            {
                Cursor = Cursors.Default;
                Saving = false;
            }
        }

        const string ReadyText = "Type a code, or a part of a code or name (e005) to pick it from the list.";

        //Ready for the next code. Esc also forgets the message of the last save.
        private void ClearInput(bool ClearMessage)
        {
            Suggest.Hide();
            ShowingMaterial = true;
            txtCode.Text = "";
            ShowingMaterial = false;
            txtSummary.Text = "";
            txtRemark.Text = "";
            ShowMaterial(null);
            if (ClearMessage)
                SetLookupText(ReadyText, InventoryUi.MutedFore);
            txtCode.Focus();
        }

        #endregion

        #region Today's list

        private void LoadToday()
        {
            string Error;
            DataTable dt = DB.Load(DateTime.Today, DateTime.Today, false, out Error);
            dtToday = dt;
            dgvToday.DataSource = dtToday;
            dgvToday.ClearSelection();

            int Count = dtToday.Rows.Count;
            lblTodayCount.Text = Count + (Count == 1 ? " label" : " labels");
            int Width = TextRenderer.MeasureText(lblTodayCount.Text, lblTodayCount.Font).Width + 24;
            pnlTodayCount.Width = Math.Max(80, Width);
            pnlTodayCount.Left = pnlTodayBar.Width - pnlTodayCount.Width;

            lblTodayEmpty.Visible = Count == 0;
            lblTodayEmpty.Text = Error != "" ? "The list could not be read." : "Nothing counted yet today.\r\nThe labels you save show here.";
            InventoryUi.PlaceEmptyLabel(lblTodayEmpty, dgvToday);
            lblTodayEmpty.BringToFront();

            if (Error != "")
            {
                EMsg.AlertText = Error;
                EMsg.ShowingMsg();
            }
        }

        private void SelectRow(int ID)
        {
            foreach (DataGridViewRow Row in dgvToday.Rows)
            {
                DataRowView Item = Row.DataBoundItem as DataRowView;
                if (Item != null && Convert.ToInt32(Item["ID"]) == ID)
                {
                    dgvToday.ClearSelection();
                    Row.Selected = true;
                    dgvToday.FirstDisplayedScrollingRowIndex = Row.Index;
                    return;
                }
            }
        }

        private DataRow RowAt(int Index)
        {
            DataRowView Item = Index >= 0 && Index < dgvToday.Rows.Count ? dgvToday.Rows[Index].DataBoundItem as DataRowView : null;
            return Item?.Row;
        }

        private void DgvToday_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == colTodayID.Index)
            {
                DataRow Row = RowAt(e.RowIndex);
                if (Row != null)
                {
                    e.Value = MCNMInventoryData.LabelText(Row["ID"]);
                    e.FormattingApplied = true;
                }
            }
            else if (e.ColumnIndex == colTodayQty.Index)
            {
                DataRow Row = RowAt(e.RowIndex);
                if (Row != null)
                {
                    e.Value = MCNMInventoryData.FormatQty(Row["Qty"]) + " " + Convert.ToString(Row["Unit"]).Trim();
                    e.FormattingApplied = true;
                }
            }
            else if (e.ColumnIndex == colTodayName.Index)
            {
                DataRow Row = RowAt(e.RowIndex);
                if (Row != null)
                    dgvToday.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = Convert.ToString(Row["Name"]) + "  ·  " +
                        Convert.ToString(Row["Maker"]) + "  ·  " + Convert.ToString(Row["Summary"]) + "  ·  " +
                        Convert.ToDateTime(Row["RegDate"]).ToString("HH:mm", CultureInfo.InvariantCulture) + " " + Convert.ToString(Row["RegBy"]) +
                        "\r\nTo change or delete it : scan its label in កែប្រែ/លុបរាប់ស្តុក (MCNM)";
            }
        }

        private void Actions_Clicked(int RowIndex, string Key)
        {
            DataRow Row = RowAt(RowIndex);
            if (Row == null)
                return;
            if (Key == "Print")
                InventoryRowActions.TryPrint(this, InventoryRowActions.LabelOf(Row), true);
        }

        #endregion
    }
}
