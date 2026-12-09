using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace MachineDeptApp.Inventory.MCNM
{
    //The label of a counted lot, printed from the Excel template Template\MCNMInventoryTemplate.xlsx (sheet Inventory_Label).
    //The layout, the fonts, the BC39 barcode font, the Approved / Confirmed / Checked boxes and the page setup (A6 landscape)
    //all live in the template, so they are changed in Excel, not here. The program makes a new workbook from the template
    //(the template file is never changed), writes the label in the cells below, prints it with Excel hidden, and closes it unsaved.
    //    B1   count date                     D2   Label No (NM015)              A3   barcode *NM015/0324* (BC39 font)
    //    D7   material code                  D9   description (name)            D11  type          D13  maker
    //    D16  qty                            E16  unit                          F16  ( count breakdown )
    //A field moved to another cell in the template : change its cell here.
    //The barcode is what the Edit / Delete form scans (MCNMInventoryData.TryParseLabelBarcode).
    internal static class InventoryLabelPrinter
    {
        public class LabelInfo
        {
            public int LabelNo;
            public string Code = "";
            public string Name = "";
            public string Maker = "";
            public string Type = "";
            public string Unit = "";
            public string Summary = "";
            public decimal Qty;
            public string CountedBy = "";
            public DateTime CountDate = DateTime.Now;
        }

        public const string TemplateFile = @"Template\MCNMInventoryTemplate.xlsx";       //in the folder of the application, like the other templates
        const string SheetName = "Inventory_Label";
        const string CellDate = "B1";
        const string CellLabelNo = "D2";
        const string CellBarcode = "A3";
        const string CellCode = "D7";
        const string CellName = "D9";
        const string CellType = "D11";
        const string CellMaker = "D13";
        const string CellQty = "D16";
        const string CellUnit = "E16";
        const string CellSummary = "F16";

        //The copies of the "ព្រីនឡាប៊ែល" box : 2 when a form opens, 1 to MaxCopies
        public const int DefaultCopies = 2;
        public const int MaxCopies = 10;

        //Prints the label Copies times on the default printer, or on the printer (and copies) the user picks when AskPrinter is true.
        //False when the user cancelled the printer choice. Any problem (no printer, template missing, Excel ...) is thrown to the caller.
        public static bool Print(LabelInfo Label, bool AskPrinter, IWin32Window Owner, int Copies = 1)
        {
            Copies = Math.Max(1, Math.Min(MaxCopies, Copies));
            string Printer = null;
            if (AskPrinter)
            {
                using (PrintDialog Dlg = new PrintDialog { UseEXDialog = true, AllowSomePages = false, AllowPrintToFile = false })
                {
                    Dlg.PrinterSettings.Copies = (short)Copies;
                    if (Dlg.ShowDialog(Owner) != DialogResult.OK)
                        return false;
                    Printer = Dlg.PrinterSettings.PrinterName;
                    Copies = Math.Max(1, Math.Min(MaxCopies, (int)Dlg.PrinterSettings.Copies));
                }
            }
            else
            {
                PrinterSettings Default = new PrinterSettings();
                if (!Default.IsValid)
                    throw new InvalidPrinterException(Default);
            }

            Cursor Old = Cursor.Current;
            Cursor.Current = Cursors.WaitCursor;           //Excel takes a few seconds to start
            try
            {
                PrintOut(Label, Copies, Printer, null);
            }
            finally
            {
                Cursor.Current = Old;
            }
            return true;
        }

        //Fills a workbook made from the template and prints it Copies times. Printer null : the default printer.
        //ToFile : one print goes to that file instead (a test with the "Microsoft Print to PDF" printer gives a PDF of the label).
        internal static void PrintOut(LabelInfo Label, int Copies, string Printer, string ToFile)
        {
            string TemplatePath = Path.Combine(Environment.CurrentDirectory, TemplateFile);
            if (!File.Exists(TemplatePath))
                throw new FileNotFoundException("The template " + TemplateFile + " was not found.\nPut " + Path.GetFileName(TemplateFile) +
                                                " in the Template folder of the application.", TemplatePath);

            Excel.Application excelApp = null;
            Excel.Workbook xlWorkBook = null;
            Excel.Worksheet worksheet = null;
            List<object> Used = new List<object>();     //every Range taken from the sheet, released at the end
            try
            {
                excelApp = new Excel.Application { Visible = false, DisplayAlerts = false, ScreenUpdating = false };
                excelApp.AskToUpdateLinks = false;          //the template's VLOOKUP to another workbook is written over below
                xlWorkBook = excelApp.Workbooks.Add(TemplatePath);
                worksheet = SheetOf(xlWorkBook);

                SetDate(Used, worksheet, CellDate, Label.CountDate);
                SetText(Used, worksheet, CellLabelNo, MCNMInventoryData.LabelText(Label.LabelNo));
                SetText(Used, worksheet, CellBarcode, "*" + MCNMInventoryData.LabelBarcode(Label.LabelNo, Label.Code) + "*");   //the BC39 font needs the stars
                SetText(Used, worksheet, CellCode, Label.Code);
                SetText(Used, worksheet, CellName, Label.Name);
                SetText(Used, worksheet, CellType, Label.Type);
                SetText(Used, worksheet, CellMaker, Label.Maker);
                Excel.Range Qty = SetText(Used, worksheet, CellQty, MCNMInventoryData.FormatQty(Label.Qty));
                Qty.ShrinkToFit = true;                     //a long qty (2,391.75) gets smaller instead of pushing the unit
                SetText(Used, worksheet, CellUnit, Label.Unit);
                Excel.Range Summary = SetText(Used, worksheet, CellSummary, Label.Summary.Length == 0 ? "" : "( " + Label.Summary.Replace("*", "x") + " )");
                Summary.ShrinkToFit = true;                 //a long breakdown gets smaller instead of being cut

                //One print job per copy : some printer drivers (and the PDF printer) print only one when asked for copies
                if (ToFile != null)
                    worksheet.PrintOut(ActivePrinter: Printer, PrintToFile: true, PrToFileName: ToFile);
                else
                {
                    for (int Copy = 1; Copy <= Copies; Copy++)
                    {
                        if (Printer != null)
                            worksheet.PrintOut(ActivePrinter: Printer);
                        else
                            worksheet.PrintOut();
                    }
                }
            }
            finally
            {
                foreach (object Item in Used)
                    Marshal.ReleaseComObject(Item);
                if (worksheet != null)
                    Marshal.ReleaseComObject(worksheet);
                if (xlWorkBook != null)
                {
                    try { xlWorkBook.Close(false); } catch (COMException) { }
                    Marshal.ReleaseComObject(xlWorkBook);
                }
                if (excelApp != null)
                {
                    try { excelApp.Quit(); } catch (COMException) { }
                    Marshal.ReleaseComObject(excelApp);
                }
            }
        }

        //The label sheet of the template (the first sheet when it was renamed)
        private static Excel.Worksheet SheetOf(Excel.Workbook xlWorkBook)
        {
            for (int i = 1; i <= xlWorkBook.Worksheets.Count; i++)
            {
                Excel.Worksheet Sheet = (Excel.Worksheet)xlWorkBook.Worksheets[i];
                if (string.Equals(Sheet.Name, SheetName, StringComparison.OrdinalIgnoreCase))
                    return Sheet;
                Marshal.ReleaseComObject(Sheet);
            }
            return (Excel.Worksheet)xlWorkBook.Worksheets[1];
        }

        //Writes the text in the cell (the first cell of a merged cell) as text : 0324 stays 0324
        private static Excel.Range SetText(List<object> Used, Excel.Worksheet Sheet, string Address, string Text)
        {
            Excel.Range Cell = Sheet.Range[Address];
            Used.Add(Cell);
            Cell.NumberFormat = "@";
            Cell.Value2 = Text ?? "";
            return Cell;
        }

        //Writes the date in the cell : it keeps the date format of the template
        private static void SetDate(List<object> Used, Excel.Worksheet Sheet, string Address, DateTime Value)
        {
            Excel.Range Cell = Sheet.Range[Address];
            Used.Add(Cell);
            Cell.Value2 = Value.ToOADate();
        }
    }
}
