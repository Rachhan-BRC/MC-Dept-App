using MachineDeptApp.OtherClass;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace MachineDeptApp.Admin
{
    public partial class SubLeaderEmployeeListForm : Form
    {
        const string AllText = "ទាំងអស់";
        const string NotYetText = "មិនទាន់មាន";

        static readonly Color Ink = Color.FromArgb(31, 45, 58);
        static readonly Color MutedInk = Color.FromArgb(82, 97, 110);
        static readonly Color Steel = Color.FromArgb(230, 235, 239);
        static readonly Color HarnessBlue = Color.FromArgb(27, 94, 145);
        static readonly Color NotYetAmber = Color.FromArgb(242, 182, 50);
        //Group colors = wire insulation colors. After the last one they repeat with a white stripe, like a striped wire
        static readonly Color[] WireColors =
        {
            Color.FromArgb(200, 40, 45), Color.FromArgb(35, 105, 185), Color.FromArgb(240, 200, 30), Color.FromArgb(40, 140, 75),
            Color.FromArgb(235, 125, 30), Color.FromArgb(120, 70, 155), Color.FromArgb(120, 80, 50), Color.FromArgb(235, 130, 170),
            Color.FromArgb(100, 185, 220), Color.FromArgb(40, 40, 40)
        };

        class Team
        {
            public string ID, Name;
            public int Count;
            public bool IsNotYet;
        }

        SQLConnect cnn = new SQLConnect();
        ExportAsCSVClass CSV = new ExportAsCSVClass();
        DataTable dtEmployee = new DataTable();
        DataTable dtSubLeader = new DataTable();
        readonly Font LbSmallFont = new Font("Khmer OS Battambang", 8.25F);
        List<string> GroupNames = new List<string>();
        bool IsFillingFilter = false;
        bool GroupTableReady = false;
        string ErrorText = "";

        public SubLeaderEmployeeListForm()
        {
            InitializeComponent();
            this.cnn.Connection();
            this.DgvSearch.AutoGenerateColumns = false;
            this.Shown += SubLeaderEmployeeListForm_Shown;
            this.txtSearch.TextChanged += Filter_Changed;
            this.lstTeam.SelectedIndexChanged += Filter_Changed;
            this.lstTeam.DrawItem += LstTeam_DrawItem;
            this.lstTeam.Resize += (s, e) => lstTeam.Invalidate();
            this.cboGroupFilter.SelectedIndexChanged += Filter_Changed;
            this.btnReload.Click += BtnReload_Click;
            this.btnExport.Click += BtnExport_Click;
            this.btnSetSubL.Click += BtnSetSubL_Click;
            this.btnSetGroup.Click += BtnSetGroup_Click;
            this.btnSetSubL.EnabledChanged += PrimaryButton_EnabledChanged;
            this.btnSetGroup.EnabledChanged += PrimaryButton_EnabledChanged;
            this.DgvSearch.SelectionChanged += DgvSearch_SelectionChanged;
            this.DgvSearch.CellFormatting += DgvSearch_CellFormatting;
            this.DgvSearch.CellPainting += DgvSearch_CellPainting;
            this.DgvSearch.Paint += DgvSearch_Paint;
            CheckEditButtons();
        }

        private void SubLeaderEmployeeListForm_Shown(object sender, EventArgs e)
        {
            LoadData();
        }
        private void BtnReload_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void Filter_Changed(object sender, EventArgs e)
        {
            if (IsFillingFilter == false)
                ApplyFilter();
        }
        private void DgvSearch_SelectionChanged(object sender, EventArgs e)
        {
            CheckEditButtons();
        }
        private void PrimaryButton_EnabledChanged(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = btn.Enabled ? HarnessBlue : Steel;
            btn.FlatAppearance.BorderColor = btn.Enabled ? HarnessBlue : Color.FromArgb(178, 189, 198);
        }
        private void LstTeam_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            Team team = (Team)lstTeam.Items[e.Index];
            bool Selected = (e.State & DrawItemState.Selected) != 0;
            Rectangle r = e.Bounds;
            using (SolidBrush back = new SolidBrush(Selected ? Color.White : Steel))
                e.Graphics.FillRectangle(back, r);
            if (Selected)
            {
                using (SolidBrush bar = new SolidBrush(HarnessBlue))
                    e.Graphics.FillRectangle(bar, r.X, r.Y, 4, r.Height);
            }

            //Count on the right side
            string Count = team.Count.ToString("N0");
            Rectangle rCount = new Rectangle(r.Right - 58, r.Y + 12, 46, r.Height - 24);
            if (team.IsNotYet && team.Count > 0)
            {
                using (SolidBrush amber = new SolidBrush(NotYetAmber))
                    e.Graphics.FillRectangle(amber, rCount);
            }
            TextRenderer.DrawText(e.Graphics, Count, lstTeam.Font, rCount, Ink,
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding);

            //Name, with ID under it
            const TextFormatFlags Flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            int TextWidth = rCount.X - r.X - 22;
            if (team.ID == "")
                TextRenderer.DrawText(e.Graphics, team.Name, lstTeam.Font, new Rectangle(r.X + 16, r.Y, TextWidth, r.Height), Ink, Flags);
            else
            {
                TextRenderer.DrawText(e.Graphics, team.Name, lstTeam.Font, new Rectangle(r.X + 16, r.Y + 2, TextWidth, 28), Ink, Flags);
                TextRenderer.DrawText(e.Graphics, team.ID, LbSmallFont, new Rectangle(r.X + 16, r.Y + 28, TextWidth, 20), MutedInk, Flags);
            }
            if ((e.State & DrawItemState.Focus) != 0 && (e.State & DrawItemState.NoFocusRect) == 0)
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(r, -6, -3));
        }
        private void DgvSearch_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //Only for showing, the value for export is not changed
            if (e.RowIndex >= 0 && DgvSearch.Columns[e.ColumnIndex].Name == "SubLName" &&
                ((DataRowView)DgvSearch.Rows[e.RowIndex].DataBoundItem)["SubLID"].ToString() == "")
            {
                e.Value = NotYetText;
                if (lstTeam.SelectedIndex != 1)
                    e.CellStyle.BackColor = Color.FromArgb(253, 241, 208);
                e.FormattingApplied = true;
            }
        }
        private void DgvSearch_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || DgvSearch.Columns[e.ColumnIndex].Name != "GroupName")
                return;
            string Group = Convert.ToString(e.Value).Trim();
            int Index = GroupNames.FindIndex(g => string.Equals(g, Group, StringComparison.OrdinalIgnoreCase));
            if (Index < 0)
                return;

            e.PaintBackground(e.CellBounds, (e.State & DataGridViewElementStates.Selected) != 0);
            Rectangle wire = new Rectangle(e.CellBounds.X + 6, e.CellBounds.Y + 6, 8, e.CellBounds.Height - 13);
            using (SolidBrush color = new SolidBrush(WireColors[Index % WireColors.Length]))
                e.Graphics.FillRectangle(color, wire);
            if (Index >= WireColors.Length)
                e.Graphics.FillRectangle(Brushes.White, wire.X + 3, wire.Y, 2, wire.Height);
            TextRenderer.DrawText(e.Graphics, Group, e.CellStyle.Font,
                new Rectangle(wire.Right + 6, e.CellBounds.Y, e.CellBounds.Right - wire.Right - 8, e.CellBounds.Height), Ink,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
            e.Handled = true;
        }
        private void DgvSearch_Paint(object sender, PaintEventArgs e)
        {
            if (DgvSearch.Rows.Count > 0 || dtEmployee.Columns.Count == 0)
                return;
            bool Filtering = txtSearch.Text.Trim() != "" || cboGroupFilter.SelectedIndex > 0;
            string Message = Filtering
                ? "រកមិនឃើញបុគ្គលិកទេ។\nសូមប្ដូរពាក្យស្វែងរក ឬជ្រើសរើសក្រុមផ្សេង។"
                : "មិនមានបុគ្គលិកក្នុងបញ្ជីនេះទេ។";
            TextRenderer.DrawText(e.Graphics, Message, lstTeam.Font, DgvSearch.ClientRectangle, MutedInk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (DgvSearch.Rows.Count > 0)
            {
                CSV.CSVErrorT = "";
                CSV.ExportAsCSV(this.DgvSearch, "Employee_SubL_Group", 0);
                if (CSV.CSVErrorT == "OK")
                    MessageBox.Show("Export successfully!", MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                else if (CSV.CSVErrorT.Trim() != "")
                    MessageBox.Show("Something went wrong!\n" + CSV.CSVErrorT, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BtnSetSubL_Click(object sender, EventArgs e)
        {
            List<DataRow> Selected = SelectedEmployees();
            if (Selected.Count == 0 || cboSubL.SelectedIndex < 0)
                return;

            string SubLID = cboSubL.SelectedValue.ToString();
            if (Selected.Any(r => r["StaffNo"].ToString() == SubLID))
            {
                MessageBox.Show("មិនអាចចុះឈ្មោះខ្លួនឯងបានទេ!\n" + SubLID, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int AlreadyHave = Selected.Count(r => r["SubLID"].ToString() != "" && r["SubLID"].ToString() != SubLID);
            string Question = "តើអ្នកចង់កំណត់ Sub-Leader សម្រាប់បុគ្គលិក " + Selected.Count.ToString("N0") + " នាក់មែនឬទេ?" +
                "\n • Sub-Leader : " + cboSubL.Text;
            if (AlreadyHave > 0)
                Question += "\n\n" + AlreadyHave.ToString("N0") + " នាក់មាន Sub-Leader រួចហើយ ហើយនឹងត្រូវប្ដូរ!";
            if (AskYesNo(Question, AlreadyHave > 0) && SaveSubLeader(Selected, SubLID))
                AfterSaved();
        }
        private void BtnSetGroup_Click(object sender, EventArgs e)
        {
            List<DataRow> Selected = SelectedEmployees();
            if (Selected.Count == 0)
                return;

            string Group = cboGroup.Text.Trim();
            string Question = Group == ""
                ? "តើអ្នកចង់លុបក្រុមរបស់បុគ្គលិក " + Selected.Count.ToString("N0") + " នាក់មែនឬទេ?"
                : "តើអ្នកចង់កំណត់ក្រុមសម្រាប់បុគ្គលិក " + Selected.Count.ToString("N0") + " នាក់មែនឬទេ?\n • ក្រុម : " + Group;
            if (AskYesNo(Question, Group == "") && SaveGroup(Selected, Group))
                AfterSaved();
        }

        //Method
        private bool AskYesNo(string Question, bool IsWarning)
        {
            return MessageBox.Show(Question, MenuFormV2.MsgTitle, MessageBoxButtons.YesNo,
                IsWarning ? MessageBoxIcon.Warning : MessageBoxIcon.Question) == DialogResult.Yes;
        }
        private void AfterSaved()
        {
            FillFilters();
            ApplyFilter();
            LbSelected.Text = "រក្សាទុករួចរាល់!";
        }
        private void LoadData()
        {
            Cursor = Cursors.WaitCursor;
            LbStatus.Text = "កំពុងស្វែងរក . . .";
            LbStatus.Refresh();

            if (TakingData())
            {
                FillSubLeader();
                FillFilters();
                DgvSearch.DataSource = dtEmployee.DefaultView;
                ApplyFilter();
                Cursor = Cursors.Default;
                if (GroupTableReady == false)
                    MessageBox.Show("មិនទាន់មានតារាង MstEmployeeGroup ក្នុង Database ទេ!\nសូមដំណើរការ \"MC Employee Group.sql\" ជាមុនសិន ដើម្បីប្រើប្រាស់ក្រុម។", MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                Cursor = Cursors.Default;
                LbStatus.Text = "មានបញ្ហា!";
                CheckEditButtons();
                MessageBox.Show("មានបញ្ហា!\n" + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool TakingData()
        {
            ErrorText = "";
            DataTable dtEmp = new DataTable();
            DataTable dtSubL = new DataTable();
            try
            {
                cnn.con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT OBJECT_ID('MstEmployeeGroup', 'U')", cnn.con))
                {
                    GroupTableReady = cmd.ExecuteScalar() != DBNull.Value;
                }

                //Employee_list is in another database, so the collation must be the same to compare
                string SQLQuery = "SELECT E.Staff_No AS StaffNo, UPPER(E.Name) AS EngName, E.Khmer_Name AS KhName, " +
                    "\nCASE WHEN E.Sex = 'Male' THEN N'ប្រុស' ELSE N'ស្រី' END AS SexKH, E.Sex, E.Position, E.Started, E.Card_ID AS NFC, " +
                    "\nM.SubL_IDNo AS SubLID, S.NameKH AS SubLName, S.StaffNameKH AS StaffName, " +
                    (GroupTableReady ? "G.GroupName" : "CAST(NULL AS NVARCHAR(50))") + " AS GroupName " +
                    "\nFROM [TD_Database].[dbo].[Employee_list] E " +
                    "\nLEFT JOIN MstSubLMember M ON M.Memb_IDNo COLLATE DATABASE_DEFAULT = E.Staff_No COLLATE DATABASE_DEFAULT " +
                    "\nLEFT JOIN MstSubL S ON S.SubL_IDNo = M.SubL_IDNo " +
                    (GroupTableReady ? "\nLEFT JOIN MstEmployeeGroup G ON G.Staff_No COLLATE DATABASE_DEFAULT = E.Staff_No COLLATE DATABASE_DEFAULT " : "") +
                    "\nWHERE E.Department = 'Machine' AND E.Position = 'Operator' " +
                    "\nORDER BY E.Staff_No ASC";
                new SqlDataAdapter(SQLQuery, cnn.con).Fill(dtEmp);

                SQLQuery = "SELECT SubL_IDNo AS SubLID, NameKH AS SubLName, StaffNameKH AS StaffName, " +
                    "\nSubL_IDNo + N' - ' + ISNULL(NameKH, N'') AS Display FROM MstSubL ORDER BY SubL_IDNo ASC";
                new SqlDataAdapter(SQLQuery, cnn.con).Fill(dtSubL);
            }
            catch (Exception ex)
            {
                ErrorText = "Taking Employee : " + ex.Message;
            }
            cnn.con.Close();

            if (ErrorText != "")
                return false;

            foreach (DataColumn col in dtEmp.Columns)
                col.ReadOnly = false;
            dtEmployee = dtEmp;
            dtSubLeader = dtSubL;
            return true;
        }
        private void FillSubLeader()
        {
            object Before = cboSubL.SelectedValue;
            cboSubL.DisplayMember = "Display";
            cboSubL.ValueMember = "SubLID";
            cboSubL.DataSource = dtSubLeader;
            cboSubL.SelectedIndex = -1;
            if (Before != null)
                cboSubL.SelectedValue = Before;
        }
        private void FillFilters()
        {
            IsFillingFilter = true;

            string[] Groups = dtEmployee.Rows.Cast<DataRow>().Select(r => r["GroupName"].ToString().Trim())
                .Where(g => g != "").Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(g => g).ToArray();
            string GroupBefore = cboGroup.Text;
            cboGroup.Items.Clear();
            cboGroup.Items.AddRange(Groups);
            cboGroup.Text = GroupBefore;
            GroupNames = Groups.ToList();
            FillFilter(cboGroupFilter, Groups);
            FillTeam();

            IsFillingFilter = false;
        }
        private void FillTeam()
        {
            string Before = lstTeam.SelectedIndex > 1 ? ((Team)lstTeam.SelectedItem).ID : "";
            int BeforeIndex = Math.Max(0, lstTeam.SelectedIndex);
            Dictionary<string, int> Counts = dtEmployee.Rows.Cast<DataRow>().GroupBy(r => r["SubLID"].ToString(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
            Func<string, int> CountOf = id => Counts.ContainsKey(id) ? Counts[id] : 0;

            //Index 0 = All, 1 = Not yet have, 2.. = same order as dtSubLeader
            lstTeam.BeginUpdate();
            lstTeam.Items.Clear();
            lstTeam.Items.Add(new Team { ID = "", Name = "Machine Operator", Count = dtEmployee.Rows.Count });
            lstTeam.Items.Add(new Team { ID = "", Name = "មិនទាន់មាន Sub-Leader", Count = CountOf(""), IsNotYet = true });
            foreach (DataRow row in dtSubLeader.Rows)
                lstTeam.Items.Add(new Team { ID = row["SubLID"].ToString(), Name = row["SubLName"].ToString(), Count = CountOf(row["SubLID"].ToString()) });
            lstTeam.SelectedIndex = Before == "" ? Math.Min(BeforeIndex, 1) : Math.Max(0, lstTeam.Items.Cast<Team>().ToList().FindIndex(t => t.ID == Before));
            lstTeam.EndUpdate();
        }
        private void FillFilter(ComboBox cbo, string[] Values)
        {
            string Before = cbo.Text;
            cbo.Items.Clear();
            cbo.Items.Add(AllText);
            cbo.Items.Add(NotYetText);
            cbo.Items.AddRange(Values);
            cbo.SelectedIndex = Math.Max(0, cbo.Items.IndexOf(Before));
        }
        private void ApplyFilter()
        {
            if (dtEmployee.Columns.Count == 0)
                return;

            List<string> Conds = new List<string>();
            string SearchValue = EscapeLike(txtSearch.Text.Trim());
            if (SearchValue != "")
                Conds.Add("(StaffNo LIKE '%" + SearchValue + "%' OR EngName LIKE '%" + SearchValue + "%' OR KhName LIKE '%" + SearchValue + "%')");

            //Index 0 = All, 1 = Not yet have, 2.. = value
            if (lstTeam.SelectedIndex == 1)
                Conds.Add("ISNULL(SubLID, '') = ''");
            else if (lstTeam.SelectedIndex > 1)
                Conds.Add("SubLID = '" + dtSubLeader.Rows[lstTeam.SelectedIndex - 2]["SubLID"].ToString().Replace("'", "''") + "'");

            if (cboGroupFilter.SelectedIndex == 1)
                Conds.Add("ISNULL(GroupName, '') = ''");
            else if (cboGroupFilter.SelectedIndex > 1)
                Conds.Add("GroupName = '" + cboGroupFilter.Text.Replace("'", "''") + "'");

            dtEmployee.DefaultView.RowFilter = string.Join(" AND ", Conds);
            DgvSearch.ClearSelection();
            CheckEditButtons();

            LbTitle.Text = lstTeam.SelectedItem == null ? "" : ((Team)lstTeam.SelectedItem).Name;
            LbStatus.Text = "បង្ហាញបុគ្គលិក " + dtEmployee.DefaultView.Count.ToString("N0") + " នាក់";
            DgvSearch.Invalidate();
        }
        private static string EscapeLike(string Value)
        {
            return string.Concat(Value.Select(c => c == '\'' ? "''" : "[]*%".IndexOf(c) >= 0 ? "[" + c + "]" : c.ToString()));
        }
        private List<DataRow> SelectedEmployees()
        {
            return DgvSearch.SelectedRows.Cast<DataGridViewRow>().Select(r => ((DataRowView)r.DataBoundItem).Row).ToList();
        }
        private void CheckEditButtons()
        {
            bool HaveSelected = DgvSearch.SelectedRows.Count > 0;
            btnSetSubL.Enabled = HaveSelected;
            btnSetGroup.Enabled = HaveSelected && GroupTableReady;
            cboGroup.Enabled = GroupTableReady;
            btnExport.Enabled = DgvSearch.Rows.Count > 0;
            LbSelected.Text = HaveSelected
                ? "បានជ្រើសរើស " + DgvSearch.SelectedRows.Count.ToString("N0") + " នាក់"
                : "ជ្រើសរើសបុគ្គលិកក្នុងតារាង";
        }
        private bool SaveSubLeader(List<DataRow> Employees, string SubLID)
        {
            //One employee has only one Sub-Leader
            string SQLQuery = "DELETE FROM MstSubLMember WHERE Memb_IDNo = @Mid; " +
                "\nINSERT INTO MstSubLMember (SubL_IDNo, Memb_IDNo, Memb_NFC, Memb_EngName, Memb_KhName, Sex, Memb_StartWork, RegBy, RegDate) " +
                "\nVALUES (@Sid, @Mid, @Mnfc, @MenN, @MkhN, @sex, @Msd, @RegB, @RegD)";
            DateTime RegDate = DateTime.Now;
            bool Saved = SaveAll(Employees, SQLQuery, (cmd, row) =>
            {
                cmd.Parameters.AddWithValue("@Sid", SubLID);
                cmd.Parameters.AddWithValue("@Mid", row["StaffNo"]);
                cmd.Parameters.AddWithValue("@Mnfc", row["NFC"].ToString().Trim() != "" ? row["NFC"] : DBNull.Value);
                cmd.Parameters.AddWithValue("@MenN", row["EngName"]);
                cmd.Parameters.AddWithValue("@MkhN", row["KhName"]);
                cmd.Parameters.AddWithValue("@sex", row["Sex"]);
                cmd.Parameters.Add("@Msd", SqlDbType.DateTime).Value =
                    row["Started"].ToString().Trim() != "" ? (object)Convert.ToDateTime(row["Started"]).Date : DBNull.Value;
                cmd.Parameters.AddWithValue("@RegB", MenuFormV2.UserForNextForm);
                cmd.Parameters.AddWithValue("@RegD", RegDate);
            });
            if (Saved)
            {
                DataRow SubL = dtSubLeader.Rows.Cast<DataRow>().First(r => r["SubLID"].ToString() == SubLID);
                foreach (DataRow row in Employees)
                {
                    row["SubLID"] = SubLID;
                    row["SubLName"] = SubL["SubLName"];
                    row["StaffName"] = SubL["StaffName"];
                }
            }
            return Saved;
        }
        private bool SaveGroup(List<DataRow> Employees, string Group)
        {
            string SQLQuery = Group == ""
                ? "DELETE FROM MstEmployeeGroup WHERE Staff_No = @Id"
                : "UPDATE MstEmployeeGroup SET GroupName = @G, UpdateDate = @D, UpdateBy = @B WHERE Staff_No = @Id; " +
                  "\nIF @@ROWCOUNT = 0 INSERT INTO MstEmployeeGroup (Staff_No, GroupName, RegDate, RegBy, UpdateDate, UpdateBy) " +
                  "\nVALUES (@Id, @G, @D, @B, @D, @B)";
            DateTime Now = DateTime.Now;
            bool Saved = SaveAll(Employees, SQLQuery, (cmd, row) =>
            {
                cmd.Parameters.AddWithValue("@Id", row["StaffNo"]);
                if (Group != "")
                {
                    cmd.Parameters.AddWithValue("@G", Group);
                    cmd.Parameters.AddWithValue("@D", Now);
                    cmd.Parameters.AddWithValue("@B", MenuFormV2.UserForNextForm);
                }
            });
            if (Saved)
            {
                foreach (DataRow row in Employees)
                    row["GroupName"] = Group == "" ? (object)DBNull.Value : Group;
            }
            return Saved;
        }
        private bool SaveAll(List<DataRow> Employees, string SQLQuery, Action<SqlCommand, DataRow> AddParameters)
        {
            //Save all of them or nothing
            ErrorText = "";
            Cursor = Cursors.WaitCursor;
            try
            {
                cnn.con.Open();
                using (SqlTransaction trans = cnn.con.BeginTransaction())
                {
                    foreach (DataRow row in Employees)
                    {
                        using (SqlCommand cmd = new SqlCommand(SQLQuery, cnn.con, trans))
                        {
                            AddParameters(cmd, row);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    trans.Commit();
                }
            }
            catch (Exception ex)
            {
                ErrorText = "Save to DB : " + ex.Message;
            }
            cnn.con.Close();
            Cursor = Cursors.Default;

            if (ErrorText != "")
                MessageBox.Show("មានបញ្ហា!\n" + ErrorText, MenuFormV2.MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return ErrorText == "";
        }
    }
}
