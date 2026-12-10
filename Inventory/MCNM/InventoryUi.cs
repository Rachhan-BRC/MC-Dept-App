using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace MachineDeptApp.Inventory.MCNM
{
    //The look shared by the Inventory forms : the colours (the same light green / blue as the Master Sample forms), the line icons,
    //and the small round buttons painted in the Action column of a grid. The layout of each form lives in its Designer.cs.
    internal static class InventoryUi
    {
        #region Colours

        public static readonly Color TitleFore = Color.FromArgb(23, 37, 84);
        public static readonly Color TextFore = Color.FromArgb(30, 41, 59);
        public static readonly Color MutedFore = Color.FromArgb(100, 116, 139);
        public static readonly Color FaintFore = Color.FromArgb(148, 163, 184);
        public static readonly Color BlueFore = Color.FromArgb(30, 64, 175);
        public static readonly Color BlueMark = Color.FromArgb(37, 99, 235);
        public static readonly Color BlueTrack = Color.FromArgb(219, 234, 254);
        public static readonly Color HoverBack = Color.FromArgb(239, 246, 255);
        public static readonly Color GreenFore = Color.FromArgb(21, 128, 61);
        public static readonly Color GreenFill = Color.FromArgb(220, 252, 231);
        public static readonly Color RedFore = Color.FromArgb(185, 28, 28);
        public static readonly Color RedFill = Color.FromArgb(254, 226, 226);
        public static readonly Color AmberFore = Color.FromArgb(180, 83, 9);
        public static readonly Color AmberFill = Color.FromArgb(254, 243, 199);
        public static readonly Color VioletFore = Color.FromArgb(91, 33, 182);
        public static readonly Color VioletFill = Color.FromArgb(237, 233, 254);
        public static readonly Color TealFore = Color.FromArgb(15, 118, 110);
        public static readonly Color TealFill = Color.FromArgb(204, 251, 241);

        //The small buttons of a row
        public static readonly Color EditFill = Color.FromArgb(219, 234, 254);
        public static readonly Color EditFillHover = Color.FromArgb(191, 219, 254);
        public static readonly Color DeleteFill = Color.FromArgb(254, 226, 226);
        public static readonly Color DeleteFillHover = Color.FromArgb(254, 202, 202);
        public static readonly Color PrintFill = Color.FromArgb(219, 234, 254);         //blue like the MC app (it was violet)
        public static readonly Color PrintFillHover = Color.FromArgb(191, 219, 254);

        //The colours of a material type (OBS MstMatType) : the pill in the lists and the meter of the Report
        public class TypeLook
        {
            public Color Fill;          //the pill
            public Color Fore;          //the text on the pill
            public Color Mark;          //the meter bar
        }

        public static TypeLook TypeColors(string Type)
        {
            string T = (Type ?? "").Trim().ToUpperInvariant();
            if (T.StartsWith("TERMINAL"))
                return new TypeLook { Fill = AmberFill, Fore = AmberFore, Mark = Color.FromArgb(245, 158, 11) };
            if (T.StartsWith("WIRE"))
                return new TypeLook { Fill = TealFill, Fore = TealFore, Mark = Color.FromArgb(20, 184, 166) };
            if (T.StartsWith("CONNECTOR") || T.StartsWith("HOUSING"))
                return new TypeLook { Fill = VioletFill, Fore = VioletFore, Mark = Color.FromArgb(139, 92, 246) };
            return new TypeLook { Fill = Color.FromArgb(241, 245, 249), Fore = MutedFore, Mark = Color.FromArgb(100, 116, 139) };
        }

        #endregion

        #region Icons

        public enum IconKind { Box, Barcode, Search, Plus, Edit, Trash, Print, Export, Refresh, Calculator, List, Chart, Layers, Check, Cross, User, Tag, Calendar, Save }

        //A rounded square in a soft colour with the icon on it (drawn at 88x88, shown at 44x44 so the lines stay sharp)
        public static Bitmap DrawChip(IconKind Kind, Color Tint, Color Fore)
        {
            Bitmap Bmp = new Bitmap(88, 88);
            using (Graphics G = Graphics.FromImage(Bmp))
            {
                G.SmoothingMode = SmoothingMode.AntiAlias;
                if (Tint.A > 0)
                {
                    using (GraphicsPath Path = RoundedRectangle(new Rectangle(0, 0, 88, 88), 26))
                    using (Brush Back = new SolidBrush(Tint))
                    {
                        G.FillPath(Back, Path);
                    }
                }
                G.TranslateTransform(20, 20);
                G.ScaleTransform(2F, 2F);
                DrawGlyph(G, Kind, Fore, 2F);
            }
            return Bmp;
        }

        public static Bitmap DrawIcon(IconKind Kind, int Size, Color Fore, float Stroke)
        {
            Bitmap Bmp = new Bitmap(Size, Size);
            using (Graphics G = Graphics.FromImage(Bmp))
            {
                G.SmoothingMode = SmoothingMode.AntiAlias;
                G.ScaleTransform(Size / 24F, Size / 24F);
                DrawGlyph(G, Kind, Fore, Stroke);
            }
            return Bmp;
        }

        //The icon and the text of a Guna button shown as one group, centred in the button
        public static void SetButtonIcon(Guna.UI2.WinForms.Guna2GradientButton Btn, IconKind Kind, Color Fore)
        {
            const int IconSize = 16;
            const int IconGap = 8;
            const int Nudge = 3;        //the button draws the group about 3px to the right of where it is asked

            Image Old = Btn.Image;
            Btn.Image = DrawIcon(Kind, 32, Fore, 2.4F);
            Old?.Dispose();
            Btn.ImageSize = new Size(IconSize, IconSize);
            Btn.ImageAlign = HorizontalAlignment.Left;

            if (string.IsNullOrEmpty(Btn.Text))
            {
                Btn.ImageAlign = HorizontalAlignment.Center;
                Btn.ImageOffset = Point.Empty;
                return;
            }
            int TextWidth = TextRenderer.MeasureText(Btn.Text, Btn.Font).Width;
            Btn.ImageOffset = new Point((Btn.Width - (IconSize + IconGap + TextWidth)) / 2 - Nudge, 0);
            Btn.TextOffset = new Point((IconSize + IconGap) / 2 - Nudge, 0);
        }

        //Every glyph is laid out on a 24 x 24 grid
        public static void DrawGlyph(Graphics G, IconKind Kind, Color Fore, float Stroke)
        {
            using (Pen P = new Pen(Fore, Stroke))
            {
                P.StartCap = LineCap.Round;
                P.EndCap = LineCap.Round;
                P.LineJoin = LineJoin.Round;

                switch (Kind)
                {
                    case IconKind.Box:
                        G.DrawPolygon(P, new[] { new PointF(12, 3), new PointF(20, 7.5F), new PointF(20, 16.5F),
                                                 new PointF(12, 21), new PointF(4, 16.5F), new PointF(4, 7.5F) });
                        G.DrawLines(P, new[] { new PointF(4, 7.5F), new PointF(12, 12), new PointF(20, 7.5F) });
                        G.DrawLine(P, 12, 12, 12, 21);
                        break;
                    case IconKind.Barcode:
                        G.DrawLines(P, new[] { new PointF(3, 8), new PointF(3, 3), new PointF(8, 3) });
                        G.DrawLines(P, new[] { new PointF(16, 3), new PointF(21, 3), new PointF(21, 8) });
                        G.DrawLines(P, new[] { new PointF(3, 16), new PointF(3, 21), new PointF(8, 21) });
                        G.DrawLines(P, new[] { new PointF(16, 21), new PointF(21, 21), new PointF(21, 16) });
                        G.DrawLine(P, 8.5F, 8, 8.5F, 16);
                        G.DrawLine(P, 12, 8, 12, 16);
                        G.DrawLine(P, 15.5F, 8, 15.5F, 16);
                        break;
                    case IconKind.Search:
                        G.DrawEllipse(P, 4, 4, 11, 11);
                        G.DrawLine(P, 13, 13, 19.5F, 19.5F);
                        break;
                    case IconKind.Plus:
                        G.DrawLine(P, 12, 5, 12, 19);
                        G.DrawLine(P, 5, 12, 19, 12);
                        break;
                    case IconKind.Edit:
                        G.DrawPolygon(P, new[] { new PointF(4, 20), new PointF(5.5F, 14.5F), new PointF(15.5F, 4.5F),
                                                 new PointF(19.5F, 8.5F), new PointF(9.5F, 18.5F) });
                        G.DrawLine(P, 5.5F, 14.5F, 9.5F, 18.5F);
                        G.DrawLine(P, 13, 7, 17, 11);
                        break;
                    case IconKind.Trash:
                        G.DrawLine(P, 5, 7, 19, 7);
                        G.DrawLines(P, new[] { new PointF(9.5F, 7), new PointF(9.5F, 4.5F), new PointF(14.5F, 4.5F), new PointF(14.5F, 7) });
                        G.DrawLines(P, new[] { new PointF(6.5F, 7), new PointF(7.5F, 20), new PointF(16.5F, 20), new PointF(17.5F, 7) });
                        G.DrawLine(P, 10.2F, 10.5F, 10.2F, 16.5F);
                        G.DrawLine(P, 13.8F, 10.5F, 13.8F, 16.5F);
                        break;
                    case IconKind.Print:
                        G.DrawLines(P, new[] { new PointF(7, 8.5F), new PointF(7, 3.5F), new PointF(17, 3.5F), new PointF(17, 8.5F) });
                        G.DrawRectangle(P, 4F, 8.5F, 16F, 8F);
                        G.DrawRectangle(P, 7F, 14F, 10F, 6.5F);
                        G.DrawLine(P, 16.5F, 11.5F, 16.6F, 11.5F);
                        break;
                    case IconKind.Export:
                        G.DrawLine(P, 12, 4, 12, 15);
                        G.DrawLines(P, new[] { new PointF(7.5F, 10.5F), new PointF(12, 15), new PointF(16.5F, 10.5F) });
                        G.DrawLines(P, new[] { new PointF(4, 15), new PointF(4, 20), new PointF(20, 20), new PointF(20, 15) });
                        break;
                    case IconKind.Refresh:
                        G.DrawArc(P, 4.5F, 4.5F, 15, 15, -60, 290);
                        G.DrawLines(P, new[] { new PointF(15.5F, 3.5F), new PointF(16.2F, 6.6F), new PointF(13, 7.6F) });
                        break;
                    case IconKind.Calculator:
                        G.DrawRectangle(P, 5F, 3F, 14F, 18F);
                        G.DrawRectangle(P, 8F, 6F, 8F, 3.5F);
                        foreach (float Y in new[] { 13F, 17F })
                            foreach (float X in new[] { 8.5F, 12F, 15.5F })
                                G.DrawLine(P, X, Y, X + 0.1F, Y);
                        break;
                    case IconKind.List:
                        foreach (float Y in new[] { 6F, 12F, 18F })
                        {
                            G.DrawLine(P, 4, Y, 4.1F, Y);
                            G.DrawLine(P, 8.5F, Y, 20, Y);
                        }
                        break;
                    case IconKind.Chart:
                        G.DrawLines(P, new[] { new PointF(4, 3.5F), new PointF(4, 20), new PointF(20.5F, 20) });
                        G.DrawLine(P, 8.5F, 16, 8.5F, 12);
                        G.DrawLine(P, 13, 16, 13, 7);
                        G.DrawLine(P, 17.5F, 16, 17.5F, 10);
                        break;
                    case IconKind.Layers:
                        G.DrawPolygon(P, new[] { new PointF(12, 3.5F), new PointF(20.5F, 8), new PointF(12, 12.5F), new PointF(3.5F, 8) });
                        G.DrawLines(P, new[] { new PointF(3.5F, 12), new PointF(12, 16.5F), new PointF(20.5F, 12) });
                        G.DrawLines(P, new[] { new PointF(3.5F, 16), new PointF(12, 20.5F), new PointF(20.5F, 16) });
                        break;
                    case IconKind.Check:
                        G.DrawEllipse(P, 3, 3, 18, 18);
                        G.DrawLines(P, new[] { new PointF(7.5F, 12.5F), new PointF(10.8F, 15.8F), new PointF(16.5F, 9) });
                        break;
                    case IconKind.Cross:
                        G.DrawEllipse(P, 3, 3, 18, 18);
                        G.DrawLine(P, 8.5F, 8.5F, 15.5F, 15.5F);
                        G.DrawLine(P, 15.5F, 8.5F, 8.5F, 15.5F);
                        break;
                    case IconKind.User:
                        G.DrawEllipse(P, 8, 3.5F, 8, 8);
                        G.DrawArc(P, 4.5F, 13.5F, 15, 13, 180, 180);
                        break;
                    case IconKind.Tag:
                        G.DrawPolygon(P, new[] { new PointF(3.5F, 3.5F), new PointF(12, 3.5F), new PointF(20.5F, 12),
                                                 new PointF(12, 20.5F), new PointF(3.5F, 12) });
                        G.DrawEllipse(P, 7, 7, 2.5F, 2.5F);
                        break;
                    case IconKind.Calendar:
                        G.DrawRectangle(P, 3.5F, 5F, 17F, 15.5F);
                        G.DrawLine(P, 3.5F, 9.5F, 20.5F, 9.5F);
                        G.DrawLine(P, 8, 3, 8, 6.5F);
                        G.DrawLine(P, 16, 3, 16, 6.5F);
                        break;
                    case IconKind.Save:
                        G.DrawPolygon(P, new[] { new PointF(4, 4), new PointF(16.5F, 4), new PointF(20, 7.5F), new PointF(20, 20), new PointF(4, 20) });
                        G.DrawRectangle(P, 8F, 4F, 7F, 4.5F);
                        G.DrawRectangle(P, 7.5F, 13F, 9F, 7F);
                        break;
                }
            }
        }

        public static GraphicsPath RoundedRectangle(Rectangle Rect, int Diameter)
        {
            Diameter = Math.Max(1, Math.Min(Diameter, Math.Min(Rect.Width, Rect.Height)));
            GraphicsPath Path = new GraphicsPath();
            Path.AddArc(Rect.X, Rect.Y, Diameter, Diameter, 180, 90);
            Path.AddArc(Rect.Right - Diameter, Rect.Y, Diameter, Diameter, 270, 90);
            Path.AddArc(Rect.Right - Diameter, Rect.Bottom - Diameter, Diameter, Diameter, 0, 90);
            Path.AddArc(Rect.X, Rect.Bottom - Diameter, Diameter, Diameter, 90, 90);
            Path.CloseFigure();
            return Path;
        }

        //A rounded "pill" with the text in it, centred in the rectangle (a status tag like on a web page)
        public static void DrawPill(Graphics G, Rectangle Area, string Text, Font Font, Color Fill, Color Fore)
        {
            int Width = TextRenderer.MeasureText(G, Text, Font).Width + 20;
            const int Height = 22;
            Rectangle Pill = new Rectangle(Area.X + (Area.Width - Width) / 2, Area.Y + (Area.Height - Height) / 2, Width, Height);
            SmoothingMode Old = G.SmoothingMode;
            try
            {
                G.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath Path = RoundedRectangle(Pill, Height))
                using (Brush Back = new SolidBrush(Fill))
                {
                    G.FillPath(Back, Path);
                }
            }
            finally
            {
                G.SmoothingMode = Old;
            }
            TextRenderer.DrawText(G, Text, Font, Pill, Fore, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        #endregion

        //Stops the rows of a grid from flickering while the mouse moves over them
        public static void DoubleBuffer(Control C)
        {
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(C, true, null);
        }

        #region Grid

        //The colours of the other MC app grids : LightCyan header with black titles, Lavender alternate rows, black text.
        //The selection is a light blue (not the dark system blue) : the green / orange / red GAP and the grey of a deleted label stay readable on it.
        public static void StyleGrid(Guna.UI2.WinForms.Guna2DataGridView Grid, int RowHeight)
        {
            Color Line = Color.FromArgb(215, 220, 240);
            Color HeaderBack = Color.LightCyan;
            Color HeaderFore = Color.Black;
            Color RowFore = Color.Black;
            Color AlternateBack = Color.Lavender;
            Color Selection = Color.FromArgb(191, 219, 254);
            Color SelectionFore = Color.FromArgb(30, 58, 138);
            Font RowFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            Font HeaderFont = new Font("Segoe UI", 9F, FontStyle.Bold);

            Grid.BackgroundColor = Color.White;
            Grid.BorderStyle = BorderStyle.None;
            Grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            Grid.GridColor = Line;
            Grid.EnableHeadersVisualStyles = false;
            Grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            Grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            Grid.ColumnHeadersHeight = 38;
            Grid.RowTemplate.Height = RowHeight;
            Grid.AllowUserToResizeRows = false;

            Grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBack;
            Grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderFore;
            Grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBack;
            Grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = HeaderFore;
            Grid.ColumnHeadersDefaultCellStyle.Font = HeaderFont;
            Grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            Grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            Grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            Grid.DefaultCellStyle.BackColor = Color.White;
            Grid.DefaultCellStyle.ForeColor = RowFore;
            Grid.DefaultCellStyle.SelectionBackColor = Selection;
            Grid.DefaultCellStyle.SelectionForeColor = SelectionFore;
            Grid.DefaultCellStyle.Font = RowFont;
            Grid.DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
            Grid.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            Grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateBack;

            Grid.ThemeStyle.BackColor = Color.White;
            Grid.ThemeStyle.GridColor = Line;
            Grid.ThemeStyle.AlternatingRowsStyle.BackColor = AlternateBack;
            Grid.ThemeStyle.HeaderStyle.BackColor = HeaderBack;
            Grid.ThemeStyle.HeaderStyle.ForeColor = HeaderFore;
            Grid.ThemeStyle.HeaderStyle.Font = HeaderFont;
            Grid.ThemeStyle.HeaderStyle.Height = 38;
            Grid.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            Grid.ThemeStyle.RowsStyle.BackColor = Color.White;
            Grid.ThemeStyle.RowsStyle.ForeColor = RowFore;
            Grid.ThemeStyle.RowsStyle.Font = RowFont;
            Grid.ThemeStyle.RowsStyle.Height = RowHeight;
            Grid.ThemeStyle.RowsStyle.SelectionBackColor = Selection;
            Grid.ThemeStyle.RowsStyle.SelectionForeColor = SelectionFore;
            Grid.ThemeStyle.ReadOnly = true;
            DoubleBuffer(Grid);
        }

        //Column looks : centred, right (numbers), bold blue (a code), muted (a running number or a date)
        public static void Center(DataGridViewColumn Col)
        {
            //Padding(0) would be "not set" and take the 8 / 4 of the grid : 2 on each side keeps the text in the middle
            Col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Col.DefaultCellStyle.Padding = new Padding(2, 0, 2, 0);
            Col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Col.HeaderCell.Style.Padding = new Padding(2, 0, 2, 0);
        }

        public static void Right(DataGridViewColumn Col)
        {
            Col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            Col.DefaultCellStyle.Padding = new Padding(0, 0, 12, 0);
            Col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            Col.HeaderCell.Style.Padding = new Padding(0, 0, 12, 0);
        }

        public static void Bold(DataGridViewColumn Col, Color Fore)
        {
            Col.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Col.DefaultCellStyle.ForeColor = Fore;
        }

        public static void Muted(DataGridViewColumn Col)
        {
            Col.DefaultCellStyle.ForeColor = MutedFore;
        }

        //Puts a centred "nothing here" text over the empty grid
        public static void PlaceEmptyLabel(Label Empty, DataGridView Grid)
        {
            Empty.Location = new Point(Grid.Left + Math.Max(0, (Grid.Width - Empty.Width) / 2),
                                       Grid.Top + Grid.ColumnHeadersHeight + Math.Max(12, (Grid.Height - Grid.ColumnHeadersHeight - Empty.Height) / 3));
        }

        #endregion
    }

    //The small round buttons (Print / Edit / Delete ...) painted side by side in one column of a grid, like the Master Sample lists,
    //plus the light blue of the row under the mouse. Clicked tells which button of which row was clicked.
    internal class GridActionButtons
    {
        public class ActionButton
        {
            public string Key;
            public InventoryUi.IconKind Icon;
            public Color Fill;
            public Color FillHover;
            public Color Fore;
            public string Tip;
            public bool Visible = true;
        }

        const int ButtonSize = 26;
        const int ButtonGap = 6;

        readonly DataGridView Grid;
        readonly DataGridViewColumn Column;
        readonly List<ActionButton> Buttons;
        readonly ToolTip Tip = new ToolTip();
        int HoverRow = -1;
        int HoverActionRow = -1;
        string HoverKey;

        //Which rows get buttons (null : every row)
        public Func<int, bool> RowHasButtons;

        public event Action<int, string> Clicked;

        public GridActionButtons(DataGridView Grid, DataGridViewColumn Column, params ActionButton[] Buttons)
        {
            this.Grid = Grid;
            this.Column = Column;
            this.Buttons = new List<ActionButton>(Buttons);
            InventoryUi.DoubleBuffer(Grid);

            Grid.CellPainting += Grid_CellPainting;
            Grid.CellFormatting += Grid_CellFormatting;
            Grid.CellMouseEnter += (s, e) => SetHoverRow(e.RowIndex);
            Grid.CellMouseMove += Grid_CellMouseMove;
            Grid.CellMouseLeave += (s, e) => SetHoverAction(-1, null);
            Grid.CellMouseClick += Grid_CellMouseClick;
            Grid.MouseLeave += (s, e) => { SetHoverRow(-1); SetHoverAction(-1, null); };
            Grid.Disposed += (s, e) => Tip.Dispose();
        }

        public void SetVisible(string Key, bool Visible)
        {
            foreach (ActionButton B in Buttons)
                if (B.Key == Key)
                    B.Visible = Visible;
            Grid.InvalidateColumn(Column.Index);
        }

        public bool AnyVisible
        {
            get
            {
                foreach (ActionButton B in Buttons)
                    if (B.Visible)
                        return true;
                return false;
            }
        }

        //The width the column needs for the visible buttons
        public int NeededWidth
        {
            get
            {
                int Count = 0;
                foreach (ActionButton B in Buttons)
                    if (B.Visible)
                        Count++;
                return Count == 0 ? 0 : Count * ButtonSize + (Count - 1) * ButtonGap + 20;
            }
        }

        private List<KeyValuePair<ActionButton, Rectangle>> Layout(int CellWidth, int CellHeight)
        {
            List<ActionButton> Shown = Buttons.FindAll(B => B.Visible);
            List<KeyValuePair<ActionButton, Rectangle>> Result = new List<KeyValuePair<ActionButton, Rectangle>>();
            int Left = (CellWidth - (ButtonSize * Shown.Count + ButtonGap * Math.Max(0, Shown.Count - 1))) / 2;
            int Top = (CellHeight - ButtonSize) / 2;
            foreach (ActionButton B in Shown)
            {
                Result.Add(new KeyValuePair<ActionButton, Rectangle>(B, new Rectangle(Left, Top, ButtonSize, ButtonSize)));
                Left += ButtonSize + ButtonGap;
            }
            return Result;
        }

        private bool HasButtons(int Row)
        {
            return Row >= 0 && Row < Grid.RowCount && (RowHasButtons == null || RowHasButtons(Row));
        }

        private string HitAction(int Row, Point P)
        {
            if (!HasButtons(Row))
                return null;
            Rectangle Cell = Grid.GetCellDisplayRectangle(Column.Index, Row, false);
            foreach (KeyValuePair<ActionButton, Rectangle> Item in Layout(Cell.Width, Cell.Height))
                if (Item.Value.Contains(P))
                    return Item.Key.Key;
            return null;
        }

        private void SetHoverRow(int Row)
        {
            if (Row == HoverRow)
                return;
            int Old = HoverRow;
            HoverRow = Row;
            if (Old >= 0 && Old < Grid.RowCount)
                Grid.InvalidateRow(Old);
            if (Row >= 0 && Row < Grid.RowCount)
                Grid.InvalidateRow(Row);
        }

        private void SetHoverAction(int Row, string Key)
        {
            if (Row == HoverActionRow && Key == HoverKey)
                return;
            int Old = HoverActionRow;
            HoverActionRow = Row;
            HoverKey = Key;
            if (Old >= 0 && Old < Grid.RowCount)
                Grid.InvalidateCell(Column.Index, Old);
            if (Row >= 0 && Row < Grid.RowCount)
                Grid.InvalidateCell(Column.Index, Row);

            Grid.Cursor = Key == null ? Cursors.Default : Cursors.Hand;
            ActionButton B = Key == null ? null : Buttons.Find(x => x.Key == Key);
            Tip.SetToolTip(Grid, B == null ? "" : B.Tip);
        }

        private void Grid_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != Column.Index)
            {
                SetHoverAction(-1, null);
                return;
            }
            SetHoverAction(e.RowIndex, HitAction(e.RowIndex, new Point(e.X, e.Y)));
        }

        private void Grid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.RowIndex < 0 || e.ColumnIndex != Column.Index)
                return;
            string Key = HitAction(e.RowIndex, new Point(e.X, e.Y));
            if (Key != null)
                Clicked?.Invoke(e.RowIndex, Key);
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex == HoverRow && !Grid.Rows[e.RowIndex].Selected)
                e.CellStyle.BackColor = InventoryUi.HoverBack;
        }

        private void Grid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != Column.Index)
                return;

            e.Paint(e.CellBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            e.Handled = true;
            if (!HasButtons(e.RowIndex))
                return;

            //On the selected row (light blue) the buttons are white so they don't melt into the row
            bool Selected = Grid.Rows[e.RowIndex].Selected;
            string Hot = e.RowIndex == HoverActionRow ? HoverKey : null;
            SmoothingMode OldMode = e.Graphics.SmoothingMode;
            try
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                foreach (KeyValuePair<ActionButton, Rectangle> Item in Layout(e.CellBounds.Width, e.CellBounds.Height))
                {
                    Rectangle R = Item.Value;
                    R.Offset(e.CellBounds.Location);
                    ActionButton B = Item.Key;
                    Color Fill = Hot == B.Key ? B.FillHover : (Selected ? Color.White : B.Fill);
                    using (GraphicsPath Path = InventoryUi.RoundedRectangle(R, 14))
                    using (Brush Back = new SolidBrush(Fill))
                    {
                        e.Graphics.FillPath(Back, Path);
                    }

                    const float GlyphSize = 14F;
                    GraphicsState State = e.Graphics.Save();
                    e.Graphics.TranslateTransform(R.X + (R.Width - GlyphSize) / 2F, R.Y + (R.Height - GlyphSize) / 2F);
                    e.Graphics.ScaleTransform(GlyphSize / 24F, GlyphSize / 24F);
                    InventoryUi.DrawGlyph(e.Graphics, B.Icon, B.Fore, 2.4F);
                    e.Graphics.Restore(State);
                }
            }
            finally
            {
                e.Graphics.SmoothingMode = OldMode;
            }
        }

        //The three buttons the Inventory lists use
        public static ActionButton PrintButton()
        {
            return new ActionButton { Key = "Print", Icon = InventoryUi.IconKind.Print, Fill = InventoryUi.PrintFill, FillHover = InventoryUi.PrintFillHover, Fore = InventoryUi.BlueFore, Tip = "Print the label again" };
        }

        public static ActionButton EditButton()
        {
            return new ActionButton { Key = "Edit", Icon = InventoryUi.IconKind.Edit, Fill = InventoryUi.EditFill, FillHover = InventoryUi.EditFillHover, Fore = InventoryUi.BlueFore, Tip = "Edit" };
        }

        public static ActionButton DeleteButton()
        {
            return new ActionButton { Key = "Delete", Icon = InventoryUi.IconKind.Trash, Fill = InventoryUi.DeleteFill, FillHover = InventoryUi.DeleteFillHover, Fore = InventoryUi.RedFore, Tip = "Delete" };
        }
    }
}
