namespace MachineDeptApp.Inventory.MCNM
{
    partial class MCNMInventoryListForm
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
            this.pnlBackground = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.pnlCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.dgvList = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaker = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSummary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActions = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.pnlCount = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.cbStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlGapTop = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnExport = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2GradientButton();
            this.dtpTo = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBadge = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.picBadge = new System.Windows.Forms.PictureBox();
            this.pnlBackground.SuspendLayout();
            this.pnlCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvList)).BeginInit();
            this.pnlToolbar.SuspendLayout();
            this.pnlCount.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlBadge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge)).BeginInit();
            this.SuspendLayout();
            //
            // pnlBackground
            //
            this.pnlBackground.Controls.Add(this.pnlCard);
            this.pnlBackground.Controls.Add(this.pnlGapTop);
            this.pnlBackground.Controls.Add(this.pnlHeader);
            this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBackground.FillColor = System.Drawing.Color.FromArgb(220, 244, 231);
            this.pnlBackground.FillColor2 = System.Drawing.Color.FromArgb(244, 251, 246);
            this.pnlBackground.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.pnlBackground.Location = new System.Drawing.Point(0, 0);
            this.pnlBackground.Name = "pnlBackground";
            this.pnlBackground.Padding = new System.Windows.Forms.Padding(20, 12, 20, 14);
            this.pnlBackground.Size = new System.Drawing.Size(1025, 520);
            this.pnlBackground.TabIndex = 0;
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.btnExport);
            this.pnlHeader.Controls.Add(this.btnRefresh);
            this.pnlHeader.Controls.Add(this.dtpTo);
            this.pnlHeader.Controls.Add(this.lblTo);
            this.pnlHeader.Controls.Add(this.dtpFrom);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.pnlBadge);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(20, 12);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(985, 58);
            this.pnlHeader.TabIndex = 0;
            //
            // pnlBadge
            //
            this.pnlBadge.BackColor = System.Drawing.Color.Transparent;
            this.pnlBadge.BorderRadius = 14;
            this.pnlBadge.Controls.Add(this.picBadge);
            this.pnlBadge.FillColor = System.Drawing.Color.FromArgb(96, 165, 250);
            this.pnlBadge.FillColor2 = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlBadge.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.pnlBadge.Location = new System.Drawing.Point(0, 7);
            this.pnlBadge.Name = "pnlBadge";
            this.pnlBadge.Size = new System.Drawing.Size(44, 44);
            this.pnlBadge.TabIndex = 0;
            this.pnlBadge.UseTransparentBackground = true;
            //
            // picBadge
            //
            this.picBadge.BackColor = System.Drawing.Color.Transparent;
            this.picBadge.Location = new System.Drawing.Point(0, 0);
            this.picBadge.Name = "picBadge";
            this.picBadge.Size = new System.Drawing.Size(44, 44);
            this.picBadge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge.TabIndex = 0;
            this.picBadge.TabStop = false;
            //
            // lblTitle
            //
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Khmer OS Bokor", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23, 37, 84);
            this.lblTitle.Location = new System.Drawing.Point(56, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "ទិន្នន័យរាប់ស្តុក MCNM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoEllipsis = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(58, 36);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(430, 22);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Find a label or print it again  ·  scan a label to change or delete it";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // dtpFrom
            //
            this.dtpFrom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFrom.BackColor = System.Drawing.Color.Transparent;
            this.dtpFrom.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.dtpFrom.BorderRadius = 19;
            this.dtpFrom.BorderThickness = 1;
            this.dtpFrom.CheckedState.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.dtpFrom.CheckedState.FillColor = System.Drawing.Color.White;
            this.dtpFrom.CheckedState.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dtpFrom.CustomFormat = "dd-MM-yyyy";
            this.dtpFrom.FillColor = System.Drawing.Color.White;
            this.dtpFrom.FocusedColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.dtpFrom.HoverState.FillColor = System.Drawing.Color.FromArgb(238, 245, 255);
            this.dtpFrom.HoverState.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dtpFrom.Location = new System.Drawing.Point(503, 10);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4);
            this.dtpFrom.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpFrom.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(132, 38);
            this.dtpFrom.TabIndex = 3;
            this.dtpFrom.TextOffset = new System.Drawing.Point(6, 0);
            this.dtpFrom.Value = new System.DateTime(2026, 12, 1, 0, 0, 0, 0);
            //
            // lblTo
            //
            this.lblTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTo.BackColor = System.Drawing.Color.Transparent;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTo.Location = new System.Drawing.Point(635, 10);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(26, 38);
            this.lblTo.TabIndex = 4;
            this.lblTo.Text = "to";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dtpTo
            //
            this.dtpTo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpTo.BackColor = System.Drawing.Color.Transparent;
            this.dtpTo.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.dtpTo.BorderRadius = 19;
            this.dtpTo.BorderThickness = 1;
            this.dtpTo.CheckedState.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.dtpTo.CheckedState.FillColor = System.Drawing.Color.White;
            this.dtpTo.CheckedState.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.FillColor = System.Drawing.Color.White;
            this.dtpTo.FocusedColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.dtpTo.HoverState.FillColor = System.Drawing.Color.FromArgb(238, 245, 255);
            this.dtpTo.HoverState.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dtpTo.Location = new System.Drawing.Point(661, 10);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4);
            this.dtpTo.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpTo.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(132, 38);
            this.dtpTo.TabIndex = 5;
            this.dtpTo.TextOffset = new System.Drawing.Point(6, 0);
            this.dtpTo.Value = new System.DateTime(2026, 12, 4, 0, 0, 0, 0);
            //
            // btnRefresh
            //
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Animated = true;
            this.btnRefresh.BackColor = System.Drawing.Color.Transparent;
            this.btnRefresh.BorderRadius = 19;
            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.btnRefresh.FillColor2 = System.Drawing.Color.FromArgb(191, 219, 254);
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnRefresh.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnRefresh.HoverState.FillColor = System.Drawing.Color.FromArgb(191, 219, 254);
            this.btnRefresh.HoverState.FillColor2 = System.Drawing.Color.FromArgb(147, 197, 253);
            this.btnRefresh.Location = new System.Drawing.Point(801, 10);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(38, 38);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.UseTransparentBackground = true;
            //
            // btnExport
            //
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Animated = true;
            this.btnExport.BackColor = System.Drawing.Color.Transparent;
            this.btnExport.BorderRadius = 19;
            this.btnExport.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnExport.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnExport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnExport.FillColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.btnExport.FillColor2 = System.Drawing.Color.FromArgb(187, 247, 208);
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnExport.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnExport.HoverState.FillColor = System.Drawing.Color.FromArgb(187, 247, 208);
            this.btnExport.HoverState.FillColor2 = System.Drawing.Color.FromArgb(134, 239, 172);
            this.btnExport.Location = new System.Drawing.Point(847, 10);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(138, 38);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "Export Excel";
            this.btnExport.UseTransparentBackground = true;
            //
            // pnlGapTop
            //
            this.pnlGapTop.BackColor = System.Drawing.Color.Transparent;
            this.pnlGapTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGapTop.Location = new System.Drawing.Point(20, 70);
            this.pnlGapTop.Name = "pnlGapTop";
            this.pnlGapTop.Size = new System.Drawing.Size(985, 10);
            this.pnlGapTop.TabIndex = 1;
            //
            // pnlCard
            //
            this.pnlCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlCard.BorderColor = System.Drawing.Color.FromArgb(205, 234, 217);
            this.pnlCard.BorderRadius = 18;
            this.pnlCard.BorderThickness = 1;
            this.pnlCard.Controls.Add(this.lblEmpty);
            this.pnlCard.Controls.Add(this.dgvList);
            this.pnlCard.Controls.Add(this.pnlToolbar);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCard.FillColor = System.Drawing.Color.White;
            this.pnlCard.Location = new System.Drawing.Point(20, 80);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Padding = new System.Windows.Forms.Padding(14, 12, 14, 14);
            this.pnlCard.Size = new System.Drawing.Size(985, 426);
            this.pnlCard.TabIndex = 2;
            this.pnlCard.UseTransparentBackground = true;
            //
            // pnlToolbar
            //
            this.pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            this.pnlToolbar.Controls.Add(this.pnlCount);
            this.pnlToolbar.Controls.Add(this.cbStatus);
            this.pnlToolbar.Controls.Add(this.cbType);
            this.pnlToolbar.Controls.Add(this.txtSearch);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(14, 12);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(957, 50);
            this.pnlToolbar.TabIndex = 0;
            //
            // txtSearch
            //
            this.txtSearch.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.txtSearch.BorderRadius = 19;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.DefaultText = "";
            this.txtSearch.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.txtSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.txtSearch.Location = new System.Drawing.Point(0, 0);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.MaxLength = 100;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtSearch.PlaceholderText = "Search code, name, maker, breakdown, remark, who or Label No.  (Ctrl+F)";
            this.txtSearch.SelectedText = "";
            this.txtSearch.Size = new System.Drawing.Size(523, 38);
            this.txtSearch.TabIndex = 0;
            this.txtSearch.TextOffset = new System.Drawing.Point(4, 0);
            //
            // cbType
            //
            this.cbType.BackColor = System.Drawing.Color.Transparent;
            this.cbType.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.cbType.BorderRadius = 19;
            this.cbType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbType.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.cbType.FocusedColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.cbType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.cbType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbType.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cbType.FormattingEnabled = true;
            this.cbType.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.cbType.ItemHeight = 32;
            this.cbType.Items.AddRange(new object[] {
            "All types"});
            this.cbType.Location = new System.Drawing.Point(531, 0);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(150, 38);
            this.cbType.TabIndex = 1;
            this.cbType.TextOffset = new System.Drawing.Point(8, 0);
            //
            // cbStatus
            //
            this.cbStatus.BackColor = System.Drawing.Color.Transparent;
            this.cbStatus.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.cbStatus.BorderRadius = 19;
            this.cbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.cbStatus.FocusedColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.cbStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.cbStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbStatus.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.cbStatus.ItemHeight = 32;
            this.cbStatus.Items.AddRange(new object[] {
            "Active",
            "Deleted",
            "All status"});
            this.cbStatus.Location = new System.Drawing.Point(689, 0);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(130, 38);
            this.cbStatus.TabIndex = 2;
            this.cbStatus.TextOffset = new System.Drawing.Point(8, 0);
            //
            // pnlCount
            //
            this.pnlCount.BackColor = System.Drawing.Color.Transparent;
            this.pnlCount.BorderRadius = 13;
            this.pnlCount.Controls.Add(this.lblCount);
            this.pnlCount.FillColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.pnlCount.Location = new System.Drawing.Point(829, 6);
            this.pnlCount.Name = "pnlCount";
            this.pnlCount.Size = new System.Drawing.Size(128, 26);
            this.pnlCount.TabIndex = 3;
            this.pnlCount.UseTransparentBackground = true;
            //
            // lblCount
            //
            this.lblCount.BackColor = System.Drawing.Color.Transparent;
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCount.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblCount.Location = new System.Drawing.Point(0, 0);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(128, 26);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "0 labels";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dgvList
            //
            this.dgvList.AllowUserToAddRows = false;
            this.dgvList.AllowUserToDeleteRows = false;
            this.dgvList.AllowUserToResizeRows = false;
            this.dgvList.AutoGenerateColumns = false;
            this.dgvList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colID,
            this.colDate,
            this.colCode,
            this.colName,
            this.colMaker,
            this.colType,
            this.colSummary,
            this.colQty,
            this.colBy,
            this.colActions});
            this.dgvList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvList.Location = new System.Drawing.Point(14, 62);
            this.dgvList.MultiSelect = false;
            this.dgvList.Name = "dgvList";
            this.dgvList.ReadOnly = true;
            this.dgvList.RowHeadersVisible = false;
            this.dgvList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvList.Size = new System.Drawing.Size(957, 350);
            this.dgvList.TabIndex = 1;
            //
            // colID
            //
            this.colID.DataPropertyName = "ID";
            this.colID.HeaderText = "Label";
            this.colID.Name = "colID";
            this.colID.ReadOnly = true;
            this.colID.Width = 62;
            //
            // colDate
            //
            this.colDate.DataPropertyName = "RegDate";
            this.colDate.HeaderText = "Date";
            this.colDate.Name = "colDate";
            this.colDate.ReadOnly = true;
            this.colDate.Width = 106;
            //
            // colCode
            //
            this.colCode.DataPropertyName = "Code";
            this.colCode.HeaderText = "Code";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            this.colCode.Width = 84;
            //
            // colName
            //
            this.colName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colName.DataPropertyName = "Name";
            this.colName.FillWeight = 160F;
            this.colName.HeaderText = "Name";
            this.colName.MinimumWidth = 110;
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            //
            // colMaker
            //
            this.colMaker.DataPropertyName = "Maker";
            this.colMaker.HeaderText = "Maker";
            this.colMaker.Name = "colMaker";
            this.colMaker.ReadOnly = true;
            this.colMaker.Width = 68;
            //
            // colType
            //
            this.colType.DataPropertyName = "Type";
            this.colType.HeaderText = "Type";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colType.Width = 92;
            //
            // colSummary
            //
            this.colSummary.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSummary.DataPropertyName = "Summary";
            this.colSummary.FillWeight = 80F;
            this.colSummary.HeaderText = "Breakdown";
            this.colSummary.MinimumWidth = 90;
            this.colSummary.Name = "colSummary";
            this.colSummary.ReadOnly = true;
            //
            // colQty
            //
            this.colQty.DataPropertyName = "Qty";
            this.colQty.HeaderText = "Qty";
            this.colQty.Name = "colQty";
            this.colQty.ReadOnly = true;
            this.colQty.Width = 100;
            //
            // colBy
            //
            this.colBy.DataPropertyName = "RegBy";
            this.colBy.HeaderText = "By";
            this.colBy.Name = "colBy";
            this.colBy.ReadOnly = true;
            this.colBy.Width = 72;
            //
            // colActions
            //
            this.colActions.HeaderText = "";
            this.colActions.Name = "colActions";
            this.colActions.ReadOnly = true;
            this.colActions.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colActions.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colActions.Width = 110;
            //
            // lblEmpty
            //
            this.lblEmpty.BackColor = System.Drawing.Color.White;
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblEmpty.Location = new System.Drawing.Point(300, 160);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(380, 48);
            this.lblEmpty.TabIndex = 2;
            this.lblEmpty.Text = "Nothing counted in these days.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.Visible = false;
            //
            // MCNMInventoryListForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 251, 246);
            this.ClientSize = new System.Drawing.Size(1025, 520);
            this.Controls.Add(this.pnlBackground);
            this.KeyPreview = true;
            this.Name = "MCNMInventoryListForm";
            this.Text = "ទិន្នន័យរាប់ស្តុក (MCNM)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlBackground.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvList)).EndInit();
            this.pnlToolbar.ResumeLayout(false);
            this.pnlCount.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlBadge.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picBadge)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MachineDeptApp.OtherClass.SafeGradientPanel pnlBackground;
        private System.Windows.Forms.Panel pnlHeader;
        private MachineDeptApp.OtherClass.SafeGradientPanel pnlBadge;
        private System.Windows.Forms.PictureBox picBadge;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpTo;
        private Guna.UI2.WinForms.Guna2GradientButton btnRefresh;
        private Guna.UI2.WinForms.Guna2GradientButton btnExport;
        private System.Windows.Forms.Panel pnlGapTop;
        private Guna.UI2.WinForms.Guna2Panel pnlCard;
        private System.Windows.Forms.Panel pnlToolbar;
        private Guna.UI2.WinForms.Guna2TextBox txtSearch;
        private Guna.UI2.WinForms.Guna2ComboBox cbType;
        private Guna.UI2.WinForms.Guna2ComboBox cbStatus;
        private Guna.UI2.WinForms.Guna2Panel pnlCount;
        private System.Windows.Forms.Label lblCount;
        private Guna.UI2.WinForms.Guna2DataGridView dgvList;
        private System.Windows.Forms.DataGridViewTextBoxColumn colID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaker;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActions;
        private System.Windows.Forms.Label lblEmpty;
    }
}
