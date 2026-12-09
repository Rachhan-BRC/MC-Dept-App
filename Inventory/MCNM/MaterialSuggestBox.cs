using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MachineDeptApp.Inventory.MCNM
{
    //The list that drops under a material code box while the user types : the OBS raw materials whose code OR name has the
    //typed text anywhere in it (e005 finds ABCDE005), the best matches first (the code itself, codes then names that start with it,
    //then the rest). Up / Down + Enter or a click fills the box : the Picked event.
    //The materials are read once from OBS in the background (MCNMInventoryData.LoadMaterials) and kept for an hour for every form.
    //The list waits a little (TypeDelay) before it opens : a scanner types the whole code and Enter faster, so a scan never opens it.
    internal class MaterialSuggestBox
    {
        public const int MinChars = 2;              //fewer letters : no list (one digit is in hundreds of codes)
        const int MaxShown = 200;
        const int VisibleRows = 7;
        const int RowHeight = 30;
        const int TypeDelay = 180;                  //ms
        const double ReloadMinutes = 60;
        const double RetryMinutes = 1;              //OBS could not be read : try again only after this

        static readonly object Gate = new object();
        static List<MCNMInventoryData.MaterialInfo> Materials;        //null : not read yet
        static DateTime LoadedAt;
        static DateTime FailedAt = DateTime.MinValue;
        static Task Loading;

        readonly Control Box;
        readonly Panel Frame;
        readonly ListBox Rows;
        readonly Timer Delay = new Timer { Interval = TypeDelay };
        readonly Font CodeFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        readonly Font NameFont = new Font("Segoe UI", 10F);
        readonly Font SideFont = new Font("Segoe UI", 8.5F);
        string ShownFor = "";                       //the text the list was made for (its letters are marked in each row)

        //A material was chosen in the list (the list is closed already)
        public event Action<MCNMInventoryData.MaterialInfo> Picked;

        public MaterialSuggestBox(Control CodeBox)
        {
            Box = CodeBox;
            Rows = new ListBox
            {
                BorderStyle = BorderStyle.None,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = RowHeight,
                IntegralHeight = false,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                TabStop = false
            };
            Frame = new Panel
            {
                BackColor = Color.FromArgb(147, 197, 253),          //the border : the blue of the box when the mouse is on it
                Padding = new Padding(1),
                Visible = false,
                TabStop = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Frame.Controls.Add(Rows);
            Box.Parent.Controls.Add(Frame);

            Rows.DrawItem += DrawRow;
            Rows.MouseMove += (s, e) =>
            {
                int Index = Rows.IndexFromPoint(e.Location);
                if (Index >= 0 && Index != Rows.SelectedIndex)
                    Rows.SelectedIndex = Index;
            };
            Rows.MouseClick += (s, e) =>
            {
                int Index = Rows.IndexFromPoint(e.Location);
                if (e.Button == MouseButtons.Left && Index >= 0)
                    Pick(Index);
            };
            Rows.Leave += (s, e) =>
            {
                if (!Box.ContainsFocus)
                    Hide();
            };
            //A click on the list takes the focus from the box first : check after it where the focus went
            Box.Leave += (s, e) =>
            {
                if (Box.IsHandleCreated)
                    Box.BeginInvoke((Action)(() =>
                    {
                        if (!Rows.Focused && !Box.ContainsFocus)
                            Hide();
                    }));
            };
            Delay.Tick += (s, e) =>
            {
                Delay.Stop();
                if (Box.ContainsFocus)
                    ShowMatches(false);
            };
            Box.Disposed += (s, e) =>
            {
                Delay.Dispose();
                CodeFont.Dispose();
                NameFont.Dispose();
                SideFont.Dispose();
            };
        }

        public bool Visible
        {
            get { return Frame.Visible; }
        }

        //Starts reading the materials from OBS in the background, when they are not read yet (or older than an hour)
        public static void EnsureLoaded()
        {
            lock (Gate)
            {
                if (Loading != null && !Loading.IsCompleted)
                    return;
                if (Materials != null && (DateTime.Now - LoadedAt).TotalMinutes < ReloadMinutes)
                    return;
                if ((DateTime.Now - FailedAt).TotalMinutes < RetryMinutes)
                    return;
                Loading = Task.Run(() =>
                {
                    List<MCNMInventoryData.MaterialInfo> Items = null;
                    try
                    {
                        string Error;
                        Items = new MCNMInventoryData().LoadMaterials(out Error);
                    }
                    catch
                    {
                        Items = null;
                    }
                    lock (Gate)
                    {
                        if (Items != null)
                        {
                            Materials = Items;
                            LoadedAt = DateTime.Now;
                        }
                        else
                            FailedAt = DateTime.Now;
                    }
                });
            }
        }

        //The user typed in the box (not the program) : the list follows the text
        public void TextChanged()
        {
            Delay.Stop();
            if (Box.Text.Trim().Length < MinChars)
            {
                Hide();
                return;
            }
            EnsureLoaded();
            if (Frame.Visible)
                ShowMatches(false);         //open already : follow each letter
            else
                Delay.Start();
        }

        //Up / Down / Page Up / Page Down move in the list (Down also opens it), Enter takes the highlighted material.
        //True when the key was used here. Enter with nothing highlighted closes the list and is left to the box.
        public bool HandleKey(KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Down:
                case Keys.Up:
                case Keys.PageDown:
                case Keys.PageUp:
                    if (!Frame.Visible)
                    {
                        if (e.KeyCode != Keys.Down)
                            return false;
                        Delay.Stop();
                        if (!ShowMatches(true))
                            return false;
                    }
                    else
                        Move(e.KeyCode);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return true;

                case Keys.Enter:
                    Delay.Stop();
                    if (Frame.Visible && Rows.SelectedIndex >= 0)
                    {
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                        Pick(Rows.SelectedIndex);
                        return true;
                    }
                    Hide();
                    return false;
            }
            return false;
        }

        //The text of the box is not a whole code : opens the list with the first material highlighted. False when nothing matches.
        public bool ShowForChoice()
        {
            Delay.Stop();
            return ShowMatches(true);
        }

        public void Hide()
        {
            Delay.Stop();
            Frame.Visible = false;
        }

        #region List

        private bool ShowMatches(bool HighlightFirst)
        {
            string Text = Box.Text.Trim();
            if (Text.Length < MinChars)
            {
                Hide();
                return false;
            }

            List<MCNMInventoryData.MaterialInfo> All = Materials;
            if (All == null)
            {
                //Still reading OBS : look again in a moment
                Task Reading = Loading;
                if (Reading != null && !Reading.IsCompleted && Box.ContainsFocus)
                    Delay.Start();
                Hide();
                return false;
            }

            List<MCNMInventoryData.MaterialInfo> Found = Find(All, Text);
            if (Found.Count == 0)
            {
                Hide();
                return false;
            }

            ShownFor = Text;
            Rows.BeginUpdate();
            Rows.Items.Clear();
            foreach (MCNMInventoryData.MaterialInfo M in Found)
                Rows.Items.Add(M);
            Rows.SelectedIndex = HighlightFirst ? 0 : -1;
            Rows.TopIndex = 0;
            Rows.EndUpdate();

            Frame.SetBounds(Box.Left, Box.Bottom + 2, Box.Width, Math.Min(Found.Count, VisibleRows) * RowHeight + Frame.Padding.Vertical);
            Frame.Visible = true;
            Frame.BringToFront();
            return true;
        }

        //The materials whose code or name has the text : the code itself first, then codes starting with it, names starting with it,
        //codes with it inside, names with it inside; by code in each group
        private static List<MCNMInventoryData.MaterialInfo> Find(List<MCNMInventoryData.MaterialInfo> All, string Text)
        {
            List<KeyValuePair<int, MCNMInventoryData.MaterialInfo>> Hits = new List<KeyValuePair<int, MCNMInventoryData.MaterialInfo>>();
            foreach (MCNMInventoryData.MaterialInfo M in All)
            {
                int InCode = M.Code.IndexOf(Text, StringComparison.OrdinalIgnoreCase);
                int InName = M.Name.IndexOf(Text, StringComparison.OrdinalIgnoreCase);
                int Rank;
                if (InCode == 0 && M.Code.Length == Text.Length)
                    Rank = 0;
                else if (InCode == 0)
                    Rank = 1;
                else if (InName == 0)
                    Rank = 2;
                else if (InCode > 0)
                    Rank = 3;
                else if (InName > 0)
                    Rank = 4;
                else
                    continue;
                Hits.Add(new KeyValuePair<int, MCNMInventoryData.MaterialInfo>(Rank, M));
            }
            Hits.Sort((a, b) => a.Key != b.Key ? a.Key.CompareTo(b.Key) : string.Compare(a.Value.Code, b.Value.Code, StringComparison.OrdinalIgnoreCase));

            List<MCNMInventoryData.MaterialInfo> Found = new List<MCNMInventoryData.MaterialInfo>();
            for (int i = 0; i < Hits.Count && i < MaxShown; i++)
                Found.Add(Hits[i].Value);
            return Found;
        }

        private void Move(Keys Key)
        {
            int Index = Rows.SelectedIndex, Last = Rows.Items.Count - 1;
            switch (Key)
            {
                case Keys.Down: Index = Math.Min(Last, Index + 1); break;
                case Keys.Up: Index = Math.Max(-1, Index - 1); break;          //above the first : back to the typed text
                case Keys.PageDown: Index = Math.Min(Last, Math.Max(0, Index) + VisibleRows); break;
                case Keys.PageUp: Index = Math.Max(0, Index - VisibleRows); break;
            }
            Rows.SelectedIndex = Index;
        }

        private void Pick(int Index)
        {
            MCNMInventoryData.MaterialInfo M = Rows.Items[Index] as MCNMInventoryData.MaterialInfo;
            Hide();
            if (M != null)
                Picked?.Invoke(M);
        }

        //One row : code (bold blue) | name | maker · type on the right, with the typed letters on a light amber mark
        private void DrawRow(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Rows.Items.Count)
                return;
            MCNMInventoryData.MaterialInfo M = Rows.Items[e.Index] as MCNMInventoryData.MaterialInfo;
            if (M == null)
                return;
            Graphics G = e.Graphics;
            Rectangle R = e.Bounds;
            bool Selected = (e.State & DrawItemState.Selected) != 0;

            using (SolidBrush Back = new SolidBrush(Selected ? InventoryUi.HoverBack : Color.White))
                G.FillRectangle(Back, R);
            if (Selected)
            {
                using (SolidBrush Mark = new SolidBrush(InventoryUi.BlueMark))
                    G.FillRectangle(Mark, R.Left, R.Top, 3, R.Height);
            }
            using (Pen Line = new Pen(Color.FromArgb(241, 245, 249)))
                G.DrawLine(Line, R.Left, R.Bottom - 1, R.Right, R.Bottom - 1);

            string Side = M.Maker.Length > 0 && M.Type.Length > 0 ? M.Maker + "  ·  " + M.Type : M.Maker + M.Type;
            int SideWidth = Side.Length == 0 ? 0 : Math.Min(170, TextRenderer.MeasureText(G, Side, SideFont).Width + 2);
            Rectangle CodeArea = new Rectangle(R.Left + 12, R.Top, 64, R.Height);
            Rectangle SideArea = new Rectangle(R.Right - 10 - SideWidth, R.Top, SideWidth, R.Height);
            Rectangle NameArea = new Rectangle(CodeArea.Right + 8, R.Top, Math.Max(10, SideArea.Left - CodeArea.Right - 18), R.Height);

            DrawMarked(G, M.Code, CodeFont, CodeArea, InventoryUi.BlueFore, ShownFor);
            DrawMarked(G, M.Name, NameFont, NameArea, InventoryUi.TextFore, ShownFor);
            if (Side.Length > 0)
                TextRenderer.DrawText(G, Side, SideFont, SideArea, InventoryUi.MutedFore,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private static void DrawMarked(Graphics G, string Text, Font Font, Rectangle Area, Color Fore, string Typed)
        {
            const TextFormatFlags Measure = TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;
            int At = Typed.Length == 0 ? -1 : Text.IndexOf(Typed, StringComparison.OrdinalIgnoreCase);
            if (At >= 0)
            {
                int Before = At == 0 ? 0 : TextRenderer.MeasureText(G, Text.Substring(0, At), Font, Size.Empty, Measure).Width;
                int Width = TextRenderer.MeasureText(G, Text.Substring(At, Typed.Length), Font, Size.Empty, Measure).Width;
                if (Before + Width <= Area.Width)          //the mark only when the letters are not cut by the ...
                {
                    Rectangle Mark = new Rectangle(Area.Left + Before - 1, Area.Top + (Area.Height - Font.Height) / 2, Width + 2, Font.Height);
                    using (SolidBrush Fill = new SolidBrush(InventoryUi.AmberFill))
                        G.FillRectangle(Fill, Mark);
                }
            }
            TextRenderer.DrawText(G, Text, Font, Area, Fore,
                Measure | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        #endregion
    }
}
