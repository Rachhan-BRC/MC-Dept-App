using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace MachineDeptApp.Admin
{
    public partial class MasterItemForm : Form
    {
        SQLConnect cnn = new SQLConnect();
        DataTable dtMstMCType, dtMstMCName, dtMstSlot, dtMstApplicator;
        string ErrorText = "", BeforeEdit = "";

        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, string lParam);

        public MasterItemForm()
        {
            InitializeComponent();
            this.cnn.Connection();
            this.Load += MasterItemForm_Load;
            this.Shown += MasterItemForm_Shown;
            this.btnSearch.Click += BtnSearch_Click;
            this.btnExport.Click += BtnExport_Click;
            this.dgvSearchResult.CellClick += DgvSearchResult_CellClick;
            this.dgvSearchResult.CellFormatting += DgvSearchResult_CellFormatting;
            this.dgvSearchResult.Scroll += DgvSearchResult_Scroll;
            this.dgvSearchResult.CellBeginEdit += DgvSearchResult_CellBeginEdit;
            this.dgvSearchResult.CellEndEdit += DgvSearchResult_CellEndEdit;

            this.dgvMCType.LostFocus += DgvMCType_LostFocus;
            this.dgvMCType.CellClick += DgvMCType_CellClick;

            this.dgvMCName.LostFocus += DgvMCName_LostFocus;
            this.dgvMCName.CellClick += DgvMCName_CellClick;

            this.dgvSlot.LostFocus += DgvSlot_LostFocus;
            this.dgvSlot.CellClick += DgvSlot_CellClick;

            //Applicator popup = search box + list (closes when focus leaves it)
            this.panelApplicator.Leave += PanelApplicator_Leave;
            this.txtApplicatorSearch.TextChanged += TxtApplicatorSearch_TextChanged;
            this.txtApplicatorSearch.KeyDown += TxtApplicatorSearch_KeyDown;
            this.dgvApplicator.CellClick += DgvApplicator_CellClick;
            this.dgvApplicator.KeyDown += DgvApplicator_KeyDown;

            this.dgvStatus.LostFocus += DgvStatus_LostFocus;
            this.dgvStatus.CellClick += DgvStatus_CellClick;

            this.cboMCType.TextChanged += Cbmctype_TextChanged;
            this.txtWIPCode.TextChanged += TxtWIPCode_TextChanged;
            this.txtWIPName.TextChanged += TxtWIPName_TextChanged;
            this.txtModel.TextChanged += TxtModel_TextChanged;
            this.txtMCName.TextChanged += TxtMCName_TextChanged;
            this.cboSlot.TextChanged += CboSlot_TextChanged;

        }

        private void CboSlot_TextChanged(object sender, EventArgs e)
        {
            if (cboSlot.Text.Trim() != "")
                chkSlot.Checked = true;
            else
                chkSlot.Checked = false;
        }

        private void TxtMCName_TextChanged(object sender, EventArgs e)
        {
            if (txtMCName.Text.Trim() != "")
                chkMCName.Checked = true;
            else
                chkMCName.Checked = false;
        }
        private void TxtModel_TextChanged(object sender, EventArgs e)
        {
            if (txtModel.Text.Trim() != "")
                chkModel.Checked = true;
            else
                chkModel.Checked = false;
        }
        private void TxtWIPName_TextChanged(object sender, EventArgs e)
        {
            if (txtWIPName.Text.Trim() != "")
                chkWIPName.Checked = true;
            else
                chkWIPName.Checked = false;
        }
        private void TxtWIPCode_TextChanged(object sender, EventArgs e)
        {
            if(txtWIPCode.Text.Trim() != "")
                chkWIPCode.Checked = true;
            else
                chkWIPCode.Checked = false; 
        }
        private void DgvSearchResult_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvSearchResult.Columns[e.ColumnIndex].Name == "ColRemark")
                {
                    string NewValue = dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
                    if (BeforeEdit != NewValue)
                    {
                        if (dgvSearchResult.SelectedCells.Count > 0 && dgvSearchResult.CurrentCell != null &&
                        dgvSearchResult.CurrentRow.Index >= 0 && dgvSearchResult.CurrentCell.ColumnIndex >= 0)
                        {
                            string WIPCode = dgvSearchResult.CurrentRow.Cells["ColCode"].Value.ToString();
                            SaveStatusOrRemark(WIPCode, "Remarks", NewValue);
                        }
                    }

                }
            }

        }
        private void DgvSearchResult_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvSearchResult.Columns[e.ColumnIndex].Name == "ColRemark")
                    BeforeEdit = dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
            }
        }
        private void DgvSearchResult_Scroll(object sender, ScrollEventArgs e)
        {
            dgvMCType.SendToBack();
            dgvMCName.SendToBack();
            dgvSlot.SendToBack();
            panelApplicator.SendToBack();
            dgvStatus.SendToBack();
        }
        private void DgvMCName_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSearchResult.SelectedCells.Count > 0 && dgvSearchResult.CurrentCell != null && 
                dgvSearchResult.CurrentRow.Index >= 0 && dgvSearchResult.CurrentCell.ColumnIndex >= 0 && 
                dgvMCName.SelectedCells.Count > 0 && dgvMCName.CurrentCell != null)
            {
                string WIPCode = dgvSearchResult.CurrentRow.Cells["ColCode"].Value.ToString(), 
                    ColName = dgvSearchResult.Columns[dgvSearchResult.CurrentCell.ColumnIndex].Name,
                    SelectedValue = dgvMCName.CurrentRow.Cells[0].Value?.ToString() ?? "";

                if (ColName.Contains("MCName"))
                {
                    ColName = ColName.Replace("ColMCName", "");
                    SaveMCName(WIPCode, ColName, SelectedValue);
                }

            }
        }
        private void DgvMCName_LostFocus(object sender, EventArgs e)
        {
            dgvMCName.SendToBack();
        }
        private void BtnExport_Click(object sender, EventArgs e)
        {
            DialogResult DLS = MessageBox.Show("តើអ្នកចង់ទាញទិន្នន័យចេញមែន ឬទេ?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DLS == DialogResult.Yes)
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV file (*.csv)|*.csv";
                saveDialog.FileName = "MasterItem.csv";
                if (saveDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        //Write Column name
                        int columnCount = 0;
                        foreach (DataGridViewColumn DgvCol in dgvSearchResult.Columns)
                        {
                            if (DgvCol.Visible == true)
                            {
                                columnCount = columnCount + 1;
                            }
                        }
                        string columnNames = "";

                        //String array for Csv
                        string[] outputCsv;
                        outputCsv = new string[dgvSearchResult.Rows.Count + 1];

                        //Set Column Name
                        for (int i = 0; i < columnCount; i++)
                        {
                            if (dgvSearchResult.Columns[i].Visible == true)
                            {
                                columnNames += dgvSearchResult.Columns[i].HeaderText.ToString() + ",";
                            }
                        }
                        outputCsv[0] += columnNames;

                        //Row of data 
                        for (int i = 1; (i - 1) < dgvSearchResult.Rows.Count; i++)
                        {
                            for (int j = 0; j < columnCount; j++)
                            {
                                if (dgvSearchResult.Columns[j].Visible == true)
                                {
                                    string Value = "";
                                    if (dgvSearchResult.Rows[i - 1].Cells[j].Value != null)
                                    {
                                        Value = dgvSearchResult.Rows[i - 1].Cells[j].Value.ToString();
                                    }
                                    //Fix don't separate if it contain '\n' or ','
                                    Value = "\"" + Value.Replace("\"", "\"\"") + "\"";
                                    outputCsv[i] += Value + ",";
                                }
                            }
                        }

                        File.WriteAllLines(saveDialog.FileName, outputCsv, Encoding.UTF8);
                        Cursor = Cursors.Default;
                        MessageBox.Show("ទាញទិន្នន័យចេញរួចរាល់!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        Cursor = Cursors.Default;
                        MessageBox.Show("មានបញ្ហា!\n" + ex.Message, "Something went wrong !", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void Cbmctype_TextChanged(object sender, EventArgs e)
        {
            if (cboMCType.Text.Trim() != "")
                chkMCType.Checked = true;
            else
                chkMCType.Checked = false;
        }
        private void DgvStatus_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSearchResult.SelectedCells.Count > 0 && dgvSearchResult.CurrentCell != null &&
                dgvSearchResult.CurrentRow.Index >= 0 && dgvSearchResult.CurrentCell.ColumnIndex >= 0 &&
                dgvStatus.SelectedCells.Count > 0 && dgvStatus.CurrentCell != null)
            {
                string WIPCode = dgvSearchResult.CurrentRow.Cells["ColCode"].Value.ToString(),
                    SelectedValue = dgvStatus.CurrentRow.Cells[0].Value?.ToString() ?? "";

                SaveStatusOrRemark(WIPCode, "Status", SelectedValue);

            }
        }
        private void DgvStatus_LostFocus(object sender, EventArgs e)
        {
            this.dgvStatus.SendToBack();
        }
        private void DgvSlot_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSearchResult.SelectedCells.Count > 0 && dgvSearchResult.CurrentCell != null &&
                dgvSearchResult.CurrentRow.Index >= 0 && dgvSearchResult.CurrentCell.ColumnIndex >= 0 &&
                dgvSlot.SelectedCells.Count > 0 && dgvSlot.CurrentCell != null)
            {
                string WIPCode = dgvSearchResult.CurrentRow.Cells["ColCode"].Value.ToString(),
                    SelectedValue = dgvSlot.CurrentRow.Cells[0].Value?.ToString() ?? "";

                SaveSlot(WIPCode, SelectedValue);

            }
        }
        private void DgvSlot_LostFocus(object sender, EventArgs e)
        {
            this.dgvSlot.SendToBack();
        }
        private void DgvApplicator_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                PickApplicator(dgvApplicator.Rows[e.RowIndex]);
        }
        private void DgvApplicator_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                PickApplicator(dgvApplicator.CurrentRow);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                CloseApplicatorPopup();
            }
        }
        private void TxtApplicatorSearch_TextChanged(object sender, EventArgs e)
        {
            FillApplicatorList(txtApplicatorSearch.Text, "");
        }
        private void TxtApplicatorSearch_KeyDown(object sender, KeyEventArgs e)
        {
            //Enter = pick the highlighted one, Up/Down = move the highlight, Esc = close
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                PickApplicator(dgvApplicator.CurrentRow);
            }
            else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
            {
                e.Handled = true;
                if (dgvApplicator.Rows.Count == 0)
                    return;
                int i = dgvApplicator.CurrentRow?.Index ?? -1;
                i = e.KeyCode == Keys.Down ? Math.Min(i + 1, dgvApplicator.Rows.Count - 1) : Math.Max(i - 1, 0);
                dgvApplicator.CurrentCell = dgvApplicator.Rows[i].Cells[0];
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                CloseApplicatorPopup();
            }
        }
        private void PanelApplicator_Leave(object sender, EventArgs e)
        {
            panelApplicator.SendToBack();
        }
        private void DgvSearchResult_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            /*
            string ItemCode = "";
            ItemCode = dgvSearchResult.Rows[e.RowIndex].Cells[0].Value.ToString();
            DataTable dt = new DataTable();

            //Find Already have or not yet
            try
            {
                cnn.con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT ItemCode FROM tbMasterItemPlan WHERE ItemCode = '" + ItemCode + "' ", cnn.con);
                sda.Fill(dt);                
            }
            catch (Exception ex)
            {
                MessageBox.Show("មានបញ្ហា!\n" + ex.Message, "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cnn.con.Close();

            try
            {
                cnn.con.Open();
                if (dgvSearchResult.Columns[e.ColumnIndex].Name == "ColMCType1" || dgvSearchResult.Columns[e.ColumnIndex].Name == "ColMCType2" || dgvSearchResult.Columns[e.ColumnIndex].Name == "ColMCType3")
                {
                    int mc = 0;
                    if (dgvSearchResult.Columns[e.ColumnIndex].Name == "ColMCType1")
                    {
                        mc = 1;
                    }
                    else if (dgvSearchResult.Columns[e.ColumnIndex].Name == "ColMCType2")
                    {
                        mc = 2;
                    }
                    else
                    { 
                        mc = 3;
                    }

                    //Update becuz it already have
                    if (dt.Rows.Count > 0)
                    {
                        string query = "";
                        if (dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                        {
                            query = "UPDATE tbMasterItemPlan SET " +
                                            "MC" + (mc) + "Type='" + dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString() + "' " +
                                            "WHERE ItemCode = '" + ItemCode + "' ;";
                        }
                        else
                        {
                            query = "UPDATE tbMasterItemPlan SET " +
                                            "MC" + (mc) + "Type=NULL " +
                                            "WHERE ItemCode = '" + ItemCode + "' ;";
                        }
                        SqlCommand cmd = new SqlCommand(query, cnn.con);
                        cmd.ExecuteNonQuery();
                    }
                    //Add becuz it not yet have
                    else
                    {
                        if (dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                        {
                            cmd = new SqlCommand("INSERT INTO tbMasterItemPlan (ItemCode, MC" + (-7 + e.ColumnIndex + 1) + "Type) " +
                                                                            "VALUES (@Ic, @McT)", cnn.con);
                            cmd.Parameters.AddWithValue("@Ic", ItemCode);
                            cmd.Parameters.AddWithValue("@McT", dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString());
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                else if (dgvSearchResult.Columns[e.ColumnIndex].Name =="ColStatus")
                {
                    if (dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                    {
                        DataTable dtstatus = new DataTable();
                        string wipcode = dgvSearchResult.Rows[e.RowIndex].Cells[0].Value.ToString();
                        string query = "SELECT * FROM tbMasterItemStatus WHERE WipCode = '" + wipcode + "'";
                        SqlDataAdapter sda = new SqlDataAdapter(query, cnn.con);
                        sda.Fill(dtstatus);

                        if (dtstatus.Rows.Count > 0)
                        {
                            string queryupdate = "UPDATE tbMasterItemStatus SET Status = @status WHERE WipCode = @wipcode";
                            SqlCommand cmd = new SqlCommand(queryupdate, cnn.con);
                            cmd.Parameters.AddWithValue("@status", dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString()??"");
                            cmd.Parameters.AddWithValue("@wipcode",wipcode);
                            cmd.ExecuteNonQuery();
                        }
                        else
                        {
                            string queryinsert = "INSERT INTO tbMasterItemStatus (Status, WipCode) VALUES (@status, @wipcode)";
                            SqlCommand cmd = new SqlCommand(queryinsert, cnn.con);
                            cmd.Parameters.AddWithValue("@status", dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "");
                            cmd.Parameters.AddWithValue("@wipcode", wipcode);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                else if (dgvSearchResult.Columns[e.ColumnIndex].Name == "ColSlot")
                {
                    //Update becuz it already have
                    if (dt.Rows.Count > 0)
                    {
                        string query = "";
                        if (dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value != null)
                        {
                            query = "UPDATE tbMasterItemPlan SET " +
                                            "Slot='" + dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString() + "' " +
                                            "WHERE ItemCode = '" + ItemCode + "' ;";
                           
                        }
                        else
                        {
                            query = "UPDATE tbMasterItemPlan SET " +
                                            "Slot=NULL " +
                                            "WHERE ItemCode = '" + ItemCode + "' ;";
                        }

                        SqlCommand cmd = new SqlCommand(query, cnn.con);
                        cmd.ExecuteNonQuery();
                    }
                    //Add becuz it not yet have
                    else
                    {
                        SqlCommand cmd = new SqlCommand("INSERT INTO tbMasterItemPlan (ItemCode, Slot) " +
                                                                            "VALUES (@Ic, @Sl)", cnn.con);
                        cmd.Parameters.AddWithValue("@Ic", ItemCode);
                        cmd.Parameters.AddWithValue("@Sl", dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
                else if (dgvSearchResult.Columns[e.ColumnIndex].Name == "ColRemark")
                {
                    DataTable dtstatus = new DataTable();
                    string wipcode = dgvSearchResult.Rows[e.RowIndex].Cells[0].Value.ToString();
                    string query = "SELECT * FROM tbMasterItemStatus WHERE WipCode = '" + wipcode + "'";
                    SqlDataAdapter sda = new SqlDataAdapter(query, cnn.con);
                    sda.Fill(dtstatus);

                    if (dtstatus.Rows.Count > 0)
                    {
                        string queryupdate = "UPDATE tbMasterItemStatus SET Remarks = @remark WHERE WipCode = @wipcode";
                        SqlCommand cmd = new SqlCommand(queryupdate, cnn.con);
                        cmd.Parameters.AddWithValue("@remark", dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@wipcode", wipcode);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        string queryinsert = "INSERT INTO tbMasterItemStatus (Remarks, WipCode) VALUES (@Remarks, @wipcode)";
                        SqlCommand cmd = new SqlCommand(queryinsert, cnn.con);
                        cmd.Parameters.AddWithValue("@Remarks", dgvSearchResult.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@wipcode", wipcode);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("មានបញ្ហា!\n"+ex.Message,"Rachhan System",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            cnn.con.Close();

            */

        }
        private void DgvSearchResult_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvSearchResult.Columns[e.ColumnIndex].Name.Contains("MCType") || dgvSearchResult.Columns[e.ColumnIndex].Name.Contains("MCName") ||
                    dgvSearchResult.Columns[e.ColumnIndex].Name.Contains("Slot") || dgvSearchResult.Columns[e.ColumnIndex].Name.Contains("Remark") ||
                    dgvSearchResult.Columns[e.ColumnIndex].Name.Contains("Applicator"))
                {
                    e.CellStyle.ForeColor = Color.Black;
                }
            }
        }
        private void DgvMCType_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSearchResult.SelectedCells.Count > 0 && dgvSearchResult.CurrentCell != null &&
                dgvSearchResult.CurrentRow.Index >= 0 && dgvSearchResult.CurrentCell.ColumnIndex >= 0 &&
                dgvMCType.SelectedCells.Count > 0 && dgvMCType.CurrentCell != null)
            {
                string WIPCode = dgvSearchResult.CurrentRow.Cells["ColCode"].Value.ToString(),
                    ColName = dgvSearchResult.Columns[dgvSearchResult.CurrentCell.ColumnIndex].Name,
                    SelectedValue = dgvMCType.CurrentRow.Cells[0].Value?.ToString() ?? "";

                if (ColName.Contains("MCType"))
                {
                    ColName = ColName.Replace("ColMCType", "");
                    SaveMCType(WIPCode, ColName, SelectedValue);
                }
            }
        }
        private void DgvMCType_LostFocus(object sender, EventArgs e)
        {
            dgvMCType.SendToBack();
        }
        private void DgvSearchResult_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSearchResult.SelectedCells.Count > 0 && dgvSearchResult.CurrentCell != null && e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string SelColName = dgvSearchResult.Columns[e.ColumnIndex].Name;
                DataGridView dgvToBeShow = null;
                if (SelColName.Contains("MCType"))
                {
                    dgvToBeShow = dgvMCType;
                    dgvToBeShow.Rows.Clear();
                    dgvToBeShow.Rows.Add();
                    foreach(DataRow row in dtMstMCType.Rows)
                        dgvToBeShow.Rows.Add(row["MCType"].ToString());
                    string CurrentValue = dgvSearchResult.CurrentRow.Cells[e.ColumnIndex].Value?.ToString() ?? "";
                    if (CurrentValue.Trim() != "")
                    {
                        foreach (DataGridViewRow​ drow in dgvToBeShow.Rows)
                        {
                            if ((drow.Cells[0].Value?.ToString() ?? "") == CurrentValue)
                                dgvToBeShow.CurrentCell = drow.Cells[0];
                        }
                    }
                    else
                    {
                        dgvToBeShow.ClearSelection();
                        dgvToBeShow.CurrentCell = null;
                    }
                }
                if (SelColName.Contains("MCName"))
                {
                    dgvToBeShow = dgvMCName;
                    dgvToBeShow.Rows.Clear();
                    dgvToBeShow.Rows.Add();
                    string MCNoSelected = dgvSearchResult.Columns[e.ColumnIndex].Name.Replace("ColMCName",""),
                        MCTypeText = dgvSearchResult.CurrentRow.Cells["ColMCType" + MCNoSelected].Value?.ToString() ?? "";
                    foreach (DataRow row in dtMstMCName.Rows)
                    {
                        bool OkayToAdd = false;
                        if (MCTypeText.Trim() != "")
                        {
                            if (row["MCType"].ToString() == MCTypeText)
                                OkayToAdd = true;
                        }
                        else
                            OkayToAdd = true;
                        if (OkayToAdd)
                        {
                            string Value = row["MCName"].ToString();
                            bool Found = false;
                            foreach (DataGridViewRow drow in dgvToBeShow.Rows)
                            {
                                if ((drow.Cells[0].Value?.ToString() ?? "") == Value)
                                {
                                    Found = true;
                                    break;
                                }
                            }
                            if (!Found)
                                dgvToBeShow.Rows.Add(Value);
                        }
                    }
                    string CurrentValue = dgvSearchResult.CurrentRow.Cells[e.ColumnIndex].Value?.ToString() ?? "";
                    if (CurrentValue.Trim() != "")
                    {
                        foreach (DataGridViewRow​ drow in dgvToBeShow.Rows)
                        {
                            if ((drow.Cells[0].Value?.ToString() ?? "") == CurrentValue)
                                dgvToBeShow.CurrentCell = drow.Cells[0];
                        }
                    }
                    else
                    {
                        dgvToBeShow.ClearSelection();
                        dgvToBeShow.CurrentCell = null;
                    }

                }
                if (SelColName.Contains("Slot"))
                {
                    dgvToBeShow = dgvSlot;
                    dgvToBeShow.Rows.Clear();
                    dgvToBeShow.Rows.Add();
                    foreach (DataRow row in dtMstSlot.Rows)
                        dgvToBeShow.Rows.Add(row["SLOTName"].ToString());
                }
                if (SelColName.StartsWith("ColApplicator"))
                {
                    //Applicator has its own popup with a search box (the list can be long)
                    ShowApplicatorPopup(e.ColumnIndex, e.RowIndex);
                    return;
                }
                if (SelColName.Contains("Status"))
                    dgvToBeShow = dgvStatus;

                if (dgvToBeShow != null)
                {
                    //Match the popup's width to the clicked column (its inner column is set to Fill)
                    dgvToBeShow.Width = dgvSearchResult.Columns[e.ColumnIndex].Width;

                    //Shrink the popup's height to fit its rows, but never taller than its Designer height
                    if (dgvToBeShow.Tag == null)
                        dgvToBeShow.Tag = dgvToBeShow.Height;
                    int maxHeight = (int)dgvToBeShow.Tag;
                    //DataGridView draws its border inside the client area, so add it manually (top + bottom)
                    int borderHeight = dgvToBeShow.BorderStyle == BorderStyle.Fixed3D ? 5 : dgvToBeShow.BorderStyle == BorderStyle.FixedSingle ? 3 : 0;
                    int rowsHeight = dgvToBeShow.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
                    dgvToBeShow.Height = Math.Min(maxHeight, rowsHeight + borderHeight);

                    PlacePopupUnderCell(dgvToBeShow, e.ColumnIndex, e.RowIndex);
                    dgvToBeShow.Focus();
                }
            }
        }
        private void PlacePopupUnderCell(Control Popup, int ColIndex, int RowIndex)
        {
            //Position the popup just below the clicked cell, relative to the popup's own parent
            Rectangle cellRect = dgvSearchResult.GetCellDisplayRectangle(ColIndex, RowIndex, false);
            Point cellBottomLeft = new Point(cellRect.Left, cellRect.Bottom);
            Point popupLocation = Popup.Parent.PointToClient(dgvSearchResult.PointToScreen(cellBottomLeft));

            //Keep the popup inside its parent so it is never cut off
            Size parentSize = Popup.Parent.ClientSize;
            if (popupLocation.Y + Popup.Height > parentSize.Height)
                popupLocation.Y = popupLocation.Y - cellRect.Height - Popup.Height;
            popupLocation.X = Math.Max(0, Math.Min(popupLocation.X, parentSize.Width - Popup.Width));
            popupLocation.Y = Math.Max(0, popupLocation.Y);

            Popup.Location = popupLocation;
            Popup.BringToFront();
        }
        private void ShowApplicatorPopup(int ColIndex, int RowIndex)
        {
            string CurrentValue = dgvSearchResult.Rows[RowIndex].Cells[ColIndex].Value?.ToString() ?? "";

            //Start with an empty search and the full list, the applicator already in the cell highlighted
            txtApplicatorSearch.TextChanged -= TxtApplicatorSearch_TextChanged;
            txtApplicatorSearch.Text = "";
            txtApplicatorSearch.TextChanged += TxtApplicatorSearch_TextChanged;
            FillApplicatorList("", CurrentValue);

            //At least as wide as the column (wide enough to type in), tall enough for up to 10 rows
            panelApplicator.Width = Math.Max(dgvSearchResult.Columns[ColIndex].Width, 160);
            int RowHeight = dgvApplicator.Rows.Count > 0 ? dgvApplicator.Rows[0].Height : dgvApplicator.RowTemplate.Height;
            int ListHeight = Math.Min(RowHeight * 10, Math.Max(RowHeight, dgvApplicator.Rows.GetRowsHeight(DataGridViewElementStates.Visible)));
            panelApplicator.Height = ListHeight + txtApplicatorSearch.Height + panelApplicator.Padding.Vertical + 2;

            PlacePopupUnderCell(panelApplicator, ColIndex, RowIndex);
            txtApplicatorSearch.Focus();
        }
        private void FillApplicatorList(string Key, string Highlight)
        {
            Key = Key.Trim();
            dgvApplicator.Rows.Clear();

            //"(Clear)" empties the cell, only shown when not searching
            if (Key == "")
            {
                int i = dgvApplicator.Rows.Add("(Clear)");
                dgvApplicator.Rows[i].Tag = "";
                dgvApplicator.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
            }
            if (dtMstApplicator != null)
            {
                foreach (DataRow row in dtMstApplicator.Rows)
                {
                    string Value = row["Applicator"].ToString();
                    if (Key == "" || Value.IndexOf(Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        int i = dgvApplicator.Rows.Add(Value);
                        dgvApplicator.Rows[i].Tag = Value;
                    }
                }
            }
            if (Key != "" && dgvApplicator.Rows.Count == 0)
            {
                //Nothing to pick (Tag stays null)
                int i = dgvApplicator.Rows.Add("Not found");
                dgvApplicator.Rows[i].DefaultCellStyle.ForeColor = Color.Gray;
                dgvApplicator.Rows[i].DefaultCellStyle.SelectionForeColor = Color.Gray;
                dgvApplicator.Rows[i].DefaultCellStyle.SelectionBackColor = Color.White;
            }

            //Highlight the current applicator when the list opens, or the first match while searching (Enter picks it)
            dgvApplicator.ClearSelection();
            dgvApplicator.CurrentCell = null;
            foreach (DataGridViewRow drow in dgvApplicator.Rows)
            {
                string Value = drow.Tag as string;
                if (Value != null && (Key != "" || (Highlight != "" && Value == Highlight)))
                {
                    dgvApplicator.CurrentCell = drow.Cells[0];
                    break;
                }
            }
        }
        private void PickApplicator(DataGridViewRow PickedRow)
        {
            //Rows without a Tag ("Not found") can't be picked
            if (PickedRow == null || PickedRow.Tag == null)
                return;
            if (dgvSearchResult.CurrentCell == null || dgvSearchResult.CurrentRow == null)
                return;
            string ColName = dgvSearchResult.Columns[dgvSearchResult.CurrentCell.ColumnIndex].Name;
            if (!ColName.StartsWith("ColApplicator"))
                return;

            string WIPCode = dgvSearchResult.CurrentRow.Cells["ColCode"].Value.ToString(),
                NewValue = PickedRow.Tag.ToString(),
                OldValue = dgvSearchResult.CurrentCell.Value?.ToString() ?? "";

            //Same as before: nothing to save
            if (NewValue == OldValue)
            {
                CloseApplicatorPopup();
                return;
            }
            panelApplicator.SendToBack();
            SaveApplicator(WIPCode, ColName.Replace("ColApplicator", ""), NewValue);
        }
        private void CloseApplicatorPopup()
        {
            panelApplicator.SendToBack();
            dgvSearchResult.Focus();
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            LbStatus.Text = "កំពុងស្វែងរក . . .";
            LbStatus.Refresh();
            Cursor = Cursors.WaitCursor;
            dgvSearchResult.Rows.Clear();
            TakingMstMC();
            ErrorText = "";

            string SQLCond = "";
            if (chkWIPCode.Checked && txtWIPCode.Text.Trim() != "")
                SQLCond += "AND tbM.ItemCode LIKE '%" + txtWIPCode.Text + "%' ";

            if (chkWIPName.Checked && txtWIPName.Text.Trim() != "")
                SQLCond += "AND tbM.ItemName LIKE '%" + txtWIPName.Text + "%' ";

            if (chkModel.Checked && txtModel.Text.Trim() != "")
                SQLCond += "AND tbFG.Remarks2 LIKE '%" + txtModel.Text + "%' ";

            if (chkMCType.Checked && cboMCType.Text.Trim() != "")
                SQLCond += "AND (MC1Type = '" + cboMCType.Text + "' OR MC2Type = '" + cboMCType.Text + "' OR MC3Type = '" + cboMCType.Text + "') ";
            
            if (chkMCName.Checked && txtMCName.Text.Trim() != "")
                SQLCond += "AND (MC1Name LIKE '%" + txtMCName.Text + "%' OR MC2Name LIKE '%" + txtMCName.Text + "%' OR MC3Name LIKE '%" + txtMCName.Text + "%') ";

            if (chkSlot.Checked && cboSlot.Text.Trim() != "")
                SQLCond += "AND tbP.Slot = '" + cboSlot.Text.Replace("'", "''") + "' ";

            if (cbstatus.Text.Trim() != "")
            {
                if (cbstatus.Text.Trim() != "All")
                {
                    SQLCond += "AND tbS.Status = '" + cbstatus.Text + "' ";
                }
            }

            if(chkOnlyPlanItems.Checked)
                SQLCond += "AND tbPlan.WIPCode IS NOT NULL ";

            //Searching Data
            DataTable dt = new DataTable();
            try
            {
                cnn.con.Open();
                string query = @"SELECT tbM.ItemCode, tbM.ItemName, tbFG.Remarks2 AS Model, 
	                    tbM.Remarks1 AS PinAssign, 
	                    tbM.Remarks2 AS WireTube, 
	                    tbM.Remarks3 AS Length, 
	                    COALESCE(MC1Type,'') AS MC1Type, MC1Name, 
	                    COALESCE(MC2Type,'') AS MC2Type, MC2Name, 
	                    COALESCE(MC3Type,'') AS MC3Type, MC3Name, 
	                    COALESCE(Slot,'') AS Slot,
	                    COALESCE(tbP.Applicator1,'') AS Applicator1,
	                    COALESCE(tbP.Applicator2,'') AS Applicator2,
	                    COALESCE(tbP.Applicator3,'') AS Applicator3,
	                    COALESCE(tbP.Applicator4,'') AS Applicator4,
	                    COALESCE(tbP.Applicator5,'') AS Applicator5,
	                    COALESCE(tbP.Applicator6,'') AS Applicator6,
	                    tbS.Status, tbS.Remarks
                    FROM tbMasterItem tbM 
                    LEFT JOIN tbMasterItemPlan tbP ON tbP.ItemCode = tbM.ItemCode 
                    LEFT JOIN tbMasterItemStatus tbS ON tbM.ItemCode = tbS.WipCode 
                    LEFT JOIN tbMasterItem tbFG ON LEFT(tbM.ItemCode, LEN(tbM.ItemCode)-2) = tbFG.ItemCode AND tbFG.ItemType = 'Product' 
                    LEFT JOIN (SELECT DISTINCT WIPCode FROM tbPOSDetailofMC WHERE PosCStatus <> 2) tbPlan ON tbM.ItemCode = tbPlan.WIPCode 
                    WHERE tbM.ItemType = 'Work In Process' " + SQLCond + @" 
                    ORDER BY tbM.ItemCode ASC";
                SqlDataAdapter sda = new SqlDataAdapter(query, cnn.con);
                sda.SelectCommand.CommandTimeout = 5000;
                //Console.WriteLine(query);
                sda.Fill(dt);
                
            }
            catch (Exception ex)
            {
                ErrorText = "Searching Data : \n" + ex.Message;
            }
            cnn.con.Close();

            //Add to DGV
            if (ErrorText.Trim() == "" && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    DataGridViewRow dgvRow = dgvSearchResult.Rows[dgvSearchResult.Rows.Add()];
                    dgvRow.Cells[ColCode.Name].Value = row["ItemCode"].ToString();
                    dgvRow.Cells[ColItemName.Name].Value = row["ItemName"].ToString();
                    dgvRow.Cells[ColModel.Name].Value = row["Model"].ToString();
                    dgvRow.Cells[ColPin.Name].Value = row["PinAssign"].ToString();
                    dgvRow.Cells[ColWireTubeColor.Name].Value = row["WireTube"].ToString();
                    dgvRow.Cells[ColLength.Name].Value = row["Length"].ToString();
                    dgvRow.Cells[ColMCType1.Name].Value = row["MC1Type"].ToString();
                    dgvRow.Cells[ColMCName1.Name].Value = row["MC1Name"].ToString();
                    dgvRow.Cells[ColMCType2.Name].Value = row["MC2Type"].ToString();
                    dgvRow.Cells[ColMCName2.Name].Value = row["MC2Name"].ToString();
                    dgvRow.Cells[ColMCType3.Name].Value = row["MC3Type"].ToString();
                    dgvRow.Cells[ColMCName3.Name].Value = row["MC3Name"].ToString();
                    dgvRow.Cells[ColSlot.Name].Value = row["Slot"].ToString();
                    dgvRow.Cells[ColApplicator1.Name].Value = row["Applicator1"].ToString();
                    dgvRow.Cells[ColApplicator2.Name].Value = row["Applicator2"].ToString();
                    dgvRow.Cells[ColApplicator3.Name].Value = row["Applicator3"].ToString();
                    dgvRow.Cells[ColApplicator4.Name].Value = row["Applicator4"].ToString();
                    dgvRow.Cells[ColApplicator5.Name].Value = row["Applicator5"].ToString();
                    dgvRow.Cells[ColApplicator6.Name].Value = row["Applicator6"].ToString();
                    dgvRow.Cells[ColStatus.Name].Value = row["Status"].ToString();
                    dgvRow.Cells[ColRemark.Name].Value = row["Remarks"].ToString();
                }
                dgvSearchResult.ClearSelection();
            }

            Cursor = Cursors.Default;

            if (ErrorText.Trim() == "")
            {
                if(dgvSearchResult.Rows.Count == 0)
                    LbStatus.Text = "រកមិនឃើញទិន្នន័យទេ!";
                else
                    LbStatus.Text = "រកឃើញទិន្នន័យចំនួន " + dgvSearchResult.Rows.Count.ToString("N0") + " ";
            }
            else
                MessageBox.Show("មានបញ្ហា! " + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void MasterItemForm_Load(object sender, EventArgs e)
        {
            dgvStatus.Rows.Add();
            dgvStatus.Rows.Add();
            dgvStatus.Rows[dgvStatus.Rows.Count - 1].Cells[0].Value = "EOL";
            dgvStatus.Rows.Add();
            dgvStatus.Rows[dgvStatus.Rows.Count - 1].Cells[0].Value = "ACTIVE";
            dgvStatus.Rows.Add();
            dgvStatus.Rows[dgvStatus.Rows.Count - 1].Cells[0].Value = "EVENT";
            cbstatus.SelectedIndex = 0;

            //Grey hint inside the Applicator search box (EM_SETCUEBANNER, shown while focused too)
            SendMessage(txtApplicatorSearch.Handle, 0x1501, (IntPtr)1, "Search applicator...");

            foreach (DataGridViewColumn col in dgvSearchResult.Columns)
            {
                //Only Remark is typed; MC, SLOT, Applicator and Status are picked from a list
                if (!col.Name.Contains("Remark"))
                    col.ReadOnly = true;

                //Applicator1~6 are not MC1~3, skip the MC header colors
                if (col.Name.Contains("Applicator"))
                    continue;

                if (col.Name.Contains("1"))
                {
                    col.HeaderCell.Style.BackColor = Color.Green;
                    col.HeaderCell.Style.SelectionBackColor = Color.Green;
                    col.HeaderCell.Style.ForeColor = Color.White;
                    col.HeaderCell.Style.SelectionForeColor = Color.White;
                }
                if (col.Name.Contains("2"))
                {
                    col.HeaderCell.Style.BackColor = Color.Orange;
                    col.HeaderCell.Style.SelectionBackColor = Color.Orange;
                    col.HeaderCell.Style.ForeColor = Color.White;
                    col.HeaderCell.Style.SelectionForeColor = Color.White;
                }
                if (col.Name.Contains("3"))
                {
                    col.HeaderCell.Style.BackColor = Color.Blue;
                    col.HeaderCell.Style.SelectionBackColor = Color.Blue;
                    col.HeaderCell.Style.ForeColor = Color.White;
                    col.HeaderCell.Style.SelectionForeColor = Color.White;
                }

            }

        }
        private void MasterItemForm_Shown(object sender, EventArgs e)
        {
            ErrorText = "";
            Cursor = Cursors.WaitCursor;

            TakingMstMC();

            if (dtMstMCType.Rows.Count > 0)
            {
                try
                {
                    foreach (DataRow row in dtMstMCType.Rows)
                        cboMCType.Items.Add(row["MCType"]);

                }
                catch { }
            }

            //SLOT list from SLOT Master (tbMasterSLOT)
            if (dtMstSlot != null && dtMstSlot.Rows.Count > 0)
            {
                foreach (DataRow row in dtMstSlot.Rows)
                    cboSlot.Items.Add(row["SLOTName"].ToString());
            }

            Cursor = Cursors.Default;

            if (ErrorText.Trim() != "")
                MessageBox.Show("មានបញ្ហា! " + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        //Method
        private void TakingMstMC()
        {
            //Taking Mst Data
            try
            {
                cnn.con.Open();
                SqlDataAdapter sda = new SqlDataAdapter("SELECT DISTINCT MCType FROM tbMasterMCType ORDER BY MCType", cnn.con);
                dtMstMCType = new DataTable();
                sda.Fill(dtMstMCType);
                sda = new SqlDataAdapter("SELECT MCType, MCName FROM tbMasterMCType ORDER BY MCName", cnn.con);
                dtMstMCName = new DataTable();
                sda.Fill(dtMstMCName);
                sda = new SqlDataAdapter("SELECT SLOTName FROM tbMasterSLOT ORDER BY SLOTName ASC", cnn.con);
                dtMstSlot = new DataTable();
                sda.Fill(dtMstSlot);
                sda = new SqlDataAdapter(@"SELECT Remarks AS Applicator FROM [MCA_DB].[dbo].mstEqpPressingApplicator WHERE IsActive = 1
                    UNION
                    SELECT Remarks AS Applicator FROM [MCA_DB].[dbo].mstEqpCrimpingApplicator WHERE IsActive = 1
                    ORDER BY Remarks", cnn.con);
                dtMstApplicator = new DataTable();
                sda.Fill(dtMstApplicator);
            }
            catch (Exception ex)
            {
                ErrorText = "Taking Mst Data:\n" + ex.Message;
                //MessageBox.Show("មានបញ្ហា!\n" + ex.Message, "Rachhan System", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            cnn.con.Close();

        }
        private void SaveMCType(string WIPCode, string MCNo, string MCType)
        {
            ErrorText = "";
            Cursor = Cursors.WaitCursor;

            //Save MCType
            try
            {
                cnn.con.Open();
                SqlCommand cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM tbMasterItemPlan WHERE ItemCode = @code)
                        BEGIN
                            UPDATE tbMasterItemPlan SET MC" + MCNo + @"Type = @type WHERE ItemCode = @code; 
                        END
                    ELSE 
                        BEGIN 
                            INSERT INTO tbMasterItemPlan (ItemCode, MC" + MCNo + @"Type) VALUES (@code, @type); 
                        END", cnn.con);
                if(MCType.Trim()!="")
                    cmd.Parameters.AddWithValue("@type", MCType);
                else
                    cmd.Parameters.AddWithValue("@type", DBNull.Value);
                cmd.Parameters.AddWithValue("@code", WIPCode);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ErrorText = "Save MCType : \n" + ex.Message;
            }
            finally
            {
                cnn.con.Close();
            }

            Cursor = Cursors.Default;

            if (ErrorText.Trim() == "")
                dgvSearchResult.CurrentRow.Cells[dgvSearchResult.CurrentCell.ColumnIndex].Value = MCType;
            else
                MessageBox.Show("Something went wrong! "+ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

            dgvSearchResult.Focus();

        }
        private void SaveMCName(string WIPCode, string MCNo, string MCName)
        {
            ErrorText = "";
            Cursor = Cursors.WaitCursor;

            //Save MCName
            try
            {
                cnn.con.Open();
                SqlCommand cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM tbMasterItemPlan WHERE ItemCode = @code)
                        BEGIN
                            UPDATE tbMasterItemPlan SET MC" + MCNo + @"Name = @name WHERE ItemCode = @code; 
                        END
                    ELSE 
                        BEGIN 
                            INSERT INTO tbMasterItemPlan (ItemCode, MC" + MCNo + @"Name) VALUES (@code, @name); 
                        END", cnn.con);
                if(MCName.Trim()!="")
                    cmd.Parameters.AddWithValue("@name", MCName);
                else
                    cmd.Parameters.AddWithValue("@name", DBNull.Value);
                cmd.Parameters.AddWithValue("@code", WIPCode);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ErrorText = "Save MCName : \n" + ex.Message;
            }
            finally
            {
                cnn.con.Close();
            }

            Cursor = Cursors.Default;

            if (ErrorText.Trim() == "")
                dgvSearchResult.CurrentRow.Cells[dgvSearchResult.CurrentCell.ColumnIndex].Value = MCName;
            else
                MessageBox.Show("Something went wrong! " + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

            dgvSearchResult.Focus();

        }
        private void SaveSlot(string WIPCode, string Slot)
        {
            ErrorText = "";
            Cursor = Cursors.WaitCursor;

            //Save Slot
            try
            {
                cnn.con.Open();
                SqlCommand cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM tbMasterItemPlan WHERE ItemCode = @code)
                        BEGIN
                            UPDATE tbMasterItemPlan SET Slot = @slot WHERE ItemCode = @code; 
                        END
                    ELSE 
                        BEGIN 
                            INSERT INTO tbMasterItemPlan (ItemCode, Slot) VALUES (@code, @slot); 
                        END", cnn.con);
                if (Slot.Trim() != "")
                    cmd.Parameters.AddWithValue("@slot", Slot);
                else
                    cmd.Parameters.AddWithValue("@slot", DBNull.Value);
                cmd.Parameters.AddWithValue("@code", WIPCode);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ErrorText = "Save Slot : \n" + ex.Message;
            }
            finally
            {
                cnn.con.Close();
            }

            Cursor = Cursors.Default;

            if (ErrorText.Trim() == "")
                dgvSearchResult.CurrentRow.Cells[dgvSearchResult.CurrentCell.ColumnIndex].Value = Slot;
            else
                MessageBox.Show("Something went wrong! " + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

            dgvSearchResult.Focus();

        }
        private void SaveApplicator(string WIPCode, string ApplicatorNo, string Value)
        {
            ErrorText = "";
            Cursor = Cursors.WaitCursor;

            //Save Applicator1~6
            try
            {
                cnn.con.Open();
                SqlCommand cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM tbMasterItemPlan WHERE ItemCode = @code)
                        BEGIN
                            UPDATE tbMasterItemPlan SET Applicator" + ApplicatorNo + @" = @value WHERE ItemCode = @code;
                        END
                    ELSE
                        BEGIN
                            INSERT INTO tbMasterItemPlan (ItemCode, Applicator" + ApplicatorNo + @") VALUES (@code, @value);
                        END", cnn.con);
                if (Value.Trim() != "")
                    cmd.Parameters.AddWithValue("@value", Value);
                else
                    cmd.Parameters.AddWithValue("@value", DBNull.Value);
                cmd.Parameters.AddWithValue("@code", WIPCode);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ErrorText = "Save Applicator" + ApplicatorNo + " : \n" + ex.Message;
            }
            finally
            {
                cnn.con.Close();
            }

            Cursor = Cursors.Default;

            if (ErrorText.Trim() == "")
                dgvSearchResult.CurrentRow.Cells[dgvSearchResult.CurrentCell.ColumnIndex].Value = Value;
            else
                MessageBox.Show("Something went wrong! " + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

            dgvSearchResult.Focus();

        }
        private void SaveStatusOrRemark(string WIPCode, string StatusOrRemark, string Value)
        {
            ErrorText = "";
            Cursor = Cursors.WaitCursor;

            //Save StatusOrRemark
            try
            {
                cnn.con.Open();
                SqlCommand cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM tbMasterItemStatus WHERE WipCode = @code)
                        BEGIN
                            UPDATE tbMasterItemStatus SET " + StatusOrRemark + @" = @value WHERE WipCode = @code; 
                        END
                    ELSE 
                        BEGIN 
                            INSERT INTO tbMasterItemStatus (WipCode, " + StatusOrRemark + @") VALUES (@code, @value); 
                        END", cnn.con);
                if (Value.Trim() != "")
                    cmd.Parameters.AddWithValue("@value", Value);
                else
                    cmd.Parameters.AddWithValue("@value", DBNull.Value);
                cmd.Parameters.AddWithValue("@code", WIPCode);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                ErrorText = "Save StatusOrRemark : \n" + ex.Message;
            }
            finally
            {
                cnn.con.Close();
            }

            Cursor = Cursors.Default;

            if (ErrorText.Trim() == "")
                dgvSearchResult.CurrentRow.Cells[dgvSearchResult.CurrentCell.ColumnIndex].Value = Value;
            else
                MessageBox.Show("Something went wrong! " + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);

            dgvSearchResult.Focus();

        }
    }
}
