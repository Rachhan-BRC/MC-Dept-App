namespace MachineDeptApp.Inventory.MCNM
{
    partial class MCNMInventoryReportForm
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
            this.pnlGridCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblEmpty = new System.Windows.Forms.Label();
            this.dgvLabel = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colLblNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblSummary = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblRegDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblRegBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblUpdDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLblUpdBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCompare = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colCmpNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCmpCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCmpName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCmpMaker = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCmpType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCmpInv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCmpObs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCmpGap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTabs = new System.Windows.Forms.Panel();
            this.lblTabHint = new System.Windows.Forms.Label();
            this.btnTabLabel = new Guna.UI2.WinForms.Guna2Button();
            this.btnTabCompare = new Guna.UI2.WinForms.Guna2Button();
            this.pnlGapTiles = new System.Windows.Forms.Panel();
            this.tlpTiles = new System.Windows.Forms.TableLayoutPanel();
            this.pnlTileTotal = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.lblTotalRate = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotalTitle = new System.Windows.Forms.Label();
            this.pnlTileMatching = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.lblMatchingRate = new System.Windows.Forms.Label();
            this.lblMatchingValue = new System.Windows.Forms.Label();
            this.lblMatchingTitle = new System.Windows.Forms.Label();
            this.pnlTileOver = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.lblOverRate = new System.Windows.Forms.Label();
            this.lblOverValue = new System.Windows.Forms.Label();
            this.lblOverTitle = new System.Windows.Forms.Label();
            this.pnlTileMinus = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.lblMinusRate = new System.Windows.Forms.Label();
            this.lblMinusValue = new System.Windows.Forms.Label();
            this.lblMinusTitle = new System.Windows.Forms.Label();
            this.pnlGapSearch = new System.Windows.Forms.Panel();
            this.pnlSearch = new Guna.UI2.WinForms.Guna2Panel();
            this.cboRMType = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTypeEn = new System.Windows.Forms.Label();
            this.lblTypeKh = new System.Windows.Forms.Label();
            this.txtItemName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNameEn = new System.Windows.Forms.Label();
            this.lblNameKh = new System.Windows.Forms.Label();
            this.txtItemCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCodeEn = new System.Windows.Forms.Label();
            this.lblCodeKh = new System.Windows.Forms.Label();
            this.lblSearchEn = new System.Windows.Forms.Label();
            this.lblSearchKh = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnExport = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnPrint = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnCalculate = new Guna.UI2.WinForms.Guna2GradientButton();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBadge = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.picBadge = new System.Windows.Forms.PictureBox();
            this.pnlBackground.SuspendLayout();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLabel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompare)).BeginInit();
            this.pnlTabs.SuspendLayout();
            this.tlpTiles.SuspendLayout();
            this.pnlTileTotal.SuspendLayout();
            this.pnlTileMatching.SuspendLayout();
            this.pnlTileOver.SuspendLayout();
            this.pnlTileMinus.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlBadge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge)).BeginInit();
            this.SuspendLayout();
            //
            // pnlBackground
            //
            this.pnlBackground.Controls.Add(this.pnlGridCard);
            this.pnlBackground.Controls.Add(this.pnlTabs);
            this.pnlBackground.Controls.Add(this.pnlGapTiles);
            this.pnlBackground.Controls.Add(this.tlpTiles);
            this.pnlBackground.Controls.Add(this.pnlGapSearch);
            this.pnlBackground.Controls.Add(this.pnlSearch);
            this.pnlBackground.Controls.Add(this.pnlHeader);
            this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBackground.FillColor = System.Drawing.Color.FromArgb(220, 244, 231);
            this.pnlBackground.FillColor2 = System.Drawing.Color.FromArgb(244, 251, 246);
            this.pnlBackground.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.pnlBackground.Location = new System.Drawing.Point(0, 0);
            this.pnlBackground.Name = "pnlBackground";
            this.pnlBackground.Padding = new System.Windows.Forms.Padding(16, 8, 16, 12);
            this.pnlBackground.Size = new System.Drawing.Size(1025, 520);
            this.pnlBackground.TabIndex = 0;
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.btnExport);
            this.pnlHeader.Controls.Add(this.btnPrint);
            this.pnlHeader.Controls.Add(this.btnCalculate);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.pnlBadge);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(16, 8);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(993, 52);
            this.pnlHeader.TabIndex = 0;
            //
            // pnlBadge
            //
            this.pnlBadge.BackColor = System.Drawing.Color.Transparent;
            this.pnlBadge.BorderRadius = 13;
            this.pnlBadge.Controls.Add(this.picBadge);
            this.pnlBadge.FillColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.pnlBadge.FillColor2 = System.Drawing.Color.FromArgb(124, 58, 237);
            this.pnlBadge.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.pnlBadge.Location = new System.Drawing.Point(0, 5);
            this.pnlBadge.Name = "pnlBadge";
            this.pnlBadge.Size = new System.Drawing.Size(42, 42);
            this.pnlBadge.TabIndex = 0;
            this.pnlBadge.UseTransparentBackground = true;
            //
            // picBadge
            //
            this.picBadge.BackColor = System.Drawing.Color.Transparent;
            this.picBadge.Location = new System.Drawing.Point(0, 0);
            this.picBadge.Name = "picBadge";
            this.picBadge.Size = new System.Drawing.Size(42, 42);
            this.picBadge.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBadge.TabIndex = 0;
            this.picBadge.TabStop = false;
            //
            // lblTitle
            //
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Khmer OS Bokor", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(23, 37, 84);
            this.lblTitle.Location = new System.Drawing.Point(52, -2);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(540, 34);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "របាយការណ៍រាប់ស្តុក MCNM  (Inventory Report)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSubtitle
            //
            this.lblSubtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubtitle.AutoEllipsis = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(54, 30);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(535, 22);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Date & Time : -";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtitle.UseMnemonic = false;
            //
            // btnCalculate
            //
            this.btnCalculate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCalculate.Animated = true;
            this.btnCalculate.BackColor = System.Drawing.Color.Transparent;
            this.btnCalculate.BorderRadius = 18;
            this.btnCalculate.FillColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.btnCalculate.FillColor2 = System.Drawing.Color.FromArgb(191, 219, 254);
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalculate.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnCalculate.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnCalculate.HoverState.FillColor = System.Drawing.Color.FromArgb(191, 219, 254);
            this.btnCalculate.HoverState.FillColor2 = System.Drawing.Color.FromArgb(147, 197, 253);
            this.btnCalculate.Location = new System.Drawing.Point(605, 8);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(122, 36);
            this.btnCalculate.TabIndex = 3;
            this.btnCalculate.Text = "Calculate";
            this.btnCalculate.UseTransparentBackground = true;
            //
            // btnPrint
            //
            this.btnPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPrint.Animated = true;
            this.btnPrint.BackColor = System.Drawing.Color.Transparent;
            this.btnPrint.BorderRadius = 18;
            this.btnPrint.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnPrint.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnPrint.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnPrint.Enabled = false;
            this.btnPrint.FillColor = System.Drawing.Color.FromArgb(237, 233, 254);
            this.btnPrint.FillColor2 = System.Drawing.Color.FromArgb(221, 214, 254);
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(91, 33, 182);
            this.btnPrint.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnPrint.HoverState.FillColor = System.Drawing.Color.FromArgb(221, 214, 254);
            this.btnPrint.HoverState.FillColor2 = System.Drawing.Color.FromArgb(196, 181, 253);
            this.btnPrint.Location = new System.Drawing.Point(735, 8);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(118, 36);
            this.btnPrint.TabIndex = 4;
            this.btnPrint.Text = "Print label";
            this.btnPrint.UseTransparentBackground = true;
            //
            // btnExport
            //
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExport.Animated = true;
            this.btnExport.BackColor = System.Drawing.Color.Transparent;
            this.btnExport.BorderRadius = 18;
            this.btnExport.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnExport.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnExport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnExport.Enabled = false;
            this.btnExport.FillColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.btnExport.FillColor2 = System.Drawing.Color.FromArgb(187, 247, 208);
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.btnExport.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnExport.HoverState.FillColor = System.Drawing.Color.FromArgb(187, 247, 208);
            this.btnExport.HoverState.FillColor2 = System.Drawing.Color.FromArgb(134, 239, 172);
            this.btnExport.Location = new System.Drawing.Point(861, 8);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(132, 36);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "Export Excel";
            this.btnExport.UseTransparentBackground = true;
            //
            // pnlSearch
            //
            this.pnlSearch.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearch.BorderColor = System.Drawing.Color.FromArgb(205, 234, 217);
            this.pnlSearch.BorderRadius = 14;
            this.pnlSearch.BorderThickness = 1;
            this.pnlSearch.Controls.Add(this.cboRMType);
            this.pnlSearch.Controls.Add(this.lblTypeEn);
            this.pnlSearch.Controls.Add(this.lblTypeKh);
            this.pnlSearch.Controls.Add(this.txtItemName);
            this.pnlSearch.Controls.Add(this.lblNameEn);
            this.pnlSearch.Controls.Add(this.lblNameKh);
            this.pnlSearch.Controls.Add(this.txtItemCode);
            this.pnlSearch.Controls.Add(this.lblCodeEn);
            this.pnlSearch.Controls.Add(this.lblCodeKh);
            this.pnlSearch.Controls.Add(this.lblSearchEn);
            this.pnlSearch.Controls.Add(this.lblSearchKh);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSearch.FillColor = System.Drawing.Color.White;
            this.pnlSearch.Location = new System.Drawing.Point(16, 60);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(993, 54);
            this.pnlSearch.TabIndex = 1;
            this.pnlSearch.UseTransparentBackground = true;
            //
            // lblSearchKh
            //
            this.lblSearchKh.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchKh.Font = new System.Drawing.Font("Khmer OS Battambang", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchKh.ForeColor = System.Drawing.Color.FromArgb(23, 37, 84);
            this.lblSearchKh.Location = new System.Drawing.Point(14, 4);
            this.lblSearchKh.Name = "lblSearchKh";
            this.lblSearchKh.Size = new System.Drawing.Size(130, 26);
            this.lblSearchKh.TabIndex = 0;
            this.lblSearchKh.Text = "លក្ខខណ្ឌស្វែងរក";
            this.lblSearchKh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSearchEn
            //
            this.lblSearchEn.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchEn.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchEn.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSearchEn.Location = new System.Drawing.Point(14, 30);
            this.lblSearchEn.Name = "lblSearchEn";
            this.lblSearchEn.Size = new System.Drawing.Size(130, 18);
            this.lblSearchEn.TabIndex = 1;
            this.lblSearchEn.Text = "Search Conditions";
            this.lblSearchEn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCodeKh
            //
            this.lblCodeKh.BackColor = System.Drawing.Color.Transparent;
            this.lblCodeKh.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodeKh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblCodeKh.Location = new System.Drawing.Point(160, 4);
            this.lblCodeKh.Name = "lblCodeKh";
            this.lblCodeKh.Size = new System.Drawing.Size(72, 26);
            this.lblCodeKh.TabIndex = 2;
            this.lblCodeKh.Text = "លេខកូដ";
            this.lblCodeKh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCodeEn
            //
            this.lblCodeEn.BackColor = System.Drawing.Color.Transparent;
            this.lblCodeEn.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodeEn.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblCodeEn.Location = new System.Drawing.Point(160, 30);
            this.lblCodeEn.Name = "lblCodeEn";
            this.lblCodeEn.Size = new System.Drawing.Size(72, 18);
            this.lblCodeEn.TabIndex = 3;
            this.lblCodeEn.Text = "Item Code";
            this.lblCodeEn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtItemCode
            //
            this.txtItemCode.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.txtItemCode.BorderRadius = 17;
            this.txtItemCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtItemCode.DefaultText = "";
            this.txtItemCode.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.txtItemCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.txtItemCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemCode.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtItemCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.txtItemCode.Location = new System.Drawing.Point(234, 9);
            this.txtItemCode.Margin = new System.Windows.Forms.Padding(4);
            this.txtItemCode.MaxLength = 50;
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtItemCode.PlaceholderText = "";
            this.txtItemCode.SelectedText = "";
            this.txtItemCode.Size = new System.Drawing.Size(150, 36);
            this.txtItemCode.TabIndex = 4;
            this.txtItemCode.TextOffset = new System.Drawing.Point(2, 0);
            //
            // lblNameKh
            //
            this.lblNameKh.BackColor = System.Drawing.Color.Transparent;
            this.lblNameKh.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameKh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblNameKh.Location = new System.Drawing.Point(404, 4);
            this.lblNameKh.Name = "lblNameKh";
            this.lblNameKh.Size = new System.Drawing.Size(116, 26);
            this.lblNameKh.TabIndex = 5;
            this.lblNameKh.Text = "ឈ្មោះវត្ថុធាតុដើម";
            this.lblNameKh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNameEn
            //
            this.lblNameEn.BackColor = System.Drawing.Color.Transparent;
            this.lblNameEn.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameEn.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNameEn.Location = new System.Drawing.Point(404, 30);
            this.lblNameEn.Name = "lblNameEn";
            this.lblNameEn.Size = new System.Drawing.Size(116, 18);
            this.lblNameEn.TabIndex = 6;
            this.lblNameEn.Text = "Item Name";
            this.lblNameEn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtItemName
            //
            this.txtItemName.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.txtItemName.BorderRadius = 17;
            this.txtItemName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtItemName.DefaultText = "";
            this.txtItemName.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.txtItemName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.txtItemName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtItemName.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.txtItemName.Location = new System.Drawing.Point(522, 9);
            this.txtItemName.Margin = new System.Windows.Forms.Padding(4);
            this.txtItemName.MaxLength = 100;
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtItemName.PlaceholderText = "";
            this.txtItemName.SelectedText = "";
            this.txtItemName.Size = new System.Drawing.Size(200, 36);
            this.txtItemName.TabIndex = 7;
            this.txtItemName.TextOffset = new System.Drawing.Point(2, 0);
            //
            // lblTypeKh
            //
            this.lblTypeKh.BackColor = System.Drawing.Color.Transparent;
            this.lblTypeKh.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeKh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblTypeKh.Location = new System.Drawing.Point(742, 4);
            this.lblTypeKh.Name = "lblTypeKh";
            this.lblTypeKh.Size = new System.Drawing.Size(66, 26);
            this.lblTypeKh.TabIndex = 8;
            this.lblTypeKh.Text = "ប្រភេទ";
            this.lblTypeKh.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTypeEn
            //
            this.lblTypeEn.BackColor = System.Drawing.Color.Transparent;
            this.lblTypeEn.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTypeEn.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTypeEn.Location = new System.Drawing.Point(742, 30);
            this.lblTypeEn.Name = "lblTypeEn";
            this.lblTypeEn.Size = new System.Drawing.Size(66, 18);
            this.lblTypeEn.TabIndex = 9;
            this.lblTypeEn.Text = "RM Type";
            this.lblTypeEn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cboRMType
            //
            this.cboRMType.BackColor = System.Drawing.Color.Transparent;
            this.cboRMType.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.cboRMType.BorderRadius = 17;
            this.cboRMType.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboRMType.DropDownHeight = 260;
            this.cboRMType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRMType.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.cboRMType.FocusedColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.cboRMType.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.cboRMType.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboRMType.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cboRMType.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.cboRMType.IntegralHeight = false;
            this.cboRMType.ItemHeight = 30;
            this.cboRMType.Location = new System.Drawing.Point(810, 9);
            this.cboRMType.MaxDropDownItems = 10;
            this.cboRMType.Name = "cboRMType";
            this.cboRMType.Size = new System.Drawing.Size(168, 36);
            this.cboRMType.TabIndex = 10;
            this.cboRMType.TextOffset = new System.Drawing.Point(4, 0);
            //
            // pnlGapSearch
            //
            this.pnlGapSearch.BackColor = System.Drawing.Color.Transparent;
            this.pnlGapSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGapSearch.Location = new System.Drawing.Point(16, 114);
            this.pnlGapSearch.Name = "pnlGapSearch";
            this.pnlGapSearch.Size = new System.Drawing.Size(993, 8);
            this.pnlGapSearch.TabIndex = 2;
            //
            // tlpTiles
            //
            this.tlpTiles.BackColor = System.Drawing.Color.Transparent;
            this.tlpTiles.ColumnCount = 4;
            this.tlpTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTiles.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpTiles.Controls.Add(this.pnlTileTotal, 0, 0);
            this.tlpTiles.Controls.Add(this.pnlTileMatching, 1, 0);
            this.tlpTiles.Controls.Add(this.pnlTileOver, 2, 0);
            this.tlpTiles.Controls.Add(this.pnlTileMinus, 3, 0);
            this.tlpTiles.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpTiles.Location = new System.Drawing.Point(16, 122);
            this.tlpTiles.Name = "tlpTiles";
            this.tlpTiles.RowCount = 1;
            this.tlpTiles.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpTiles.Size = new System.Drawing.Size(993, 76);
            this.tlpTiles.TabIndex = 3;
            //
            // pnlTileTotal
            //
            this.pnlTileTotal.BackColor = System.Drawing.Color.Transparent;
            this.pnlTileTotal.BorderColor = System.Drawing.Color.White;
            this.pnlTileTotal.BorderRadius = 14;
            this.pnlTileTotal.Controls.Add(this.lblTotalRate);
            this.pnlTileTotal.Controls.Add(this.lblTotalValue);
            this.pnlTileTotal.Controls.Add(this.lblTotalTitle);
            this.pnlTileTotal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlTileTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTileTotal.FillColor = System.Drawing.Color.FromArgb(129, 140, 248);
            this.pnlTileTotal.FillColor2 = System.Drawing.Color.FromArgb(79, 70, 229);
            this.pnlTileTotal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.pnlTileTotal.Location = new System.Drawing.Point(0, 0);
            this.pnlTileTotal.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlTileTotal.Name = "pnlTileTotal";
            this.pnlTileTotal.Size = new System.Drawing.Size(238, 76);
            this.pnlTileTotal.TabIndex = 0;
            this.pnlTileTotal.UseTransparentBackground = true;
            //
            // lblTotalTitle
            //
            this.lblTotalTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalTitle.AutoEllipsis = true;
            this.lblTotalTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalTitle.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTitle.ForeColor = System.Drawing.Color.White;
            this.lblTotalTitle.Location = new System.Drawing.Point(12, 4);
            this.lblTotalTitle.Name = "lblTotalTitle";
            this.lblTotalTitle.Size = new System.Drawing.Size(216, 26);
            this.lblTotalTitle.TabIndex = 0;
            this.lblTotalTitle.Text = "វត្ថុធាតុដើមសរុប  (Total RM)";
            this.lblTotalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTotalValue
            //
            this.lblTotalValue.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalValue.ForeColor = System.Drawing.Color.White;
            this.lblTotalValue.Location = new System.Drawing.Point(10, 30);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(120, 40);
            this.lblTotalValue.TabIndex = 1;
            this.lblTotalValue.Text = "0";
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTotalRate
            //
            this.lblTotalRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalRate.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalRate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRate.ForeColor = System.Drawing.Color.FromArgb(224, 231, 255);
            this.lblTotalRate.Location = new System.Drawing.Point(118, 38);
            this.lblTotalRate.Name = "lblTotalRate";
            this.lblTotalRate.Size = new System.Drawing.Size(110, 30);
            this.lblTotalRate.TabIndex = 2;
            this.lblTotalRate.Text = "";
            this.lblTotalRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlTileMatching
            //
            this.pnlTileMatching.BackColor = System.Drawing.Color.Transparent;
            this.pnlTileMatching.BorderColor = System.Drawing.Color.White;
            this.pnlTileMatching.BorderRadius = 14;
            this.pnlTileMatching.Controls.Add(this.lblMatchingRate);
            this.pnlTileMatching.Controls.Add(this.lblMatchingValue);
            this.pnlTileMatching.Controls.Add(this.lblMatchingTitle);
            this.pnlTileMatching.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlTileMatching.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTileMatching.FillColor = System.Drawing.Color.FromArgb(34, 197, 94);
            this.pnlTileMatching.FillColor2 = System.Drawing.Color.FromArgb(21, 128, 61);
            this.pnlTileMatching.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.pnlTileMatching.Location = new System.Drawing.Point(248, 0);
            this.pnlTileMatching.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlTileMatching.Name = "pnlTileMatching";
            this.pnlTileMatching.Size = new System.Drawing.Size(238, 76);
            this.pnlTileMatching.TabIndex = 1;
            this.pnlTileMatching.UseTransparentBackground = true;
            //
            // lblMatchingTitle
            //
            this.lblMatchingTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMatchingTitle.AutoEllipsis = true;
            this.lblMatchingTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMatchingTitle.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatchingTitle.ForeColor = System.Drawing.Color.White;
            this.lblMatchingTitle.Location = new System.Drawing.Point(12, 4);
            this.lblMatchingTitle.Name = "lblMatchingTitle";
            this.lblMatchingTitle.Size = new System.Drawing.Size(216, 26);
            this.lblMatchingTitle.TabIndex = 0;
            this.lblMatchingTitle.Text = "ស្មើគ្នា  (Matching)";
            this.lblMatchingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMatchingValue
            //
            this.lblMatchingValue.BackColor = System.Drawing.Color.Transparent;
            this.lblMatchingValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatchingValue.ForeColor = System.Drawing.Color.White;
            this.lblMatchingValue.Location = new System.Drawing.Point(10, 30);
            this.lblMatchingValue.Name = "lblMatchingValue";
            this.lblMatchingValue.Size = new System.Drawing.Size(120, 40);
            this.lblMatchingValue.TabIndex = 1;
            this.lblMatchingValue.Text = "0";
            this.lblMatchingValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMatchingRate
            //
            this.lblMatchingRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMatchingRate.BackColor = System.Drawing.Color.Transparent;
            this.lblMatchingRate.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMatchingRate.ForeColor = System.Drawing.Color.White;
            this.lblMatchingRate.Location = new System.Drawing.Point(118, 36);
            this.lblMatchingRate.Name = "lblMatchingRate";
            this.lblMatchingRate.Size = new System.Drawing.Size(110, 32);
            this.lblMatchingRate.TabIndex = 2;
            this.lblMatchingRate.Text = "0.00%";
            this.lblMatchingRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlTileOver
            //
            this.pnlTileOver.BackColor = System.Drawing.Color.Transparent;
            this.pnlTileOver.BorderColor = System.Drawing.Color.White;
            this.pnlTileOver.BorderRadius = 14;
            this.pnlTileOver.Controls.Add(this.lblOverRate);
            this.pnlTileOver.Controls.Add(this.lblOverValue);
            this.pnlTileOver.Controls.Add(this.lblOverTitle);
            this.pnlTileOver.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlTileOver.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTileOver.FillColor = System.Drawing.Color.FromArgb(251, 146, 60);
            this.pnlTileOver.FillColor2 = System.Drawing.Color.FromArgb(194, 65, 12);
            this.pnlTileOver.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.pnlTileOver.Location = new System.Drawing.Point(496, 0);
            this.pnlTileOver.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlTileOver.Name = "pnlTileOver";
            this.pnlTileOver.Size = new System.Drawing.Size(238, 76);
            this.pnlTileOver.TabIndex = 2;
            this.pnlTileOver.UseTransparentBackground = true;
            //
            // lblOverTitle
            //
            this.lblOverTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOverTitle.AutoEllipsis = true;
            this.lblOverTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblOverTitle.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverTitle.ForeColor = System.Drawing.Color.White;
            this.lblOverTitle.Location = new System.Drawing.Point(12, 4);
            this.lblOverTitle.Name = "lblOverTitle";
            this.lblOverTitle.Size = new System.Drawing.Size(216, 26);
            this.lblOverTitle.TabIndex = 0;
            this.lblOverTitle.Text = "លើស  (Over)";
            this.lblOverTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOverValue
            //
            this.lblOverValue.BackColor = System.Drawing.Color.Transparent;
            this.lblOverValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverValue.ForeColor = System.Drawing.Color.White;
            this.lblOverValue.Location = new System.Drawing.Point(10, 30);
            this.lblOverValue.Name = "lblOverValue";
            this.lblOverValue.Size = new System.Drawing.Size(120, 40);
            this.lblOverValue.TabIndex = 1;
            this.lblOverValue.Text = "0";
            this.lblOverValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOverRate
            //
            this.lblOverRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOverRate.BackColor = System.Drawing.Color.Transparent;
            this.lblOverRate.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOverRate.ForeColor = System.Drawing.Color.White;
            this.lblOverRate.Location = new System.Drawing.Point(118, 36);
            this.lblOverRate.Name = "lblOverRate";
            this.lblOverRate.Size = new System.Drawing.Size(110, 32);
            this.lblOverRate.TabIndex = 2;
            this.lblOverRate.Text = "0.00%";
            this.lblOverRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlTileMinus
            //
            this.pnlTileMinus.BackColor = System.Drawing.Color.Transparent;
            this.pnlTileMinus.BorderColor = System.Drawing.Color.White;
            this.pnlTileMinus.BorderRadius = 14;
            this.pnlTileMinus.Controls.Add(this.lblMinusRate);
            this.pnlTileMinus.Controls.Add(this.lblMinusValue);
            this.pnlTileMinus.Controls.Add(this.lblMinusTitle);
            this.pnlTileMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlTileMinus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTileMinus.FillColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.pnlTileMinus.FillColor2 = System.Drawing.Color.FromArgb(153, 27, 27);
            this.pnlTileMinus.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.pnlTileMinus.Location = new System.Drawing.Point(744, 0);
            this.pnlTileMinus.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTileMinus.Name = "pnlTileMinus";
            this.pnlTileMinus.Size = new System.Drawing.Size(249, 76);
            this.pnlTileMinus.TabIndex = 3;
            this.pnlTileMinus.UseTransparentBackground = true;
            //
            // lblMinusTitle
            //
            this.lblMinusTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMinusTitle.AutoEllipsis = true;
            this.lblMinusTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblMinusTitle.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinusTitle.ForeColor = System.Drawing.Color.White;
            this.lblMinusTitle.Location = new System.Drawing.Point(12, 4);
            this.lblMinusTitle.Name = "lblMinusTitle";
            this.lblMinusTitle.Size = new System.Drawing.Size(227, 26);
            this.lblMinusTitle.TabIndex = 0;
            this.lblMinusTitle.Text = "ខ្វះ  (Minus)";
            this.lblMinusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMinusValue
            //
            this.lblMinusValue.BackColor = System.Drawing.Color.Transparent;
            this.lblMinusValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinusValue.ForeColor = System.Drawing.Color.White;
            this.lblMinusValue.Location = new System.Drawing.Point(10, 30);
            this.lblMinusValue.Name = "lblMinusValue";
            this.lblMinusValue.Size = new System.Drawing.Size(120, 40);
            this.lblMinusValue.TabIndex = 1;
            this.lblMinusValue.Text = "0";
            this.lblMinusValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMinusRate
            //
            this.lblMinusRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMinusRate.BackColor = System.Drawing.Color.Transparent;
            this.lblMinusRate.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMinusRate.ForeColor = System.Drawing.Color.White;
            this.lblMinusRate.Location = new System.Drawing.Point(129, 36);
            this.lblMinusRate.Name = "lblMinusRate";
            this.lblMinusRate.Size = new System.Drawing.Size(110, 32);
            this.lblMinusRate.TabIndex = 2;
            this.lblMinusRate.Text = "0.00%";
            this.lblMinusRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // pnlGapTiles
            //
            this.pnlGapTiles.BackColor = System.Drawing.Color.Transparent;
            this.pnlGapTiles.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlGapTiles.Location = new System.Drawing.Point(16, 198);
            this.pnlGapTiles.Name = "pnlGapTiles";
            this.pnlGapTiles.Size = new System.Drawing.Size(993, 6);
            this.pnlGapTiles.TabIndex = 4;
            //
            // pnlTabs
            //
            this.pnlTabs.BackColor = System.Drawing.Color.Transparent;
            this.pnlTabs.Controls.Add(this.lblTabHint);
            this.pnlTabs.Controls.Add(this.btnTabLabel);
            this.pnlTabs.Controls.Add(this.btnTabCompare);
            this.pnlTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTabs.Location = new System.Drawing.Point(16, 204);
            this.pnlTabs.Name = "pnlTabs";
            this.pnlTabs.Size = new System.Drawing.Size(993, 40);
            this.pnlTabs.TabIndex = 5;
            //
            // btnTabCompare
            //
            this.btnTabCompare.Animated = true;
            this.btnTabCompare.BackColor = System.Drawing.Color.Transparent;
            this.btnTabCompare.BorderColor = System.Drawing.Color.FromArgb(205, 234, 217);
            this.btnTabCompare.BorderRadius = 12;
            this.btnTabCompare.BorderThickness = 1;
            this.btnTabCompare.FillColor = System.Drawing.Color.White;
            this.btnTabCompare.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTabCompare.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.btnTabCompare.HoverState.FillColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.btnTabCompare.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTabCompare.ImageSize = new System.Drawing.Size(16, 16);
            this.btnTabCompare.Location = new System.Drawing.Point(0, 3);
            this.btnTabCompare.Name = "btnTabCompare";
            this.btnTabCompare.Size = new System.Drawing.Size(290, 34);
            this.btnTabCompare.TabIndex = 0;
            this.btnTabCompare.Text = "ទិន្នន័យសរុប  (Combine Data)";
            this.btnTabCompare.UseTransparentBackground = true;
            //
            // btnTabLabel
            //
            this.btnTabLabel.Animated = true;
            this.btnTabLabel.BackColor = System.Drawing.Color.Transparent;
            this.btnTabLabel.BorderColor = System.Drawing.Color.FromArgb(205, 234, 217);
            this.btnTabLabel.BorderRadius = 12;
            this.btnTabLabel.BorderThickness = 1;
            this.btnTabLabel.FillColor = System.Drawing.Color.FromArgb(236, 247, 240);
            this.btnTabLabel.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTabLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnTabLabel.HoverState.FillColor = System.Drawing.Color.FromArgb(239, 246, 255);
            this.btnTabLabel.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTabLabel.ImageSize = new System.Drawing.Size(16, 16);
            this.btnTabLabel.Location = new System.Drawing.Point(298, 3);
            this.btnTabLabel.Name = "btnTabLabel";
            this.btnTabLabel.Size = new System.Drawing.Size(290, 34);
            this.btnTabLabel.TabIndex = 1;
            this.btnTabLabel.Text = "ទិន្នន័យឡាប៊ែល  (Label Data)";
            this.btnTabLabel.UseTransparentBackground = true;
            //
            // lblTabHint
            //
            this.lblTabHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTabHint.AutoEllipsis = true;
            this.lblTabHint.BackColor = System.Drawing.Color.Transparent;
            this.lblTabHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTabHint.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTabHint.Location = new System.Drawing.Point(596, 3);
            this.lblTabHint.Name = "lblTabHint";
            this.lblTabHint.Size = new System.Drawing.Size(397, 34);
            this.lblTabHint.TabIndex = 2;
            this.lblTabHint.Text = "GAP = Inventory Qty - OBS Qty  ·  click a tile to filter";
            this.lblTabHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTabHint.UseMnemonic = false;
            //
            // pnlGridCard
            //
            this.pnlGridCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlGridCard.BorderColor = System.Drawing.Color.FromArgb(205, 234, 217);
            this.pnlGridCard.BorderRadius = 14;
            this.pnlGridCard.BorderThickness = 1;
            this.pnlGridCard.Controls.Add(this.lblEmpty);
            this.pnlGridCard.Controls.Add(this.dgvLabel);
            this.pnlGridCard.Controls.Add(this.dgvCompare);
            this.pnlGridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridCard.FillColor = System.Drawing.Color.White;
            this.pnlGridCard.Location = new System.Drawing.Point(16, 244);
            this.pnlGridCard.Name = "pnlGridCard";
            this.pnlGridCard.Padding = new System.Windows.Forms.Padding(8, 8, 8, 10);
            this.pnlGridCard.Size = new System.Drawing.Size(993, 264);
            this.pnlGridCard.TabIndex = 6;
            this.pnlGridCard.UseTransparentBackground = true;
            //
            // dgvCompare
            //
            this.dgvCompare.AllowUserToAddRows = false;
            this.dgvCompare.AllowUserToDeleteRows = false;
            this.dgvCompare.AllowUserToResizeRows = false;
            this.dgvCompare.AutoGenerateColumns = false;
            this.dgvCompare.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvCompare.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCmpNo,
            this.colCmpCode,
            this.colCmpName,
            this.colCmpMaker,
            this.colCmpType,
            this.colCmpInv,
            this.colCmpObs,
            this.colCmpGap});
            this.dgvCompare.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCompare.Location = new System.Drawing.Point(8, 8);
            this.dgvCompare.MultiSelect = false;
            this.dgvCompare.Name = "dgvCompare";
            this.dgvCompare.ReadOnly = true;
            this.dgvCompare.RowHeadersVisible = false;
            this.dgvCompare.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCompare.Size = new System.Drawing.Size(977, 246);
            this.dgvCompare.TabIndex = 0;
            //
            // colCmpNo
            //
            this.colCmpNo.HeaderText = "ល.រ\r\nNo";
            this.colCmpNo.Name = "colCmpNo";
            this.colCmpNo.ReadOnly = true;
            this.colCmpNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCmpNo.Width = 50;
            //
            // colCmpCode
            //
            this.colCmpCode.DataPropertyName = "ItemCode";
            this.colCmpCode.HeaderText = "លេខកូដ\r\nItem Code";
            this.colCmpCode.Name = "colCmpCode";
            this.colCmpCode.ReadOnly = true;
            this.colCmpCode.Width = 92;
            //
            // colCmpName
            //
            this.colCmpName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCmpName.DataPropertyName = "ItemName";
            this.colCmpName.HeaderText = "ឈ្មោះវត្ថុធាតុដើម\r\nItem Name";
            this.colCmpName.MinimumWidth = 150;
            this.colCmpName.Name = "colCmpName";
            this.colCmpName.ReadOnly = true;
            //
            // colCmpMaker
            //
            this.colCmpMaker.DataPropertyName = "Maker";
            this.colCmpMaker.HeaderText = "រោងចក្រ\r\nMaker";
            this.colCmpMaker.Name = "colCmpMaker";
            this.colCmpMaker.ReadOnly = true;
            this.colCmpMaker.Width = 110;
            //
            // colCmpType
            //
            this.colCmpType.DataPropertyName = "RMType";
            this.colCmpType.HeaderText = "ប្រភេទ\r\nRM Type";
            this.colCmpType.Name = "colCmpType";
            this.colCmpType.ReadOnly = true;
            this.colCmpType.Width = 115;
            //
            // colCmpInv
            //
            this.colCmpInv.DataPropertyName = "InventoryQty";
            this.colCmpInv.HeaderText = "ចំនួនរាប់ស្តុក\r\nInventory Qty";
            this.colCmpInv.Name = "colCmpInv";
            this.colCmpInv.ReadOnly = true;
            this.colCmpInv.Width = 120;
            //
            // colCmpObs
            //
            this.colCmpObs.DataPropertyName = "ObsQty";
            this.colCmpObs.HeaderText = "ស្តុក OBS\r\nOBS Qty";
            this.colCmpObs.Name = "colCmpObs";
            this.colCmpObs.ReadOnly = true;
            this.colCmpObs.Width = 120;
            //
            // colCmpGap
            //
            this.colCmpGap.DataPropertyName = "Gap";
            this.colCmpGap.HeaderText = "GAP\r\nInv vs OBS";
            this.colCmpGap.Name = "colCmpGap";
            this.colCmpGap.ReadOnly = true;
            this.colCmpGap.Width = 120;
            //
            // dgvLabel
            //
            this.dgvLabel.AllowUserToAddRows = false;
            this.dgvLabel.AllowUserToDeleteRows = false;
            this.dgvLabel.AllowUserToResizeRows = false;
            this.dgvLabel.AutoGenerateColumns = false;
            this.dgvLabel.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvLabel.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLblNo,
            this.colLblLabel,
            this.colLblCode,
            this.colLblName,
            this.colLblQty,
            this.colLblSummary,
            this.colLblStatus,
            this.colLblRegDate,
            this.colLblRegBy,
            this.colLblUpdDate,
            this.colLblUpdBy});
            this.dgvLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLabel.Location = new System.Drawing.Point(8, 8);
            this.dgvLabel.MultiSelect = false;
            this.dgvLabel.Name = "dgvLabel";
            this.dgvLabel.ReadOnly = true;
            this.dgvLabel.RowHeadersVisible = false;
            this.dgvLabel.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLabel.Size = new System.Drawing.Size(977, 246);
            this.dgvLabel.TabIndex = 1;
            this.dgvLabel.Visible = false;
            //
            // colLblNo
            //
            this.colLblNo.HeaderText = "ល.រ\r\nNo";
            this.colLblNo.Name = "colLblNo";
            this.colLblNo.ReadOnly = true;
            this.colLblNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colLblNo.Width = 40;
            //
            // colLblLabel
            //
            this.colLblLabel.DataPropertyName = "ID";
            this.colLblLabel.HeaderText = "លេខឡាប៊ែល\r\nLabel No.";
            this.colLblLabel.Name = "colLblLabel";
            this.colLblLabel.ReadOnly = true;
            this.colLblLabel.Width = 88;
            //
            // colLblCode
            //
            this.colLblCode.DataPropertyName = "Code";
            this.colLblCode.HeaderText = "លេខកូដ\r\nItem Code";
            this.colLblCode.Name = "colLblCode";
            this.colLblCode.ReadOnly = true;
            this.colLblCode.Width = 88;
            //
            // colLblName
            //
            this.colLblName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colLblName.DataPropertyName = "Name";
            this.colLblName.HeaderText = "ឈ្មោះវត្ថុធាតុដើម\r\nItem Name";
            this.colLblName.MinimumWidth = 110;
            this.colLblName.Name = "colLblName";
            this.colLblName.ReadOnly = true;
            //
            // colLblQty
            //
            this.colLblQty.DataPropertyName = "Qty";
            this.colLblQty.HeaderText = "ចំនួនរាប់ស្តុក\r\nInv. Qty";
            this.colLblQty.Name = "colLblQty";
            this.colLblQty.ReadOnly = true;
            this.colLblQty.Width = 92;
            //
            // colLblSummary
            //
            this.colLblSummary.DataPropertyName = "Summary";
            this.colLblSummary.HeaderText = "សម្រាយចំនួន\r\nSummary";
            this.colLblSummary.Name = "colLblSummary";
            this.colLblSummary.ReadOnly = true;
            this.colLblSummary.Width = 88;
            //
            // colLblStatus
            //
            this.colLblStatus.DataPropertyName = "Status";
            this.colLblStatus.HeaderText = "ស្ថានភាព\r\nStatus";
            this.colLblStatus.Name = "colLblStatus";
            this.colLblStatus.ReadOnly = true;
            this.colLblStatus.Width = 68;
            //
            // colLblRegDate
            //
            this.colLblRegDate.DataPropertyName = "RegDate";
            this.colLblRegDate.HeaderText = "ថ្ងៃបញ្ចូល\r\nReg. Date";
            this.colLblRegDate.Name = "colLblRegDate";
            this.colLblRegDate.ReadOnly = true;
            this.colLblRegDate.Width = 100;
            //
            // colLblRegBy
            //
            this.colLblRegBy.DataPropertyName = "RegBy";
            this.colLblRegBy.HeaderText = "បញ្ចូលដោយ\r\nReg. By";
            this.colLblRegBy.Name = "colLblRegBy";
            this.colLblRegBy.ReadOnly = true;
            this.colLblRegBy.Width = 88;
            //
            // colLblUpdDate
            //
            this.colLblUpdDate.DataPropertyName = "UpdateDate";
            this.colLblUpdDate.HeaderText = "ថ្ងៃអាប់ដេត\r\nUpd. Date";
            this.colLblUpdDate.Name = "colLblUpdDate";
            this.colLblUpdDate.ReadOnly = true;
            this.colLblUpdDate.Width = 100;
            //
            // colLblUpdBy
            //
            this.colLblUpdBy.DataPropertyName = "UpdateBy";
            this.colLblUpdBy.HeaderText = "អាប់ដេតដោយ\r\nUpd. By";
            this.colLblUpdBy.Name = "colLblUpdBy";
            this.colLblUpdBy.ReadOnly = true;
            this.colLblUpdBy.Width = 96;
            //
            // lblEmpty
            //
            this.lblEmpty.BackColor = System.Drawing.Color.Transparent;
            this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblEmpty.Location = new System.Drawing.Point(296, 120);
            this.lblEmpty.Name = "lblEmpty";
            this.lblEmpty.Size = new System.Drawing.Size(400, 50);
            this.lblEmpty.TabIndex = 2;
            this.lblEmpty.Text = "Nothing to show.";
            this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmpty.UseMnemonic = false;
            this.lblEmpty.Visible = false;
            //
            // MCNMInventoryReportForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 251, 246);
            this.ClientSize = new System.Drawing.Size(1025, 520);
            this.Controls.Add(this.pnlBackground);
            this.KeyPreview = true;
            this.Name = "MCNMInventoryReportForm";
            this.Text = "របាយការណ៍រាប់ស្តុក (MCNM)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlBackground.ResumeLayout(false);
            this.pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLabel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCompare)).EndInit();
            this.pnlTabs.ResumeLayout(false);
            this.tlpTiles.ResumeLayout(false);
            this.pnlTileTotal.ResumeLayout(false);
            this.pnlTileMatching.ResumeLayout(false);
            this.pnlTileOver.ResumeLayout(false);
            this.pnlTileMinus.ResumeLayout(false);
            this.pnlSearch.ResumeLayout(false);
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
        private Guna.UI2.WinForms.Guna2GradientButton btnCalculate;
        private Guna.UI2.WinForms.Guna2GradientButton btnPrint;
        private Guna.UI2.WinForms.Guna2GradientButton btnExport;
        private Guna.UI2.WinForms.Guna2Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchKh;
        private System.Windows.Forms.Label lblSearchEn;
        private System.Windows.Forms.Label lblCodeKh;
        private System.Windows.Forms.Label lblCodeEn;
        private Guna.UI2.WinForms.Guna2TextBox txtItemCode;
        private System.Windows.Forms.Label lblNameKh;
        private System.Windows.Forms.Label lblNameEn;
        private Guna.UI2.WinForms.Guna2TextBox txtItemName;
        private System.Windows.Forms.Label lblTypeKh;
        private System.Windows.Forms.Label lblTypeEn;
        private Guna.UI2.WinForms.Guna2ComboBox cboRMType;
        private System.Windows.Forms.Panel pnlGapSearch;
        private System.Windows.Forms.TableLayoutPanel tlpTiles;
        private MachineDeptApp.OtherClass.SafeGradientPanel pnlTileTotal;
        private System.Windows.Forms.Label lblTotalTitle;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblTotalRate;
        private MachineDeptApp.OtherClass.SafeGradientPanel pnlTileMatching;
        private System.Windows.Forms.Label lblMatchingTitle;
        private System.Windows.Forms.Label lblMatchingValue;
        private System.Windows.Forms.Label lblMatchingRate;
        private MachineDeptApp.OtherClass.SafeGradientPanel pnlTileOver;
        private System.Windows.Forms.Label lblOverTitle;
        private System.Windows.Forms.Label lblOverValue;
        private System.Windows.Forms.Label lblOverRate;
        private MachineDeptApp.OtherClass.SafeGradientPanel pnlTileMinus;
        private System.Windows.Forms.Label lblMinusTitle;
        private System.Windows.Forms.Label lblMinusValue;
        private System.Windows.Forms.Label lblMinusRate;
        private System.Windows.Forms.Panel pnlGapTiles;
        private System.Windows.Forms.Panel pnlTabs;
        private Guna.UI2.WinForms.Guna2Button btnTabCompare;
        private Guna.UI2.WinForms.Guna2Button btnTabLabel;
        private System.Windows.Forms.Label lblTabHint;
        private Guna.UI2.WinForms.Guna2Panel pnlGridCard;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCompare;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpMaker;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpInv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpObs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCmpGap;
        private Guna.UI2.WinForms.Guna2DataGridView dgvLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblSummary;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblRegDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblRegBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblUpdDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLblUpdBy;
        private System.Windows.Forms.Label lblEmpty;
    }
}
