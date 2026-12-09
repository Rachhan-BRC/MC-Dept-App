using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using MachineDeptApp.MsgClass;

namespace MachineDeptApp.Inventory.MCNM
{
    //រាប់ស្តុក > MCNM Inventory > កែប្រែ/លុបរាប់ស្តុក (MCNM) : the only place where a counted label is changed or deleted.
    //  1. scan the barcode of the label : NM015/0324 = Label No / material code :
    //     the label comes in (code, name, maker, type, count breakdown, remark). Only that whole text works, with the code the
    //     label has now : the Label No alone (NM015) is refused, and so is an old label printed before its code was changed.
    //  2. change the count breakdown / remark (or the code : Enter finds the new material in OBS), then Enter or F2 : saved.
    //     "ព្រីនឡាប៊ែលថ្មី" ticked : the corrected label is printed, to replace the old one on the lot.
    //  3. or Delete : asks first, then the label leaves the count (Status Deleted : the List still shows it).
    //The right side lists the labels changed or deleted today (everybody). Esc clears the form for the next scan.
    public partial class MCNMInventoryScanEditForm : Form
    {
        //The "ព្រីនឡាប៊ែលថ្មី" tick (on when the program starts) and how many copies (2 when the program starts) : kept while the program runs
        static bool PrintChoice = true;
        static int CopiesChoice = InventoryLabelPrinter.DefaultCopies;

        readonly MCNMInventoryData DB = new MCNMInventoryData();
        readonly ErrorMsgClass EMsg = new ErrorMsgClass();
        readonly InformationMsgClass IMsg = new InformationMsgClass();
        readonly ToolTip Tips = new ToolTip();

        DataRow CurrentLabel;                   //the scanned label (null : none, the edit boxes are off)
        string FirstCode = "", FirstSummary = "", FirstRemark = "";     //what the boxes held when it was scanned : changed or not
        MCNMInventoryData.MaterialInfo Material;  //the material of the code box (null : the new code is not looked up yet)
        bool ShowingMaterial;                   //the code box is being filled by the program : don't forget the material
        bool Busy;
        DataTable dtChanged = new DataTable();
        Font PillFont, DeletedQtyFont;
        DateTime LastLoad = DateTime.MinValue;

        public MCNMInventoryScanEditForm()
        {
            InitializeComponent();
            InitLook();
            ApplyPermission();
            WireEvents();
        }

        #region Setup

        private void InitLook()
        {
            picBadge.Image = InventoryUi.DrawChip(InventoryUi.IconKind.Edit, Color.Transparent, Color.White);
            txtScan.IconLeft = InventoryUi.DrawIcon(InventoryUi.IconKind.Barcode, 32, InventoryUi.MutedFore, 2.2F);
            txtScan.IconLeftSize = new Size(20, 20);
            txtSummary.IconLeft = InventoryUi.DrawIcon(InventoryUi.IconKind.Calculator, 32, InventoryUi.MutedFore, 2.2F);
            txtSummary.IconLeftSize = new Size(20, 20);
            InventoryUi.SetButtonIcon(btnSave, InventoryUi.IconKind.Save, Color.White);
            InventoryUi.SetButtonIcon(btnDelete, InventoryUi.IconKind.Trash, InventoryUi.RedFore);
            Tips.SetToolTip(txtCode, "The material code. Change it and press Enter to take the material of another code.");
            Tips.SetToolTip(btnDelete, "Delete this label : it leaves the count (asks first)");

            PillFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            DeletedQtyFont = new Font("Segoe UI", 9.5F, FontStyle.Bold | FontStyle.Strikeout);
            InventoryUi.StyleGrid(dgvChanged, 36);
            InventoryUi.Center(colChgID);
            InventoryUi.Muted(colChgID);
            InventoryUi.Bold(colChgCode, InventoryUi.BlueFore);
            InventoryUi.Right(colChgQty);
            InventoryUi.Bold(colChgQty, InventoryUi.TextFore);
            InventoryUi.Center(colChgWhat);
            InventoryUi.Muted(colChgBy);

            lblUser.Text = "Changed by  " + (string.IsNullOrEmpty(MCNMInventoryData.CurrentUser()) ? "-" : MCNMInventoryData.CurrentUser());
            chkPrint.Checked = PrintChoice;
            nudCopies.Maximum = InventoryLabelPrinter.MaxCopies;
            nudCopies.Value = Math.Max(1, Math.Min(InventoryLabelPrinter.MaxCopies, CopiesChoice));
            Tips.SetToolTip(chkPrint, "Print new label : the corrected label is printed when it is saved");
            Tips.SetToolTip(nudCopies, "How many labels are printed for each save");
            ShowCopies();
            ShowLabel(null);
            SetState("No label scanned yet.", InventoryUi.MutedFore);
        }

