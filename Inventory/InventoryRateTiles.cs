using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using MachineDeptApp.OtherClass;

namespace MachineDeptApp.Inventory
{
    //The 4 tiles of a stock count check, like រាប់ស្តុក > MCNM Inventory > របាយការណ៍រាប់ស្តុក :
    //  All Items (and how many of them were counted), Matching (Diff 0), Over (Diff > 0), Minus (Diff < 0), each with its share of All Items.
    //A click on Matching / Over / Minus shows only those items (FilterChanged); a second click on it, or All Items, shows all again.
    //Used by MCSDInventoryDataForm and KITInventoryDataForm (at the top of the form; a click shows the items in tab ផ្ទៀងផ្ទាត់).
    public class InventoryRateTiles : UserControl
    {
        public const string All = "", Matching = "Matching", Over = "Over", Minus = "Minus";

        class Tile
        {
            public string Key;
            public SafeGradientPanel Panel;
            public Label Title, Value, Rate;
        }

        readonly Tile TileAll, TileMatching, TileOver, TileMinus;
        readonly Tile[] Tiles;
        readonly ToolTip Tips = new ToolTip();
        readonly Font TitleFont = new Font("Khmer OS Battambang", 8.5F, FontStyle.Regular);
        readonly Font ValueFont = new Font("Segoe UI", 20F, FontStyle.Bold);
        readonly Font RateFont = new Font("Segoe UI", 13F, FontStyle.Bold);
        readonly Font CountedFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        string CurrentFilter = All;

        //Matching, Over or Minus clicked (or clicked again : All)
        public event EventHandler FilterChanged;

        public InventoryRateTiles()
        {
            DoubleBuffered = true;
            Padding = new Padding(3, 6, 3, 6);
            Size = new Size(900, 88);

            TableLayoutPanel Row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty };
            for (int i = 0; i < 4; i++)
                Row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            Row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            TileAll = MakeTile(All, "ទាំងអស់  (All Items)", Color.FromArgb(96, 165, 250), Color.FromArgb(37, 99, 235),
                               "Every item : counted, in the system stock, or both  ·  click : show all again");
            TileMatching = MakeTile(Matching, "ស្មើគ្នា  (Matching)", Color.FromArgb(34, 197, 94), Color.FromArgb(21, 128, 61),
                                    "Click : only the items whose count is the system stock (Diff 0)");
            TileOver = MakeTile(Over, "លើស  (Over)", Color.FromArgb(251, 146, 60), Color.FromArgb(194, 65, 12),
                                "Click : only the items counted more than the system stock (Diff above 0)");
            TileMinus = MakeTile(Minus, "ខ្វះ  (Minus)", Color.FromArgb(239, 68, 68), Color.FromArgb(153, 27, 27),
                                 "Click : only the items counted less than the system stock, or not counted (Diff below 0)");
            Tiles = new[] { TileAll, TileMatching, TileOver, TileMinus };
            for (int i = 0; i < Tiles.Length; i++)
            {
                Tiles[i].Panel.Margin = new Padding(i == 0 ? 0 : 5, 0, i == Tiles.Length - 1 ? 0 : 5, 0);
                Row.Controls.Add(Tiles[i].Panel, i, 0);
            }
            Controls.Add(Row);

            TileAll.Rate.Font = CountedFont;
            TileAll.Rate.ForeColor = Color.FromArgb(219, 234, 254);
            ShowNothing();
        }

        private Tile MakeTile(string Key, string Title, Color Fill, Color Fill2, string Tip)
        {
            Tile T = new Tile { Key = Key };
            T.Panel = new SafeGradientPanel
            {
                Dock = DockStyle.Fill,
                BorderRadius = 14,
                BorderColor = Color.White,
                FillColor = Fill,
                FillColor2 = Fill2,
                GradientMode = LinearGradientMode.Horizontal,
                UseTransparentBackground = true,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Size = new Size(220, 76)
            };
            T.Title = new Label
            {
                Text = Title, Font = TitleFont, ForeColor = Color.White, BackColor = Color.Transparent,
                Location = new Point(12, 4), Size = new Size(196, 26), TextAlign = ContentAlignment.MiddleLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoEllipsis = true
            };
            T.Value = new Label
            {
                Text = "0", Font = ValueFont, ForeColor = Color.White, BackColor = Color.Transparent,
                Location = new Point(10, 30), AutoSize = true
            };
            T.Rate = new Label
            {
                Text = "", Font = RateFont, ForeColor = Color.White, BackColor = Color.Transparent,
                Location = new Point(100, 36), Size = new Size(110, 32), TextAlign = ContentAlignment.MiddleRight,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            T.Panel.Controls.Add(T.Rate);
            T.Panel.Controls.Add(T.Value);
            T.Panel.Controls.Add(T.Title);

            //The tile and everything on it can be clicked
            foreach (Control C in new Control[] { T.Panel, T.Title, T.Value, T.Rate })
            {
                C.Click += (s, e) => TileClicked(T.Key);
                C.Cursor = Cursors.Hand;
                Tips.SetToolTip(C, Tip);
            }
            return T;
        }

        //"" (all), Matching, Over or Minus : the tile with the white ring
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Filter
        {
            get { return CurrentFilter; }
            set
            {
                CurrentFilter = value ?? All;
                ShowRing();
            }
        }

        //The counts of the check : the rate of each tile is its share of Total
        public void ShowCounts(int Total, int Counted, int MatchingCount, int OverCount, int MinusCount)
        {
            TileAll.Value.Text = Total.ToString("#,##0", CultureInfo.InvariantCulture);
            TileAll.Rate.Text = Counted.ToString("#,##0", CultureInfo.InvariantCulture) + " counted";
            ShowTile(TileMatching, MatchingCount, Total);
            ShowTile(TileOver, OverCount, Total);
            ShowTile(TileMinus, MinusCount, Total);
            ShowRing();
        }

        //Nothing read yet, or the data could not be read
        public void ShowNothing()
        {
            foreach (Tile T in Tiles)
            {
                T.Value.Text = "-";
                T.Rate.Text = "";
            }
            ShowRing();
        }

        //The Result of one item : Matching / Over / Minus from Diff = Count - Stock
        public static string ResultOf(double Diff)
        {
            return Diff == 0 ? Matching : Diff > 0 ? Over : Minus;
        }

        //The text colour of a Diff / Result cell : green, orange or red like the tiles
        public static Color ColorOf(string Result)
        {
            return Result == Matching ? Color.FromArgb(21, 128, 61) : Result == Over ? Color.FromArgb(234, 88, 12) : Color.FromArgb(185, 28, 28);
        }

        private void ShowTile(Tile T, int Count, int Total)
        {
            T.Value.Text = Count.ToString("#,##0", CultureInfo.InvariantCulture);
            T.Rate.Text = (Total == 0 ? 0 : Count * 100.0 / Total).ToString("0.00", CultureInfo.InvariantCulture) + "%";
        }

        private void TileClicked(string Key)
        {
            CurrentFilter = Key == CurrentFilter ? All : Key;
            ShowRing();
            FilterChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ShowRing()
        {
            foreach (Tile T in Tiles)
            {
                T.Panel.BorderThickness = T.Key == CurrentFilter ? 3 : 0;
                T.Panel.Invalidate();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Tips.Dispose();
                TitleFont.Dispose();
                ValueFont.Dispose();
                RateFont.Dispose();
                CountedFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
