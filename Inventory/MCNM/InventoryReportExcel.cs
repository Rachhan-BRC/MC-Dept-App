using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp.Inventory.MCNM
{
    //Export Excel of the Inventory Report (MCNMInventoryReportForm), made like the RM warehouse report : the Excel template
    //Template\MCNMInventoryReportTemplate.xlsx (in the folder of the application, like the label template) looks like the form :
    //  sheet "Inv vs OBS"          title, Date & Time line (name ReportInfo), the 4 tiles Total RM / Matching / Over / Minus,
    //                              table tbInvVsOBS : No, Item Code, Item Name, Maker, RM Type, Inventory Qty, OBS Qty, GAP
    //  sheet "All-Inventory Data"  title, info line (name LabelInfo), table tbLabelData : one row per label, a deleted one in pink
    //  sheet "Tiles" (hidden)      the numbers of the tiles, counted from tbInvVsOBS by formulas (names TileMatching ...)
    //The template can be changed in Excel (colours, titles, widths, a column added at the end of a table, as a Remark ...) as long as
    //the two tables keep their names and their first columns. The program only writes the rows of the tables and the named cells.
    //The workbook is saved in Documents\Boeun Rachhan\Stock Count, then shown.
    internal static class InventoryReportExcel
    {
        public const string TemplateFile = @"Template\MCNMInventoryReportTemplate.xlsx";
        static readonly string SaveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), @"Boeun Rachhan\Stock Count");
        const string CompareTable = "tbInvVsOBS", LabelTable = "tbLabelData";
        const string QtyFormat = "#,##0", FractionFormat = "#,##0.0#";

        //What the report writes : the rows as on the form, every code and every label (not only the ones of the search)
        internal class Report
        {
            public string Info = "";                //ReportInfo : Date & Time of the calculation, OBS ...
            public string LabelInfo = "";           //LabelInfo
            public bool ObsRead;                    //false : the tiles show ? (there is no GAP)
            public readonly List<object[]> Compare = new List<object[]>();    //ItemCode, ItemName, Maker, RMType, Inventory, OBS, GAP (decimal or null)
            public readonly List<DataRow> Labels = new List<DataRow>();        //rows of MCNMInventoryData.LoadAll, in the order to write
        }

        public static void Open(Report R, string FileName)
        {
            Make(R, SaveFolder, FileName, true);
        }

        //Show false : Excel is closed once the file is saved (a test of the template). Returns the file saved, null if it could not be.
        //Any problem (no template, Excel not installed ...) is thrown to the caller.
        internal static string Make(Report R, string Folder, string FileName, bool Show)
        {
            string TemplatePath = Path.Combine(Environment.CurrentDirectory, TemplateFile);
            if (!File.Exists(TemplatePath))
                throw new FileNotFoundException("The template " + TemplateFile + " was not found.\nPut " + Path.GetFileName(TemplateFile) +
                                                " in the Template folder of the application.", TemplatePath);

            Excel.Application excelApp = null;
            Excel.Workbook Book = null;
            List<object> Used = new List<object>();     //every COM object taken from the workbook, released at the end
            try
            {
                excelApp = new Excel.Application { Visible = false, DisplayAlerts = false, ScreenUpdating = false };
                Excel.Workbooks Books = excelApp.Workbooks;
                Used.Add(Books);
                Book = Books.Add(TemplatePath);

                //Inv vs OBS : No, Item Code, Item Name, Maker, RM Type, Inventory Qty, OBS Qty, GAP
                List<object[]> Rows = new List<object[]>();
                foreach (object[] Item in R.Compare)
                {
                    Rows.Add(new object[]
                    {
                        (double)(Rows.Count + 1), Text(Item[0]), Text(Item[1]), Text(Item[2]), Text(Item[3]), Qty(Item[4]), Qty(Item[5]), Qty(Item[6])
                    });
                }
                FillTable(Used, Table(Used, Book, CompareTable), Rows, new[] { 5, 6, 7 });

                //All-Inventory Data : No, Label No, Item Code, Item Name, Inventory Qty, Summary Qty, Status, Register Date / By, Update Date / By
                Rows = new List<object[]>();
                foreach (DataRow Row in R.Labels)
                {
                    Rows.Add(new object[]
                    {
                        (double)(Rows.Count + 1), MCNMInventoryData.LabelText(Row["ID"]), Text(Row["Code"]), Text(Row["Name"]), Qty(Row["Qty"]),
                        Text(Str(Row["Summary"]).Replace("*", "x")), Str(Row["Status"]), Date(Row["RegDate"]), Str(Row["RegBy"]),
                        Date(Row["UpdateDate"]), Str(Row["UpdateBy"])
                    });
                }
                FillTable(Used, Table(Used, Book, LabelTable), Rows, new[] { 4 });

                SetNamed(Used, Book, "ReportInfo", R.Info);
                SetNamed(Used, Book, "LabelInfo", R.LabelInfo);
                if (!R.ObsRead)
                {
                    //No GAP : the tiles would count 0 everywhere
                    foreach (string Tile in new[] { "TileMatching", "TileOver", "TileMinus" })
                    {
                        SetNamed(Used, Book, Tile, "?");
                        SetNamed(Used, Book, Tile + "Rate", "");
                    }
                }

                Excel.Sheets All = Book.Worksheets;
                Used.Add(All);
                Excel.Worksheet First = (Excel.Worksheet)All[1];
                Used.Add(First);
                First.Activate();

                excelApp.ScreenUpdating = true;
                string Saved = InventoryExcel.SaveWorkbook(excelApp, Folder, FileName);      //not saved (folder not writable ...) : it is still shown, as a new book
                if (Show)
                {
                    excelApp.Visible = true;
                    excelApp.UserControl = true;
                }
                else
                {
                    Book.Close(false);
                    excelApp.Quit();
                }
                return Saved;
            }
            catch
            {
                try { if (Book != null) Book.Close(false); } catch (COMException) { }
                try { if (excelApp != null) excelApp.Quit(); } catch (COMException) { }
                throw;
            }
            finally
            {
                for (int i = Used.Count - 1; i >= 0; i--)
                    Marshal.ReleaseComObject(Used[i]);
                if (Book != null)
                    Marshal.ReleaseComObject(Book);
                if (excelApp != null)
                    Marshal.ReleaseComObject(excelApp);
            }
        }

        //The table of that name, on whichever sheet it is
        private static Excel.ListObject Table(List<object> Used, Excel.Workbook Book, string Name)
        {
            Excel.Sheets Sheets = Book.Worksheets;
            Used.Add(Sheets);
            for (int s = 1; s <= Sheets.Count; s++)
            {
                Excel.Worksheet Ws = (Excel.Worksheet)Sheets[s];
                Used.Add(Ws);
                Excel.ListObjects Lists = Ws.ListObjects;
                Used.Add(Lists);
                for (int t = 1; t <= Lists.Count; t++)
                {
                    Excel.ListObject List = Lists[t];
                    Used.Add(List);
                    if (string.Equals(List.Name, Name, StringComparison.OrdinalIgnoreCase))
                        return List;
                }
            }
            throw new InvalidOperationException("The table " + Name + " is not in the template " + TemplateFile + ".\n" +
                                                "Its name must stay " + Name + " (Excel : Table Design > Table Name).");
        }

        //The table gets one row per item (one empty row when there is none), the values go in its first columns in one go.
        //The table style, the colours of GAP / Status and the column formats of the template apply to the new rows.
        //Qty columns : 1,234 ; a qty with a fraction gets 1,234.5 (the format #,##0.## would show "1,234." for a whole number).
        private static void FillTable(List<object> Used, Excel.ListObject List, List<object[]> Rows, int[] QtyColumns)
        {
            Excel.Range Header = List.HeaderRowRange;
            Used.Add(Header);
            Excel.Worksheet Ws = Header.Worksheet;
            Used.Add(Ws);
            int Top = Header.Row, Left = Header.Column;
            int ColCount = Header.Columns.Count;
            int Width = Rows.Count == 0 ? 0 : Math.Min(Rows[0].Length, ColCount);

            Excel.Range Body = List.DataBodyRange;
            if (Body != null)
            {
                Used.Add(Body);
                Body.ClearContents();
            }
            Excel.Range NewRange = Area(Used, Ws, Top, Left, Top + Math.Max(Rows.Count, 1), Left + ColCount - 1);
            List.Resize(NewRange);
            if (Width == 0)
                return;

            object[,] Values = new object[Rows.Count, Width];
            for (int i = 0; i < Rows.Count; i++)
            {
                for (int c = 0; c < Width; c++)
                    Values[i, c] = Rows[i][c];
            }
            Excel.Range Data = Area(Used, Ws, Top + 1, Left, Top + Rows.Count, Left + Width - 1);
            Data.Value2 = Values;

            foreach (int c in QtyColumns)
            {
                if (c >= Width)
                    continue;
                string Letter = InventoryExcel.Letter(Left - 1 + c);
                Excel.Range Column = InventoryExcel.Range(Used, Ws, Letter + (Top + 1) + ":" + Letter + (Top + Rows.Count));
                Column.NumberFormat = QtyFormat;
                List<int> Fractions = new List<int>();
                for (int i = 0; i < Rows.Count; i++)
                {
                    if (Rows[i][c] is double && (double)Rows[i][c] % 1 != 0)
                        Fractions.Add(Top + 1 + i);
                }
                InventoryExcel.ForRows(Used, Ws, Letter, Letter, Fractions, Cells => Cells.NumberFormat = FractionFormat);
            }
        }

        private static Excel.Range Area(List<object> Used, Excel.Worksheet Ws, int Row1, int Col1, int Row2, int Col2)
        {
            Excel.Range Cells = Ws.Cells;
            Used.Add(Cells);
            Excel.Range From = (Excel.Range)Cells[Row1, Col1];
            Used.Add(From);
            Excel.Range To = (Excel.Range)Cells[Row2, Col2];
            Used.Add(To);
            Excel.Range R = Ws.Range[From, To];
            Used.Add(R);
            return R;
        }

        //A named cell of the template (ReportInfo, TileMatching ...). A name removed from the template is left out.
        private static void SetNamed(List<object> Used, Excel.Workbook Book, string Name, object Value)
        {
            try
            {
                Excel.Names Names = Book.Names;
                Used.Add(Names);
                Excel.Name N = Names.Item(Name, Type.Missing, Type.Missing);
                Used.Add(N);
                Excel.Range Cell = N.RefersToRange;
                Used.Add(Cell);
                Cell.Value2 = Value;
            }
            catch (COMException)
            {
            }
        }

        private static object Qty(object Value)
        {
            return Value == null || Value is DBNull ? null : (object)Convert.ToDouble(Value, CultureInfo.InvariantCulture);
        }

        private static object Date(object Value)
        {
            return Value is DateTime ? (object)((DateTime)Value).ToOADate() : null;
        }

        //0206 keeps its 0, 1-2 is not made a date
        private static object Text(object Value)
        {
            return InventoryExcel.TextValue(Str(Value));
        }

        private static string Str(object Value)
        {
            return Value == null || Value is DBNull ? "" : Convert.ToString(Value, CultureInfo.InvariantCulture).Trim();
        }
    }
}
