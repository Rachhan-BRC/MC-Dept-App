using System;
using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using MachineDeptApp.MsgClass;

namespace MachineDeptApp.Inventory.MCNM
{
    //Print of a row (the lists) and the Delete of a scanned label (MCNMInventoryScanEditForm)
    internal static class InventoryRowActions
    {
        public static InventoryLabelPrinter.LabelInfo LabelOf(DataRow Row)
        {
            return new InventoryLabelPrinter.LabelInfo
            {
                LabelNo = Convert.ToInt32(Row["ID"]),
                Code = Convert.ToString(Row["Code"]).Trim(),
                Name = Convert.ToString(Row["Name"]).Trim(),
                Maker = Convert.ToString(Row["Maker"]).Trim(),
                Type = Convert.ToString(Row["Type"]).Trim(),
                Unit = Convert.ToString(Row["Unit"]).Trim(),
                Summary = Convert.ToString(Row["Summary"]).Trim(),
                Qty = Convert.ToDecimal(Row["Qty"], CultureInfo.InvariantCulture),
                CountedBy = Convert.ToString(Row["RegBy"]).Trim(),
                CountDate = Convert.ToDateTime(Row["RegDate"])
            };
        }

        //Prints the label Copies times; a printer problem is shown and gives false. AskPrinter : the printer dialog first (a reprint).
        public static bool TryPrint(IWin32Window Owner, InventoryLabelPrinter.LabelInfo Label, bool AskPrinter, int Copies = 1)
        {
            try
            {
                return InventoryLabelPrinter.Print(Label, AskPrinter, Owner, Copies);
            }
            catch (Exception ex)
            {
                string Why = ex is InvalidPrinterException ? "No printer is set up on this PC (or the default printer is not available)."
                           : ex is System.Runtime.InteropServices.COMException ? "Excel could not print the label : " + ex.Message
                           : ex.Message;
                new ErrorMsgClass
                {
                    AlertText = "ព្រីនឡាប៊ែលមិនបានទេ។\n(Label " + MCNMInventoryData.LabelText(Label.LabelNo) + " was not printed.)\n\n" + Why
                }.ShowingMsg();
                return false;
            }
        }

        //Asks first (Enter = No), then marks the label Deleted. True when the list must be read again.
        public static bool Delete(Form Owner, MCNMInventoryData DB, DataRow Row)
        {
            int ID = Convert.ToInt32(Row["ID"]);
            QuestionMsgClass QMsg = new QuestionMsgClass
            {
                MsgIcon = MessageBoxIcon.Warning,
                DefaultButton = MessageBoxDefaultButton.Button2,
                QAText = "តើអ្នកចង់លុបឡាប៊ែលលេខ " + MCNMInventoryData.LabelText(ID) + " មែនទេ?\n(Delete label " + MCNMInventoryData.LabelText(ID) + "?)\n\n" +
                         Convert.ToString(Row["Code"]).Trim() + "  ·  " + Convert.ToString(Row["Name"]).Trim() + "\n" +
                         "Qty " + MCNMInventoryData.FormatQty(Row["Qty"]) + " " + Convert.ToString(Row["Unit"]).Trim() +
                         "  (" + Convert.ToString(Row["Summary"]).Trim() + ")\n\n" +
                         "It leaves the count and the reports. The List still shows it with Status Deleted."
            };
            QMsg.ShowingMsg();
            if (!QMsg.UserClickedYes)
                return false;

            string Error;
            switch (DB.Delete(ID, out Error))
            {
                case MCNMInventoryData.ChangeResult.Done:
                    return true;
                case MCNMInventoryData.ChangeResult.NotFound:
                    new InformationMsgClass { InfoText = "Label " + MCNMInventoryData.LabelText(ID) + " was already deleted." }.ShowingMsg();
                    return true;
                default:
                    new ErrorMsgClass { AlertText = Error }.ShowingMsg();
                    return false;
            }
        }
    }
}
