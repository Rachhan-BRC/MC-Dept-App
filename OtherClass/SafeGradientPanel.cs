using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace MachineDeptApp.OtherClass
{
    //Guna2GradientPanel throws when it paints with an empty size (e.g. the form is minimised),
    //so skip painting until the panel has a size again (copied from the QC app, used by Inventory\MCNM)
    public class SafeGradientPanel : Guna2GradientPanel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;
            base.OnPaint(e);
        }
    }
}
