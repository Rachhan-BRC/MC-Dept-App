using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp.Inventory.MCNM
{
    //The Export Excel button of the Inventory List and Report : one sheet per table, made like the list on screen, then Excel opens it.
    //No template. Each sheet :
    //    row 1   the title
    //    row 2   the info line (how many rows, the days, the filter, when)
    //    row 4   the column titles, with filter arrows, kept on screen while scrolling and on every printed page
    //    row 5.. the rows
    //The file is saved in Documents\Boeun Rachhan\Stock Count (Stock Count List 2026-12-03.xlsx).
    internal static class InventoryExcel
    {
        static readonly string SaveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), @"Boeun Rachhan\Stock Count");
        const int TitleRow = 1, InfoRow = 2, HeaderRow = 4, FirstDataRow = 5;

        static readonly Color TitleFore = Color.FromArgb(23, 37, 84);
        static readonly Color MutedFore = Color.FromArgb(100, 116, 139);
        static readonly Color TextFore = Color.FromArgb(30, 41, 59);
        static readonly Color HeaderBack = Color.FromArgb(239, 246, 255);
        static readonly Color HeaderFore = Color.FromArgb(30, 64, 175);
        static readonly Color AlternateBack = Color.FromArgb(248, 251, 255);
        static readonly Color LineColor = Color.FromArgb(226, 234, 247);
        static readonly Color DeletedFore = Color.FromArgb(185, 28, 28);

        public enum Kind { Text, Number, Qty, Date, DateTime }

        public class Column
        {
            public string Header;
            public Kind Kind;
            public bool Center;
            public bool Bold;
            public double MinWidth = 8;
            public double MaxWidth = 40;

            public Column(string Header, Kind Kind, bool Center, double MinWidth, double MaxWidth, bool Bold = false)
            {
                this.Header = Header;
                this.Kind = Kind;
                this.Center = Center;
                this.MinWidth = MinWidth;
                this.MaxWidth = MaxWidth;
                this.Bold = Bold;
            }
        }

        public class Sheet
        {
            public string Name;
            public string Title;
            public string Info;
            public List<Column> Columns = new List<Column>();
            public List<object[]> Rows = new List<object[]>();
            public HashSet<int> RedRows = new HashSet<int>();      //row indexes (in Rows) written in red : a deleted label
        }

        //Makes the workbook, saves it and shows Excel. Any problem (Excel not installed ...) is thrown to the caller.
        public static void Open(string FileName, IList<Sheet> Sheets)
        {
            Excel.Application excelApp = null;
            Excel.Workbook Book = null;
            List<object> Used = new List<object>();     //every COM object taken from the workbook, released at the end
            try
            {
                excelApp = new Excel.Application();
                excelApp.ScreenUpdating = false;
                Excel.Workbooks Books = excelApp.Workbooks;
                Used.Add(Books);
                Book = Books.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                Excel.Sheets All = Book.Worksheets;
                Used.Add(All);

                for (int i = 0; i < Sheets.Count; i++)
                {
                    Excel.Worksheet Ws;
                    if (i == 0)
                        Ws = (Excel.Worksheet)All[1];
                    else
                    {
                        Excel.Worksheet After = (Excel.Worksheet)All[All.Count];
                        Used.Add(After);
                        Ws = (Excel.Worksheet)All.Add(Type.Missing, After);
                    }
                    Used.Add(Ws);
                    Ws.Name = SheetName(Sheets[i].Name);
                    Fill(Used, Ws, Sheets[i]);
                    Ws.Activate();
                    SetWindow(Used, Book, HeaderRow);
                    SetPage(Used, excelApp, Ws, HeaderRow);
                }
                Excel.Worksheet First = (Excel.Worksheet)All[1];
                Used.Add(First);
                First.Activate();

                excelApp.ScreenUpdating = true;
                SaveWorkbook(excelApp, SaveFolder, FileName);      //not saved (folder not writable ...) : it is still shown, as Book1
                excelApp.Visible = true;
            }
            catch
            {
                try { if (Book != null) Book.Close(false); } catch (COMException) { }
                try { if (excelApp != null) excelApp.Quit(); } catch (COMException) { }
                throw;
            }
            finally
            {
                foreach (object Item in Used)
                    Marshal.ReleaseComObject(Item);
                if (Book != null)
                    Marshal.ReleaseComObject(Book);
                if (excelApp != null)
                    Marshal.ReleaseComObject(excelApp);
            }
        }

        //One row per label (rows of MCNMInventoryData.Load), the same in the List and in the Report : a deleted label is written in red
        public static Sheet LabelsSheet(string Name, string Title, string Info, IEnumerable<System.Data.DataRow> Rows)
        {
            Sheet S = new Sheet { Name = Name, Title = Title, Info = Info };
            S.Columns.Add(new Column("Label No", Kind.Text, true, 9, 12));
            S.Columns.Add(new Column("Count date", Kind.DateTime, true, 15, 17));
            S.Columns.Add(new Column("Code", Kind.Text, false, 10, 20, true));
            S.Columns.Add(new Column("Name", Kind.Text, false, 16, 45));
            S.Columns.Add(new Column("Maker", Kind.Text, false, 8, 20));
            S.Columns.Add(new Column("Type", Kind.Text, false, 9, 16));
            S.Columns.Add(new Column("Breakdown", Kind.Text, false, 12, 40));
            S.Columns.Add(new Column("Qty", Kind.Qty, false, 9, 16, true));
            S.Columns.Add(new Column("Unit", Kind.Text, true, 6, 8));
            S.Columns.Add(new Column("Remark", Kind.Text, false, 10, 40));
            S.Columns.Add(new Column("Counted by", Kind.Text, false, 10, 20));
            S.Columns.Add(new Column("Status", Kind.Text, true, 8, 10));
            S.Columns.Add(new Column("Last change by", Kind.Text, false, 10, 20));
            S.Columns.Add(new Column("Last change", Kind.DateTime, true, 15, 17));
            foreach (System.Data.DataRow Row in Rows)
            {
                bool Deleted = string.Equals(Convert.ToString(Row["Status"]).Trim(), MCNMInventoryData.StatusDeleted, StringComparison.OrdinalIgnoreCase);
                if (Deleted)
                    S.RedRows.Add(S.Rows.Count);
                S.Rows.Add(new object[]
                {
                    MCNMInventoryData.LabelText(Row["ID"]), Row["RegDate"], Text(Row["Code"]), Text(Row["Name"]), Text(Row["Maker"]), Text(Row["Type"]),
                    Text(Row["Summary"]), Row["Qty"], Text(Row["Unit"]), Text(Row["Remark"]), Text(Row["RegBy"]), Text(Row["Status"]),
                    Text(Row["UpdateBy"]), Row["UpdateDate"]
                });
            }
            return S;
        }

        private static string Text(object Value)
        {
            return Value == null || Value is DBNull ? "" : Convert.ToString(Value, CultureInfo.InvariantCulture).Trim();
        }

        private static string SheetName(string Name)
        {
            string Clean = (Name ?? "Sheet").Trim();
            foreach (char C in new[] { '\\', '/', '?', '*', '[', ']', ':' })
                Clean = Clean.Replace(C, ' ');
            return Clean.Length > 31 ? Clean.Substring(0, 31) : (Clean.Length == 0 ? "Sheet" : Clean);
        }

        //A for 0, B for 1 ... AA for 26 (also used by InventoryReportExcel)
        internal static string Letter(int Index)
        {
            string Result = "";
            int N = Index + 1;
            while (N > 0)
            {
                int R = (N - 1) % 26;
                Result = (char)('A' + R) + Result;
                N = (N - 1) / 26;
            }
            return Result;
        }

        private static void Fill(List<object> Used, Excel.Worksheet Ws, Sheet S)
        {
            int ColCount = S.Columns.Count;
            int Count = S.Rows.Count;
            int LastRow = Count > 0 ? FirstDataRow + Count - 1 : HeaderRow;
            string Last = Letter(ColCount - 1);

            Excel.Range Cells = Ws.Cells;
            Used.Add(Cells);
            Excel.Font AllFont = FontOf(Used, Cells);
            AllFont.Name = "Segoe UI";
            AllFont.Size = 10;
            AllFont.Color = ColorTranslator.ToOle(TextFore);

            Excel.Range Title = Range(Used, Ws, "A" + TitleRow);
            Title.Value2 = S.Title;
            Excel.Font TitleFont = FontOf(Used, Title);
            TitleFont.Size = 16;
            TitleFont.Bold = true;
            TitleFont.Color = ColorTranslator.ToOle(TitleFore);
            Title.RowHeight = 26;

            Excel.Range InfoCell = Range(Used, Ws, "A" + InfoRow);
            InfoCell.Value2 = TextValue(S.Info);
            Excel.Font InfoFont = FontOf(Used, InfoCell);
            InfoFont.Size = 9;
            InfoFont.Color = ColorTranslator.ToOle(MutedFore);

            Excel.Range Header = Range(Used, Ws, "A" + HeaderRow + ":" + Last + HeaderRow);
            object[,] HeaderValues = new object[1, ColCount];
            for (int c = 0; c < ColCount; c++)
                HeaderValues[0, c] = S.Columns[c].Header;
            Header.Value2 = HeaderValues;
            Header.RowHeight = 28;
            Header.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;
            Interior(Used, Header).Color = ColorTranslator.ToOle(HeaderBack);
            Excel.Font HeaderFont = FontOf(Used, Header);
            HeaderFont.Bold = true;
            HeaderFont.Color = ColorTranslator.ToOle(HeaderFore);

            if (Count > 0)
            {
                object[,] Values = new object[Count, ColCount];
                List<int> Alternate = new List<int>();
                List<int> Red = new List<int>();
                for (int i = 0; i < Count; i++)
                {
                    object[] Row = S.Rows[i];
                    for (int c = 0; c < ColCount; c++)
                        Values[i, c] = CellValue(S.Columns[c].Kind, c < Row.Length ? Row[c] : null);
                    if (i % 2 == 1)
                        Alternate.Add(FirstDataRow + i);
                    if (S.RedRows.Contains(i))
                        Red.Add(FirstDataRow + i);
                }
                Excel.Range Data = Range(Used, Ws, "A" + FirstDataRow + ":" + Last + LastRow);
                Data.Value2 = Values;
                Data.RowHeight = 22;
                Data.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                for (int c = 0; c < ColCount; c++)
                {
                    Column Col = S.Columns[c];
                    Excel.Range Body = Range(Used, Ws, Letter(c) + FirstDataRow + ":" + Letter(c) + LastRow);
                    if (Col.Kind == Kind.Date)
                        Body.NumberFormat = "[$-409]dd-mmm-yy";
                    else if (Col.Kind == Kind.DateTime)
                        Body.NumberFormat = "[$-409]dd-mmm-yy hh:mm";
                    else if (Col.Kind == Kind.Qty)
                        Body.NumberFormat = "#,##0.##;-#,##0.##;0";
                    else if (Col.Kind == Kind.Number)
                        Body.NumberFormat = "#,##0";
                    if (Col.Bold)
                        FontOf(Used, Body).Bold = true;
                }

                ForRows(Used, Ws, "A", Last, Alternate, R => Interior(Used, R).Color = ColorTranslator.ToOle(AlternateBack));
                ForRows(Used, Ws, "A", Last, Red, R => FontOf(Used, R).Color = ColorTranslator.ToOle(DeletedFore));
            }

            for (int c = 0; c < ColCount; c++)
            {
                Excel.Range Column = Range(Used, Ws, Letter(c) + HeaderRow + ":" + Letter(c) + LastRow);
                Column.HorizontalAlignment = S.Columns[c].Center ? Excel.XlHAlign.xlHAlignCenter
                                           : (S.Columns[c].Kind == Kind.Qty || S.Columns[c].Kind == Kind.Number) ? Excel.XlHAlign.xlHAlignRight
                                           : Excel.XlHAlign.xlHAlignLeft;
                Column.IndentLevel = S.Columns[c].Center ? 0 : 1;
            }

            Excel.Range Table = Range(Used, Ws, "A" + HeaderRow + ":" + Last + LastRow);
            Excel.Borders Lines = Table.Borders;
            Used.Add(Lines);
            foreach (Excel.XlBordersIndex Edge in new[] { Excel.XlBordersIndex.xlEdgeTop, Excel.XlBordersIndex.xlEdgeBottom,
                                                          Excel.XlBordersIndex.xlEdgeLeft, Excel.XlBordersIndex.xlEdgeRight,
                                                          Excel.XlBordersIndex.xlInsideHorizontal })
            {
                if (Edge == Excel.XlBordersIndex.xlInsideHorizontal && Count == 0)
                    continue;
                Excel.Border Line = Lines[Edge];
                Used.Add(Line);
                Line.LineStyle = Excel.XlLineStyle.xlContinuous;
                Line.Weight = Excel.XlBorderWeight.xlThin;
                Line.Color = ColorTranslator.ToOle(LineColor);
            }
            Table.AutoFilter(1, Type.Missing, Excel.XlAutoFilterOperator.xlAnd, Type.Missing, true);

            Excel.Range Columns = Table.Columns;
            Used.Add(Columns);
            Columns.AutoFit();
            for (int c = 0; c < ColCount; c++)
            {
                Excel.Range Whole = Range(Used, Ws, Letter(c) + ":" + Letter(c));
                double Width = Convert.ToDouble(Whole.ColumnWidth, CultureInfo.InvariantCulture) + 2;
                Whole.ColumnWidth = Math.Max(S.Columns[c].MinWidth, Math.Min(S.Columns[c].MaxWidth, Width));
            }
        }

        private static object CellValue(Kind Kind, object Value)
        {
            if (Value == null || Value is DBNull)
                return null;
            switch (Kind)
            {
                case Kind.Date:
                    return Value is DateTime ? (object)((DateTime)Value).Date.ToOADate() : null;
                case Kind.DateTime:
                    return Value is DateTime ? (object)((DateTime)Value).ToOADate() : null;
                case Kind.Number:
                case Kind.Qty:
                    return Convert.ToDouble(Value, CultureInfo.InvariantCulture);
                default:
                    return TextValue(Convert.ToString(Value, CultureInfo.InvariantCulture));
            }
        }

        #region Helpers (from the QC app : Master Sample\StockListExcel and SampleLabelExcel)

        //No grid lines (the list has none), the title rows stay on screen while scrolling. Only niceties : a problem is ignored.
        internal static void SetWindow(List<object> Used, Excel.Workbook xlWorkBook, int HeaderRow)
        {
            try
            {
                Excel.Windows Windows = xlWorkBook.Windows;
                Used.Add(Windows);
                Excel.Window Win = Windows[1];
                Used.Add(Win);
                Win.DisplayGridlines = false;
                Win.SplitColumn = 0;
                Win.SplitRow = HeaderRow;
                Win.FreezePanes = true;
            }
            catch (COMException)
            {
            }
        }

        //Printed landscape, as wide as one page, the column titles on every page. Only niceties : a PC without a printer can refuse them.
        internal static void SetPage(List<object> Used, Excel.Application excelApp, Excel.Worksheet Ws, int HeaderRow)
        {
            bool Paused = false;
            try
            {
                try { excelApp.PrintCommunication = false; Paused = true; } catch (COMException) { }      //much faster (Excel 2010 and later)
                Excel.PageSetup Page = Ws.PageSetup;
                Used.Add(Page);
                Page.Orientation = Excel.XlPageOrientation.xlLandscape;
                Page.Zoom = false;
                Page.FitToPagesWide = 1;
                Page.FitToPagesTall = false;
                Page.PrintTitleRows = "$" + HeaderRow + ":$" + HeaderRow;
                Page.CenterHorizontally = true;
                Page.LeftMargin = excelApp.InchesToPoints(0.4);
                Page.RightMargin = excelApp.InchesToPoints(0.4);
                Page.TopMargin = excelApp.InchesToPoints(0.5);
                Page.BottomMargin = excelApp.InchesToPoints(0.6);
                Page.CenterFooter = "Page &P of &N";
            }
            catch (COMException)
            {
            }
            finally
            {
                if (Paused)
                    try { excelApp.PrintCommunication = true; } catch (COMException) { }
            }
        }

        internal static Excel.Range Range(List<object> Used, Excel.Worksheet Ws, string Address)
        {
            Excel.Range R = Ws.Range[Address];
            Used.Add(R);
            return R;
        }

        internal static Excel.Font FontOf(List<object> Used, Excel.Range R)
        {
            Excel.Font F = R.Font;
            Used.Add(F);
            return F;
        }

        internal static Excel.Interior Interior(List<object> Used, Excel.Range R)
        {
            Excel.Interior I = R.Interior;
            Used.Add(I);
            return I;
        }

        //Applies a format to the cells of these rows in the columns From..To in as few calls as possible : following rows are joined
        //(H5:H9), and the parts go together in addresses of up to 250 characters (Excel refuses an address longer than 255).
        internal static void ForRows(List<object> Used, Excel.Worksheet Ws, string From, string To, List<int> SheetRows, Action<Excel.Range> Apply)
        {
            StringBuilder Address = new StringBuilder();
            int i = 0;
            while (i < SheetRows.Count)
            {
                int First = SheetRows[i];
                int End = First;
                while (i + 1 < SheetRows.Count && SheetRows[i + 1] == End + 1)
                {
                    End++;
                    i++;
                }
                i++;

                string Part = From + First + ":" + To + End;
                if (Address.Length > 0 && Address.Length + 1 + Part.Length > 250)
                {
                    Apply(Range(Used, Ws, Address.ToString()));
                    Address.Clear();
                }
                if (Address.Length > 0)
                    Address.Append(',');
                Address.Append(Part);
            }
            if (Address.Length > 0)
                Apply(Range(Used, Ws, Address.ToString()));
        }

        //What a text cell gets. A whole number such as 8838 is written as a number (it looks the same, and Excel shows no green
        //"number stored as text" corner). Anything else is written as text (the ' in front is not shown) : 0123 keeps its 0,
        //1-2 is not made a date, =A1 is not made a formula.
        internal static object TextValue(string Text)
        {
            Text = (Text ?? "").Trim();
            if (Text.Length == 0)
                return null;

            int Number;
            if (int.TryParse(Text, NumberStyles.None, CultureInfo.InvariantCulture, out Number) &&
                Number.ToString(CultureInfo.InvariantCulture) == Text)
                return (double)Number;
            return "'" + Text;
        }

        //Saves the active workbook as Name.xlsx in the folder. An older file of the same name is replaced; one that is open in Excel
        //gets " (2)", " (3)" ... Null when it could not be saved.
        internal static string SaveWorkbook(Excel.Application excelApp, string Folder, string Name)
        {
            Excel.Workbook xlWorkBook = excelApp.ActiveWorkbook;
            try
            {
                Directory.CreateDirectory(Folder);
                excelApp.DisplayAlerts = false;                 //no "replace the existing file?" question
                for (int Copy = 1; Copy <= 20; Copy++)
                {
                    string FullPath = Path.Combine(Folder, Name + (Copy == 1 ? "" : " (" + Copy + ")") + ".xlsx");
                    try
                    {
                        xlWorkBook.SaveAs(FullPath, Excel.XlFileFormat.xlOpenXMLWorkbook);
                        return FullPath;
                    }
                    catch (COMException)
                    {
                        //the file of that name is open in another Excel : try the next name
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                if (ex is IOException || ex is UnauthorizedAccessException || ex is COMException || ex is NotSupportedException)
                    return null;
                throw;
            }
            finally
            {
                try { excelApp.DisplayAlerts = true; } catch (COMException) { }
                Marshal.ReleaseComObject(xlWorkBook);
            }
        }

        #endregion
    }
}
