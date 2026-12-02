using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp.MCReportTrackingResult
{
    public partial class MonthlyCustomerClaimFrom : Form
    {
        SQLConnect cnn = new SQLConnect();
        const string MsgTitle = "System Alert";
        //month range of the last search, printed on the exported sheet
        string SearchPeriod = "";
        ToolTip Tips = new ToolTip();

        public MonthlyCustomerClaimFrom()
        {
            InitializeComponent();
            cnn.Connection();
            StyleGrid();
            this.Load += MonthlyCustomerClaimFrom_Load;
            btnserch.Click += Btnserch_Click;
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnExport.Click += BtnExport_Click;
            dgvMonthlyCustomerClaim.CellDoubleClick += DgvMonthlyCustomerClaim_CellDoubleClick;
        }



        // Call this after updating your DataGridView data
        private void UpdateCustomerClaimChart()
        {
            chartMonthlyCustomerClaim.Series.Clear();
            chartMonthlyCustomerClaim.ChartAreas[0].BackColor = Color.FromArgb(204, 255, 255); // Light blue
            chartMonthlyCustomerClaim.BackColor = Color.FromArgb(255, 255, 204); // Light yellow
            chartMonthlyCustomerClaim.Titles.Clear();
            chartMonthlyCustomerClaim.Titles.Add("Monthly Customer Claim");
            chartMonthlyCustomerClaim.Titles[0].Font = new Font("Segoe UI", 16, FontStyle.Regular);
            chartMonthlyCustomerClaim.Titles[0].ForeColor = Color.DeepSkyBlue;
            chartMonthlyCustomerClaim.Legends[0].Docking = Docking.Bottom;

            // Prepare X axis labels (months)
            var monthCols = dgvMonthlyCustomerClaim.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Name.StartsWith("col_") && c.Name != "colTotal")
                .ToList();

            // Get PLAN and ACTUAL values
            double[] plan = new double[monthCols.Count];
            double[] actual = new double[monthCols.Count];
            for (int i = 0; i < monthCols.Count; i++)
            {
                plan[i] = 0;
                actual[i] = 0;
                if (dgvMonthlyCustomerClaim.Rows.Count > 0 && double.TryParse(dgvMonthlyCustomerClaim.Rows[0].Cells[monthCols[i].Name].Value?.ToString(), out double p))
                    plan[i] = p;
                if (dgvMonthlyCustomerClaim.Rows.Count > 1 && double.TryParse(dgvMonthlyCustomerClaim.Rows[1].Cells[monthCols[i].Name].Value?.ToString(), out double a))
                    actual[i] = a;
            }

            // ACTUAL: Red column/bar
            var seriesActual = new Series("Customer Claim ACTUAL")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.Red,
                BorderWidth = 2,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.Brown,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            // PLAN: Green line with diamond markers
            var seriesPlan = new Series("Customer Claim PLAN")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Green,
                BorderWidth = 2,
                MarkerStyle = MarkerStyle.Diamond,
                MarkerSize = 10,
                MarkerColor = Color.Orange,
                IsValueShownAsLabel = true,
                LabelForeColor = Color.Brown,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            for (int i = 0; i < monthCols.Count; i++)
            {
                string xLabel = (i + 1).ToString();
                seriesActual.Points.AddXY(xLabel, actual[i]);
                seriesPlan.Points.AddXY(xLabel, plan[i]);
                // Optionally, set custom label text
                seriesActual.Points[i].Label = actual[i].ToString("0");
                seriesPlan.Points[i].Label = plan[i].ToString("0");
            }

            chartMonthlyCustomerClaim.Series.Add(seriesActual);
            chartMonthlyCustomerClaim.Series.Add(seriesPlan);

            // Axis and grid styling
            var area = chartMonthlyCustomerClaim.ChartAreas[0];
            area.AxisX.MajorGrid.LineColor = Color.White;
            area.AxisY.MajorGrid.LineColor = Color.White;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            area.AxisX.Interval = 1;
            area.AxisY.Minimum = -0.2;
            area.AxisY.Maximum = Math.Max(plan.Concat(actual).Max(), 2);

            // Remove border
            area.BorderWidth = 0;
            area.BorderColor = Color.Transparent;
        }

        private void MonthlyCustomerClaimFrom_Load(object sender, EventArgs e)
        {
            Btnserch_Click(null, null);
            
        }

        private void CalculateTotals()
        {
            // Find all month columns (skip colNo, colCategory, colType, colTotal)
            var monthCols = dgvMonthlyCustomerClaim.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Name.StartsWith("col_") && c.Name != "colTotal")
                .ToList();

            foreach (DataGridViewRow row in dgvMonthlyCustomerClaim.Rows)
            {
                double sum = 0;
                foreach (var col in monthCols)
                {
                    var val = row.Cells[col.Name].Value;
                    if (val != null && double.TryParse(val.ToString(), out double d))
                        sum += d;
                }
                row.Cells["colTotal"].Value = sum == 0 ? "" : sum.ToString("0.##");
                row.Cells["colTotal"].Style.BackColor = ClrTotalBack;
            }
            //Plan / Actual / Gap tags (same colours are used in the Excel export)
            for (int r = 0; r < dgvMonthlyCustomerClaim.Rows.Count; r++)
            {
                DataGridViewCell typeCell = dgvMonthlyCustomerClaim.Rows[r].Cells["colType"];
                Color back, text;
                TypeColors(typeCell.Value?.ToString() ?? "", out back, out text);
                typeCell.Style.BackColor = back;
                typeCell.Style.ForeColor = text;
            }
            //Gap: red when Actual is over Plan, green when it is within Plan
            for (int i = 3; i < dgvMonthlyCustomerClaim.ColumnCount - 1; i++)
            {
                var gapCell = dgvMonthlyCustomerClaim.Rows[2].Cells[i];
                if ( gapCell.Value != null && double.TryParse(gapCell.Value.ToString(), out double d))
                {
                    gapCell.Style.Font = GapFont;
                    if (d < 0)
                    {
                        gapCell.Style.BackColor = ClrBadBack;
                        gapCell.Style.ForeColor = ClrBadText;
                    }
                    else
                    {
                        gapCell.Style.ForeColor = ClrGoodText;
                    }
                }
            }
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var cell1 = dgvMonthlyCustomerClaim.CurrentCell;
            if (cell1 == null) return;
            int rowIndex = cell1.RowIndex;
            int colIndex = cell1.ColumnIndex;
            if (rowIndex < 0 || colIndex < 0) return;
            string colName = dgvMonthlyCustomerClaim.Columns[colIndex].Name;
            if (!colName.StartsWith("col_") || colName == "colTotal")
            {
                MessageBox.Show("Please select a month column cell (not No, Category, QC or Total).",
                    "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var cell = dgvMonthlyCustomerClaim.Rows[rowIndex].Cells[colName];
            if (cell.Value == null || cell.Value.ToString() == "")
            {
                MessageBox.Show("This cell is empty. Please select a cell with data to edit.",
                    "Cell Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string type = dgvMonthlyCustomerClaim.Rows[rowIndex].Cells["colType"].Value?.ToString() ?? "";
            if (type == "" || type == "Gap")
            {
                MessageBox.Show("Cannot edit a Gap row. Please select a Plan or Actual cell.",
                    "Invalid Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string category = "";
            if (rowIndex <= 2)
                category = dgvMonthlyCustomerClaim.Rows[0].Cells["colCategory"].Value?.ToString() ?? "";
            else if (rowIndex >= 3)
                category = dgvMonthlyCustomerClaim.Rows[3].Cells["colCategory"].Value?.ToString() ?? "";
            if (category == "") return;
            string mmyyyy = colName.Replace("col_", "");
            if (!DateTime.TryParseExact(mmyyyy, "MMyyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime monthYear)) return;
            if (MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    cnn.con.Open();
                    SqlCommand cmd = new SqlCommand("Delete from tbCustomerClaim Where Category = @Category And Type = @Type And MonthYear = @MonthYear", cnn.con);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@Type", type);
                    cmd.Parameters.AddWithValue("@MonthYear", new DateTime(monthYear.Year, monthYear.Month, 1));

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
        }


        private void BtnEdit_Click(object sender, EventArgs e)
        {
            var cell = dgvMonthlyCustomerClaim.CurrentCell;
            if (cell == null)
            {
                MessageBox.Show("Please select a cell first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpendUpdateFrom(cell.RowIndex, cell.ColumnIndex);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var cell = dgvMonthlyCustomerClaim.CurrentCell;
            if (cell == null)
            {
                MessageBox.Show("Please select a cell first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            OpenInsertForm(cell.RowIndex, cell.ColumnIndex);
        }

        private void DgvMonthlyCustomerClaim_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            OpenInsertForm(e.RowIndex, e.ColumnIndex);
        }


        private void OpendUpdateFrom(int rowIndex, int colIndex)
        {
            if (rowIndex < 0 || colIndex < 0) return;
            string colName = dgvMonthlyCustomerClaim.Columns[colIndex].Name;
            if (!colName.StartsWith("col_") || colName == "colTotal")
            {
                MessageBox.Show("Please select a month column cell (not No, Category, QC or Total).",
                    "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var cell = dgvMonthlyCustomerClaim.Rows[rowIndex].Cells[colName];
            if (cell.Value == null || cell.Value.ToString() == "")
            {
                MessageBox.Show("This cell is empty. Please select a cell with data to edit.",
                    "Cell Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string type = dgvMonthlyCustomerClaim.Rows[rowIndex].Cells["colType"].Value?.ToString() ?? "";
            if (type == "" || type == "Gap")
            {
                MessageBox.Show("Cannot edit a Gap row. Please select a Plan or Actual cell.",
                    "Invalid Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string category = "";
            if (rowIndex <= 2)
                category = dgvMonthlyCustomerClaim.Rows[0].Cells["colCategory"].Value?.ToString() ?? "";
            else if (rowIndex >= 3)
                category = dgvMonthlyCustomerClaim.Rows[3].Cells["colCategory"].Value?.ToString() ?? "";
            if (category == "") return;
            string mmyyyy = colName.Replace("col_", "");
            if (!DateTime.TryParseExact(mmyyyy, "MMyyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime monthYear)) return;
            using (var form = new EditCustomerClaim(category, type, monthYear))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    Btnserch_Click(null, null);
            }
        }

        private void OpenInsertForm(int rowIndex, int colIndex)
        {
            if (rowIndex < 0 || colIndex < 0) return;

            string colName = dgvMonthlyCustomerClaim.Columns[colIndex].Name;

            if (!colName.StartsWith("col_") || colName == "colTotal")
            {
                MessageBox.Show("Please select a month column cell (not No, Category, QC or Total).",
                    "Invalid Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cell = dgvMonthlyCustomerClaim.Rows[rowIndex].Cells[colName];
            if (cell.Value != null && cell.Value.ToString() != "")
            {
                MessageBox.Show("This cell already has data. Please select an empty cell.",
                    "Cell Not Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string type = dgvMonthlyCustomerClaim.Rows[rowIndex].Cells["colType"].Value?.ToString() ?? "";
            if (type == "" || type == "Gap")
            {
                MessageBox.Show("Cannot insert into a Gap row. Please select a Plan or Actual cell.",
                    "Invalid Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string category = "";
            if (rowIndex <= 2)
                category = dgvMonthlyCustomerClaim.Rows[0].Cells["colCategory"].Value?.ToString() ?? "";

            if (category == "") return;

            string mmyyyy = colName.Replace("col_", "");
            if (!DateTime.TryParseExact(mmyyyy, "MMyyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime monthYear)) return;

            using (var form = new AddCustomerClaimForm(category, type, monthYear))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    Btnserch_Click(null, null);
            }
        }




        private void Btnserch_Click(object sender, EventArgs e)
        {
            string queryCondition = "";
            if (cbStartDate.Checked)
            {
                if (dtpStart.Value > dtpEnd.Value)
                {
                    MessageBox.Show("Start date must be before or equal to end date.", "Invalid Range",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                BuildGrid(dtpStart.Value, dtpEnd.Value);
                queryCondition = $" And MonthYear >= '{dtpStart.Value:yyyy-MM-01}' AND MonthYear <= '{dtpEnd.Value:yyyy-MM-dd}'";
                SearchPeriod = "Month: " + dtpStart.Value.ToString("MMM yyyy") + " to " + dtpEnd.Value.ToString("MMM yyyy");
            }
            else
            {
                BuildGrid(new DateTime(DateTime.Now.Year, 1, 1), new DateTime(DateTime.Now.Year, 12, 1));
                SearchPeriod = "Year: " + DateTime.Now.Year;
            }

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(" Select * From tbCustomerClaim Where Status = 1 " + queryCondition, cnn.con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string monthYear = Convert.ToDateTime(dt.Rows[i]["MonthYear"]).ToString("MMyyyy");
                        string colName = "col_" + monthYear;
                        if (dgvMonthlyCustomerClaim.Columns.Contains(colName))
                        {
                            for (int j = 0; dgvMonthlyCustomerClaim.Rows.Count > j; j++)
                            {
                                if (j < 3 && dt.Rows[i]["Category"].ToString() == dgvMonthlyCustomerClaim.Rows[0].Cells["colCategory"].Value.ToString() && dt.Rows[i]["Type"].ToString() == dgvMonthlyCustomerClaim.Rows[j].Cells["colType"].Value.ToString())
                                {
                                    dgvMonthlyCustomerClaim.Rows[j].Cells[colName].Value = dt.Rows[i]["Qty"];
                                }

                            }
                        }
                    }
                }
            }
            catch
            {

            }
            CalculateGap();
            CalculateTotals();
            UpdateCustomerClaimChart();
            dgvMonthlyCustomerClaim.ClearSelection();
            FitGridHeight();
        }
        private void CalculateGap()
        {
            foreach (DataGridViewColumn col in dgvMonthlyCustomerClaim.Columns)
            {
                if (!col.Name.StartsWith("col_") || col.Name == "colTotal") continue;

                // Crimping PPM: rows 0=Plan, 1=Actual, 2=Gap
                object planVal = dgvMonthlyCustomerClaim.Rows[0].Cells[col.Name].Value;
                object actualVal = dgvMonthlyCustomerClaim.Rows[1].Cells[col.Name].Value;
                if (planVal != null && planVal.ToString() != "" &&
                    actualVal != null && actualVal.ToString() != "")
                {
                    if (decimal.TryParse(planVal.ToString(), out decimal p1) &&
                        decimal.TryParse(actualVal.ToString(), out decimal a1))
                        dgvMonthlyCustomerClaim.Rows[2].Cells[col.Name].Value = p1 - a1;
                }
            }
        }
        private void BuildGrid(DateTime start, DateTime end)
        {
            // Remove all dynamic month/total columns (keep colNo, colCategory, colQC)
            for (int i = dgvMonthlyCustomerClaim.Columns.Count - 1; i >= 0; i--)
            {
                string name = dgvMonthlyCustomerClaim.Columns[i].Name;
                if (name != "colNo" && name != "colCategory" && name != "colType")
                    dgvMonthlyCustomerClaim.Columns.RemoveAt(i);
            }

            // Add month columns
            DateTime current = new DateTime(start.Year, start.Month, 1);
            DateTime endMonth = new DateTime(end.Year, end.Month, 1);

            while (current <= endMonth)
            {
                string header = current.ToString("MMM yy").ToUpper();
                string colName = "col_" + current.ToString("MMyyyy");
                var col = new DataGridViewTextBoxColumn
                {
                    Name = colName,
                    HeaderText = header,
                    Width = 80,
                    FillWeight = 70,
                    MinimumWidth = 68,
                    SortMode = DataGridViewColumnSortMode.NotSortable,
                    ReadOnly = true
                };
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvMonthlyCustomerClaim.Columns.Add(col);
                current = current.AddMonths(1);
            }

            // Add TOTAL column
            var colTotal = new DataGridViewTextBoxColumn
            {
                Name = "colTotal",
                HeaderText = "TOTAL",
                Width = 80,
                FillWeight = 80,
                MinimumWidth = 70,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                ReadOnly = true
            };
            colTotal.DefaultCellStyle.Font = TotalFont;
            colTotal.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMonthlyCustomerClaim.Columns.Add(colTotal);

            // Rebuild rows
            dgvMonthlyCustomerClaim.Rows.Clear();
            for (int i = 0; i < 3; i++)
                dgvMonthlyCustomerClaim.Rows.Add();

            dgvMonthlyCustomerClaim.Rows[0].Cells["colNo"].Value = "1";
            dgvMonthlyCustomerClaim.Rows[0].Cells["colCategory"].Value = "Customer Claim";
            dgvMonthlyCustomerClaim.Rows[0].Cells[2].Value = "Plan";
            dgvMonthlyCustomerClaim.Rows[1].Cells[2].Value = "Actual";
            dgvMonthlyCustomerClaim.Rows[2].Cells[2].Value = "Gap";

        }

        #region Export to Excel

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvMonthlyCustomerClaim.Rows.Count == 0 || !dgvMonthlyCustomerClaim.Columns.Contains("colTotal"))
            {
                MessageBox.Show("No data to export.", MsgTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string filePath;
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel file (*.xlsx)|*.xlsx";
                saveDialog.FileName = "Monthly_Customer_Claim_" + DateTime.Now.ToString("yyyyMMdd") + ".xlsx";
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

        //1 -> A, 27 -> AA
        private static string XlColumnName(int col)
        {
            string name = "";
            while (col > 0)
            {
                int m = (col - 1) % 26;
                name = (char)('A' + m) + name;
                col = (col - 1) / 26;
            }
            return name;
        }

        private static string CellText(object value)
        {
            return value == null || value == DBNull.Value ? "" : value.ToString().Trim();
        }

        //Build an Excel sheet that looks like the form: title, the Plan / Actual / Gap table (same colours as the grid),
        //then the chart (Actual = red columns, Plan = green line). The chart is a real Excel chart linked to the table cells.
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
            List<DataGridViewColumn> cols = dgvMonthlyCustomerClaim.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .OrderBy(c => c.DisplayIndex)
                .ToList();
            int colCount = cols.Count;                     //No., Category, Type, months..., TOTAL
            int rowCount = dgvMonthlyCustomerClaim.Rows.Count;  //Plan, Actual, Gap
            const int firstMonthCol = 4;
            int lastMonthCol = colCount - 1;
            int xlType = 3;

            //sheet layout
            const int titleRow = 1;
            const int subTitleRow = 2;
            const int headerRow = 4;
            int firstDataRow = headerRow + 1;
            int lastDataRow = headerRow + rowCount;
            int chartTopRow = lastDataRow + 2;
            int chartBottomRow = chartTopRow + 21;
            int chartLastCol = Math.Max(colCount, 15);

            object[,] data = new object[rowCount + 1, colCount];
            double maxQty = 0;      //highest Plan / Actual value, for the chart scale
            for (int c = 0; c < colCount; c++)
            {
                data[0, c] = cols[c].HeaderText;
            }
            for (int r = 0; r < rowCount; r++)
            {
                for (int c = 0; c < colCount; c++)
                {
                    string text = CellText(dgvMonthlyCustomerClaim.Rows[r].Cells[cols[c].Index].Value);
                    double num;
                    if ((c == 0 || c >= firstMonthCol - 1) && double.TryParse(text, out num))
                    {
                        data[r + 1, c] = num;
                        if (r < 2 && c >= firstMonthCol - 1 && c <= lastMonthCol - 1)
                            maxQty = Math.Max(maxQty, num);
                    }
                    else
                        data[r + 1, c] = text;
                }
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
                ws.Name = "Customer Claim";
                ws.Cells.Font.Name = "Segoe UI";
                ws.Cells.Font.Size = 10;

                //column widths first, the chart size is taken from them
                ((Excel.Range)ws.Columns[1]).ColumnWidth = 7;
                ((Excel.Range)ws.Columns[2]).ColumnWidth = 20;
                ((Excel.Range)ws.Columns[3]).ColumnWidth = 10;
                ws.Range[ws.Cells[1, firstMonthCol], ws.Cells[1, chartLastCol]].EntireColumn.ColumnWidth = 9.5;
                ((Excel.Range)ws.Columns[colCount]).ColumnWidth = 10;

                //title
                Excel.Range title = ws.Range[ws.Cells[titleRow, 1], ws.Cells[titleRow, colCount]];
                title.Merge();
                title.Value2 = "Monthly Customer Claim";
                title.Font.Size = 16;
                title.Font.Bold = true;
                title.Font.Color = XlColor(Color.RoyalBlue);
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
                //keep "JAN 26" as text, otherwise Excel turns it into the date 26-Jan
                header.NumberFormat = "@";
                table.Value2 = data;

                table.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                table.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                Excel.Range categoryCol = ws.Range[ws.Cells[headerRow, 2], ws.Cells[lastDataRow, 2]];
                categoryCol.HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                categoryCol.IndentLevel = 1;

                header.Interior.Color = XlColor(Color.LightCyan);
                header.Font.Bold = true;
                header.Font.Color = XlColor(Color.Black);
                header.RowHeight = 26;
                body.RowHeight = 24;

                if (rowCount > 1)
                {
                    //alternating row like the grid (Actual)
                    ws.Range[ws.Cells[firstDataRow + 1, xlType], ws.Cells[firstDataRow + 1, colCount]].Interior.Color = XlColor(Color.Lavender);
                }
                for (int r = 0; r < rowCount; r++)
                {
                    int xlRow = firstDataRow + r;
                    //Plan / Actual / Gap tag
                    Color back, text;
                    TypeColors(CellText(data[r + 1, xlType - 1]), out back, out text);
                    Excel.Range typeCell = (Excel.Range)ws.Cells[xlRow, xlType];
                    typeCell.Interior.Color = XlColor(back);
                    typeCell.Font.Color = XlColor(text);
                    typeCell.Font.Bold = true;
                    //TOTAL
                    Excel.Range totalCell = (Excel.Range)ws.Cells[xlRow, colCount];
                    totalCell.Interior.Color = XlColor(ClrTotalBack);
                    totalCell.Font.Bold = true;
                }
                if (rowCount > 2)
                {
                    //Gap: red when Actual is over Plan, green when it is within Plan
                    int gapRow = firstDataRow + 2;
                    for (int c = firstMonthCol; c <= lastMonthCol; c++)
                    {
                        object gap = data[3, c - 1];
                        if (!(gap is double))
                            continue;
                        Excel.Range gapCell = (Excel.Range)ws.Cells[gapRow, c];
                        gapCell.Font.Bold = true;
                        if ((double)gap < 0)
                        {
                            gapCell.Interior.Color = XlColor(ClrBadBack);
                            gapCell.Font.Color = XlColor(ClrBadText);
                        }
                        else
                        {
                            gapCell.Font.Color = XlColor(ClrGoodText);
                        }
                    }
                }

                //No. and Category belong to all 3 rows: one merged cell each, like the grid
                for (int c = 1; c <= 2; c++)
                {
                    Excel.Range merged = ws.Range[ws.Cells[firstDataRow, c], ws.Cells[lastDataRow, c]];
                    merged.Merge();
                    merged.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                    merged.Interior.Color = XlColor(Color.White);
                }
                ((Excel.Range)ws.Cells[firstDataRow, 2]).Font.Bold = true;

                table.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                table.Borders.Color = XlColor(ClrGridLine);

                //chart (same as the chart on the form)
                Excel.Range chartPlace = ws.Range[ws.Cells[chartTopRow, 1], ws.Cells[chartBottomRow, chartLastCol]];
                Excel.ChartObjects chartObjects = (Excel.ChartObjects)ws.ChartObjects(Type.Missing);
                Excel.ChartObject chartObject = chartObjects.Add((double)chartPlace.Left, (double)chartPlace.Top, (double)chartPlace.Width, (double)chartPlace.Height);
                Excel.Chart chart = chartObject.Chart;
                Excel.SeriesCollection seriesList = (Excel.SeriesCollection)chart.SeriesCollection(Type.Missing);
                while (seriesList.Count > 0)
                {
                    seriesList.Item(1).Delete();
                }

                Excel.Range monthHeader = ws.Range[ws.Cells[headerRow, firstMonthCol], ws.Cells[headerRow, lastMonthCol]];
                Excel.Series actual = seriesList.NewSeries();
                actual.Name = "Customer Claim ACTUAL";
                actual.Values = ws.Range[ws.Cells[firstDataRow + 1, firstMonthCol], ws.Cells[firstDataRow + 1, lastMonthCol]];
                actual.XValues = monthHeader;
                actual.ChartType = Excel.XlChartType.xlColumnClustered;
                actual.Format.Fill.ForeColor.RGB = XlColor(Color.Red);
                actual.HasDataLabels = true;
                Excel.DataLabels actualLabels = (Excel.DataLabels)actual.DataLabels(Type.Missing);
                actualLabels.Font.Color = XlColor(Color.Brown);
                actualLabels.Font.Bold = true;
                actualLabels.Font.Size = 10;
                actualLabels.Position = Excel.XlDataLabelPosition.xlLabelPositionOutsideEnd;

                Excel.Series plan = seriesList.NewSeries();
                plan.Name = "Customer Claim PLAN";
                plan.Values = ws.Range[ws.Cells[firstDataRow, firstMonthCol], ws.Cells[firstDataRow, lastMonthCol]];
                plan.XValues = monthHeader;
                plan.ChartType = Excel.XlChartType.xlLineMarkers;
                plan.Format.Line.ForeColor.RGB = XlColor(Color.Green);
                plan.Format.Line.Weight = 2f;
                plan.MarkerStyle = Excel.XlMarkerStyle.xlMarkerStyleDiamond;
                plan.MarkerSize = 9;
                plan.MarkerBackgroundColor = XlColor(Color.Orange);
                plan.MarkerForegroundColor = XlColor(Color.Orange);
                plan.HasDataLabels = true;
                Excel.DataLabels planLabels = (Excel.DataLabels)plan.DataLabels(Type.Missing);
                planLabels.Font.Color = XlColor(Color.Brown);
                planLabels.Font.Bold = true;
                planLabels.Font.Size = 10;
                planLabels.Position = Excel.XlDataLabelPosition.xlLabelPositionAbove;

                chart.HasTitle = true;
                chart.ChartTitle.Text = "Monthly Customer Claim";
                chart.ChartTitle.Font.Size = 16;
                chart.ChartTitle.Font.Color = XlColor(Color.DeepSkyBlue);
                chart.HasLegend = true;
                chart.Legend.Position = Excel.XlLegendPosition.xlLegendPositionBottom;
                chart.ChartArea.Format.Fill.ForeColor.RGB = XlColor(Color.FromArgb(255, 255, 204));
                chart.PlotArea.Format.Fill.ForeColor.RGB = XlColor(Color.FromArgb(204, 255, 255));

                Excel.Axis xAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlCategory, Excel.XlAxisGroup.xlPrimary);
                xAxis.HasMajorGridlines = false;
                xAxis.MajorTickMark = Excel.XlTickMark.xlTickMarkNone;
                Excel.Axis yAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlValue, Excel.XlAxisGroup.xlPrimary);
                yAxis.MinimumScale = 0;
                if (maxQty <= 10)
                {
                    //claims are whole numbers: steps of 1 instead of 0.1 when the values are small
                    yAxis.MaximumScale = Math.Max(2, Math.Ceiling(maxQty) + 1);
                    yAxis.MajorUnit = 1;
                }
                yAxis.HasMajorGridlines = true;
                yAxis.MajorGridlines.Format.Line.ForeColor.RGB = XlColor(Color.White);

                //print on one landscape page (needs a printer driver, so skip it if there is none)
                try
                {
                    ws.PageSetup.Orientation = Excel.XlPageOrientation.xlLandscape;
                    ws.PageSetup.Zoom = false;
                    ws.PageSetup.FitToPagesWide = 1;
                    ws.PageSetup.FitToPagesTall = 1;
                    ws.PageSetup.CenterHorizontally = true;
                    ws.PageSetup.PrintArea = "$A$" + titleRow + ":$" + XlColumnName(chartLastCol) + "$" + chartBottomRow;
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

        static readonly Color ClrTotalBack = Color.FromArgb(235, 245, 255);
        static readonly Color ClrGoodText = Color.FromArgb(21, 128, 61);
        static readonly Color ClrBadBack = Color.FromArgb(254, 226, 226);
        static readonly Color ClrBadText = Color.FromArgb(185, 28, 28);
        static readonly Color ClrGridLine = Color.FromArgb(204, 210, 224);
        static readonly Font GapFont = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        static readonly Font TotalFont = new Font("Segoe UI", 9.75F, FontStyle.Bold);

        private void StyleGrid()
        {
            //smooth repaint (no flicker when scrolling / resizing)
            typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(dgvMonthlyCustomerClaim, true, null);

            //set here, not only in the designer: the form's Khmer font (set last in InitializeComponent) overwrites the grid's header / cell font
            dgvMonthlyCustomerClaim.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvMonthlyCustomerClaim.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);

            //sorting would mix up the Plan / Actual / Gap rows (the code reads them by position)
            foreach (DataGridViewColumn col in new DataGridViewColumn[] { colNo, colCategory, colType })
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            colNo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colType.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            //no dotted focus box, No. / Category drawn as one merged cell, grid height fits its rows
            dgvMonthlyCustomerClaim.RowPrePaint += (s, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;
            dgvMonthlyCustomerClaim.CellPainting += DgvMonthlyCustomerClaim_CellPainting;
            dgvMonthlyCustomerClaim.Resize += (s, e) => FitGridHeight();

            Tips.SetToolTip(btnserch, "Search");
            Tips.SetToolTip(btnEdit, "Edit (select a month cell)");
            Tips.SetToolTip(btnAdd, "New (select an empty month cell)");
            Tips.SetToolTip(btnDelete, "Delete (select a month cell)");
            Tips.SetToolTip(btnExport, "Export to Excel");
        }

        private static void TypeColors(string type, out Color back, out Color text)
        {
            switch (type)
            {
                case "Plan":
                    back = Color.FromArgb(220, 252, 231);
                    text = Color.FromArgb(21, 128, 61);
                    break;
                case "Actual":
                    back = Color.FromArgb(219, 234, 254);
                    text = Color.FromArgb(29, 78, 216);
                    break;
                case "Gap":
                    back = ClrBadBack;
                    text = ClrBadText;
                    break;
                default:
                    back = Color.White;
                    text = Color.Black;
                    break;
            }
        }

        private void DgvMonthlyCustomerClaim_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            //No. and Category belong to all 3 rows (Plan / Actual / Gap): draw them as one merged white cell
            if (e.RowIndex < 0 || (e.ColumnIndex != colNo.Index && e.ColumnIndex != colCategory.Index))
                return;
            DataGridView grid = dgvMonthlyCustomerClaim;
            Rectangle r = e.CellBounds;
            e.Graphics.FillRectangle(Brushes.White, r);
            using (Pen line = new Pen(grid.GridColor))
            {
                e.Graphics.DrawLine(line, r.Right - 1, r.Top, r.Right - 1, r.Bottom - 1);
                if (e.RowIndex == grid.Rows.Count - 1)
                    e.Graphics.DrawLine(line, r.Left, r.Bottom - 1, r.Right - 1, r.Bottom - 1);
            }
            if (e.RowIndex == grid.Rows.Count / 2)
            {
                //text once, in the middle row
                string text = grid.Rows[0].Cells[e.ColumnIndex].Value?.ToString() ?? "";
                TextFormatFlags align = e.ColumnIndex == colNo.Index ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left;
                Rectangle textBox = new Rectangle(r.X + 8, r.Y, Math.Max(0, r.Width - 16), r.Height);
                TextRenderer.DrawText(e.Graphics, text, e.CellStyle.Font, textBox, Color.Black,
                    align | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            e.Handled = true;
        }

        //Make the grid exactly as tall as its rows (plus the scroll bar when there are many months), the chart gets the rest
        private void FitGridHeight()
        {
            DataGridView grid = dgvMonthlyCustomerClaim;
            int height = grid.ColumnHeadersHeight + grid.Rows.GetRowsHeight(DataGridViewElementStates.Visible) + 1;
            HScrollBar hScroll = grid.Controls.OfType<HScrollBar>().FirstOrDefault();
            if (hScroll != null && hScroll.Visible)
                height += hScroll.Height;
            if (grid.Height != height)
                grid.Height = height;
        }

        #endregion


    }
}
