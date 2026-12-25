namespace MachineDeptApp.Admin
{
    partial class SubLeaderEmployeeListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lstTeam = new System.Windows.Forms.ListBox();
            this.panelTeam = new System.Windows.Forms.Panel();
            this.LbTitle = new System.Windows.Forms.Label();
            this.LbStatus = new System.Windows.Forms.Label();
            this.panelTitle = new System.Windows.Forms.Panel();
            this.LbSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.LbGroupFilter = new System.Windows.Forms.Label();
            this.cboGroupFilter = new System.Windows.Forms.ComboBox();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.panelSearch = new System.Windows.Forms.FlowLayoutPanel();
            this.LbSelected = new System.Windows.Forms.Label();
            this.LbSubL = new System.Windows.Forms.Label();
            this.cboSubL = new System.Windows.Forms.ComboBox();
            this.btnSetSubL = new System.Windows.Forms.Button();
            this.LbGroup = new System.Windows.Forms.Label();
            this.cboGroup = new System.Windows.Forms.ComboBox();
            this.btnSetGroup = new System.Windows.Forms.Button();
            this.panelSubL = new System.Windows.Forms.FlowLayoutPanel();
            this.panelGroup = new System.Windows.Forms.FlowLayoutPanel();
            this.panelEdit = new System.Windows.Forms.FlowLayoutPanel();
            this.DgvSearch = new System.Windows.Forms.DataGridView();
            this.IDCard = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EngName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.KhName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubLName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubLID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Sex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Position = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StartWork = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StaffName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelTeam.SuspendLayout();
            this.panelTitle.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.panelSubL.SuspendLayout();
            this.panelGroup.SuspendLayout();
            this.panelEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // lstTeam
            // 
            this.lstTeam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(239)))));
            this.lstTeam.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstTeam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstTeam.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstTeam.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstTeam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.lstTeam.IntegralHeight = false;
            this.lstTeam.ItemHeight = 52;
            this.lstTeam.Location = new System.Drawing.Point(0, 8);
            this.lstTeam.Name = "lstTeam";
            this.lstTeam.Size = new System.Drawing.Size(250, 603);
            this.lstTeam.TabIndex = 0;
            // 
            // panelTeam
            // 
            this.panelTeam.Controls.Add(this.lstTeam);
            this.panelTeam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(239)))));
            this.panelTeam.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelTeam.Location = new System.Drawing.Point(0, 0);
            this.panelTeam.Name = "panelTeam";
            this.panelTeam.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.panelTeam.Size = new System.Drawing.Size(250, 611);
            this.panelTeam.TabIndex = 1;
            // 
            // LbTitle
            // 
            this.LbTitle.AutoEllipsis = true;
            this.LbTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LbTitle.Font = new System.Drawing.Font("Khmer OS Battambang", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.LbTitle.Location = new System.Drawing.Point(14, 6);
            this.LbTitle.Name = "LbTitle";
            this.LbTitle.Size = new System.Drawing.Size(420, 46);
            this.LbTitle.TabIndex = 2;
            this.LbTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LbStatus
            // 
            this.LbStatus.Dock = System.Windows.Forms.DockStyle.Right;
            this.LbStatus.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(97)))), ((int)(((byte)(110)))));
            this.LbStatus.Location = new System.Drawing.Point(434, 6);
            this.LbStatus.Name = "LbStatus";
            this.LbStatus.Size = new System.Drawing.Size(286, 46);
            this.LbStatus.TabIndex = 3;
            this.LbStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelTitle
            // 
            this.panelTitle.Controls.Add(this.LbTitle);
            this.panelTitle.Controls.Add(this.LbStatus);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(250, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Padding = new System.Windows.Forms.Padding(14, 6, 14, 0);
            this.panelTitle.Size = new System.Drawing.Size(734, 52);
            this.panelTitle.TabIndex = 4;
            // 
            // LbSearch
            // 
            this.LbSearch.AutoSize = true;
            this.LbSearch.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.LbSearch.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.LbSearch.Name = "LbSearch";
            this.LbSearch.TabIndex = 5;
            this.LbSearch.Text = "ស្វែងរកលេខកាត ឬឈ្មោះ";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 16, 3);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(180, 32);
            this.txtSearch.TabIndex = 6;
            // 
            // LbGroupFilter
            // 
            this.LbGroupFilter.AutoSize = true;
            this.LbGroupFilter.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbGroupFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.LbGroupFilter.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.LbGroupFilter.Name = "LbGroupFilter";
            this.LbGroupFilter.TabIndex = 7;
            this.LbGroupFilter.Text = "ក្រុម";
            // 
            // cboGroupFilter
            // 
            this.cboGroupFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGroupFilter.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboGroupFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.cboGroupFilter.FormattingEnabled = true;
            this.cboGroupFilter.Margin = new System.Windows.Forms.Padding(0, 4, 8, 3);
            this.cboGroupFilter.Name = "cboGroupFilter";
            this.cboGroupFilter.Size = new System.Drawing.Size(130, 32);
            this.cboGroupFilter.TabIndex = 8;
            // 
            // btnReload
            // 
            this.btnReload.BackColor = System.Drawing.Color.White;
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.btnReload.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(110, 34);
            this.btnReload.TabIndex = 9;
            this.btnReload.Text = "ផ្ទុកឡើងវិញ";
            this.btnReload.UseVisualStyleBackColor = false;
            this.btnReload.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(212)))), ((int)(((byte)(219)))));
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.btnExport.Margin = new System.Windows.Forms.Padding(0, 3, 8, 3);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(105, 34);
            this.btnExport.TabIndex = 10;
            this.btnExport.Text = "Export CSV";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(212)))), ((int)(((byte)(219)))));
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.LbSearch);
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.LbGroupFilter);
            this.panelSearch.Controls.Add(this.cboGroupFilter);
            this.panelSearch.Controls.Add(this.btnReload);
            this.panelSearch.Controls.Add(this.btnExport);
            this.panelSearch.AutoSize = true;
            this.panelSearch.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.TabIndex = 11;
            this.panelSearch.Location = new System.Drawing.Point(250, 52);
            this.panelSearch.Padding = new System.Windows.Forms.Padding(16, 2, 8, 8);
            this.panelSearch.Size = new System.Drawing.Size(734, 50);
            // 
            // LbSelected
            // 
            this.LbSelected.AutoSize = true;
            this.LbSelected.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbSelected.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.LbSelected.Margin = new System.Windows.Forms.Padding(0, 8, 20, 0);
            this.LbSelected.Name = "LbSelected";
            this.LbSelected.TabIndex = 12;
            this.LbSelected.Text = "ជ្រើសរើសបុគ្គលិកក្នុងតារាង";
            // 
            // LbSubL
            // 
            this.LbSubL.AutoSize = true;
            this.LbSubL.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbSubL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.LbSubL.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.LbSubL.Name = "LbSubL";
            this.LbSubL.TabIndex = 13;
            this.LbSubL.Text = "Sub-Leader";
            // 
            // cboSubL
            // 
            this.cboSubL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubL.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSubL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.cboSubL.FormattingEnabled = true;
            this.cboSubL.Margin = new System.Windows.Forms.Padding(0, 4, 8, 3);
            this.cboSubL.Name = "cboSubL";
            this.cboSubL.Size = new System.Drawing.Size(210, 32);
            this.cboSubL.TabIndex = 14;
            // 
            // btnSetSubL
            // 
            this.btnSetSubL.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(145)))));
            this.btnSetSubL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetSubL.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetSubL.ForeColor = System.Drawing.Color.White;
            this.btnSetSubL.Margin = new System.Windows.Forms.Padding(0, 3, 24, 3);
            this.btnSetSubL.Name = "btnSetSubL";
            this.btnSetSubL.Size = new System.Drawing.Size(140, 34);
            this.btnSetSubL.TabIndex = 15;
            this.btnSetSubL.Text = "កំណត់ Sub-Leader";
            this.btnSetSubL.UseVisualStyleBackColor = false;
            this.btnSetSubL.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(145)))));
            // 
            // LbGroup
            // 
            this.LbGroup.AutoSize = true;
            this.LbGroup.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.LbGroup.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this.LbGroup.Name = "LbGroup";
            this.LbGroup.TabIndex = 16;
            this.LbGroup.Text = "ក្រុម";
            // 
            // cboGroup
            // 
            this.cboGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
            this.cboGroup.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboGroup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            this.cboGroup.FormattingEnabled = true;
            this.cboGroup.Margin = new System.Windows.Forms.Padding(0, 4, 8, 3);
            this.cboGroup.MaxLength = 50;
            this.cboGroup.Name = "cboGroup";
            this.cboGroup.Size = new System.Drawing.Size(120, 32);
            this.cboGroup.TabIndex = 17;
            // 
            // btnSetGroup
            // 
            this.btnSetGroup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(145)))));
            this.btnSetGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetGroup.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetGroup.ForeColor = System.Drawing.Color.White;
            this.btnSetGroup.Margin = new System.Windows.Forms.Padding(0, 3, 24, 3);
            this.btnSetGroup.Name = "btnSetGroup";
            this.btnSetGroup.Size = new System.Drawing.Size(110, 34);
            this.btnSetGroup.TabIndex = 18;
            this.btnSetGroup.Text = "កំណត់ក្រុម";
            this.btnSetGroup.UseVisualStyleBackColor = false;
            this.btnSetGroup.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(145)))));
            // 
            // panelSubL
            // 
            this.panelSubL.Controls.Add(this.LbSubL);
            this.panelSubL.Controls.Add(this.cboSubL);
            this.panelSubL.Controls.Add(this.btnSetSubL);
            this.panelSubL.AutoSize = true;
            this.panelSubL.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelSubL.Margin = new System.Windows.Forms.Padding(0);
            this.panelSubL.Name = "panelSubL";
            this.panelSubL.TabIndex = 19;
            this.panelSubL.WrapContents = false;
            // 
            // panelGroup
            // 
            this.panelGroup.Controls.Add(this.LbGroup);
            this.panelGroup.Controls.Add(this.cboGroup);
            this.panelGroup.Controls.Add(this.btnSetGroup);
            this.panelGroup.AutoSize = true;
            this.panelGroup.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelGroup.Margin = new System.Windows.Forms.Padding(0);
            this.panelGroup.Name = "panelGroup";
            this.panelGroup.TabIndex = 20;
            this.panelGroup.WrapContents = false;
            // 
            // panelEdit
            // 
            this.panelEdit.Controls.Add(this.LbSelected);
            this.panelEdit.Controls.Add(this.panelSubL);
            this.panelEdit.Controls.Add(this.panelGroup);
            this.panelEdit.AutoSize = true;
            this.panelEdit.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panelEdit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelEdit.Name = "panelEdit";
            this.panelEdit.TabIndex = 21;
            this.panelEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(239)))));
            this.panelEdit.Location = new System.Drawing.Point(250, 555);
            this.panelEdit.Padding = new System.Windows.Forms.Padding(16, 8, 8, 8);
            this.panelEdit.Size = new System.Drawing.Size(734, 56);
            // 
            // DgvSearch
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Khmer OS Battambang", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(97)))), ((int)(((byte)(110)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(4, 4, 0, 4);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(97)))), ((int)(((byte)(110)))));
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Khmer OS Battambang", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(230)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(45)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle3.Format = "dd-MM-yyyy";
            this.DgvSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDCard,
            this.EngName,
            this.KhName,
            this.SubLName,
            this.GroupName,
            this.SubLID,
            this.Sex,
            this.Position,
            this.StartWork,
            this.StaffName});
            this.DgvSearch.AllowUserToAddRows = false;
            this.DgvSearch.AllowUserToDeleteRows = false;
            this.DgvSearch.AllowUserToResizeRows = false;
            this.DgvSearch.BackgroundColor = System.Drawing.Color.White;
            this.DgvSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.DgvSearch.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DgvSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.DgvSearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.DgvSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DgvSearch.EnableHeadersVisualStyles = false;
            this.DgvSearch.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(212)))), ((int)(((byte)(219)))));
            this.DgvSearch.Location = new System.Drawing.Point(250, 102);
            this.DgvSearch.Name = "DgvSearch";
            this.DgvSearch.ReadOnly = true;
            this.DgvSearch.RowHeadersVisible = false;
            this.DgvSearch.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.DgvSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvSearch.Size = new System.Drawing.Size(734, 453);
            this.DgvSearch.TabIndex = 22;
            this.DgvSearch.RowTemplate.Height = 32;
            // 
            // IDCard
            // 
            this.IDCard.DataPropertyName = "StaffNo";
            this.IDCard.HeaderText = "លេខកាត";
            this.IDCard.Name = "IDCard";
            this.IDCard.ReadOnly = true;
            this.IDCard.Width = 95;
            // 
            // EngName
            // 
            this.EngName.DataPropertyName = "EngName";
            this.EngName.HeaderText = "ឈ្មោះ";
            this.EngName.Name = "EngName";
            this.EngName.ReadOnly = true;
            this.EngName.Width = 165;
            // 
            // KhName
            // 
            this.KhName.DataPropertyName = "KhName";
            this.KhName.HeaderText = "ឈ្មោះជាភាសាខ្មែរ";
            this.KhName.Name = "KhName";
            this.KhName.ReadOnly = true;
            this.KhName.Width = 145;
            // 
            // SubLName
            // 
            this.SubLName.DataPropertyName = "SubLName";
            this.SubLName.HeaderText = "Sub-Leader";
            this.SubLName.Name = "SubLName";
            this.SubLName.ReadOnly = true;
            this.SubLName.Width = 145;
            // 
            // GroupName
            // 
            this.GroupName.DataPropertyName = "GroupName";
            this.GroupName.HeaderText = "ក្រុម";
            this.GroupName.Name = "GroupName";
            this.GroupName.ReadOnly = true;
            this.GroupName.Width = 110;
            // 
            // SubLID
            // 
            this.SubLID.DataPropertyName = "SubLID";
            this.SubLID.HeaderText = "ID Sub-Leader";
            this.SubLID.Name = "SubLID";
            this.SubLID.ReadOnly = true;
            this.SubLID.Width = 110;
            // 
            // Sex
            // 
            this.Sex.DataPropertyName = "SexKH";
            this.Sex.HeaderText = "ភេទ";
            this.Sex.Name = "Sex";
            this.Sex.ReadOnly = true;
            this.Sex.Width = 55;
            // 
            // Position
            // 
            this.Position.DataPropertyName = "Position";
            this.Position.HeaderText = "មុខតំណែង";
            this.Position.Name = "Position";
            this.Position.ReadOnly = true;
            this.Position.Width = 130;
            // 
            // StartWork
            // 
            this.StartWork.DataPropertyName = "Started";
            this.StartWork.DefaultCellStyle = dataGridViewCellStyle3;
            this.StartWork.HeaderText = "ថ្ងៃចូលធ្វើការ";
            this.StartWork.Name = "StartWork";
            this.StartWork.ReadOnly = true;
            this.StartWork.Width = 110;
            // 
            // StaffName
            // 
            this.StaffName.DataPropertyName = "StaffName";
            this.StaffName.HeaderText = "គ្រប់គ្រងដោយ";
            this.StaffName.Name = "StaffName";
            this.StaffName.ReadOnly = true;
            this.StaffName.Width = 130;
            // 
            // SubLeaderEmployeeListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 611);
            this.Controls.Add(this.DgvSearch);
            this.Controls.Add(this.panelEdit);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.panelTitle);
            this.Controls.Add(this.panelTeam);
            this.DoubleBuffered = true;
            this.MinimumSize = new System.Drawing.Size(700, 460);
            this.Name = "SubLeaderEmployeeListForm";
            this.Text = "Sub-Leader Register (Machine Dept)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelTeam.ResumeLayout(false);
            this.panelTitle.ResumeLayout(false);
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.panelSubL.ResumeLayout(false);
            this.panelSubL.PerformLayout();
            this.panelGroup.ResumeLayout(false);
            this.panelGroup.PerformLayout();
            this.panelEdit.ResumeLayout(false);
            this.panelEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListBox lstTeam;
        private System.Windows.Forms.Panel panelTeam;
        private System.Windows.Forms.Label LbTitle;
        private System.Windows.Forms.Label LbStatus;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Label LbSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label LbGroupFilter;
        private System.Windows.Forms.ComboBox cboGroupFilter;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.FlowLayoutPanel panelSearch;
        private System.Windows.Forms.Label LbSelected;
        private System.Windows.Forms.Label LbSubL;
        private System.Windows.Forms.ComboBox cboSubL;
        private System.Windows.Forms.Button btnSetSubL;
        private System.Windows.Forms.Label LbGroup;
        private System.Windows.Forms.ComboBox cboGroup;
        private System.Windows.Forms.Button btnSetGroup;
        private System.Windows.Forms.FlowLayoutPanel panelSubL;
        private System.Windows.Forms.FlowLayoutPanel panelGroup;
        private System.Windows.Forms.FlowLayoutPanel panelEdit;
        private System.Windows.Forms.DataGridView DgvSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDCard;
        private System.Windows.Forms.DataGridViewTextBoxColumn EngName;
        private System.Windows.Forms.DataGridViewTextBoxColumn KhName;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubLName;
        private System.Windows.Forms.DataGridViewTextBoxColumn GroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubLID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Sex;
        private System.Windows.Forms.DataGridViewTextBoxColumn Position;
        private System.Windows.Forms.DataGridViewTextBoxColumn StartWork;
        private System.Windows.Forms.DataGridViewTextBoxColumn StaffName;
    }
}
