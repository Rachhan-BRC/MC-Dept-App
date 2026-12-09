namespace MachineDeptApp.Inventory.MCNM
{
    partial class MCNMInventoryScanEditForm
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
            this.tlpBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlEditCard = new Guna.UI2.WinForms.Guna2Panel();
            this.chkPrint = new Guna.UI2.WinForms.Guna2CheckBox();
            this.nudCopies = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblCopies = new System.Windows.Forms.Label();
            this.btnSave = new Guna.UI2.WinForms.Guna2GradientButton();
            this.btnDelete = new Guna.UI2.WinForms.Guna2GradientButton();
            this.pnlTotal = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTotalUnit = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.txtRemark = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtSummary = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSummaryCaption = new System.Windows.Forms.Label();
            this.lblLookup = new System.Windows.Forms.Label();
            this.lblLabel = new System.Windows.Forms.Label();
            this.tlpInfo = new System.Windows.Forms.TableLayoutPanel();
            this.txtCode = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlInfoName = new Guna.UI2.WinForms.Guna2Panel();
            this.lblInfoNameValue = new System.Windows.Forms.Label();
            this.lblInfoNameCaption = new System.Windows.Forms.Label();
            this.pnlInfoMaker = new Guna.UI2.WinForms.Guna2Panel();
            this.lblInfoMakerValue = new System.Windows.Forms.Label();
            this.lblInfoMakerCaption = new System.Windows.Forms.Label();
            this.pnlInfoType = new Guna.UI2.WinForms.Guna2Panel();
            this.lblInfoTypeValue = new System.Windows.Forms.Label();
            this.lblInfoTypeCaption = new System.Windows.Forms.Label();
            this.txtScan = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblScanCaption = new System.Windows.Forms.Label();
            this.pnlChangedCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lblChangedEmpty = new System.Windows.Forms.Label();
            this.dgvChanged = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colChgID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChgCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChgQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChgWhat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colChgBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlChangedBar = new System.Windows.Forms.Panel();
            this.pnlChangedCount = new Guna.UI2.WinForms.Guna2Panel();
            this.lblChangedCount = new System.Windows.Forms.Label();
            this.lblChanged = new System.Windows.Forms.Label();
            this.pnlGapTop = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlUser = new Guna.UI2.WinForms.Guna2Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlBadge = new MachineDeptApp.OtherClass.SafeGradientPanel();
            this.picBadge = new System.Windows.Forms.PictureBox();
            this.pnlBackground.SuspendLayout();
            this.tlpBody.SuspendLayout();
            this.pnlEditCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCopies)).BeginInit();
            this.pnlTotal.SuspendLayout();
            this.tlpInfo.SuspendLayout();
            this.pnlInfoName.SuspendLayout();
            this.pnlInfoMaker.SuspendLayout();
            this.pnlInfoType.SuspendLayout();
            this.pnlChangedCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChanged)).BeginInit();
            this.pnlChangedBar.SuspendLayout();
            this.pnlChangedCount.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlUser.SuspendLayout();
            this.pnlBadge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBadge)).BeginInit();
            this.SuspendLayout();
            //
            // pnlBackground
            //
            this.pnlBackground.Controls.Add(this.tlpBody);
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
            // tlpBody
            //
            this.tlpBody.BackColor = System.Drawing.Color.Transparent;
            this.tlpBody.ColumnCount = 2;
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpBody.Controls.Add(this.pnlEditCard, 0, 0);
            this.tlpBody.Controls.Add(this.pnlChangedCard, 1, 0);
            this.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpBody.Location = new System.Drawing.Point(20, 80);
            this.tlpBody.Name = "tlpBody";
            this.tlpBody.RowCount = 1;
            this.tlpBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBody.Size = new System.Drawing.Size(985, 426);
            this.tlpBody.TabIndex = 2;
            //
            // pnlEditCard
            //
            this.pnlEditCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlEditCard.BorderColor = System.Drawing.Color.FromArgb(205, 234, 217);
            this.pnlEditCard.BorderRadius = 18;
            this.pnlEditCard.BorderThickness = 1;
            this.pnlEditCard.Controls.Add(this.lblCopies);
            this.pnlEditCard.Controls.Add(this.nudCopies);
            this.pnlEditCard.Controls.Add(this.chkPrint);
            this.pnlEditCard.Controls.Add(this.btnDelete);
            this.pnlEditCard.Controls.Add(this.btnSave);
            this.pnlEditCard.Controls.Add(this.pnlTotal);
            this.pnlEditCard.Controls.Add(this.txtRemark);
            this.pnlEditCard.Controls.Add(this.txtSummary);
            this.pnlEditCard.Controls.Add(this.lblSummaryCaption);
            this.pnlEditCard.Controls.Add(this.lblLookup);
            this.pnlEditCard.Controls.Add(this.lblLabel);
            this.pnlEditCard.Controls.Add(this.tlpInfo);
            this.pnlEditCard.Controls.Add(this.txtScan);
            this.pnlEditCard.Controls.Add(this.lblScanCaption);
            this.pnlEditCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEditCard.FillColor = System.Drawing.Color.White;
            this.pnlEditCard.Location = new System.Drawing.Point(0, 0);
            this.pnlEditCard.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlEditCard.Name = "pnlEditCard";
            this.pnlEditCard.Size = new System.Drawing.Size(545, 426);
            this.pnlEditCard.TabIndex = 0;
            this.pnlEditCard.UseTransparentBackground = true;
            //
            // lblScanCaption
            //
            this.lblScanCaption.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScanCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblScanCaption.Font = new System.Drawing.Font("Khmer OS Battambang", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblScanCaption.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblScanCaption.Location = new System.Drawing.Point(18, 10);
            this.lblScanCaption.Name = "lblScanCaption";
            this.lblScanCaption.Size = new System.Drawing.Size(509, 26);
            this.lblScanCaption.TabIndex = 0;
            this.lblScanCaption.Text = "ស្កេនបាកូដលើឡាប៊ែល  ·  Scan the label barcode";
            this.lblScanCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtScan
            //
            this.txtScan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScan.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.txtScan.BorderRadius = 10;
            this.txtScan.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtScan.DefaultText = "";
            this.txtScan.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.txtScan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.txtScan.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScan.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.txtScan.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.txtScan.Location = new System.Drawing.Point(18, 38);
            this.txtScan.Margin = new System.Windows.Forms.Padding(4);
            this.txtScan.MaxLength = 30;
            this.txtScan.Name = "txtScan";
            this.txtScan.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtScan.PlaceholderText = "Scan the barcode on the label";
            this.txtScan.SelectedText = "";
            this.txtScan.Size = new System.Drawing.Size(509, 46);
            this.txtScan.TabIndex = 1;
            this.txtScan.TextOffset = new System.Drawing.Point(4, 0);
            //
            // tlpInfo
            //
            this.tlpInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpInfo.BackColor = System.Drawing.Color.Transparent;
            this.tlpInfo.ColumnCount = 4;
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26F));
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18F));
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tlpInfo.Controls.Add(this.txtCode, 0, 0);
            this.tlpInfo.Controls.Add(this.pnlInfoName, 1, 0);
            this.tlpInfo.Controls.Add(this.pnlInfoMaker, 2, 0);
            this.tlpInfo.Controls.Add(this.pnlInfoType, 3, 0);
            this.tlpInfo.Location = new System.Drawing.Point(18, 116);
            this.tlpInfo.Name = "tlpInfo";
            this.tlpInfo.RowCount = 1;
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInfo.Size = new System.Drawing.Size(509, 60);
            this.tlpInfo.TabIndex = 2;
            //
            // txtCode
            //
            this.txtCode.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.txtCode.BorderRadius = 10;
            this.txtCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCode.DefaultText = "";
            this.txtCode.DisabledState.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtCode.DisabledState.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtCode.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtCode.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCode.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.txtCode.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCode.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.txtCode.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.txtCode.Location = new System.Drawing.Point(0, 0);
            this.txtCode.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.txtCode.MaxLength = 50;
            this.txtCode.Name = "txtCode";
            this.txtCode.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtCode.PlaceholderText = "Code";
            this.txtCode.SelectedText = "";
            this.txtCode.Size = new System.Drawing.Size(124, 60);
            this.txtCode.TabIndex = 0;
            this.txtCode.TextOffset = new System.Drawing.Point(2, 0);
            //
            // pnlInfoName
            //
            this.pnlInfoName.BackColor = System.Drawing.Color.Transparent;
            this.pnlInfoName.BorderRadius = 10;
            this.pnlInfoName.Controls.Add(this.lblInfoNameValue);
            this.pnlInfoName.Controls.Add(this.lblInfoNameCaption);
            this.pnlInfoName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfoName.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlInfoName.Location = new System.Drawing.Point(101, 0);
            this.pnlInfoName.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlInfoName.Name = "pnlInfoName";
            this.pnlInfoName.Size = new System.Drawing.Size(175, 60);
            this.pnlInfoName.TabIndex = 1;
            this.pnlInfoName.UseTransparentBackground = true;
            //
            // lblInfoNameCaption
            //
            this.lblInfoNameCaption.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoNameCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoNameCaption.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoNameCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblInfoNameCaption.Location = new System.Drawing.Point(10, 4);
            this.lblInfoNameCaption.Name = "lblInfoNameCaption";
            this.lblInfoNameCaption.Size = new System.Drawing.Size(158, 23);
            this.lblInfoNameCaption.TabIndex = 0;
            this.lblInfoNameCaption.Text = "ឈ្មោះ";
            //
            // lblInfoNameValue
            //
            this.lblInfoNameValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoNameValue.AutoEllipsis = true;
            this.lblInfoNameValue.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoNameValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoNameValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblInfoNameValue.Location = new System.Drawing.Point(10, 29);
            this.lblInfoNameValue.Name = "lblInfoNameValue";
            this.lblInfoNameValue.Size = new System.Drawing.Size(158, 24);
            this.lblInfoNameValue.TabIndex = 1;
            this.lblInfoNameValue.Text = "-";
            //
            // pnlInfoMaker
            //
            this.pnlInfoMaker.BackColor = System.Drawing.Color.Transparent;
            this.pnlInfoMaker.BorderRadius = 10;
            this.pnlInfoMaker.Controls.Add(this.lblInfoMakerValue);
            this.pnlInfoMaker.Controls.Add(this.lblInfoMakerCaption);
            this.pnlInfoMaker.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfoMaker.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlInfoMaker.Location = new System.Drawing.Point(284, 0);
            this.pnlInfoMaker.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlInfoMaker.Name = "pnlInfoMaker";
            this.pnlInfoMaker.Size = new System.Drawing.Size(103, 60);
            this.pnlInfoMaker.TabIndex = 2;
            this.pnlInfoMaker.UseTransparentBackground = true;
            //
            // lblInfoMakerCaption
            //
            this.lblInfoMakerCaption.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoMakerCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoMakerCaption.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoMakerCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblInfoMakerCaption.Location = new System.Drawing.Point(10, 4);
            this.lblInfoMakerCaption.Name = "lblInfoMakerCaption";
            this.lblInfoMakerCaption.Size = new System.Drawing.Size(86, 23);
            this.lblInfoMakerCaption.TabIndex = 0;
            this.lblInfoMakerCaption.Text = "អ្នកផលិត";
            //
            // lblInfoMakerValue
            //
            this.lblInfoMakerValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoMakerValue.AutoEllipsis = true;
            this.lblInfoMakerValue.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoMakerValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoMakerValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblInfoMakerValue.Location = new System.Drawing.Point(10, 29);
            this.lblInfoMakerValue.Name = "lblInfoMakerValue";
            this.lblInfoMakerValue.Size = new System.Drawing.Size(86, 24);
            this.lblInfoMakerValue.TabIndex = 1;
            this.lblInfoMakerValue.Text = "-";
            //
            // pnlInfoType
            //
            this.pnlInfoType.BackColor = System.Drawing.Color.Transparent;
            this.pnlInfoType.BorderRadius = 10;
            this.pnlInfoType.Controls.Add(this.lblInfoTypeValue);
            this.pnlInfoType.Controls.Add(this.lblInfoTypeCaption);
            this.pnlInfoType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfoType.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlInfoType.Location = new System.Drawing.Point(395, 0);
            this.pnlInfoType.Margin = new System.Windows.Forms.Padding(0);
            this.pnlInfoType.Name = "pnlInfoType";
            this.pnlInfoType.Size = new System.Drawing.Size(114, 60);
            this.pnlInfoType.TabIndex = 3;
            this.pnlInfoType.UseTransparentBackground = true;
            //
            // lblInfoTypeCaption
            //
            this.lblInfoTypeCaption.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoTypeCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoTypeCaption.Font = new System.Drawing.Font("Khmer OS Battambang", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoTypeCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblInfoTypeCaption.Location = new System.Drawing.Point(10, 4);
            this.lblInfoTypeCaption.Name = "lblInfoTypeCaption";
            this.lblInfoTypeCaption.Size = new System.Drawing.Size(97, 23);
            this.lblInfoTypeCaption.TabIndex = 0;
            this.lblInfoTypeCaption.Text = "ប្រភេទ";
            //
            // lblInfoTypeValue
            //
            this.lblInfoTypeValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblInfoTypeValue.AutoEllipsis = true;
            this.lblInfoTypeValue.BackColor = System.Drawing.Color.Transparent;
            this.lblInfoTypeValue.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInfoTypeValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblInfoTypeValue.Location = new System.Drawing.Point(10, 29);
            this.lblInfoTypeValue.Name = "lblInfoTypeValue";
            this.lblInfoTypeValue.Size = new System.Drawing.Size(97, 24);
            this.lblInfoTypeValue.TabIndex = 1;
            this.lblInfoTypeValue.Text = "-";
            //
            // lblLabel
            //
            this.lblLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLabel.AutoEllipsis = true;
            this.lblLabel.BackColor = System.Drawing.Color.Transparent;
            this.lblLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLabel.Location = new System.Drawing.Point(18, 87);
            this.lblLabel.Name = "lblLabel";
            this.lblLabel.Size = new System.Drawing.Size(509, 24);
            this.lblLabel.TabIndex = 11;
            this.lblLabel.Text = "No label scanned yet.";
            this.lblLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLookup
            //
            this.lblLookup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblLookup.AutoEllipsis = true;
            this.lblLookup.BackColor = System.Drawing.Color.Transparent;
            this.lblLookup.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLookup.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblLookup.Location = new System.Drawing.Point(18, 179);
            this.lblLookup.Name = "lblLookup";
            this.lblLookup.Size = new System.Drawing.Size(509, 22);
            this.lblLookup.TabIndex = 3;
            this.lblLookup.Text = "Scan a label first.";
            this.lblLookup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSummaryCaption
            //
            this.lblSummaryCaption.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSummaryCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblSummaryCaption.Font = new System.Drawing.Font("Khmer OS Battambang", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryCaption.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblSummaryCaption.Location = new System.Drawing.Point(18, 203);
            this.lblSummaryCaption.Name = "lblSummaryCaption";
            this.lblSummaryCaption.Size = new System.Drawing.Size(509, 26);
            this.lblSummaryCaption.TabIndex = 4;
            this.lblSummaryCaption.Text = "សម្រាយចំនួន  ·  Count breakdown";
            this.lblSummaryCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtSummary
            //
            this.txtSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSummary.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.txtSummary.BorderRadius = 10;
            this.txtSummary.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSummary.DefaultText = "";
            this.txtSummary.DisabledState.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtSummary.DisabledState.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtSummary.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtSummary.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtSummary.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.txtSummary.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.txtSummary.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSummary.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtSummary.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.txtSummary.Location = new System.Drawing.Point(18, 231);
            this.txtSummary.Margin = new System.Windows.Forms.Padding(4);
            this.txtSummary.MaxLength = 500;
            this.txtSummary.Name = "txtSummary";
            this.txtSummary.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtSummary.PlaceholderText = "e.g. 4804+25000  or  12*500+36";
            this.txtSummary.SelectedText = "";
            this.txtSummary.Size = new System.Drawing.Size(509, 44);
            this.txtSummary.TabIndex = 5;
            this.txtSummary.TextOffset = new System.Drawing.Point(4, 0);
            //
            // txtRemark
            //
            this.txtRemark.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRemark.BorderColor = System.Drawing.Color.FromArgb(203, 219, 243);
            this.txtRemark.BorderRadius = 10;
            this.txtRemark.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRemark.DefaultText = "";
            this.txtRemark.DisabledState.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.txtRemark.DisabledState.FillColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.txtRemark.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtRemark.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtRemark.FillColor = System.Drawing.Color.FromArgb(245, 249, 255);
            this.txtRemark.FocusedState.BorderColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.txtRemark.Font = new System.Drawing.Font("Khmer OS Battambang", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRemark.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtRemark.HoverState.BorderColor = System.Drawing.Color.FromArgb(147, 197, 253);
            this.txtRemark.Location = new System.Drawing.Point(18, 283);
            this.txtRemark.Margin = new System.Windows.Forms.Padding(4);
            this.txtRemark.MaxLength = 500;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.PlaceholderForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.txtRemark.PlaceholderText = "កំណត់សម្គាល់ (Remark, optional)";
            this.txtRemark.SelectedText = "";
            this.txtRemark.Size = new System.Drawing.Size(509, 36);
            this.txtRemark.TabIndex = 6;
            this.txtRemark.TextOffset = new System.Drawing.Point(4, 0);
            //
            // pnlTotal
            //
            this.pnlTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTotal.BackColor = System.Drawing.Color.Transparent;
            this.pnlTotal.BorderColor = System.Drawing.Color.FromArgb(187, 247, 208);
            this.pnlTotal.BorderRadius = 12;
            this.pnlTotal.BorderThickness = 1;
            this.pnlTotal.Controls.Add(this.lblTotalUnit);
            this.pnlTotal.Controls.Add(this.lblTotalValue);
            this.pnlTotal.Controls.Add(this.lblTotalCaption);
            this.pnlTotal.FillColor = System.Drawing.Color.FromArgb(240, 253, 244);
            this.pnlTotal.Location = new System.Drawing.Point(18, 330);
            this.pnlTotal.Name = "pnlTotal";
            this.pnlTotal.Size = new System.Drawing.Size(236, 80);
            this.pnlTotal.TabIndex = 7;
            this.pnlTotal.UseTransparentBackground = true;
            //
            // lblTotalCaption
            //
            this.lblTotalCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCaption.Font = new System.Drawing.Font("Khmer OS Battambang", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblTotalCaption.Location = new System.Drawing.Point(14, 4);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(200, 24);
            this.lblTotalCaption.TabIndex = 0;
            this.lblTotalCaption.Text = "ចំនួនសរុប  ·  Total";
            //
            // lblTotalValue
            //
            this.lblTotalValue.AutoSize = true;
            this.lblTotalValue.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTotalValue.Location = new System.Drawing.Point(10, 30);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(34, 41);
            this.lblTotalValue.TabIndex = 1;
            this.lblTotalValue.Text = "0";
            //
            // lblTotalUnit
            //
            this.lblTotalUnit.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalUnit.AutoEllipsis = true;
            this.lblTotalUnit.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalUnit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalUnit.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalUnit.Location = new System.Drawing.Point(48, 44);
            this.lblTotalUnit.Name = "lblTotalUnit";
            this.lblTotalUnit.Size = new System.Drawing.Size(180, 22);
            this.lblTotalUnit.TabIndex = 2;
            this.lblTotalUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnSave
            //
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Animated = true;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BorderRadius = 22;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnSave.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.btnSave.FillColor2 = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSave.Font = new System.Drawing.Font("Khmer OS Battambang", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnSave.HoverState.FillColor2 = System.Drawing.Color.FromArgb(29, 78, 216);
            this.btnSave.Location = new System.Drawing.Point(374, 330);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(153, 46);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "រក្សាទុក (F2)";
            this.btnSave.UseTransparentBackground = true;
            //
            // btnDelete
            //
            this.btnDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDelete.Animated = true;
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BorderRadius = 22;
            this.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnDelete.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.btnDelete.FillColor2 = System.Drawing.Color.FromArgb(254, 202, 202);
            this.btnDelete.Font = new System.Drawing.Font("Khmer OS Battambang", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDelete.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this.btnDelete.HoverState.FillColor = System.Drawing.Color.FromArgb(254, 202, 202);
            this.btnDelete.HoverState.FillColor2 = System.Drawing.Color.FromArgb(252, 165, 165);
            this.btnDelete.Location = new System.Drawing.Point(262, 330);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(104, 46);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "លុប";
            this.btnDelete.UseTransparentBackground = true;
            //
            // chkPrint
            //
            this.chkPrint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkPrint.BackColor = System.Drawing.Color.Transparent;
            this.chkPrint.Checked = true;
            this.chkPrint.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPrint.CheckedState.BorderColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.chkPrint.CheckedState.BorderRadius = 4;
            this.chkPrint.CheckedState.BorderThickness = 0;
            this.chkPrint.CheckedState.FillColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.chkPrint.Font = new System.Drawing.Font("Khmer OS Battambang", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPrint.ForeColor = System.Drawing.Color.FromArgb(91, 33, 182);
            this.chkPrint.Location = new System.Drawing.Point(266, 382);
            this.chkPrint.Name = "chkPrint";
            this.chkPrint.Size = new System.Drawing.Size(122, 26);
            this.chkPrint.TabIndex = 10;
            this.chkPrint.Text = "ព្រីនឡាប៊ែលថ្មី";
            this.chkPrint.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.chkPrint.UncheckedState.BorderRadius = 4;
            this.chkPrint.UncheckedState.BorderThickness = 1;
            this.chkPrint.UncheckedState.FillColor = System.Drawing.Color.White;
            this.chkPrint.UseVisualStyleBackColor = false;
            //
            // nudCopies
            //
            this.nudCopies.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudCopies.BackColor = System.Drawing.Color.Transparent;
            this.nudCopies.BorderColor = System.Drawing.Color.FromArgb(196, 181, 253);
            this.nudCopies.BorderRadius = 8;
            this.nudCopies.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nudCopies.FillColor = System.Drawing.Color.White;
            this.nudCopies.FocusedState.BorderColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.nudCopies.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudCopies.ForeColor = System.Drawing.Color.FromArgb(91, 33, 182);
            this.nudCopies.Location = new System.Drawing.Point(394, 380);
            this.nudCopies.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudCopies.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCopies.Name = "nudCopies";
            this.nudCopies.Size = new System.Drawing.Size(54, 30);
            this.nudCopies.TabIndex = 20;
            this.nudCopies.UpDownButtonFillColor = System.Drawing.Color.FromArgb(237, 233, 254);
            this.nudCopies.UpDownButtonForeColor = System.Drawing.Color.FromArgb(91, 33, 182);
            this.nudCopies.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            //
            // lblCopies
            //
            this.lblCopies.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCopies.BackColor = System.Drawing.Color.Transparent;
            this.lblCopies.Font = new System.Drawing.Font("Khmer OS Battambang", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCopies.ForeColor = System.Drawing.Color.FromArgb(91, 33, 182);
            this.lblCopies.Location = new System.Drawing.Point(452, 382);
            this.lblCopies.Name = "lblCopies";
            this.lblCopies.Size = new System.Drawing.Size(75, 26);
            this.lblCopies.TabIndex = 21;
            this.lblCopies.Text = "ច្បាប់";
            this.lblCopies.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlChangedCard
            //
            this.pnlChangedCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlChangedCard.BorderColor = System.Drawing.Color.FromArgb(205, 234, 217);
            this.pnlChangedCard.BorderRadius = 18;
            this.pnlChangedCard.BorderThickness = 1;
            this.pnlChangedCard.Controls.Add(this.lblChangedEmpty);
            this.pnlChangedCard.Controls.Add(this.dgvChanged);
            this.pnlChangedCard.Controls.Add(this.pnlChangedBar);
            this.pnlChangedCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChangedCard.FillColor = System.Drawing.Color.White;
            this.pnlChangedCard.Location = new System.Drawing.Point(557, 0);
            this.pnlChangedCard.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlChangedCard.Name = "pnlChangedCard";
            this.pnlChangedCard.Padding = new System.Windows.Forms.Padding(14, 8, 14, 14);
            this.pnlChangedCard.Size = new System.Drawing.Size(428, 426);
            this.pnlChangedCard.TabIndex = 1;
            this.pnlChangedCard.UseTransparentBackground = true;
            //
            // pnlChangedBar
            //
            this.pnlChangedBar.BackColor = System.Drawing.Color.Transparent;
            this.pnlChangedBar.Controls.Add(this.pnlChangedCount);
            this.pnlChangedBar.Controls.Add(this.lblChanged);
            this.pnlChangedBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChangedBar.Location = new System.Drawing.Point(14, 8);
            this.pnlChangedBar.Name = "pnlChangedBar";
            this.pnlChangedBar.Size = new System.Drawing.Size(400, 42);
            this.pnlChangedBar.TabIndex = 0;
            //
            // lblChanged
            //
            this.lblChanged.BackColor = System.Drawing.Color.Transparent;
            this.lblChanged.Font = new System.Drawing.Font("Khmer OS Battambang", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChanged.ForeColor = System.Drawing.Color.FromArgb(23, 37, 84);
            this.lblChanged.Location = new System.Drawing.Point(0, 6);
            this.lblChanged.Name = "lblChanged";
            this.lblChanged.Size = new System.Drawing.Size(290, 28);
            this.lblChanged.TabIndex = 0;
            this.lblChanged.Text = "កែប្រែ/លុបថ្ងៃនេះ  ·  Changed today";
            this.lblChanged.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlChangedCount
            //
            this.pnlChangedCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlChangedCount.BackColor = System.Drawing.Color.Transparent;
            this.pnlChangedCount.BorderRadius = 13;
            this.pnlChangedCount.Controls.Add(this.lblChangedCount);
            this.pnlChangedCount.FillColor = System.Drawing.Color.FromArgb(219, 234, 254);
            this.pnlChangedCount.Location = new System.Drawing.Point(296, 8);
            this.pnlChangedCount.Name = "pnlChangedCount";
            this.pnlChangedCount.Size = new System.Drawing.Size(104, 26);
            this.pnlChangedCount.TabIndex = 1;
            this.pnlChangedCount.UseTransparentBackground = true;
            //
            // lblChangedCount
            //
            this.lblChangedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblChangedCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChangedCount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChangedCount.ForeColor = System.Drawing.Color.FromArgb(30, 64, 175);
            this.lblChangedCount.Location = new System.Drawing.Point(0, 0);
            this.lblChangedCount.Name = "lblChangedCount";
            this.lblChangedCount.Size = new System.Drawing.Size(104, 26);
            this.lblChangedCount.TabIndex = 0;
            this.lblChangedCount.Text = "0 labels";
            this.lblChangedCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // dgvChanged
            //
            this.dgvChanged.AllowUserToAddRows = false;
            this.dgvChanged.AllowUserToDeleteRows = false;
            this.dgvChanged.AllowUserToResizeRows = false;
            this.dgvChanged.AutoGenerateColumns = false;
            this.dgvChanged.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.dgvChanged.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colChgID,
            this.colChgCode,
            this.colChgQty,
            this.colChgWhat,
            this.colChgBy});
            this.dgvChanged.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChanged.Location = new System.Drawing.Point(14, 50);
            this.dgvChanged.MultiSelect = false;
            this.dgvChanged.Name = "dgvChanged";
            this.dgvChanged.ReadOnly = true;
            this.dgvChanged.RowHeadersVisible = false;
            this.dgvChanged.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChanged.Size = new System.Drawing.Size(400, 362);
            this.dgvChanged.TabIndex = 1;
            this.dgvChanged.TabStop = false;
            //
            // colChgID
            //
            this.colChgID.DataPropertyName = "ID";
            this.colChgID.HeaderText = "Label";
            this.colChgID.Name = "colChgID";
            this.colChgID.ReadOnly = true;
            this.colChgID.Width = 62;
            //
            // colChgCode
            //
            this.colChgCode.DataPropertyName = "Code";
            this.colChgCode.HeaderText = "Code";
            this.colChgCode.Name = "colChgCode";
            this.colChgCode.ReadOnly = true;
            this.colChgCode.Width = 70;
            //
            // colChgQty
            //
            this.colChgQty.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colChgQty.DataPropertyName = "Qty";
            this.colChgQty.HeaderText = "Qty";
            this.colChgQty.MinimumWidth = 80;
            this.colChgQty.Name = "colChgQty";
            this.colChgQty.ReadOnly = true;
            //
            // colChgWhat
            //
            this.colChgWhat.DataPropertyName = "Status";
            this.colChgWhat.HeaderText = "Change";
            this.colChgWhat.Name = "colChgWhat";
            this.colChgWhat.ReadOnly = true;
            this.colChgWhat.Width = 84;
            //
            // colChgBy
            //
            this.colChgBy.DataPropertyName = "UpdateBy";
            this.colChgBy.HeaderText = "By";
            this.colChgBy.Name = "colChgBy";
            this.colChgBy.ReadOnly = true;
            this.colChgBy.Width = 72;
            //
            // lblChangedEmpty
            //
            this.lblChangedEmpty.BackColor = System.Drawing.Color.White;
            this.lblChangedEmpty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChangedEmpty.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblChangedEmpty.Location = new System.Drawing.Point(60, 150);
            this.lblChangedEmpty.Name = "lblChangedEmpty";
            this.lblChangedEmpty.Size = new System.Drawing.Size(300, 48);
            this.lblChangedEmpty.TabIndex = 2;
            this.lblChangedEmpty.Text = "No label changed or deleted today.\r\nThe labels you change show here.";
            this.lblChangedEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.pnlUser);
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
            this.pnlBadge.FillColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this.pnlBadge.FillColor2 = System.Drawing.Color.FromArgb(217, 119, 6);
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
            this.lblTitle.Size = new System.Drawing.Size(500, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "កែប្រែ/លុបរាប់ស្តុក MCNM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSubtitle
            //
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubtitle.Location = new System.Drawing.Point(58, 36);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(640, 22);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Scan the label, change the count, then Enter or F2 to save  ·  or Delete  ·  Esc clears";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlUser
            //
            this.pnlUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlUser.BackColor = System.Drawing.Color.Transparent;
            this.pnlUser.BorderColor = System.Drawing.Color.FromArgb(187, 247, 208);
            this.pnlUser.BorderRadius = 16;
            this.pnlUser.BorderThickness = 1;
            this.pnlUser.Controls.Add(this.lblUser);
            this.pnlUser.FillColor = System.Drawing.Color.White;
            this.pnlUser.Location = new System.Drawing.Point(765, 13);
            this.pnlUser.Name = "pnlUser";
            this.pnlUser.Size = new System.Drawing.Size(220, 32);
            this.pnlUser.TabIndex = 3;
            this.pnlUser.UseTransparentBackground = true;
            //
            // lblUser
            //
            this.lblUser.AutoEllipsis = true;
            this.lblUser.BackColor = System.Drawing.Color.Transparent;
            this.lblUser.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblUser.Location = new System.Drawing.Point(0, 0);
            this.lblUser.Name = "lblUser";
            this.lblUser.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblUser.Size = new System.Drawing.Size(220, 32);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "Changed by";
            this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // MCNMInventoryScanEditForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(244, 251, 246);
            this.ClientSize = new System.Drawing.Size(1025, 520);
            this.Controls.Add(this.pnlBackground);
            this.KeyPreview = true;
            this.Name = "MCNMInventoryScanEditForm";
            this.Text = "កែប្រែ/លុបរាប់ស្តុក (MCNM)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlBackground.ResumeLayout(false);
            this.tlpBody.ResumeLayout(false);
            this.pnlEditCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudCopies)).EndInit();
            this.pnlTotal.ResumeLayout(false);
            this.pnlTotal.PerformLayout();
            this.tlpInfo.ResumeLayout(false);
            this.pnlInfoName.ResumeLayout(false);
            this.pnlInfoMaker.ResumeLayout(false);
            this.pnlInfoType.ResumeLayout(false);
            this.pnlChangedCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChanged)).EndInit();
            this.pnlChangedBar.ResumeLayout(false);
            this.pnlChangedCount.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlUser.ResumeLayout(false);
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
        private Guna.UI2.WinForms.Guna2Panel pnlUser;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Panel pnlGapTop;
        private System.Windows.Forms.TableLayoutPanel tlpBody;
        private Guna.UI2.WinForms.Guna2Panel pnlEditCard;
        private System.Windows.Forms.Label lblScanCaption;
        private Guna.UI2.WinForms.Guna2TextBox txtScan;
        private System.Windows.Forms.TableLayoutPanel tlpInfo;
        private Guna.UI2.WinForms.Guna2TextBox txtCode;
        private Guna.UI2.WinForms.Guna2Panel pnlInfoName;
        private System.Windows.Forms.Label lblInfoNameCaption;
        private System.Windows.Forms.Label lblInfoNameValue;
        private Guna.UI2.WinForms.Guna2Panel pnlInfoMaker;
        private System.Windows.Forms.Label lblInfoMakerCaption;
        private System.Windows.Forms.Label lblInfoMakerValue;
        private Guna.UI2.WinForms.Guna2Panel pnlInfoType;
        private System.Windows.Forms.Label lblInfoTypeCaption;
        private System.Windows.Forms.Label lblInfoTypeValue;
        private System.Windows.Forms.Label lblLookup;
        private System.Windows.Forms.Label lblLabel;
        private System.Windows.Forms.Label lblSummaryCaption;
        private Guna.UI2.WinForms.Guna2TextBox txtSummary;
        private Guna.UI2.WinForms.Guna2TextBox txtRemark;
        private Guna.UI2.WinForms.Guna2Panel pnlTotal;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label lblTotalUnit;
        private Guna.UI2.WinForms.Guna2GradientButton btnSave;
        private Guna.UI2.WinForms.Guna2GradientButton btnDelete;
        private Guna.UI2.WinForms.Guna2CheckBox chkPrint;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudCopies;
        private System.Windows.Forms.Label lblCopies;
        private Guna.UI2.WinForms.Guna2Panel pnlChangedCard;
        private System.Windows.Forms.Panel pnlChangedBar;
        private System.Windows.Forms.Label lblChanged;
        private Guna.UI2.WinForms.Guna2Panel pnlChangedCount;
        private System.Windows.Forms.Label lblChangedCount;
        private Guna.UI2.WinForms.Guna2DataGridView dgvChanged;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChgID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChgCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChgQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChgWhat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChgBy;
        private System.Windows.Forms.Label lblChangedEmpty;
    }
}