        //The MC app has no Read only permission (the QC app's Admin > Permission) : whoever sees the menu can change / delete
        private void ApplyPermission()
        {
            ShowCopies();
        }

        private void WireEvents()
        {
            this.Load += (s, e) => LoadChanged();
            this.Shown += (s, e) => txtScan.Focus();
            //The tab stays open while labels are changed in another PC : read again when it is shown (not twice in a row)
            this.Activated += (s, e) => { if ((DateTime.Now - LastLoad).TotalSeconds > 2) LoadChanged(); };
            this.KeyDown += Form_KeyDown;
            this.FormClosed += (s, e) => DisposeImages();

            txtScan.KeyDown += TxtScan_KeyDown;
            txtCode.KeyDown += TxtCode_KeyDown;
            txtCode.TextChanged += TxtCode_TextChanged;
            txtSummary.TextChanged += (s, e) => UpdateTotal();
            txtSummary.KeyDown += SaveOnEnter;
            txtRemark.KeyDown += SaveOnEnter;
            btnSave.Click += (s, e) => Save();
            btnDelete.Click += (s, e) => DeleteLabel();
            chkPrint.CheckedChanged += (s, e) => { PrintChoice = chkPrint.Checked; ShowCopies(); };
            nudCopies.ValueChanged += (s, e) => CopiesChoice = (int)nudCopies.Value;
            pnlTotal.Resize += (s, e) => PlaceUnit();

            dgvChanged.CellFormatting += DgvChanged_CellFormatting;
            dgvChanged.CellPainting += DgvChanged_CellPainting;
            dgvChanged.CellToolTipTextNeeded += DgvChanged_CellToolTipTextNeeded;
            dgvChanged.Resize += (s, e) => InventoryUi.PlaceEmptyLabel(lblChangedEmpty, dgvChanged);
        }

        private void DisposeImages()
        {
            Tips.Dispose();
            picBadge.Image?.Dispose();
            txtScan.IconLeft?.Dispose();
            txtSummary.IconLeft?.Dispose();
            btnSave.Image?.Dispose();
            btnDelete.Image?.Dispose();
            PillFont?.Dispose();
            DeletedQtyFont?.Dispose();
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
                if (CurrentLabel != null && Changed() && !AskLeave())
                    return;
                ShowLabel(null);
                SetState("No label scanned yet.", InventoryUi.MutedFore);
                txtScan.Focus();
            }
            else if (e.KeyCode == Keys.F5)
            {
                e.SuppressKeyPress = true;
                LoadChanged();
            }
        }

        #endregion

        #region Scan

