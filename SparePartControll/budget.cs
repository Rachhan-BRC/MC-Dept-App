using MachineDeptApp.Inventory.Inprocess;
using MachineDeptApp.OtherClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Media.Animation;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp
{
    public partial class budget : Form
    {
        SQLConnect con = new SQLConnect();
        string dept = "MC";
       
        public budget()
        {
            this.con.Connection();
            InitializeComponent();
            this.Shown += Budget_Shown;
            this.btnSearch.Click += BtnSearch_Click;
            this.dgvBudget.CellClick += DgvBudget_CellClick;
            this.btnUpdate.Click += BtnUpdate_Click;
            this.btnSave.Click += BtnSave_Click;
            this.dgvBudget.EditingControlShowing += DgvBudget_EditingControlShowing;
            this.dgvBudget.CellEndEdit += DgvBudget_CellEndEdit;
            this.dtpyear.ValueChanged += Dtpyear_ValueChanged;
            this.btnDelete.Click += BtnDelete_Click;
            this.btnExport.Click += BtnExport_Click;
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (dgvBudget.Rows.Count == 0)
            {
                MessageBox.Show("No data to export !", "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //finish any cell still in edit mode so the typed value is exported
            dgvBudget.EndEdit();

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel file (*.xlsx)|*.xlsx";
            saveDialog.FileName = "SparePart_Budget_" + dtpyear.Value.Year + ".xlsx";
            if (saveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            Cursor = Cursors.WaitCursor;
            string error = ExportBudgetToExcel(saveDialog.FileName);
            Cursor = Cursors.Default;
            if (error == "")
            {
                MessageBox.Show("Export successfully !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Process.Start(saveDialog.FileName);
            }
            else
            {
                MessageBox.Show("Something went wrong !\n(If the file is open in Excel, close it and export again.)\n" + error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Excel colour = R + G*256 + B*65536 (ColorTranslator.ToOle gives a system-colour code for SystemColors, so build it ourselves)
        private static int XlColor(Color c)
        {
            return c.R | (c.G << 8) | (c.B << 16);
        }

        //Build an Excel sheet that looks like the form: title, budget chart (Safety / Target / Actual Order), then the budget table.
        //The chart is a real Excel chart linked to the table cells, so editing a value in Excel also updates the chart.
        //Returns "" when OK, otherwise the error message.
        private string ExportBudgetToExcel(string filePath)
        {
            string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            int year = dtpyear.Value.Year;
            int colCount = 2 + months.Length;          //Budget Year, Budget Type, Jan..Dec
            int rowCount = dgvBudget.Rows.Count;

            //sheet layout
            const int titleRow = 1;
            const int subTitleRow = 2;
            const int chartTopRow = 4;
            const int chartBottomRow = 22;
            const int headerRow = 24;
            int firstDataRow = headerRow + 1;
            int lastDataRow = headerRow + rowCount;

            //Excel row of each budget type, used for the chart series and the remark (text) row
            Dictionary<string, int> typeRow = new Dictionary<string, int>();
            object[,] data = new object[rowCount + 1, colCount];
            for (int c = 0; c < colCount; c++)
            {
                data[0, c] = dgvBudget.Columns[c].HeaderText.Trim();
            }
            for (int r = 0; r < rowCount; r++)
            {
                DataGridViewRow row = dgvBudget.Rows[r];
                string type = row.Cells["budgettype"].Value?.ToString() ?? "";
                if (type != "" && !typeRow.ContainsKey(type))
                {
                    typeRow.Add(type, firstDataRow + r);
                }
                string yearText = row.Cells["budgetyear"].Value?.ToString() ?? "";
                int yearNum;
                data[r + 1, 0] = int.TryParse(yearText, out yearNum) ? (object)yearNum : yearText;
                data[r + 1, 1] = type;
                for (int m = 0; m < months.Length; m++)
                {
                    object val = row.Cells[months[m]].Value;
                    if (type == "Remark")
                    {
                        data[r + 1, m + 2] = val?.ToString() ?? "";
                    }
                    else
                    {
                        double num;
                        double.TryParse(val?.ToString(), out num);
                        data[r + 1, m + 2] = num;
                    }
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
                ws.Name = "Budget " + year;
                ws.Cells.Font.Name = "Khmer OS Battambang";
                ws.Cells.Font.Size = 10;

                //column widths first, the chart size is taken from them
                ((Excel.Range)ws.Columns[1]).ColumnWidth = 13;
                ((Excel.Range)ws.Columns[2]).ColumnWidth = 17;
                ws.Range[ws.Cells[1, 3], ws.Cells[1, colCount]].EntireColumn.ColumnWidth = 13;

                //title
                Excel.Range title = ws.Range[ws.Cells[titleRow, 1], ws.Cells[titleRow, colCount]];
                title.Merge();
                title.Value2 = "Spare Part Budget " + year + " (" + dept + ")";
                title.Font.Size = 16;
                title.Font.Bold = true;
                title.Font.Color = XlColor(Color.RoyalBlue);
                title.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                title.RowHeight = 32;

                Excel.Range subTitle = ws.Range[ws.Cells[subTitleRow, 1], ws.Cells[subTitleRow, colCount]];
                subTitle.Merge();
                subTitle.Value2 = "Exported: " + DateTime.Now.ToString("dd-MMM-yyyy HH:mm");
                subTitle.Font.Size = 9;
                subTitle.Font.Color = XlColor(Color.Gray);
                subTitle.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;

                //table (same look as dgvBudget)
                Excel.Range table = ws.Range[ws.Cells[headerRow, 1], ws.Cells[lastDataRow, colCount]];
                Excel.Range header = ws.Range[ws.Cells[headerRow, 1], ws.Cells[headerRow, colCount]];
                Excel.Range body = ws.Range[ws.Cells[firstDataRow, 1], ws.Cells[lastDataRow, colCount]];
                Excel.Range amounts = ws.Range[ws.Cells[firstDataRow, 3], ws.Cells[lastDataRow, colCount]];

                amounts.NumberFormat = "$#,##0.00";
                amounts.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                if (typeRow.ContainsKey("Remark"))
                {
                    //remark can be text, keep it as text (e.g. "001" stays "001")
                    ws.Range[ws.Cells[typeRow["Remark"], 3], ws.Cells[typeRow["Remark"], colCount]].NumberFormat = "@";
                }
                table.Value2 = data;

                header.Interior.Color = XlColor(Color.FromArgb(185, 209, 234));   //GradientActiveCaption
                header.Font.Bold = true;
                header.Font.Color = XlColor(Color.Black);
                header.HorizontalAlignment = Excel.XlHAlign.xlHAlignCenter;
                header.RowHeight = 24;

                body.Font.Color = XlColor(Color.Blue);
                body.RowHeight = 22;
                ws.Range[ws.Cells[firstDataRow, 1], ws.Cells[lastDataRow, 2]].HorizontalAlignment = Excel.XlHAlign.xlHAlignLeft;
                for (int r = 1; r < rowCount; r += 2)
                {
                    //alternating rows like the grid
                    ws.Range[ws.Cells[firstDataRow + r, 1], ws.Cells[firstDataRow + r, colCount]].Interior.Color = XlColor(Color.Lavender);
                }
                table.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
                table.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                table.Borders.Color = XlColor(Color.Silver);

                //chart (same as chart1 on the form)
                Excel.Range chartPlace = ws.Range[ws.Cells[chartTopRow, 1], ws.Cells[chartBottomRow, colCount]];
                Excel.ChartObjects chartObjects = (Excel.ChartObjects)ws.ChartObjects(Type.Missing);
                Excel.ChartObject chartObject = chartObjects.Add((double)chartPlace.Left, (double)chartPlace.Top, (double)chartPlace.Width, (double)chartPlace.Height);
                Excel.Chart chart = chartObject.Chart;
                Excel.SeriesCollection seriesList = (Excel.SeriesCollection)chart.SeriesCollection(Type.Missing);
                while (seriesList.Count > 0)
                {
                    seriesList.Item(1).Delete();
                }

                Excel.Range monthHeader = ws.Range[ws.Cells[headerRow, 3], ws.Cells[headerRow, colCount]];
                Excel.Series AddSeries(string type, Excel.XlChartType chartType)
                {
                    if (!typeRow.ContainsKey(type)) return null;
                    int row = typeRow[type];
                    Excel.Series s = seriesList.NewSeries();
                    s.Name = type;
                    s.Values = ws.Range[ws.Cells[row, 3], ws.Cells[row, colCount]];
                    s.XValues = monthHeader;
                    s.ChartType = chartType;
                    return s;
                }

                Excel.Series safety = AddSeries("Safety", Excel.XlChartType.xlLine);
                if (safety != null)
                {
                    safety.Format.Line.ForeColor.RGB = XlColor(Color.Gold);
                    safety.Format.Line.Weight = 2.25f;
                    safety.MarkerStyle = Excel.XlMarkerStyle.xlMarkerStyleNone;
                }
                Excel.Series target = AddSeries("Target", Excel.XlChartType.xlLine);
                if (target != null)
                {
                    target.Format.Line.ForeColor.RGB = XlColor(Color.Red);
                    target.Format.Line.Weight = 2.25f;
                    target.MarkerStyle = Excel.XlMarkerStyle.xlMarkerStyleNone;
                }
                Excel.Series actual = AddSeries("Actual Order", Excel.XlChartType.xlColumnClustered);
                if (actual != null)
                {
                    actual.Format.Fill.ForeColor.RGB = XlColor(Color.LightGreen);
                    actual.HasDataLabels = true;
                    Excel.DataLabels labels = (Excel.DataLabels)actual.DataLabels(Type.Missing);
                    labels.NumberFormat = "$#,##0";
                    labels.Font.Color = XlColor(Color.Blue);
                    labels.Font.Bold = true;
                    labels.Font.Size = 9;
                    labels.Position = Excel.XlDataLabelPosition.xlLabelPositionOutsideEnd;
                }

                chart.HasTitle = true;
                chart.ChartTitle.Text = "Budget Chart " + year;
                chart.ChartTitle.Font.Bold = true;
                chart.ChartTitle.Font.Size = 14;
                chart.HasLegend = true;
                chart.Legend.Position = Excel.XlLegendPosition.xlLegendPositionRight;

                Excel.Axis xAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlCategory, Excel.XlAxisGroup.xlPrimary);
                xAxis.HasMajorGridlines = false;
                xAxis.MajorTickMark = Excel.XlTickMark.xlTickMarkNone;
                Excel.Axis yAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlValue, Excel.XlAxisGroup.xlPrimary);
                yAxis.HasMajorGridlines = true;
                yAxis.MajorGridlines.Format.Line.ForeColor.RGB = XlColor(Color.Gainsboro);
                yAxis.TickLabels.NumberFormat = "$#,##0";

                //print on one landscape page (needs a printer driver, so skip it if there is none)
                try
                {
                    ws.PageSetup.Orientation = Excel.XlPageOrientation.xlLandscape;
                    ws.PageSetup.Zoom = false;
                    ws.PageSetup.FitToPagesWide = 1;
                    ws.PageSetup.FitToPagesTall = 1;
                    ws.PageSetup.CenterHorizontally = true;
                    ws.PageSetup.PrintArea = "$A$" + titleRow + ":$N$" + lastDataRow;     //column N = Dec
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
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            return error;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            DialogResult ask = MessageBox.Show("Are you sure you want to delete data budget "+dtpyear.Value.Year+" ? ", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.No)
            {
                return;
            }
            int erro = 0;
            Cursor = Cursors.WaitCursor;
            try
            {
                con.con.Open();
                string query = "DELETE FROM SparePartBudget WHERE Budget_Year = @year AND Budget_Dept =@dept " +
                               "DELETE FROM tbRemarkBudget WHERE BudgetYear = @year";
                SqlCommand cmd = new SqlCommand(query, con.con);
                cmd.Parameters.AddWithValue("@year", dtpyear.Value.Year);
                cmd.Parameters.AddWithValue("@dept", dept);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while delete data !" + ex.Message, "Error delete ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                erro++;
            }
            con.con.Close();
            if (erro == 0)
            {
                btnSearch.PerformClick();
                btnDelete.Enabled = false;
                btnDeleteGray.BringToFront();
                MessageBox.Show("Deleted successfully !", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            Cursor = Cursors.Default;
        }

        private void Budget_Shown(object sender, EventArgs e)
        {
            btnSearch.PerformClick();
            SetupChart();
        }

        private void Dtpyear_ValueChanged(object sender, EventArgs e)
        {
            con.con.Close();
            btnSearch.PerformClick();
            SetupChart();
            if (dgvBudget.Rows.Count >= 3)
            {
                btnDelete.Enabled = true;
                btnDelete.BringToFront();
            }
            else
            {
                btnDelete.Enabled = false;
                btnDeleteGray.BringToFront();
            }
        }


        private void SetupChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.ChartAreas.Add("MainArea");

            string[] months = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            double[] safety = new double[12];
            double[] target = new double[12];
            double[] actual = new double[12];

            foreach (DataGridViewRow row in dgvBudget.Rows)
            {
                string category = row.Cells[1].Value?.ToString();
                if (string.IsNullOrEmpty(category)) continue;

                for (int i = 0; i < months.Length; i++)
                {
                    object cellValue = row.Cells[months[i]].Value;
                    double value = 0;
                    double.TryParse(cellValue?.ToString(), out value);

                    if (category == "Safety") safety[i] = value;
                    else if (category == "Target") target[i] = value;
                    else if (category == "Actual Order") actual[i] = value;
                }
            }

            var area = chart1.ChartAreas[0];
            area.AxisX.LineWidth = 0;
            area.AxisX.MajorTickMark.Enabled = false;
            area.AxisX.MajorGrid.LineWidth = 0;
            area.AxisX.Interval = 1;

            var safetySeries = new Series("Safety") { ChartType = SeriesChartType.Line, Color = Color.Gold, BorderWidth = 2 };
            var targetSeries = new Series("Target") { ChartType = SeriesChartType.Line, Color = Color.Red, BorderWidth = 2 };
            var actualSeries = new Series("Actual Order") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, LabelForeColor = Color.Blue, Font = new Font("Arial", 10, FontStyle.Bold), Color = Color.LightGreen };

            for (int i = 0; i < months.Length; i++)
            {
                safetySeries.Points.AddXY(months[i], safety[i]);
                targetSeries.Points.AddXY(months[i], target[i]);
                actualSeries.Points.AddXY(months[i], actual[i]);
            }

            chart1.Series.Add(safetySeries);
            chart1.Series.Add(targetSeries);
            chart1.Series.Add(actualSeries);
        }

        private void DgvBudget_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex <=5)
            {
                string end = dgvBudget.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
                if (end.Trim() == "")
                {
                    dgvBudget.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = 0;
                }
            }
           
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {

            DialogResult ask = MessageBox.Show("Are you sure you want to update? ", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ask == DialogResult.No)
            {
                return;
            }
            DataTable dtbudget = new DataTable();
            try
            {
                int yearnow = dtpyear.Value.Year;
                con.con.Open();
                //Remark row is kept in the same table with Budget_Type = 'Remark'
                string query = "SELECT * FROM SparePartBudget WHERE Budget_Dept = '" + dept + "' AND Budget_Year = " + yearnow + " AND Budget_Type <> 'Remark'";

                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtbudget);

                Console.WriteLine(dtbudget.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while taking data" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
            //update and insert
            if (dtbudget.Rows.Count > 0)
            {
                Cursor = Cursors.WaitCursor;
                int err = 0;
                con.con.Open();
                if (dgvBudget.CurrentCell.RowIndex <=5)
                {
                    try
                    {
                        decimal SafeDecimal(object val)
                        {
                            decimal result;
                            return decimal.TryParse(val?.ToString(), out result) ? result : 0;
                        }

                        foreach (DataGridViewRow row1 in dgvBudget.Rows)
                        {
                            string year = row1.Cells["budgetyear"].Value?.ToString();
                            string type = row1.Cells["budgettype"].Value?.ToString();
                            if (type == "Remark")
                            {
                                //saved by its own branch below
                                continue;
                            }
                            decimal jan = SafeDecimal(row1.Cells["Jan"].Value);
                            decimal feb = SafeDecimal(row1.Cells["Feb"].Value);
                            decimal mar = SafeDecimal(row1.Cells["Mar"].Value);
                            decimal apr = SafeDecimal(row1.Cells["Apr"].Value);
                            decimal may = SafeDecimal(row1.Cells["May"].Value);
                            decimal jun = SafeDecimal(row1.Cells["Jun"].Value);
                            decimal jul = SafeDecimal(row1.Cells["Jul"].Value);
                            decimal aug = SafeDecimal(row1.Cells["Aug"].Value);
                            decimal sep = SafeDecimal(row1.Cells["Sep"].Value);
                            decimal oct = SafeDecimal(row1.Cells["Oct"].Value);
                            decimal nov = SafeDecimal(row1.Cells["Nov"].Value);
                            decimal dec = SafeDecimal(row1.Cells["Dec"].Value);

                            string query = "UPDATE SparePartBudget SET " +
                                           "Budget_Year = @Year, Jan = @Jan, Feb = @Feb, Mar = @Mar, Apr = @Apr, " +
                                           "May = @May, Jun = @Jun, Jul = @Jul, Aug = @Aug, Sep = @Sep, Oct = @Oct, " +
                                           "Nov = @Nov, Dec = @Dec " +
                                           "WHERE Budget_Dept = @Dept AND Budget_Type = @Type AND Budget_Year = @oldyear";

                            SqlCommand cmd = new SqlCommand(query, con.con);
                            cmd.Parameters.AddWithValue("@Year", year);
                            cmd.Parameters.AddWithValue("@oldyear", dtpyear.Value.Year);
                            cmd.Parameters.AddWithValue("@Type", type);
                            cmd.Parameters.AddWithValue("@Dept", dept);
                            cmd.Parameters.AddWithValue("@Jan", jan);
                            cmd.Parameters.AddWithValue("@Feb", feb);
                            cmd.Parameters.AddWithValue("@Mar", mar);
                            cmd.Parameters.AddWithValue("@Apr", apr);
                            cmd.Parameters.AddWithValue("@May", may);
                            cmd.Parameters.AddWithValue("@Jun", jun);
                            cmd.Parameters.AddWithValue("@Jul", jul);
                            cmd.Parameters.AddWithValue("@Aug", aug);
                            cmd.Parameters.AddWithValue("@Sep", sep);
                            cmd.Parameters.AddWithValue("@Oct", oct);
                            cmd.Parameters.AddWithValue("@Nov", nov);
                            cmd.Parameters.AddWithValue("@Dec", dec);
                            cmd.ExecuteNonQuery();
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error while updating budget2! " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        err++;
                    }

                }
                else
                {
                    try
                    {
                        //Remark can be text or number, so it is kept in tbRemarkBudget (text columns), not in SparePartBudget (number columns)
                        string[] months = { "Jan","Feb","Mar","Apr","May","Jun",
                            "Jul","Aug","Sep","Oct","Nov","Dec" };
                        foreach (DataGridViewRow row in dgvBudget.Rows)
                        {
                            if (row.Cells["budgettype"].Value?.ToString() != "Remark")
                            {
                                continue;
                            }
                            string query = "UPDATE tbRemarkBudget SET " +
                                           "Jan = @Jan, Feb = @Feb, Mar = @Mar, Apr = @Apr, " +
                                           "May = @May, Jun = @Jun, Jul = @Jul, Aug = @Aug, Sep = @Sep, Oct = @Oct, " +
                                           "Nov = @Nov, Dec = @Dec " +
                                           "WHERE BudgetYear = @Year " +
                                           "IF @@ROWCOUNT = 0 " +
                                           "INSERT INTO tbRemarkBudget (BudgetYear, Jan, Feb, Mar, Apr, May, Jun, Jul, Aug, Sep, Oct, Nov, Dec) " +
                                           "VALUES (@Year, @Jan, @Feb, @Mar, @Apr, @May, @Jun, @Jul, @Aug, @Sep, @Oct, @Nov, @Dec)";
                            SqlCommand cmd = new SqlCommand(query, con.con);
                            cmd.Parameters.AddWithValue("@Year", dtpyear.Value.Year);
                            for (int i = 0; i < 12; i++)
                            {
                                string text = row.Cells[months[i]].Value?.ToString().Trim() ?? "";
                                cmd.Parameters.AddWithValue("@" + months[i], text);
                            }
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error while updating remark! " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        err++;
                    }
                   

                }
                con.con.Close();
                if (err == 0)
                {
                    MessageBox.Show("Update successfully !", "Done.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                    btnSaveGrey.BringToFront();
                    btnUpdate.Enabled = false;
                    btnUpdateGrey.BringToFront();
                    btnSearch.PerformClick();
                }
                Cursor = Cursors.Default;
            }
            else
            {
                int err = 0;
                try
                { 
                    Cursor = Cursors.WaitCursor;
                    con.con.Open();
                    decimal SafeDecimal(object val)
                    {
                        decimal result;
                        return decimal.TryParse(val?.ToString(), out result) ? result : 0;
                    }
                    foreach (DataGridViewRow row1 in dgvBudget.Rows)
                    {
                        string year = row1.Cells["budgetyear"].Value?.ToString();
                        string type = row1.Cells["budgettype"].Value?.ToString();
                        decimal jan = SafeDecimal(row1.Cells["Jan"].Value);
                        decimal feb = SafeDecimal(row1.Cells["Feb"].Value);
                        decimal mar = SafeDecimal(row1.Cells["Mar"].Value);
                        decimal apr = SafeDecimal(row1.Cells["Apr"].Value);
                        decimal may = SafeDecimal(row1.Cells["May"].Value);
                        decimal jun = SafeDecimal(row1.Cells["Jun"].Value);
                        decimal jul = SafeDecimal(row1.Cells["Jul"].Value);
                        decimal aug = SafeDecimal(row1.Cells["Aug"].Value);
                        decimal sep = SafeDecimal(row1.Cells["Sep"].Value);
                        decimal oct = SafeDecimal(row1.Cells["Oct"].Value);
                        decimal nov = SafeDecimal(row1.Cells["Nov"].Value);
                        decimal dec = SafeDecimal(row1.Cells["Dec"].Value);

                        string query = "INSERT INTO SparePartBudget (Budget_Year, Budget_Dept, Budget_Type, Jan, Feb, Mar, Apr, May, Jun, Jul, Aug, Sep, Oct, Nov, Dec ) " +
                                                                                 "VALUES (@Year, @Dept, @Type, @Jan, @Feb, @Mar, @Apr, @May, @Jun, @Jul, @Aug, @Sep, @Oct, @Nov, @Dec)";
                        SqlCommand cmd = new SqlCommand(query, con.con);
                        cmd.Parameters.AddWithValue("@Year", year);
                        cmd.Parameters.AddWithValue("@Type", type);
                        cmd.Parameters.AddWithValue("@Dept", dept);
                        cmd.Parameters.AddWithValue("@Jan", jan);
                        cmd.Parameters.AddWithValue("@Feb", feb);
                        cmd.Parameters.AddWithValue("@Mar", mar);
                        cmd.Parameters.AddWithValue("@Apr", apr);
                        cmd.Parameters.AddWithValue("@May", may);
                        cmd.Parameters.AddWithValue("@Jun", jun);
                        cmd.Parameters.AddWithValue("@Jul", jul);
                        cmd.Parameters.AddWithValue("@Aug", aug);
                        cmd.Parameters.AddWithValue("@Sep", sep);
                        cmd.Parameters.AddWithValue("@Oct", oct);
                        cmd.Parameters.AddWithValue("@Nov", nov);
                        cmd.Parameters.AddWithValue("@Dec", dec);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex) 
                {
                    MessageBox.Show("Error while inserting data !" + ex.Message, "Error saving", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    err++;
                }
                con.con.Close();
                Cursor = Cursors.Default;
                if (err == 0)
                {
                    MessageBox.Show("Insert successfully !", "Done.", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnSave.Enabled = false;
                    btnSaveGrey.BringToFront();
                    btnUpdate.Enabled = false;
                    btnUpdateGrey.BringToFront();
                    btnSearch.PerformClick();
                }
                con.con.Close();
            }

        }
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["budgetyear"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["budgetyear"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Jan"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Feb"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Mar"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Apr"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["May"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Jun"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Jul"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Aug"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Sep"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Oct"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Nov"].ReadOnly = false;
            dgvBudget.Rows[dgvBudget.CurrentCell.RowIndex].Cells["Dec"].ReadOnly = false;

            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgettype"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Jan"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Feb"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Mar"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Apr"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["May"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Jun"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Jul"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Aug"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Sep"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Oct"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Nov"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["Dec"].ReadOnly = true;

            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["budgetyear"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["budgettype"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Jan"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Feb"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Mar"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Apr"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["May"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Jun"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Jul"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Aug"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Sep"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Oct"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Nov"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 3].Cells["Dec"].ReadOnly = true;

            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["budgetyear"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["budgettype"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Jan"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Feb"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Mar"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Apr"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["May"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Jun"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Jul"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Aug"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Sep"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Oct"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Nov"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells["Dec"].ReadOnly = true;

            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Jan"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Feb"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Mar"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Apr"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["May"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Jun"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Jul"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Aug"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Sep"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Oct"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Nov"].ReadOnly = true;
            dgvBudget.Rows[dgvBudget.Rows.Count - 5].Cells["Dec"].ReadOnly = true;
            
            dgvBudget.BeginEdit(true);
        }

        private void DgvBudget_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                btnUpdate.Enabled = true;
                btnUpdate.BringToFront();
            }

        }
        private void OnlyDigits(object sender, KeyPressEventArgs e)
        {
            btnSave.Enabled = true;
            btnSave.BringToFront();
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void DgvBudget_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb &&
               dgvBudget.CurrentCell.RowIndex <=5 &&
               dgvBudget.CurrentCell.ColumnIndex >= 0 )
            {
                tb.KeyPress -= OnlyDigits;
                tb.KeyPress += OnlyDigits;
            }
            else
            {
                //Remark row accepts text and number, so remove the digit-only filter
                //(the editing TextBox is reused, it may still have OnlyDigits from a number row)
                if (e.Control is TextBox tbRemark)
                {
                    tbRemark.KeyPress -= OnlyDigits;
                }
                btnSave.Enabled = true;
                btnSave.BringToFront();
            }
        }
        
        //taking data from database
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            dgvBudget.Rows.Clear();
            DataTable dtbudget = new DataTable();
            DataTable dtActual = new DataTable();
            DataTable dtRemain = new DataTable();
            DataTable dtReceive = new DataTable();
            DataTable dtRemark = new DataTable();

            Cursor = Cursors.WaitCursor;
            //Actual Order
            try
            {
                con.con.Open();
                string query = "SELECT FORMAT(ETA, 'yyyy-MM') AS YearMonth, " +
                    "SUM(Amount) AS ActualOrder " +
                    "FROM MCSparePartRequest " +
                    "WHERE Dept = '"+dept+"' " +
                    "GROUP BY FORMAT(ETA, 'yyyy-MM') " +
                    "ORDER BY YearMonth;";
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtActual);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while taking data" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
            //over due
            try
            {
                con.con.Open();
                string query = "SELECT FORMAT(ETA, 'yyyy-MM') AS YearMonth, SUM(RemainAmount) AS TotalRemain " +
                    "FROM MCSparePartRequest " +
                    "WHERE Dept = '"+dept+"'" +
                    "GROUP BY FORMAT(ETA, 'yyyy-MM') " +
                    "ORDER BY YearMonth;";
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtRemain);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while taking data" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
            //budget
            try
            {
                int yearnow = dtpyear.Value.Year;
                con.con.Open();
                string query = "SELECT * FROM SparePartBudget WHERE Budget_Dept = '" + dept + "' AND Budget_Year = " + yearnow + " AND Budget_Type <> 'Remark'";

                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtbudget);
               
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while taking data" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
            //Actual receive
            try
            {
                con.con.Open();
                string query = "SELECT FORMAT(RegDate, 'yyyy-MM') AS YearMonth, SUM(Stock_Amount) AS TotalAmount " +
                    "FROM SparePartTrans WHERE Dept = '" + dept+"' " +
                    "GROUP BY FORMAT(RegDate, 'yyyy-MM') ORDER BY YearMonth";
                Console.WriteLine("Receive: " + query);
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtReceive);


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while taking data" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
            ///remark (text or number) is kept in tbRemarkBudget
            try
            {
                con.con.Open();
                string query = "SELECT * FROM tbRemarkBudget WHERE BudgetYear = " + dtpyear.Value.Year;
                SqlDataAdapter sda = new SqlDataAdapter(query, con.con);
                sda.Fill(dtRemark);
                if (dtRemark.Rows.Count == 0)
                {
                    //remark that was saved as number in SparePartBudget (Budget_Type = 'Remark') before
                    DataTable dtRemarkOld = new DataTable();
                    string queryOld = "SELECT * FROM SparePartBudget WHERE Budget_Dept = '" + dept + "' AND Budget_Year = " + dtpyear.Value.Year + " AND Budget_Type = 'Remark'";
                    SqlDataAdapter sdaOld = new SqlDataAdapter(queryOld, con.con);
                    sdaOld.Fill(dtRemarkOld);
                    if (dtRemarkOld.Rows.Count > 0)
                    {
                        dtRemark = dtRemarkOld;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while taking data" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.con.Close();
            if (dtbudget.Rows.Count == 0)
            {
                dgvBudget.Rows.Add();
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dtpyear.Value.Year;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = "Safety";
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jan"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Feb"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Mar"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Apr"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["May"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jun"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jul"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Aug"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Sep"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Oct"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Nov"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Dec"].Value = 0;

                dgvBudget.Rows.Add();
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dtpyear.Value.Year;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = "Target";
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jan"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Feb"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Mar"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Apr"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["May"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jun"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jul"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Aug"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Sep"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Oct"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Nov"].Value = 0;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Dec"].Value = 0;

              
                Cursor = Cursors.Default;
                return;
            }
            else
            {
                DataTable sortedTable = dtbudget.AsEnumerable()
               .OrderBy(row => row["Budget_Type"].ToString() == "Safety" ? 0 : 1) // Safety first
               .ThenBy(row => row["Budget_Type"].ToString())                      // then alphabetical
               .CopyToDataTable();
            }
                con.con.Close();
            Cursor = Cursors.Default;
            //select budget
            //try
            //{
                foreach (DataRow row1 in dtbudget.Rows)
                {

                    string year = row1["Budget_Year"].ToString();
                    string type = row1["Budget_Type"].ToString();
                    double jan = Convert.ToDouble(row1["Jan"]);
                    double feb = Convert.ToDouble(row1["Feb"]);
                    double mar = Convert.ToDouble(row1["Mar"]);
                    double apr = Convert.ToDouble(row1["Apr"]);
                    double may = Convert.ToDouble(row1["May"]);
                    double jun = Convert.ToDouble(row1["Jun"]);
                    double jul = Convert.ToDouble(row1["Jul"]);
                    double aug = Convert.ToDouble(row1["Aug"]);
                    double sep = Convert.ToDouble(row1["Sep"]);
                    double oct = Convert.ToDouble(row1["Oct"]);
                    double nov = Convert.ToDouble(row1["Nov"]);
                    double dec = Convert.ToDouble(row1["Dec"]);

                    dgvBudget.Rows.Add();
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = year;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = type;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jan"].Value = jan;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Feb"].Value = feb;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Mar"].Value = mar;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Apr"].Value = apr;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["May"].Value = may;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jun"].Value = jun;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jul"].Value = jul;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Aug"].Value = aug;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Sep"].Value = sep;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Oct"].Value = oct;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Nov"].Value = nov;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Dec"].Value = dec;
                }
                if (dgvBudget.Rows.Count < 2 && dgvBudget.Rows[0].Cells[1].Value?.ToString() == "Target")
                {
                    dgvBudget.Rows.Add();
                    dgvBudget.Rows[0].Cells["budgettype"].Value = "Safety";
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].Value;
                   
                }
                else if (dgvBudget.Rows.Count < 2 && dgvBudget.Rows[0].Cells[1].Value?.ToString() == "Safety")
                {
                    dgvBudget.Rows.Add();
                    dgvBudget.Rows[1].Cells["budgettype"].Value = "Target";
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].Value;
                   
                 }
              
                dgvBudget.Rows.Add();
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].Value;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = "Actual Order";
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].ToolTipText = "TTL Amount based on ETA";

               dgvBudget.Rows.Add();
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].Value;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = "GAP";

                dgvBudget.Rows.Add();
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].Value;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = "Actual Receive";

                dgvBudget.Rows.Add();
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].Value;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = "Over Due";

               

            
                //actual order
                for (int i = 2; i < 14; i++)
                {
                    string monthName = dgvBudget.Columns[i].Name;
                    DateTime dt = DateTime.ParseExact(monthName, "MMM",
                        System.Globalization.CultureInfo.InvariantCulture);
                    string Colname = $"{dtpyear.Value.Year}-{dt:MM}";
                    foreach (DataRow row in dtActual.Rows)
                    {
                        string Date = row["YearMonth"].ToString();
                        double total = Convert.ToDouble(row["ActualOrder"]);
                        if (Date == Colname)
                        {
                            dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells[i].Value = Convert.ToDouble(total);
                            break;

                        }
                    }
                }
                //over due
                for (int i = 2; i < 14; i++)
                {
                    string monthName = dgvBudget.Columns[i].Name;
                    DateTime dt = DateTime.ParseExact(monthName, "MMM",
                        System.Globalization.CultureInfo.InvariantCulture);
                    string Colname = $"{dtpyear.Value.Year}-{dt:MM}";
                    foreach (DataRow row in dtRemain.Rows)
                    {
                        string Date = row["YearMonth"].ToString();
                        double total = Convert.ToDouble(row["TotalRemain"]);
                        DateTime now = Convert.ToDateTime(DateTime.Now);
                        string now1 = now.ToString("yyyy-MM");
                        DateTime now2 = Convert.ToDateTime(now1);
                        DateTime col = Convert.ToDateTime(Colname);
                        string Yearmonth = $"{now.Year}-{now:MM}";

                        if (Date == Colname)
                        {
                            if (now2 > col)
                            {
                                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells[i].Value = Convert.ToDouble(total);
                            }
                            break;

                        }
                    }
                }
                //gap
                for (int i = 2; i < 14; i++)
                {
                    double  target = Convert.ToDouble(dgvBudget.Rows[dgvBudget.Rows.Count - 6].Cells[i].Value);
                    double actualorder = Convert.ToDouble(dgvBudget.Rows[dgvBudget.Rows.Count - 4].Cells[i].Value);
                    double gap = Convert.ToDouble(actualorder - target);
                    dgvBudget.Rows[dgvBudget.Rows.Count -3].Cells[i].Value = Convert.ToDouble(gap);
                }
                //actual receive
                for (int i = 2; i < 14; i++)
                {
                    
                    string monthName = dgvBudget.Columns[i].Name;
                    DateTime dt = DateTime.ParseExact(monthName, "MMM",
                        System.Globalization.CultureInfo.InvariantCulture);
                    string Colname = $"{dtpyear.Value.Year}-{dt:MM}";
                    foreach (DataRow row in dtReceive.Rows)
                    {
                        string Date = row["YearMonth"].ToString();
                        DateTime now = Convert.ToDateTime(DateTime.Now);
                        string now1 = now.ToString("yyyy-MM");
                        DateTime now2 = Convert.ToDateTime(now1);
                        DateTime col = Convert.ToDateTime(Colname);
                        string Yearmonth = $"{now.Year}-{now:MM}";
                        if (Date == Colname)
                        {
                        double actrec = row["TotalAmount"] == DBNull.Value? 0.0: Convert.ToDouble(row["TotalAmount"]);

                        dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells[i].Value = Convert.ToDouble(actrec);
                            break;

                        }
                    }
                }
                string[] months = { "Jan","Feb","Mar","Apr","May","Jun",
                    "Jul","Aug","Sep","Oct","Nov","Dec" };

                for (int i = 2; i <14; i++)
                {
                    string safe = dgvBudget.Rows[0].Cells[i].Value?.ToString() ?? "";
                    string tag = dgvBudget.Rows[1].Cells[i].Value?.ToString() ?? "";
                    string act = dgvBudget.Rows[2].Cells[i].Value?.ToString() ?? "";
                    string gap = dgvBudget.Rows[3].Cells[i].Value?.ToString() ?? "";
                    string actrec = dgvBudget.Rows[4].Cells[i].Value?.ToString() ?? "";
                    if (string.IsNullOrEmpty(safe))
                    {
                        dgvBudget.Rows[0].Cells[i].Value = 0;
                    }
                    if (string.IsNullOrEmpty(tag))
                    {
                        dgvBudget.Rows[1].Cells[i].Value = 0;
                    }
                    if (string.IsNullOrEmpty(act))
                    {
                        dgvBudget.Rows[2].Cells[i].Value = 0;
                    }
                    if (string.IsNullOrEmpty(gap))
                    {
                        dgvBudget.Rows[3].Cells[i].Value = 0;
                    }
                    if (string.IsNullOrEmpty(actrec))
                    {
                        dgvBudget.Rows[4].Cells[i].Value = 0;
                    }

                }
                dgvBudget.Rows.Add();
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgetyear"].Value = dgvBudget.Rows[dgvBudget.Rows.Count - 2].Cells["budgetyear"].Value;
                dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["budgettype"].Value = "Remark";
                string RemarkText(object val)
                {
                    if (val == null || val == DBNull.Value) return "";
                    if (val is decimal number) return number.ToString("0.####");
                    return val.ToString();
                }
                foreach (DataRow row in dtRemark.Rows)
                {
                    string jan = RemarkText(row["Jan"]);
                    string feb = RemarkText(row["Feb"]);
                    string mar = RemarkText(row["Mar"]);
                    string apr = RemarkText(row["Apr"]);
                    string may = RemarkText(row["May"]);
                    string jun = RemarkText(row["Jun"]);
                    string jul = RemarkText(row["Jul"]);
                    string aug = RemarkText(row["Aug"]);
                    string sep = RemarkText(row["Sep"]);
                    string oct = RemarkText(row["Oct"]);
                    string nov = RemarkText(row["Nov"]);
                    string dec = RemarkText(row["Dec"]);

                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jan"].Value = jan;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Feb"].Value = feb;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Mar"].Value = mar;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Apr"].Value = apr;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["May"].Value = may;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jun"].Value = jun;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Jul"].Value = jul;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Aug"].Value = aug;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Sep"].Value = sep;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Oct"].Value = oct;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Nov"].Value = nov;
                    dgvBudget.Rows[dgvBudget.Rows.Count - 1].Cells["Dec"].Value = dec;
                }
                foreach (DataGridViewRow row1 in dgvBudget.Rows)
                {
                  
                    row1.Cells["budgetyear"].ReadOnly = true;
                    row1.Cells["budgettype"].ReadOnly = true;
                    row1.Cells["Jan"].ReadOnly = true;
                    row1.Cells["Feb"].ReadOnly = true;
                    row1.Cells["Mar"].ReadOnly = true;
                    row1.Cells["Apr"].ReadOnly = true;
                    row1.Cells["May"].ReadOnly = true;
                    row1.Cells["Jun"].ReadOnly = true;
                    row1.Cells["Jul"].ReadOnly = true;
                    row1.Cells["Aug"].ReadOnly = true;
                    row1.Cells["Sep"].ReadOnly = true;
                    row1.Cells["Oct"].ReadOnly = true;
                    row1.Cells["Nov"].ReadOnly = true;
                    row1.Cells["Dec"].ReadOnly = true;
                }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error while fill data !" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            SetupChart();
            dgvBudget.ClearSelection();
            con.con.Close();
            Cursor = Cursors.Default;
            if (dgvBudget.Rows.Count >= 3 )
            {
                btnDelete.Enabled = true;
                btnDelete.BringToFront();
            }
            else
            {
                btnDelete.Enabled = false;
                btnDeleteGray.BringToFront();
            }
        }
    }
}
