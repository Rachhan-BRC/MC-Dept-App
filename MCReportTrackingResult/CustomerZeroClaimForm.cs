using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp.MCReportTrackingResult
{

    public partial class CustomerZeroClaimForm : Form
    {
        SQLConnect cnn = new SQLConnect();
        const string MsgTitle = "System Alert";
        //date range of the last search, printed on the exported sheet
        string SearchPeriod = "";
        ToolTip Tips = new ToolTip();

        public CustomerZeroClaimForm()
        {
            InitializeComponent();
            cnn.Connection();
            StyleGrid();
            this.Load += CustomerZeroClaimForm_Load;
            btnAdd.Click += (s, e) => {
                var dlg = new AddCustomerZeroClaim(dgvCustomerZeroClaim);
                dlg.ShowDialog(this);
                Btnserch_Click(null, null);
            };
            btnEdit.Click += (s, e) =>
            {
                if (dgvCustomerZeroClaim.CurrentCell == null) return;
                new EditCustomerZeroClaim(dgvCustomerZeroClaim).ShowDialog(this);
                //reload so the grid, chart and export use the saved values (the edit form writes text like "5Days" into the grid)
                Btnserch_Click(null, null);
            };
            btnserch.Click += Btnserch_Click;
            btnExport.Click += BtnExport_Click;
            btnDelete.Click += (s, e) =>
            {
                if (dgvCustomerZeroClaim.CurrentCell == null) return;
                int rowIndex = dgvCustomerZeroClaim.CurrentCell.RowIndex;
                string SysNo = dgvCustomerZeroClaim.Rows[rowIndex].Cells["SysNo"].Value.ToString();
                if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        cnn.con.Open();
                        SqlCommand cmd = new SqlCommand("Delete from tbCustomerZeroClaim where SysNo = @SysNo", cnn.con);
                        cmd.Parameters.AddWithValue("@SysNo", SysNo);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Record deleted successfully.");
                        Btnserch_Click(null, null); // Refresh the data grid view
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting record: " + ex.Message);
                    }
                    finally
                    {
                        cnn.con.Close();
                    }
                }
            };
            dtpStart.ValueChanged += DtpStart_ValueChanged;
            dtpEnd.ValueChanged += DtpStart_ValueChanged;
        }

        private void DtpStart_ValueChanged(object sender, EventArgs e)
        {
            cbStartDate.Checked = true;
        }

        private void Btnserch_Click(object sender, EventArgs e)
        {
            string qeury = "'";
            if (cbStartDate.Checked)
            {
                qeury = "Where StartDate between '" + dtpStart.Value.ToString("yyyy-MM-dd") + "' and '" + dtpEnd.Value.ToString("yyyy-MM-dd") + "' ";
                SearchPeriod = "Start date: " + dtpStart.Value.ToString("dd-MMM-yyyy") + " to " + dtpEnd.Value.ToString("dd-MMM-yyyy");
            }
            else
            {
                qeury = " Where StartDate >= '" + DateTime.Now.Year + "' ";
                SearchPeriod = "Start date: from 01-Jan-" + DateTime.Now.Year;
            }
            SqlDataAdapter sda = new SqlDataAdapter("Select * from tbCustomerZeroClaim " + qeury, cnn.con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dgvCustomerZeroClaim.Rows.Clear();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dgvCustomerZeroClaim.Rows.Add();
                dgvCustomerZeroClaim.Rows[i].Cells[0].Value = dt.Rows[i]["SysNo"].ToString();
                dgvCustomerZeroClaim.Rows[i].Cells[1].Value = dt.Rows[i]["Cycle"].ToString();
                dgvCustomerZeroClaim.Rows[i].Cells[2].Value = dt.Rows[i]["Category"].ToString();
                dgvCustomerZeroClaim.Rows[i].Cells[3].Value = dt.Rows[i]["StartDate"];
                dgvCustomerZeroClaim.Rows[i].Cells[4].Value = dt.Rows[i]["EndDate"];
                if (dt.Rows[i]["EndDate"] != null && dt.Rows[i]["EndDate"] != DBNull.Value)
                {
                    DateTime startDate = Convert.ToDateTime(dt.Rows[i]["StartDate"]);
                    DateTime endDate = Convert.ToDateTime(dt.Rows[i]["EndDate"]);
                    int days = (endDate - startDate).Days;
                    dgvCustomerZeroClaim.Rows[i].Cells[5].Value = days;
                }
                else
                {
                    DateTime startDate = Convert.ToDateTime(dt.Rows[i]["StartDate"]);
                    int days = (DateTime.Now - startDate).Days;
                    dgvCustomerZeroClaim.Rows[i].Cells[5].Value = days;
                }
                dgvCustomerZeroClaim.Rows[i].Cells[6].Value = dt.Rows[i]["Status"];
            }

            dgvCustomerZeroClaim.ClearSelection();
            int count = dgvCustomerZeroClaim.Rows.Count;
            lbStatus.Text = "Total: " + count + (count == 1 ? " cycle" : " cycles");
            //always redraw, so an empty result also clears the old bars
            DesignChart();
        }

        private void CustomerZeroClaimForm_Load(object sender, EventArgs e)
        {
            Btnserch_Click(null, null);
        }

        private void DesignChart()
        {

            int max = 0;
            foreach (DataGridViewRow row in dgvCustomerZeroClaim.Rows)
            {
                if (row.Cells["colAchieveDay"].Value != null && row.Cells["colAchieveDay"].Value != DBNull.Value)
                {
                    int value = Convert.ToInt32(row.Cells["colAchieveDay"].Value);
                    if (value > max)
                        max = value;
                }
            }
            var chart = chartCustomerZeroClaim;
            var area = chart.ChartAreas["ChartArea"];

            // Chart & plot area background
            chart.BackColor = Color.FromArgb(230, 255, 200);
            area.BackColor = Color.Yellow;

            // Title
            chart.Titles["Title1"].Text = " CUSTOMER ZERO CLAIM ";
            chart.Titles["Title1"].Font = new Font("Arial", 13F, FontStyle.Bold);
            chart.Titles["Title1"].ForeColor = Color.Green;

            // Y-axis
            area.AxisY.Minimum = 0;
            if( dgvCustomerZeroClaim.Rows.Count > 0)
            {
                area.AxisY.Maximum = max + 5;
            } else
            {
                area.AxisY.Maximum = 50;
            }
            double interval = 10;
            if (max > 100)
            {
                interval = 20;
            }
            //area.AxisY.Maximum = max + 5;
            area.AxisY.Interval = interval;
            area.AxisY.LabelStyle.ForeColor = Color.Red;
            area.AxisY.LabelStyle.Font = new Font("Arial", 9F);
            area.AxisY.LabelStyle.Format = "00 Day";
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(200, 200, 200);
            area.AxisY.MajorTickMark.Enabled = false;
            area.AxisY.LineColor = Color.FromArgb(200, 200, 200);

            // X-axis
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.LabelStyle.Font = new Font("Arial", 9F);
            area.AxisX.LineColor = Color.FromArgb(200, 200, 200);
            area.AxisX.Interval = 1;

            // Hide legend
            chart.Legends.Clear();

            // Series style
            var series = chart.Series["Zero Claim"];
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.Font = new Font("Arial", 9F, FontStyle.Bold);
            series["PointWidth"] = "0.5";
            series.Points.Clear();

            var points = new List<(int Value, string Label, string Cycle, Color Color)>
            { };
                for (int i = 0; i < dgvCustomerZeroClaim.Rows.Count; i++)
                {
                    var cellValue = dgvCustomerZeroClaim.Rows[i].Cells["colAchieveDay"].Value;
                    int value = 0;
                    if (cellValue != null && cellValue != DBNull.Value)
                    {
                        int.TryParse(cellValue.ToString(), out value);
                    }

                    var cycleCell = dgvCustomerZeroClaim.Rows[i].Cells["colCycle"].Value;
                    string cycle = cycleCell?.ToString() ?? $"Cycle{i + 1}";

                    string label = value > 0 ? $"{value} Day" : "";
                    Color color = value > 0 ? Color.FromArgb(0, 180, 100) : Color.Transparent;
                    points.Add((Value: value, Label: label, Cycle: cycle, Color: color));
                }


            foreach (var p in points)
            {
                var pt = series.Points.Add(p.Value);
                pt.AxisLabel = $"Zero Claim\n{p.Cycle}";
                pt.Color = p.Color;
                pt.Label = p.Label;
            }
        }

        #region Export to Excel

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvCustomerZeroClaim.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string filePath;
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel file (*.xlsx)|*.xlsx";
                saveDialog.FileName = "Customer_Zero_Claim_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
                if (saveDialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                filePath = saveDialog.FileName;
            }

            Cursor = Cursors.WaitCursor;
            string error = ExportToExcel(filePath);
            Cursor = Cursors.Default;
            if (error == "")
            {
                MessageBox.Show("Export successfully !", MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                try { Process.Start(filePath); } catch { }
            }
            else
            {
                MessageBox.Show("Something went wrong !\n(If the file is open in Excel, close it and export again.)\n" + error, MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Excel colour = R + G*256 + B*65536 (ColorTranslator.ToOle gives a system-colour code for SystemColors, so build it ourselves)
        private static int XlColor(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }

        private static string CellText(object value)
        {
            return value == null || value == DBNull.Value ? "" : value.ToString().Trim();
        }

        //Build an Excel sheet that looks like the form: title, the table (same colours as the grid), then the zero claim chart.
        //The chart is a real Excel chart linked to the Achieve Day cells, so editing a value in Excel also updates the chart.
        //Returns "" when OK, otherwise the error message.
        //The Excel work is done in WriteExcelFile; collecting after it has returned releases every
        //Range / Chart COM object, so EXCEL.EXE closes right away instead of staying open in the background.
        private string ExportToExcel(string filePath)
        {
            string error = WriteExcelFile(filePath);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            return error;
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        private string WriteExcelFile(string filePath)
        {
            DataGridViewColumn[] cols = { colCycle, colCategory, colStart, colEnd, colAchieveDay, colStatus };
            int colCount = cols.Length;
            int rowCount = dgvCustomerZeroClaim.Rows.Count;

            //sheet layout
            const int titleRow = 1;
            const int subTitleRow = 2;
            const int headerRow = 4;
            int firstDataRow = headerRow + 1;
            int lastDataRow = headerRow + rowCount;
            int chartTopRow = lastDataRow + 2;
            int chartBottomRow = chartTopRow + 17;
            //Excel column number of each grid column
            const int xlStart = 3, xlEnd = 4, xlDays = 5, xlStatus = 6;

            object[,] data = new object[rowCount + 1, colCount];
            for (int c = 0; c < colCount; c++)
            {
                data[0, c] = cols[c].HeaderText;
            }
            for (int r = 0; r < rowCount; r++)
            {
                DataGridViewRow row = dgvCustomerZeroClaim.Rows[r];
                data[r + 1, 0] = CellText(row.Cells[colCycle.Index].Value);
                data[r + 1, 1] = CellText(row.Cells[colCategory.Index].Value);
                object start = row.Cells[colStart.Index].Value;
                data[r + 1, 2] = start is DateTime ? (object)((DateTime)start).ToOADate() : CellText(start);
                object end = row.Cells[colEnd.Index].Value;
                if (end is DateTime)
                    data[r + 1, 3] = ((DateTime)end).ToOADate();
                else
                    data[r + 1, 3] = CellText(end) == "" ? "Ongoing" : CellText(end);
                int days;
                data[r + 1, 4] = int.TryParse(CellText(row.Cells[colAchieveDay.Index].Value), out days) ? (object)days : "";
                data[r + 1, 5] = CellText(row.Cells[colStatus.Index].Value);
            }

            Excel.Application app = null;
            Excel.Workbook wb = null;
            Excel.Worksheet ws = null;
            string error = "";
            try
            {
                app = new Excel.Application();
                app.Visible = false;
                app.DisplayAlerts = false;
                wb = app.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                ws = (Excel.Worksheet)wb.Worksheets[1];
                ws.Name = "Zero Claim";
                ws.Cells.Font.Name = "Segoe UI";
                ws.Cells.Font.Size = 10;

                //column widths first, the chart size is taken from them
                double[] widths = { 30, 20, 15, 15, 15, 14 };
                for (int c = 0; c < colCount; c++)
                {
                    ((Excel.Range)ws.Columns[c + 1]).ColumnWidth = widths[c];
                }

                //title
                Excel.Range title = ws.Range[ws.Cells[titleRow, 1], ws.Cells[titleRow, colCount]];
                title.Merge();
                title.Value2 = "Customer Zero Claim";
                title.Font.Size = 16;
                title.Font.Bold = true;
                title.Font.Color = XlColor(ClrGreenText);
                title.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                title.RowHeight = 32;

                Excel.Range subTitle = ws.Range[ws.Cells[subTitleRow, 1], ws.Cells[subTitleRow, colCount]];
                subTitle.Merge();
                subTitle.Value2 = SearchPeriod + "      Exported: " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm");
                subTitle.Font.Size = 9;
                subTitle.Font.Color = XlColor(Color.Gray);
                subTitle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                //table (same look as the grid)
                Excel.Range table = ws.Range[ws.Cells[headerRow, 1], ws.Cells[lastDataRow, colCount]];
                Excel.Range header = ws.Range[ws.Cells[headerRow, 1], ws.Cells[headerRow, colCount]];
                Excel.Range body = ws.Range[ws.Cells[firstDataRow, 1], ws.Cells[lastDataRow, colCount]];
                Excel.Range dayCells = ws.Range[ws.Cells[firstDataRow, xlDays], ws.Cells[lastDataRow, xlDays]];

                ws.Range[ws.Cells[firstDataRow, xlStart], ws.Cells[lastDataRow, xlEnd]].NumberFormat = "dd-mmm-yyyy";
                dayCells.NumberFormat = DaysFormat;
                table.Value2 = data;

                header.Interior.Color = XlColor(Color.LightCyan);
                header.Font.Bold = true;
                header.Font.Color = XlColor(Color.Black);
                header.RowHeight = 26;
                body.RowHeight = 22;
                //Cycle / Category left with a small indent, the rest centred (like the grid)
                Excel.Range textCols = ws.Range[ws.Cells[headerRow, 1], ws.Cells[lastDataRow, 2]];
                textCols.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                textCols.IndentLevel = 1;
                ws.Range[ws.Cells[headerRow, xlStart], ws.Cells[lastDataRow, xlStatus]].HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                for (int r = 1; r < rowCount; r += 2)
                {
                    //alternating rows like the grid
                    ws.Range[ws.Cells[firstDataRow + r, 1], ws.Cells[firstDataRow + r, colCount]].Interior.Color = XlColor(Color.Lavender);
                }
                dayCells.Font.Bold = true;
                dayCells.Font.Color = XlColor(ClrGreenText);
                for (int r = 0; r < rowCount; r++)
                {
                    int xlRow = firstDataRow + r;
                    if (data[r + 1, 3] is string && (string)data[r + 1, 3] == "Ongoing")
                    {
                        ((Excel.Range)ws.Cells[xlRow, xlEnd]).Font.Color = XlColor(ClrOngoing);
                    }
                    string status = (string)data[r + 1, 5];
                    if (status != "")
                    {
                        Color back, text;
                        StatusColors(status, out back, out text);
                        Excel.Range statusCell = (Excel.Range)ws.Cells[xlRow, xlStatus];
                        statusCell.Interior.Color = XlColor(back);
                        statusCell.Font.Color = XlColor(text);
                        statusCell.Font.Bold = true;
                    }
                }
                table.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                table.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                table.Borders.Color = XlColor(ClrGridLine);

                //chart (same as the chart on the form)
                Excel.Range chartPlace = ws.Range[ws.Cells[chartTopRow, 1], ws.Cells[chartBottomRow, colCount]];
                Excel.ChartObjects chartObjects = (Excel.ChartObjects)ws.ChartObjects(Type.Missing);
                Excel.ChartObject chartObject = chartObjects.Add((double)chartPlace.Left, (double)chartPlace.Top, (double)chartPlace.Width, (double)chartPlace.Height);
                Excel.Chart chart = chartObject.Chart;
                Excel.SeriesCollection seriesList = (Excel.SeriesCollection)chart.SeriesCollection(Type.Missing);
                while (seriesList.Count > 0)
                {
                    seriesList.Item(1).Delete();
                }

                Excel.Series zeroClaim = seriesList.NewSeries();
                zeroClaim.Name = "Achieve Day";
                zeroClaim.Values = dayCells;
                zeroClaim.XValues = ws.Range[ws.Cells[firstDataRow, 1], ws.Cells[lastDataRow, 1]];
                zeroClaim.ChartType = Excel.XlChartType.xlColumnClustered;
                zeroClaim.Format.Fill.ForeColor.RGB = XlColor(Color.FromArgb(0, 180, 100));
                zeroClaim.HasDataLabels = true;
                Excel.DataLabels labels = (Excel.DataLabels)zeroClaim.DataLabels(Type.Missing);
                labels.NumberFormat = DaysFormat;
                labels.Font.Color = XlColor(ClrGreenText);
                labels.Font.Bold = true;
                labels.Font.Size = 9;
                labels.Position = Excel.XlDataLabelPosition.xlLabelPositionOutsideEnd;
                ((Excel.ChartGroup)chart.ChartGroups(1)).GapWidth = 100;

                chart.HasTitle = true;
                chart.ChartTitle.Text = "CUSTOMER ZERO CLAIM";
                chart.ChartTitle.Font.Bold = true;
                chart.ChartTitle.Font.Size = 13;
                chart.ChartTitle.Font.Color = XlColor(Color.Green);
                chart.HasLegend = false;
                chart.ChartArea.Format.Fill.ForeColor.RGB = XlColor(Color.FromArgb(230, 255, 200));
                chart.PlotArea.Format.Fill.ForeColor.RGB = XlColor(Color.Yellow);

                Excel.Axis xAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlCategory, Excel.XlAxisGroup.xlPrimary);
                xAxis.HasMajorGridlines = false;
                xAxis.MajorTickMark = Excel.XlTickMark.xlTickMarkNone;
                Excel.Axis yAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlValue, Excel.XlAxisGroup.xlPrimary);
                yAxis.MinimumScale = 0;
                yAxis.HasMajorGridlines = true;
                yAxis.MajorGridlines.Format.Line.ForeColor.RGB = XlColor(Color.FromArgb(200, 200, 200));
                yAxis.MajorTickMark = Excel.XlTickMark.xlTickMarkNone;
                yAxis.TickLabels.NumberFormat = "00 \"Day\"";
                yAxis.TickLabels.Font.Color = XlColor(Color.Red);

                //print on one landscape page (needs a printer driver, so skip it if there is none)
                try
                {
                    ws.PageSetup.Orientation = Excel.XlPageOrientation.xlLandscape;
                    ws.PageSetup.Zoom = false;
                    ws.PageSetup.FitToPagesWide = 1;
                    ws.PageSetup.FitToPagesTall = 1;
                    ws.PageSetup.CenterHorizontally = true;
                    ws.PageSetup.PrintArea = "$A$" + titleRow + ":$F$" + chartBottomRow;     //column F = Status
                }
                catch { }
                try
                {
                    app.ActiveWindow.DisplayGridlines = false;
                }
                catch { }

                wb.SaveAs(filePath, Excel.XlFileFormat.xlOpenXMLWorkbook);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                //close Excel and release COM objects so EXCEL.EXE does not stay open in the background
                try { if (wb != null) wb.Close(false); } catch { }
                try { if (app != null) app.Quit(); } catch { }
                if (ws != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(ws);
                if (wb != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(wb);
                if (app != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(app);
            }
            return error;
        }

        #endregion

        #region Grid look

        //"1 day", "5 days" (Excel number format, also used for the chart labels)
        const string DaysFormat = "[=1]0 \"day\";0 \"days\"";
        static readonly Color ClrGreenText = Color.FromArgb(0, 130, 70);
        static readonly Color ClrOngoing = Color.FromArgb(37, 99, 235);
        static readonly Color ClrGridLine = Color.FromArgb(204, 210, 224);
        static readonly Color ClrEmptyTitle = Color.FromArgb(55, 65, 81);
        static readonly Color ClrEmptySub = Color.FromArgb(120, 126, 140);
        static readonly Font PillFont = new Font("Segoe UI Semibold", 9F);

        private void StyleGrid()
        {
            //smooth repaint (no flicker when scrolling / resizing)
            typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dgvCustomerZeroClaim, true, null);

            //set here, not only in the designer: the form's Khmer font (set last in InitializeComponent) overwrites the grid's header / cell font
            dgvCustomerZeroClaim.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvCustomerZeroClaim.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);

            foreach (DataGridViewColumn col in new DataGridViewColumn[] { colStart, colEnd, colAchieveDay, colStatus })
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            //no dotted focus box, "Ongoing" / "5 days" text, status pill, friendly message when empty
            dgvCustomerZeroClaim.RowPrePaint += (s, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;
            dgvCustomerZeroClaim.CellFormatting += DgvCustomerZeroClaim_CellFormatting;
            dgvCustomerZeroClaim.CellPainting += DgvCustomerZeroClaim_CellPainting;
            dgvCustomerZeroClaim.Paint += DgvCustomerZeroClaim_Paint;
            dgvCustomerZeroClaim.Resize += (s, e) => dgvCustomerZeroClaim.Invalidate();

            Tips.SetToolTip(btnserch, "Search");
            Tips.SetToolTip(btnEdit, "Edit");
            Tips.SetToolTip(btnAdd, "New");
            Tips.SetToolTip(btnDelete, "Delete");
            Tips.SetToolTip(btnExport, "Export to Excel");
        }

        private static void StatusColors(string status, out Color back, out Color text)
        {
            switch (status.Trim().ToLower())
            {
                case "fixed":
                    back = Color.FromArgb(220, 252, 231);
                    text = Color.FromArgb(21, 128, 61);
                    break;
                case "pending":
                case "padding":     //the Add form saves "Padding"
                    back = Color.FromArgb(254, 243, 199);
                    text = Color.FromArgb(180, 83, 9);
                    break;
                default:
                    back = Color.FromArgb(229, 231, 235);
                    text = Color.FromArgb(55, 65, 81);
                    break;
            }
        }

        private void DgvCustomerZeroClaim_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (e.ColumnIndex == colEnd.Index && CellText(e.Value) == "")
            {
                //no end date yet = cycle still running
                e.Value = "Ongoing";
                e.CellStyle.ForeColor = ClrOngoing;
                e.FormattingApplied = true;
            }
            else if (e.ColumnIndex == colAchieveDay.Index && e.Value is int)
            {
                int days = (int)e.Value;
                e.Value = days == 1 ? "1 day" : days.ToString("N0") + " days";
                e.FormattingApplied = true;
            }
        }

        private void DgvCustomerZeroClaim_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            //Status as a coloured pill: green = Fixed, amber = Pending
            if (e.RowIndex < 0 || e.ColumnIndex != colStatus.Index)
                return;
            e.PaintBackground(e.ClipBounds, true);
            string status = CellText(e.Value);
            if (status != "")
            {
                Color back, text;
                StatusColors(status, out back, out text);
                Size textSize = TextRenderer.MeasureText(status, PillFont);
                int h = Math.Min(24, e.CellBounds.Height - 8);
                int w = Math.Min(textSize.Width + 18, e.CellBounds.Width - 8);
                Rectangle pill = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - w) / 2, e.CellBounds.Y + (e.CellBounds.Height - h) / 2, w, h);
                SmoothingMode oldMode = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = RoundRect(pill, h / 2f))
                using (SolidBrush brush = new SolidBrush(back))
                {
                    e.Graphics.FillPath(brush, path);
                }
                e.Graphics.SmoothingMode = oldMode;
                TextRenderer.DrawText(e.Graphics, status, PillFont, pill, text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            e.Handled = true;
        }

        private void DgvCustomerZeroClaim_Paint(object sender, PaintEventArgs e)
        {
            if (dgvCustomerZeroClaim.Rows.Count > 0)
                return;
            Rectangle area = new Rectangle(0, dgvCustomerZeroClaim.ColumnHeadersHeight, dgvCustomerZeroClaim.Width, Math.Max(0, dgvCustomerZeroClaim.Height - dgvCustomerZeroClaim.ColumnHeadersHeight));
            if (area.Height < 50)
                return;
            int mid = area.Y + area.Height / 2;
            using (Font title = new Font("Segoe UI Semibold", 10.5F))
            using (Font sub = new Font("Segoe UI", 9F))
            {
                TextRenderer.DrawText(e.Graphics, "No zero claim cycles to show", title, new Rectangle(0, mid - 24, area.Width, 22), ClrEmptyTitle,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(e.Graphics, "Change the start date or click New to add one", sub, new Rectangle(0, mid, area.Width, 20), ClrEmptySub,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private static GraphicsPath RoundRect(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            GraphicsPath path = new GraphicsPath();
            if (d <= 0)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        #endregion
    }
}