        private void TxtScan_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;          //no beep
            ScanLabel();
        }

        //The scan box is emptied every time : the next scan starts clean
        private void ScanLabel()
        {
            string Text = MCNMInventoryData.CleanCode(txtScan.Text);
            txtScan.Text = "";
            if (Text.Length == 0)
                return;

            int LabelNo;
            string LabelCode;
            if (!MCNMInventoryData.TryParseLabelBarcode(Text, out LabelNo, out LabelCode))
            {
                SetState("\"" + Text + "\" is not a label. Scan the barcode on the stock count label.", InventoryUi.RedFore);
                System.Media.SystemSounds.Beep.Play();
                return;
            }
            if (LabelCode.Length == 0)
            {
                SetState(MCNMInventoryData.LabelText(LabelNo) + " alone is not a label barcode. Scan the barcode on the label (" +
                         MCNMInventoryData.LabelText(LabelNo) + "/...).", InventoryUi.RedFore);
                System.Media.SystemSounds.Beep.Play();
                return;
            }
            if (CurrentLabel != null && Convert.ToInt32(CurrentLabel["ID"]) == LabelNo &&
                MCNMInventoryData.Code39Text(LabelCode) == MCNMInventoryData.Code39Text(Str(CurrentLabel["Code"])))
            {
                SetState("Label " + MCNMInventoryData.LabelText(LabelNo) + " is already here : change it, then F2 to save, or Delete.", InventoryUi.BlueFore);
                return;
            }
            if (CurrentLabel != null && Changed() && !AskLeave())
                return;

            string Error;
            Cursor = Cursors.WaitCursor;
            DataRow Row = DB.LoadLabel(LabelNo, out Error);
            Cursor = Cursors.Default;
            if (Error != "")
            {
                SetState("The label could not be read. Check the network, then scan again.", InventoryUi.RedFore);
                EMsg.AlertText = Error;
                EMsg.ShowingMsg();
                txtScan.Focus();
                return;
            }
            if (Row == null)
            {
                ShowLabel(null);
                SetState("Label " + MCNMInventoryData.LabelText(LabelNo) + " is not in the count.", InventoryUi.RedFore);
                System.Media.SystemSounds.Beep.Play();
                return;
            }
            if (!IsActive(Row))
            {
                ShowLabel(null);
                SetState("Label " + MCNMInventoryData.LabelText(LabelNo) + " was deleted already (" + Str(Row["UpdateBy"]) + ", " + DateText(Row["UpdateDate"], "dd-MMM-yyyy HH:mm") + ").",
                         InventoryUi.RedFore);
                System.Media.SystemSounds.Beep.Play();
                return;
            }
            //The code of the barcode must be the code of the label now : a label printed before its code was changed is not used any more
            if (MCNMInventoryData.Code39Text(LabelCode) != MCNMInventoryData.Code39Text(Str(Row["Code"])))
            {
                ShowLabel(null);
                SetState(Text + " : label " + MCNMInventoryData.LabelText(LabelNo) + " is code " + Str(Row["Code"]) + " now, this is an old label. " +
                         "Use its new label (print it again from the List).", InventoryUi.RedFore);
                System.Media.SystemSounds.Beep.Play();
                return;
            }

            ShowLabel(Row);
            txtSummary.Focus();
            txtSummary.SelectAll();
        }

        //"Label NM015 · counted by Vanna · 04-Dec-2026 13:17" above the boxes (or a message, when there is no label)
        private void SetState(string Text, Color Fore)
        {
            lblLabel.Text = Text;
            lblLabel.ForeColor = Fore;
        }

        //Asks before the changes of the label in the form are dropped (Enter = No)
        private bool AskLeave()
        {
            QuestionMsgClass QMsg = new QuestionMsgClass
            {
                MsgIcon = MessageBoxIcon.Warning,
                DefaultButton = MessageBoxDefaultButton.Button2,
                QAText = "ឡាប៊ែលលេខ " + MCNMInventoryData.LabelText(CurrentLabel["ID"]) + " មានការកែប្រែដែលមិនទាន់រក្សាទុក។ តើចង់បោះបង់វាមែនទេ?\n" +
                         "(Label " + MCNMInventoryData.LabelText(CurrentLabel["ID"]) + " has changes that are not saved. Drop them?)"
            };
            QMsg.ShowingMsg();
            return QMsg.UserClickedYes;
        }

        #endregion

        #region The label in the form

        //Null : no label, the boxes are emptied and switched off
        private void ShowLabel(DataRow Row)
        {
            CurrentLabel = Row;
            bool On = Row != null;
            txtCode.Enabled = txtSummary.Enabled = txtRemark.Enabled = btnSave.Enabled = btnDelete.Enabled = On;

            ShowingMaterial = true;
            txtCode.Text = On ? Str(Row["Code"]) : "";
            ShowingMaterial = false;
            Material = !On ? null : new MCNMInventoryData.MaterialInfo
            {
                Code = Str(Row["Code"]),
                Name = Str(Row["Name"]),
                Maker = Str(Row["Maker"]),
                Type = Str(Row["Type"]),
                Unit = Str(Row["Unit"])
            };
            ShowMaterialInfo();

            txtSummary.Text = !On ? "" : Str(Row["Summary"]).Length > 0 ? Str(Row["Summary"]) : MCNMInventoryData.FormatQty(Row["Qty"]).Replace(",", "");
            txtRemark.Text = On ? Str(Row["Remark"]) : "";
            FirstCode = MCNMInventoryData.CleanCode(txtCode.Text);
            FirstSummary = txtSummary.Text;
            FirstRemark = txtRemark.Text.Trim();
            UpdateTotal();

            if (On)
            {
                string Text = "Label " + MCNMInventoryData.LabelText(Row["ID"]) + "  ·  counted by " + Str(Row["RegBy"]) + "  ·  " + DateText(Row["RegDate"], "dd-MMM-yyyy HH:mm");
                if (WasChanged(Row))
                    Text += "  ·  changed by " + Str(Row["UpdateBy"]) + " " + DateText(Row["UpdateDate"], "dd-MMM HH:mm");
                SetState(Text, InventoryUi.BlueFore);
                Tips.SetToolTip(lblLabel, Text);
                SetLookupText("Change the count (or the code, then Enter), then F2 to save  ·  or Delete.", InventoryUi.MutedFore);
            }
            else
            {
                Tips.SetToolTip(lblLabel, "");
                SetLookupText("Scan a label first.", InventoryUi.FaintFore);
            }
        }

        //Something was changed since the scan
        private bool Changed()
        {
            return CurrentLabel != null &&
                   (MCNMInventoryData.CleanCode(txtCode.Text) != FirstCode || txtSummary.Text != FirstSummary || txtRemark.Text.Trim() != FirstRemark);
        }

        private void TxtCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            LookUp();
        }

        //A new code typed over the old one : the material shown is not the one of the box any more
        private void TxtCode_TextChanged(object sender, EventArgs e)
        {
            if (ShowingMaterial || Material == null)
                return;
            if (MCNMInventoryData.CleanCode(txtCode.Text) != Material.Code.ToUpperInvariant())
            {
                Material = null;
                ShowMaterialInfo();
                SetLookupText("Press Enter to find the new code.", InventoryUi.MutedFore);
                UpdateTotal();
            }
        }

        //Finds the code of the box in OBS. True when it is found (the cursor then goes to the count).
        private bool LookUp()
        {
            string Code = MCNMInventoryData.CleanCode(txtCode.Text);
            if (Code.Length == 0)
            {
                SetLookupText("Type a material code.", InventoryUi.AmberFore);
                txtCode.Focus();
                return false;
            }
            Cursor = Cursors.WaitCursor;
            string Error;
            MCNMInventoryData.MaterialInfo Found = DB.FindMaterial(Code, out Error);
            Cursor = Cursors.Default;
            if (Error != "")
            {
                SetLookupText("OBS could not be read. Check the network, then press Enter again.", InventoryUi.RedFore);
                EMsg.AlertText = Error;
                EMsg.ShowingMsg();
                return false;
            }
            if (Found == null)
            {
                SetLookupText("Code \"" + Code + "\" is not in OBS.", InventoryUi.RedFore);
                System.Media.SystemSounds.Beep.Play();
                txtCode.Focus();
                txtCode.SelectAll();
                return false;
            }
            Material = Found;
            ShowingMaterial = true;
            txtCode.Text = Found.Code;
            ShowingMaterial = false;
            ShowMaterialInfo();
            UpdateTotal();
            SetLookupText("Found in OBS  ·  unit " + (Found.Unit.Length > 0 ? Found.Unit : "-"), InventoryUi.GreenFore);
            txtSummary.Focus();
            return true;
        }

        private void ShowMaterialInfo()
        {
            SetInfo(lblInfoNameValue, Material == null ? "" : Material.Name);
            SetInfo(lblInfoMakerValue, Material == null ? "" : Material.Maker);
            SetInfo(lblInfoTypeValue, Material == null ? "" : Material.Type);
        }

        private void SetInfo(Label Value, string Text)
        {
            Value.Text = string.IsNullOrEmpty(Text) ? "-" : Text;
            Value.ForeColor = string.IsNullOrEmpty(Text) ? InventoryUi.FaintFore : InventoryUi.TextFore;
            Tips.SetToolTip(Value, Text ?? "");         //a long name is cut with ... : the whole name on hover
        }

        private void SetLookupText(string Text, Color Fore)
        {
            lblLookup.Text = Text;
            lblLookup.ForeColor = Fore;
        }

        private void UpdateTotal()
        {
            decimal Total;
            string Error;
            string Unit = Material == null ? "" : Material.Unit;
            if (txtSummary.Text.Trim().Length == 0)
            {
                lblTotalValue.Text = "0";
                lblTotalValue.ForeColor = InventoryUi.FaintFore;
                lblTotalUnit.Text = Unit;
                lblTotalUnit.ForeColor = InventoryUi.MutedFore;
            }
            else if (MCNMInventoryData.TryEvaluate(txtSummary.Text, out Total, out Error))
            {
                lblTotalValue.Text = MCNMInventoryData.FormatQty(Total);
                lblTotalValue.ForeColor = InventoryUi.TextFore;
                lblTotalUnit.Text = Unit;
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

        #endregion

        #region Save and Delete

        private void SaveOnEnter(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;
            e.SuppressKeyPress = true;
            Save();
        }

        private void Save()
        {
            if (Busy || CurrentLabel == null || !btnSave.Enabled)
                return;
            int ID = Convert.ToInt32(CurrentLabel["ID"]);
            if (!Changed())
            {
                SetLookupText("Nothing changed : change the count, the remark or the code first (Esc : scan another label).", InventoryUi.AmberFore);
                return;
            }

            //The code : looked up now when Enter was not pressed after it
            if (Material == null || MCNMInventoryData.CleanCode(txtCode.Text) != Material.Code.ToUpperInvariant())
            {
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

            Busy = true;
            try
            {
                string Summary = MCNMInventoryData.NormalizeSummary(txtSummary.Text);
                Cursor = Cursors.WaitCursor;
                MCNMInventoryData.ChangeResult Result = DB.Update(ID, Material, Summary, Qty, txtRemark.Text, out Error);
                Cursor = Cursors.Default;
                switch (Result)
                {
                    case MCNMInventoryData.ChangeResult.Done:
                        string Saved = "Label " + MCNMInventoryData.LabelText(ID) + " saved  ·  " + Material.Code + "  ·  " + MCNMInventoryData.FormatQty(Qty) + " " + Material.Unit;
                        if (chkPrint.Checked)
                        {
                            InventoryLabelPrinter.LabelInfo NewLabel = new InventoryLabelPrinter.LabelInfo
                            {
                                LabelNo = ID, Code = Material.Code, Name = Material.Name, Maker = Material.Maker, Type = Material.Type,
                                Unit = Material.Unit, Summary = Summary, Qty = Qty, CountedBy = Str(CurrentLabel["RegBy"]),
                                CountDate = CurrentLabel["RegDate"] is DateTime ? (DateTime)CurrentLabel["RegDate"] : DateTime.Now
                            };
                            Saved += InventoryRowActions.TryPrint(this, NewLabel, false, CopiesChoice)
                                ? "  ·  " + CopiesChoice + (CopiesChoice == 1 ? " new label printed" : " new labels printed") + " : replace the old one"
                                : "  ·  the new label was NOT printed";
                        }
                        ShowLabel(null);
                        SetState(Saved, InventoryUi.GreenFore);
                        LoadChanged();
                        SelectRow(ID);
                        break;
                    case MCNMInventoryData.ChangeResult.NotFound:
                        ShowLabel(null);
                        SetState("Label " + MCNMInventoryData.LabelText(ID) + " was deleted by another user meanwhile : nothing saved.", InventoryUi.RedFore);
                        LoadChanged();
                        break;
                    default:
                        EMsg.AlertText = Error;
                        EMsg.ShowingMsg();
                        return;
                }
                txtScan.Focus();
            }
            finally
            {
                Cursor = Cursors.Default;
                Busy = false;
            }
        }

        //Asks first (Enter = No), then the label leaves the count
        private void DeleteLabel()
        {
            if (Busy || CurrentLabel == null || !btnDelete.Enabled)
                return;
            int ID = Convert.ToInt32(CurrentLabel["ID"]);
            string What = Str(CurrentLabel["Code"]) + "  ·  " + MCNMInventoryData.FormatQty(CurrentLabel["Qty"]) + " " + Str(CurrentLabel["Unit"]);
            Busy = true;
            try
            {
                if (!InventoryRowActions.Delete(this, DB, CurrentLabel))
                    return;
                ShowLabel(null);
                SetState("Label " + MCNMInventoryData.LabelText(ID) + " deleted  ·  " + What + " left the count. Take the label off the lot.", InventoryUi.GreenFore);
                LoadChanged();
                SelectRow(ID);
                txtScan.Focus();
            }
            finally
            {
                Busy = false;
            }
        }

        #endregion

        #region Changed today

        private void LoadChanged()
        {
            string Error;
            DataTable dt = DB.LoadChanges(DateTime.Today, DateTime.Today, out Error);
            LastLoad = DateTime.Now;
            if (Error != "" && dtChanged.Rows.Count > 0)
                return;             //what is on screen stays : an empty list would look like "nothing changed"
            dtChanged = dt;
            dgvChanged.DataSource = dtChanged;
            dgvChanged.ClearSelection();

            int Count = dtChanged.Rows.Count;
            lblChangedCount.Text = Count + (Count == 1 ? " label" : " labels");
            int Width = TextRenderer.MeasureText(lblChangedCount.Text, lblChangedCount.Font).Width + 24;
            pnlChangedCount.Width = Math.Max(80, Width);
            pnlChangedCount.Left = pnlChangedBar.Width - pnlChangedCount.Width;

            lblChangedEmpty.Visible = Count == 0;
            lblChangedEmpty.Text = Error != "" ? "The list could not be read.\r\nCheck the network, then press F5."
                                               : "No label changed or deleted today.\r\nThe labels you change show here.";
            InventoryUi.PlaceEmptyLabel(lblChangedEmpty, dgvChanged);
            lblChangedEmpty.BringToFront();
        }

        private void SelectRow(int ID)
        {
            foreach (DataGridViewRow Row in dgvChanged.Rows)
            {
                DataRowView Item = Row.DataBoundItem as DataRowView;
                if (Item != null && Convert.ToInt32(Item["ID"]) == ID)
                {
                    dgvChanged.ClearSelection();
                    Row.Selected = true;
                    dgvChanged.FirstDisplayedScrollingRowIndex = Row.Index;
                    return;
                }
            }
        }

        private DataRow RowAt(int Index)
        {
            DataRowView Item = Index >= 0 && Index < dgvChanged.Rows.Count ? dgvChanged.Rows[Index].DataBoundItem as DataRowView : null;
            return Item?.Row;
        }

        //Qty + unit (struck through when deleted)
        private void DgvChanged_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChgQty.Index && e.ColumnIndex != colChgID.Index)
                return;
            DataRow Row = RowAt(e.RowIndex);
            if (Row == null)
                return;
            if (e.ColumnIndex == colChgID.Index)
            {
                e.Value = MCNMInventoryData.LabelText(Row["ID"]);
                e.FormattingApplied = true;
                return;
            }
            e.Value = MCNMInventoryData.FormatQty(Row["Qty"]) + " " + Str(Row["Unit"]);
            if (!IsActive(Row))
            {
                e.CellStyle.Font = DeletedQtyFont;
                e.CellStyle.ForeColor = InventoryUi.FaintFore;
                e.CellStyle.SelectionForeColor = InventoryUi.FaintFore;
            }
            e.FormattingApplied = true;
        }

        //Change : a blue "Changed" or a red "Deleted" tag
        private void DgvChanged_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colChgWhat.Index)
                return;
            DataRow Row = RowAt(e.RowIndex);
            if (Row == null)
                return;
            e.Paint(e.CellBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            bool Selected = (e.State & DataGridViewElementStates.Selected) != 0;      //the selection is the same blue as the tag
            if (IsActive(Row))
                InventoryUi.DrawPill(e.Graphics, e.CellBounds, "Changed", PillFont, Selected ? Color.White : InventoryUi.EditFill, InventoryUi.BlueFore);
            else
                InventoryUi.DrawPill(e.Graphics, e.CellBounds, "Deleted", PillFont, InventoryUi.RedFill, InventoryUi.RedFore);
            e.Handled = true;
        }

        private void DgvChanged_CellToolTipTextNeeded(object sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            DataRow Row = RowAt(e.RowIndex);
            if (Row == null)
                return;
            StringBuilder Sb = new StringBuilder();
            Sb.AppendLine("Label " + MCNMInventoryData.LabelText(Row["ID"]) + "  ·  " + Str(Row["Code"]) + "  ·  " + Str(Row["Name"]));
            Sb.AppendLine("Count : " + Str(Row["Summary"]) + " = " + MCNMInventoryData.FormatQty(Row["Qty"]) + " " + Str(Row["Unit"]));
            if (Str(Row["Remark"]).Length > 0)
                Sb.AppendLine("Remark : " + Str(Row["Remark"]));
            Sb.AppendLine("Counted by " + Str(Row["RegBy"]) + "  ·  " + DateText(Row["RegDate"], "dd-MMM HH:mm"));
            Sb.Append((IsActive(Row) ? "Changed by " : "Deleted by ") + Str(Row["UpdateBy"]) + "  ·  " + DateText(Row["UpdateDate"], "dd-MMM HH:mm"));
            e.ToolTipText = Sb.ToString();
        }

        #endregion

        #region Helpers

        private static bool IsActive(DataRow Row)
        {
            return string.Equals(Str(Row["Status"]), MCNMInventoryData.StatusActive, StringComparison.OrdinalIgnoreCase);
        }

        //Insert writes the same time in RegDate and UpdateDate
        private static bool WasChanged(DataRow Row)
        {
            return Row["RegDate"] is DateTime && Row["UpdateDate"] is DateTime && (DateTime)Row["UpdateDate"] != (DateTime)Row["RegDate"];
        }

        private static string DateText(object Value, string Format)
        {
            return Value is DateTime ? ((DateTime)Value).ToString(Format, CultureInfo.InvariantCulture) : "";
        }

        private static string Str(object Value)
        {
            return Value == null || Value is DBNull ? "" : Convert.ToString(Value, CultureInfo.InvariantCulture).Trim();
        }

        #endregion
    }
}
