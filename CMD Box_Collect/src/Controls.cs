using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    public class FlatBtn : Control
    {
        public bool Primary = false;
        bool hover = false;

        public FlatBtn()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = false;
            Cursor = Cursors.Hand;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color parent = Parent != null ? Parent.BackColor : Ui.PanelBg;
            g.Clear(parent);
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill, text, border;
            if (!Enabled)
            {
                fill = Color.FromArgb(23, 31, 26);
                text = Ui.Dim;
                border = Ui.Line;
            }
            else if (Primary)
            {
                fill = hover ? Color.FromArgb(40, 150, 105) : Color.FromArgb(28, 120, 84);
                text = Color.FromArgb(235, 255, 246);
                border = Color.FromArgb(58, 190, 140);
            }
            else
            {
                fill = hover ? Color.FromArgb(28, 40, 33) : Color.FromArgb(22, 30, 25);
                text = hover ? Ui.Text : Ui.Muted;
                border = Ui.Line;
            }
            Ui.Fill(g, fill, r, Ui.S(6));
            Ui.Stroke(g, border, r, Ui.S(6), 1f);
            TextRenderer.DrawText(g, Text, Font, r, text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }

    public class ChipBar : Control
    {
        public class Chip
        {
            public Chip() { }
            public Chip(string t) { Text = t; }
            public string Text = "";
            public string Key = "";
            public int Count = -1;
        }

        public List<Chip> Chips = new List<Chip>();
        public int Selected = 0;
        public int KeyIdx = 0;
        public event EventHandler Changed;
        public event EventHandler Activated;
        public event EventHandler NavUp;
        public event EventHandler NavDown;

        public delegate void CommandDropHandler(string commandId, string catId);
        public event CommandDropHandler CommandDropped;

        public Color SelFill = Color.FromArgb(18, 85, 63);
        public Color SelText = Color.FromArgb(52, 211, 153);
        public Color HoverFill = Color.FromArgb(25, 38, 29);
        public Color BorderCol;

        int hoverIdx = -1;

        public ChipBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Ui.PanelBg;
            BorderCol = Ui.Line;
            AllowDrop = true;
        }

        int ChipIndexAt(Point p)
        {
            using (Font f = CfgFont())
            {
                List<Rectangle> rs = LayoutRects(f);
                for (int i = 0; i < rs.Count; i++) if (rs[i].Contains(p)) return i;
            }
            return -1;
        }

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            e.Effect = DragDropEffects.None;
            OnDragOver(e);
        }

        protected override void OnDragOver(DragEventArgs e)
        {
            base.OnDragOver(e);
            string id = e.Data != null ? e.Data.GetData(typeof(string)) as string : null;
            if (string.IsNullOrEmpty(id)) { e.Effect = DragDropEffects.None; return; }
            int idx = ChipIndexAt(PointToClient(new Point(e.X, e.Y)));
            bool ok = idx >= 0 && idx < Chips.Count && Chips[idx].Key.StartsWith("CAT:");
            e.Effect = ok ? DragDropEffects.Move : DragDropEffects.None;
            int h = ok ? idx : -1;
            if (h != hoverIdx) { hoverIdx = h; Invalidate(); }
        }

        protected override void OnDragLeave(EventArgs e)
        {
            base.OnDragLeave(e);
            hoverIdx = -1;
            Invalidate();
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            base.OnDragDrop(e);
            string id = e.Data != null ? e.Data.GetData(typeof(string)) as string : null;
            int idx = ChipIndexAt(PointToClient(new Point(e.X, e.Y)));
            hoverIdx = -1;
            Invalidate();
            if (string.IsNullOrEmpty(id) || idx < 0 || idx >= Chips.Count) return;
            string key = Chips[idx].Key;
            if (!key.StartsWith("CAT:")) return;
            if (CommandDropped != null) CommandDropped(id, key.Substring(4));
        }

        Font CfgFont() { return Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular); }
        int ChipH { get { return Ui.S(30); } }

        int ChipWidth(Chip c, Font f)
        {
            string label = c.Count >= 0 ? c.Text + "  " + c.Count : c.Text;
            Size s = TextRenderer.MeasureText(label, f);
            return s.Width + Ui.S(32);
        }

        List<Rectangle> LayoutRects(Font f)
        {
            List<Rectangle> list = new List<Rectangle>();
            int padX = Ui.S(8);
            int x = padX, y = Ui.S(4);
            int w = Width > 0 ? Width : Ui.S(600);
            for (int i = 0; i < Chips.Count; i++)
            {
                int cw = ChipWidth(Chips[i], f);
                if (x + cw > w - padX && x > padX) { x = padX; y += ChipH + Ui.S(6); }
                list.Add(new Rectangle(x, y, cw, ChipH));
                x += cw + Ui.S(8);
            }
            return list;
        }

        public int RequiredHeight()
        {
            using (Font f = CfgFont())
            {
                List<Rectangle> rs = LayoutRects(f);
                int bottom = Ui.S(4) + ChipH;
                foreach (Rectangle r in rs) if (r.Bottom > bottom) bottom = r.Bottom;
                return bottom + Ui.S(5);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            using (Font f = CfgFont())
            {
                List<Rectangle> rs = LayoutRects(f);
                int h = -1;
                for (int i = 0; i < rs.Count; i++) if (rs[i].Contains(e.Location)) h = i;
                if (h != hoverIdx) { hoverIdx = h; Invalidate(); }
                Cursor = h >= 0 ? Cursors.Hand : Cursors.Default;
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hoverIdx = -1;
            Invalidate();
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            if (Chips.Count > 0) KeyIdx = Math.Max(0, Math.Min(Selected, Chips.Count - 1));
            Invalidate();
        }

        protected override void OnLeave(EventArgs e) { base.OnLeave(e); Invalidate(); }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys k = keyData & Keys.KeyCode;
            if (k == Keys.Left || k == Keys.Right || k == Keys.Up || k == Keys.Down || k == Keys.Enter) return true;
            return base.IsInputKey(keyData);
        }

        void ClampKey()
        {
            if (Chips.Count == 0) KeyIdx = 0;
            else if (KeyIdx < 0) KeyIdx = 0;
            else if (KeyIdx >= Chips.Count) KeyIdx = Chips.Count - 1;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (Chips.Count == 0) return;
            ClampKey();
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
            {
                int n = e.KeyCode == Keys.Left
                    ? (KeyIdx - 1 + Chips.Count) % Chips.Count
                    : (KeyIdx + 1) % Chips.Count;
                KeyIdx = n;
                if (Selected != n)
                {
                    Selected = n;
                    if (Changed != null) Changed(this, EventArgs.Empty);
                }
                Invalidate();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                if (e.KeyCode == Keys.Up) { if (NavUp != null) NavUp(this, EventArgs.Empty); }
                else { if (NavDown != null) NavDown(this, EventArgs.Empty); }
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                if (Selected != KeyIdx)
                {
                    Selected = KeyIdx;
                    Invalidate();
                    if (Changed != null) Changed(this, EventArgs.Empty);
                }
                if (Activated != null) Activated(this, EventArgs.Empty);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            using (Font f = CfgFont())
            {
                List<Rectangle> rs = LayoutRects(f);
                for (int i = 0; i < rs.Count; i++)
                {
                    if (rs[i].Contains(e.Location))
                    {
                        Focus();
                        if (Selected == i) { KeyIdx = i; Invalidate(); return; }
                        Selected = i;
                        KeyIdx = i;
                        Invalidate();
                        if (Changed != null) Changed(this, EventArgs.Empty);
                        return;
                    }
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color parentBg = Parent != null ? Parent.BackColor : Ui.PanelBg;
            g.Clear(parentBg);
            if (BackColor != parentBg)
                Ui.Fill(g, BackColor, new Rectangle(0, 0, Width, Height), Ui.S(12));
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Font f = CfgFont())
            {
                List<Rectangle> rs = LayoutRects(f);
                for (int i = 0; i < Chips.Count && i < rs.Count; i++)
                {
                    Chip c = Chips[i];
                    Rectangle r = rs[i];
                    bool sel = i == Selected;
                    if (sel) Ui.Fill(g, SelFill, r, Ui.S(13));
                    else if (i == hoverIdx) Ui.Fill(g, HoverFill, r, Ui.S(13));
                    else Ui.Stroke(g, BorderCol, r, Ui.S(13), 1f);
                    string label = c.Count >= 0 ? c.Text + "  " + c.Count : c.Text;
                    TextRenderer.DrawText(g, label, f, r, sel ? SelText : Ui.Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    if (Focused && i == KeyIdx)
                    {
                        Rectangle kr = Rectangle.Inflate(r, 1, 1);
                        Ui.Stroke(g, Color.FromArgb(210, 150, 235, 200), kr, Ui.S(14), 1.6f);
                    }
                }
            }
        }
    }

    public class ResultList : Control
    {
        public List<CommandItem> Items = new List<CommandItem>();
        public int Selected = -1;
        int scroll = 0;
        int hover = -1;
        Point dragStart = Point.Empty;

        public event EventHandler SelectionChanged;
        public event EventHandler NavUp;

        public ResultList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Ui.Bg;
            Font = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys k = keyData & Keys.KeyCode;
            if (k == Keys.Up || k == Keys.Down || k == Keys.PageUp || k == Keys.PageDown
                || k == Keys.Home || k == Keys.End || k == Keys.Enter) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            int page = Math.Max(1, Height / Math.Max(1, ItemH) - 1);
            if (e.KeyCode == Keys.Down) { MoveSel(1); e.Handled = true; }
            else if (e.KeyCode == Keys.Up)
            {
                if (Selected <= 0 && NavUp != null) NavUp(this, EventArgs.Empty);
                else MoveSel(-1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.PageDown) { MoveSel(page); e.Handled = true; }
            else if (e.KeyCode == Keys.PageUp) { MoveSel(-page); e.Handled = true; }
            else if (e.KeyCode == Keys.Home)
            {
                if (Items.Count > 0 && Selected != 0) { Selected = 0; scroll = 0; Invalidate(); Changed(); }
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.End)
            {
                if (Items.Count > 0 && Selected != Items.Count - 1) { Selected = Items.Count - 1; EnsureVisible(); Invalidate(); Changed(); }
                e.Handled = true;
            }
        }

        int ItemH { get { return Ui.S(74); } }
        int ScrollW { get { return Ui.S(8); } }
        int MaxScroll { get { return Math.Max(0, Items.Count * ItemH - Height); } }

        public void SetItems(List<CommandItem> list, bool keepSelection)
        {
            int oldSel = Selected;
            Items = list;
            scroll = 0;
            Selected = Items.Count > 0 ? Math.Min(Math.Max(0, keepSelection ? oldSel : 0), Items.Count - 1) : -1;
            hover = -1;
            EnsureVisible();
            Invalidate();
            Changed();
        }

        void Changed() { if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty); }

        public CommandItem SelectedItem
        {
            get { return Selected >= 0 && Selected < Items.Count ? Items[Selected] : null; }
        }

        public void MoveSel(int delta)
        {
            if (Items.Count == 0) return;
            int n = Selected + delta;
            if (n < 0) n = 0;
            if (n >= Items.Count) n = Items.Count - 1;
            if (n != Selected)
            {
                Selected = n;
                EnsureVisible();
                Invalidate();
                Changed();
            }
        }

        public void EnsureVisible()
        {
            if (Selected < 0) return;
            int top = Selected * ItemH;
            if (top < scroll) scroll = top;
            if (top + ItemH > scroll + Height) scroll = top + ItemH - Height;
            scroll = Math.Max(0, Math.Min(scroll, MaxScroll));
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            WheelBy(e.Delta);
        }

        public void WheelBy(int delta)
        {
            int ns = Math.Max(0, Math.Min(scroll - delta / 120 * Ui.S(90), MaxScroll));
            if (ns == scroll) return;
            scroll = ns;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragStart != Point.Empty && e.Button == MouseButtons.Left)
            {
                int dx = Math.Abs(e.X - dragStart.X);
                int dy = Math.Abs(e.Y - dragStart.Y);
                if (dx > Ui.S(6) || dy > Ui.S(6))
                {
                    dragStart = Point.Empty;
                    CommandItem sel = SelectedItem;
                    if (sel != null) DoDragDrop(sel.Id, DragDropEffects.Move);
                    return;
                }
            }
            int idx = (e.Y + scroll) / ItemH;
            if (idx >= Items.Count) idx = -1;
            if (idx != hover) { hover = idx; Invalidate(); }
            Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            dragStart = Point.Empty;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover = -1;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            dragStart = e.Location;
            int idx = (e.Y + scroll) / ItemH;
            if (idx >= 0 && idx < Items.Count && idx != Selected)
            {
                Selected = idx;
                Invalidate();
                Changed();
            }
        }

        Bitmap buf;

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            if (buf == null || buf.Width != Width || buf.Height != Height)
            {
                if (buf != null) buf.Dispose();
                buf = new Bitmap(Width, Height);
            }
            using (Graphics g = Graphics.FromImage(buf))
                Render(g);
            e.Graphics.DrawImageUnscaled(buf, 0, 0);
        }

        void Render(Graphics g)
        {
            g.Clear(Ui.Bg);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (Items.Count == 0)
            {
                using (Font f1 = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular))
                using (Font f2 = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular))
                {
                    Rectangle r1 = new Rectangle(Ui.S(16), Height / 2 - Ui.S(46), Width - Ui.S(32), Ui.S(26));
                    TextRenderer.DrawText(g, L.T("list.empty.title"), f1, r1, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                    Rectangle r2 = new Rectangle(Ui.S(16), Height / 2 - Ui.S(14), Width - Ui.S(32), Ui.S(60));
                    TextRenderer.DrawText(g, L.T("list.empty.sub"), f2, r2, Ui.Dim, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                }
                return;
            }

            int h = ItemH;
            int first = scroll / h;
            int last = Math.Min(Items.Count - 1, (scroll + Height) / h + 1);

            using (Font fName = Ui.F("Microsoft YaHei UI", 10.5f, FontStyle.Bold))
            using (Font fSmall = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
            using (Font fBrief = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular))
            {
                for (int i = first; i <= last; i++)
                {
                    if (i < 0 || i >= Items.Count) continue;
                    CommandItem en = Items[i];
                    Rectangle r = new Rectangle(Ui.S(6), i * h - scroll, Width - ScrollW - Ui.S(12), h - Ui.S(4));
                    bool sel = (i == Selected);

                    if (sel) Ui.Fill(g, Ui.Card, r, Ui.S(8));
                    else if (i == hover) Ui.Fill(g, Ui.Hover, r, Ui.S(6));

                    if (sel)
                    {
                        Rectangle bar = new Rectangle(r.X, r.Y + Ui.S(14), Ui.S(3), r.Height - Ui.S(28));
                        using (SolidBrush b = new SolidBrush(Ui.Accent)) g.FillRectangle(b, bar);
                    }

                    int x = r.X + Ui.S(16);
                    int y = r.Y + Ui.S(11);

                    string cat = Store.Cat(en.CatId) != null ? Store.Cat(en.CatId).DisplayName() : L.T("status.uncat");
                    Size osSize = TextRenderer.MeasureText(cat, fSmall);
                    int maxTagW = Math.Max(Ui.S(56), r.Width - Ui.S(130));
                    int tagW = Math.Min(osSize.Width + Ui.S(2), maxTagW);
                    Rectangle osRect = new Rectangle(r.Right - tagW - Ui.S(12), y + Ui.S(3), tagW, Ui.S(18));
                    int nameW = Math.Max(Ui.S(60), osRect.X - x - Ui.S(8));

                    TextRenderer.DrawText(g, en.DisplayName(), fName,
                        new Rectangle(x, y, nameW, Ui.S(24)),
                        sel ? Ui.Accent : Ui.Text, TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                    Color osColor = Ui.Accent2;
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(30, osColor)))
                    using (GraphicsPath p = Ui.Round(osRect, Ui.S(4))) g.FillPath(b, p);
                    TextRenderer.DrawText(g, cat, fSmall, osRect, osColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                    // 列表第二行显示「用途」，未填用途时退回显示语法
                    string second = en.DisplayBrief();
                    if (string.IsNullOrEmpty(second)) second = en.Syntax;
                    Rectangle r2 = new Rectangle(x, y + Ui.S(30), r.Width - Ui.S(30), Ui.S(20));
                    TextRenderer.DrawText(g, second, fBrief, r2, Ui.Muted, TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
            }

            if (MaxScroll > 0)
            {
                int trackX = Width - ScrollW + Ui.S(1);
                int trackH = Height;
                int thumbH = Math.Max(Ui.S(36), (int)((float)Height * Height / (Items.Count * h)));
                int thumbY = (int)((float)scroll / MaxScroll * (trackH - thumbH));
                Rectangle tr = new Rectangle(trackX, 0, Ui.S(4), trackH);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(14, 20, 17))) g.FillRectangle(b, tr);
                Ui.Fill(g, Color.FromArgb(52, 78, 63), new Rectangle(trackX, thumbY, Ui.S(4), thumbH), Ui.S(2));
            }
        }
    }

    public class DetailView : Control
    {
        public CommandItem Entry;
        public string CatPath = "";
        int scroll = 0;
        int contentH = 0;
        int exScroll = 0;
        int exContentH = 0;
        int exViewH = 0;
        Rectangle exBoxRect = Rectangle.Empty;
        bool exDrag = false;
        int exDragGrab = 0;
        Bitmap page;
        int pageW, pageH;
        CommandItem pageEntry;
        string pagePath = "";
        bool pageDirty = true;

        List<Rectangle> btnRects = new List<Rectangle>();
        List<string> btnPayload = new List<string>();
        List<Rectangle> lineRects = new List<Rectangle>();
        List<string> linePayload = new List<string>();
        List<Rectangle> tagRects = new List<Rectangle>();
        List<string> tagPayload = new List<string>();
        List<Rectangle> starRects = new List<Rectangle>();
        List<int> starIdx = new List<int>();
        Rectangle headerFavRect = Rectangle.Empty;
        List<Rectangle> delRects = new List<Rectangle>();
        List<int> delIdx = new List<int>();
        Rectangle addExampleRect = Rectangle.Empty;
        Rectangle editRect = Rectangle.Empty;
        Rectangle deleteRect = Rectangle.Empty;

        string toast = "";
        DateTime toastUntil = DateTime.MinValue;

        bool addingExample;
        TextBox qCmd, qDesc;
        FlatBtn qAdd, qCancel;
        Rectangle quickRect = Rectangle.Empty;
        Rectangle quickCmdRect, quickDescRect, quickAddRect, quickCancelRect;

        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler FavoriteRequested;
        public delegate void ExampleAddHandler(string cmd, string desc);
        public event ExampleAddHandler ExampleAddRequested;
        public delegate void ExampleDeleteHandler(int index);
        public event ExampleDeleteHandler ExampleDeleteRequested;
        public delegate void ExampleFavoriteHandler(int index);
        public event ExampleFavoriteHandler ExampleFavoriteRequested;
        public event EventHandler TagClicked;
        public string TagClickedArg = "";

        public DetailView()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Ui.Bg;
        }

        public void ShowToast(string msg)
        {
            toast = msg;
            toastUntil = DateTime.Now.AddSeconds(1.6);
            Invalidate();
        }

        public bool ToastActive { get { return DateTime.Now < toastUntil; } }

        public void SetEntry(CommandItem e, string catPath)
        {
            addingExample = false;
            HideQuick();
            Entry = e;
            CatPath = catPath ?? "";
            scroll = 0;
            exScroll = 0;
            exBoxRect = Rectangle.Empty;
            contentH = 0;
            pageDirty = true;
            Invalidate();
        }

        public void ScrollExamplesToEnd()
        {
            exScroll = int.MaxValue;
            pageDirty = true;
            Invalidate();
        }

        void EnsureQuickControls()
        {
            if (qCmd != null) return;
            qCmd = Dlg.Box(true, false, Ui.S(30));
            qCmd.Multiline = false;
            qCmd.KeyDown += (object s, KeyEventArgs e) =>
            {
                if (e.KeyCode == Keys.Enter) { CommitAdd(); e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.Escape) { CancelAdd(); e.SuppressKeyPress = true; }
            };
            Dlg.SetCue(qCmd, L.T("field.exampleCmdPh"));

            qDesc = Dlg.Box(false, false, Ui.S(30));
            qDesc.KeyDown += (object s, KeyEventArgs e) =>
            {
                if (e.KeyCode == Keys.Enter) { CommitAdd(); e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.Escape) { CancelAdd(); e.SuppressKeyPress = true; }
            };
            Dlg.SetCue(qDesc, L.T("field.exampleDesc"));

            qAdd = new FlatBtn();
            qAdd.Text = L.T("btn.add");
            qAdd.Primary = true;
            qAdd.Click += (s, e) => { CommitAdd(); };

            qCancel = new FlatBtn();
            qCancel.Text = L.T("btn.cancel");
            qCancel.Click += (s, e) => { CancelAdd(); };

            Controls.Add(qCmd);
            Controls.Add(qDesc);
            Controls.Add(qAdd);
            Controls.Add(qCancel);
            qCmd.Visible = qDesc.Visible = qAdd.Visible = qCancel.Visible = false;
        }

        public void BeginAdd()
        {
            if (Entry == null) return;
            EnsureQuickControls();
            addingExample = true;
            qCmd.Text = "";
            qDesc.Text = "";
            pageDirty = true;
            Invalidate();
            Update();
            PositionQuickAdd();
            qCmd.Focus();
        }

        void CancelAdd()
        {
            addingExample = false;
            pageDirty = true;
            HideQuick();
            Invalidate();
        }

        void CommitAdd()
        {
            if (!addingExample) return;
            string cmd = qCmd.Text.Trim();
            if (cmd.Length == 0)
            {
                ShowToast(L.T("toast.needCmd"));
                qCmd.Focus();
                return;
            }
            string desc = qDesc.Text.Trim();
            addingExample = false;
            HideQuick();
            pageDirty = true;
            Invalidate();
            if (ExampleAddRequested != null) ExampleAddRequested(cmd, desc);
        }

        void HideQuick()
        {
            if (qCmd == null) return;
            qCmd.Visible = false;
            qDesc.Visible = false;
            qAdd.Visible = false;
            qCancel.Visible = false;
        }

        void PositionQuickAdd()
        {
            if (!addingExample || qCmd == null || quickRect.IsEmpty) { HideQuick(); return; }
            int y = quickRect.Y - scroll;
            if (y + quickRect.Height < 0 || y > Height) { HideQuick(); return; }
            qCmd.SetBounds(quickCmdRect.X, quickCmdRect.Y - scroll, quickCmdRect.Width, quickCmdRect.Height);
            qDesc.SetBounds(quickDescRect.X, quickDescRect.Y - scroll, quickDescRect.Width, quickDescRect.Height);
            qAdd.SetBounds(quickAddRect.X, quickAddRect.Y - scroll, quickAddRect.Width, quickAddRect.Height);
            qCancel.SetBounds(quickCancelRect.X, quickCancelRect.Y - scroll, quickCancelRect.Width, quickCancelRect.Height);
            qCmd.Visible = true;
            qDesc.Visible = true;
            qAdd.Visible = true;
            qCancel.Visible = true;
        }

        public void ApplyLanguage()
        {
            if (qAdd == null) return;
            qAdd.Text = L.T("btn.add");
            qCancel.Text = L.T("btn.cancel");
            Dlg.SetCue(qCmd, L.T("field.exampleCmdPh"));
            Dlg.SetCue(qDesc, L.T("field.exampleDesc"));
            qAdd.Invalidate();
            qCancel.Invalidate();
        }

        public void InvalidatePage() { pageDirty = true; }
        // 内容变化但保留滚动位置
        public void RefreshContent() { pageDirty = true; Invalidate(); }
        public int ContentH { get { return contentH; } }

        int ScrollW { get { return Ui.S(10); } }
        int MaxScroll { get { return Math.Max(0, contentH - Height + Ui.S(20)); } }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            WheelCore(e.Location, e.Delta);
        }

        // 由主窗口的消息过滤器转发，屏幕坐标定位内部滚动区域
        public void WheelAt(Point screen, int delta)
        {
            WheelCore(PointToClient(screen), delta);
        }

        void WheelCore(Point c, int delta)
        {
            Point q = new Point(c.X, c.Y + scroll);
            if (exContentH > exViewH && exBoxRect.Contains(q))
            {
                int max = Math.Max(0, exContentH - exViewH);
                int ns = Math.Max(0, Math.Min(exScroll - delta / 120 * Ui.S(60), max));
                if (ns != exScroll)
                {
                    exScroll = ns;
                    pageDirty = true;
                    Invalidate();
                }
                return;
            }
            ScrollBy(-delta / 120 * Ui.S(80));
        }

        void ExBar(out Rectangle track, out Rectangle thumb)
        {
            track = Rectangle.Empty;
            thumb = Rectangle.Empty;
            if (exBoxRect.IsEmpty || exContentH <= exViewH) return;
            int trackX = exBoxRect.Right - Ui.S(8);
            int trackY = exBoxRect.Y + Ui.S(4);
            int trackH = exViewH - Ui.S(8);
            track = new Rectangle(trackX, trackY, Ui.S(4), trackH);
            int thumbH = Math.Max(Ui.S(24), trackH * exViewH / exContentH);
            int maxScroll = Math.Max(1, exContentH - exViewH);
            int thumbY = trackY + (int)((float)exScroll / maxScroll * (trackH - thumbH));
            thumb = new Rectangle(trackX, thumbY, Ui.S(4), thumbH);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Point q = new Point(e.X, e.Y + scroll);
            if (exDrag)
            {
                Rectangle track, thumb;
                ExBar(out track, out thumb);
                int maxScroll = Math.Max(0, exContentH - exViewH);
                int avail = track.Height - thumb.Height;
                int pos = q.Y - track.Y - exDragGrab;
                int ns = avail <= 0 ? 0 : Math.Max(0, Math.Min((int)((float)pos / avail * maxScroll), maxScroll));
                if (ns != exScroll)
                {
                    exScroll = ns;
                    pageDirty = true;
                    Invalidate();
                }
                return;
            }
            bool overEx = exBoxRect.Contains(q);
            Rectangle barTrack, barThumb;
            ExBar(out barTrack, out barThumb);
            bool overBar = (!barTrack.IsEmpty && new Rectangle(barTrack.X - Ui.S(4), barTrack.Y, barTrack.Width + Ui.S(8), barTrack.Height).Contains(q));
            bool hand = editRect.Contains(q) || deleteRect.Contains(q) || addExampleRect.Contains(q);
            if (overEx)
            {
                for (int i = 0; i < btnRects.Count; i++) if (btnRects[i].Contains(q)) hand = true;
                for (int i = 0; i < starRects.Count; i++) if (starRects[i].Contains(q)) hand = true;
                for (int i = 0; i < delRects.Count; i++) if (delRects[i].Contains(q)) hand = true;
            }
            for (int i = 0; i < lineRects.Count; i++) if (lineRects[i].Contains(q)) hand = true;
            for (int i = 0; i < tagRects.Count; i++) if (tagRects[i].Contains(q)) hand = true;
            Cursor = overBar ? Cursors.SizeNS : (hand ? Cursors.Hand : Cursors.Default);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            Point q = new Point(e.X, e.Y + scroll);
            bool overEx = exBoxRect.Contains(q);
            if (!exBoxRect.IsEmpty && exContentH > exViewH)
            {
                Rectangle track, thumb;
                ExBar(out track, out thumb);
                Rectangle hit = new Rectangle(track.X - Ui.S(4), track.Y, track.Width + Ui.S(8), track.Height);
                if (hit.Contains(q))
                {
                    int maxScroll = Math.Max(0, exContentH - exViewH);
                    if (thumb.Contains(q))
                    {
                        exDrag = true;
                        exDragGrab = q.Y - thumb.Y;
                    }
                    else
                    {
                        exScroll = Math.Max(0, Math.Min(q.Y < thumb.Y ? exScroll - exViewH : exScroll + exViewH, maxScroll));
                        pageDirty = true;
                        Invalidate();
                    }
                    return;
                }
            }
            if (headerFavRect.Contains(q)) { if (FavoriteRequested != null) FavoriteRequested(this, EventArgs.Empty); return; }
            if (editRect.Contains(q)) { if (EditRequested != null) EditRequested(this, EventArgs.Empty); return; }
            if (deleteRect.Contains(q)) { if (DeleteRequested != null) DeleteRequested(this, EventArgs.Empty); return; }
            if (addExampleRect.Contains(q)) { BeginAdd(); return; }
            if (overEx)
            {
                for (int i = 0; i < delRects.Count; i++)
                    if (delRects[i].Contains(q)) { if (ExampleDeleteRequested != null) ExampleDeleteRequested(delIdx[i]); return; }
                for (int i = 0; i < starRects.Count; i++)
                    if (starRects[i].Contains(q)) { if (ExampleFavoriteRequested != null) ExampleFavoriteRequested(starIdx[i]); return; }
                for (int i = 0; i < btnRects.Count; i++)
                    if (btnRects[i].Contains(q)) { Copy(btnPayload[i]); return; }
            }
            for (int i = 0; i < lineRects.Count; i++)
                if (lineRects[i].Contains(q)) { Copy(linePayload[i]); return; }
            for (int i = 0; i < tagRects.Count; i++)
                if (tagRects[i].Contains(q))
                {
                    TagClickedArg = tagPayload[i];
                    if (TagClicked != null) TagClicked(this, EventArgs.Empty);
                    return;
                }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            exDrag = false;
        }

        void Copy(string s)
        {
            try
            {
                Clipboard.SetText(s);
                ShowToast(L.T("toast.copied"));
            }
            catch (ExternalException) { }
        }

        public void ScrollBy(int dy)
        {
            int ns = Math.Max(0, Math.Min(scroll + dy, MaxScroll));
            if (ns == scroll) return;
            scroll = ns;
            Invalidate();
            PositionQuickAdd();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            EnsurePage();
            Graphics g = e.Graphics;
            g.Clear(Ui.Bg);
            int cw = Width - ScrollW;
            if (cw > 0 && page != null && Height > 0)
            {
                Rectangle src = new Rectangle(0, scroll, cw, Height);
                if (src.Y < pageH)
                {
                    if (src.Y + src.Height > pageH) src.Height = pageH - src.Y;
                    if (src.Height > 0)
                        g.DrawImage(page, new Rectangle(0, 0, cw, src.Height), src, GraphicsUnit.Pixel);
                }
            }
            DrawChrome(g);
            PositionQuickAdd();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            pageDirty = true;
            PositionQuickAdd();
        }

        void EnsurePage()
        {
            if (!pageDirty && page != null && pageW == Width && pageEntry == Entry
                && pagePath == CatPath && pageH >= contentH + Ui.S(6)) return;

            // 第一遍按当前已知高度画，画完发现内容超了再加高重画一次
            for (int pass = 0; pass < 2; pass++)
            {
                int want = pass == 0
                    ? Math.Max(Height, contentH > Ui.S(20) ? contentH + Ui.S(60) : Height)
                    : contentH + Ui.S(80);
                if (page == null || pageW != Width || pageH < want)
                {
                    if (page != null) page.Dispose();
                    page = new Bitmap(Math.Max(1, Width), Math.Max(1, want));
                    pageW = Width;
                    pageH = page.Height;
                }
                pageEntry = Entry;
                pagePath = CatPath;
                pageDirty = false;
                using (Graphics g = Graphics.FromImage(page))
                {
                    g.Clear(Ui.Bg);
                    RenderContent(g);
                }
                if (pass == 0 && contentH + Ui.S(6) <= pageH) break;
            }
        }

        void DrawChrome(Graphics g)
        {
            if (MaxScroll > 0)
            {
                int trackX = Width - ScrollW + Ui.S(2);
                int thumbH = Math.Max(Ui.S(40), (int)((float)Height * Height / Math.Max(1, contentH + Ui.S(20))));
                int thumbY = (int)((float)scroll / Math.Max(1, MaxScroll) * (Height - thumbH));
                Ui.Fill(g, Color.FromArgb(52, 78, 63), new Rectangle(trackX, thumbY, Ui.S(5), thumbH), Ui.S(2));
            }
            if (ToastActive && toast.Length > 0)
            {
                using (Font f = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular))
                {
                    Size s = TextRenderer.MeasureText(toast, f);
                    Rectangle r = new Rectangle(Width - s.Width - Ui.S(44), Height - Ui.S(52), s.Width + Ui.S(24), Ui.S(32));
                    Ui.Fill(g, Color.FromArgb(24, 74, 55), r, Ui.S(6));
                    TextRenderer.DrawText(g, toast, f, r, Color.FromArgb(200, 255, 225),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        int DrawWrapped(Graphics g, string text, Font f, Color c, int x, int y, int w)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            Size sz = TextRenderer.MeasureText(g, text, f, new Size(w, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl);
            Rectangle r = new Rectangle(x, y, w, sz.Height + Ui.S(2));
            TextRenderer.DrawText(g, text, f, r, c, TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            return sz.Height + Ui.S(2);
        }

        int Badge(Graphics g, string text, Color color, int x, int y, Font f)
        {
            Size s = TextRenderer.MeasureText(text, f);
            Rectangle r = new Rectangle(x, y, s.Width + Ui.S(16), Ui.S(22));
            using (SolidBrush b = new SolidBrush(Color.FromArgb(32, color)))
            using (GraphicsPath p = Ui.Round(r, Ui.S(4))) g.FillPath(b, p);
            TextRenderer.DrawText(g, text, f, r, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return r.Width;
        }

        void SectionTitle(Graphics g, string title, int x, int y, int w, Font f, string copyText)
        {
            TextRenderer.DrawText(g, title, f, new Point(x, y), Ui.Accent2, TextFormatFlags.NoPrefix);
            int tw = TextRenderer.MeasureText(title, f).Width;
            using (Pen p = new Pen(Color.FromArgb(28, 38, 32)))
                g.DrawLine(p, x + tw + Ui.S(10), y + Ui.S(9), x + w, y + Ui.S(9));

            if (!string.IsNullOrEmpty(copyText))
            {
                string lbl = L.T("btn.copy");
                Size s = TextRenderer.MeasureText(lbl, f);
                Rectangle r = new Rectangle(x + w - s.Width - Ui.S(14), y - Ui.S(4), s.Width + Ui.S(14), Ui.S(22));
                Ui.Stroke(g, Ui.Line, r, Ui.S(4), 1f);
                TextRenderer.DrawText(g, lbl, f, r, Ui.Dim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                btnRects.Add(r);
                btnPayload.Add(copyText);
            }
        }

        void ActionButton(Graphics g, string text, Color color, ref Rectangle store, int x, int y)
        {
            using (Font f = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
            {
                Size s = TextRenderer.MeasureText(text, f);
                Rectangle r = new Rectangle(x, y, s.Width + Ui.S(20), Ui.S(24));
                Ui.Fill(g, Color.FromArgb(20, 28, 23), r, Ui.S(4));
                Ui.Stroke(g, Color.FromArgb(50, color), r, Ui.S(4), 1f);
                TextRenderer.DrawText(g, text, f, r, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                store = r;
            }
        }

        void RenderContent(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            btnRects.Clear(); btnPayload.Clear();
            lineRects.Clear(); linePayload.Clear();
            tagRects.Clear(); tagPayload.Clear();
            starRects.Clear(); starIdx.Clear();
            headerFavRect = Rectangle.Empty;
            delRects.Clear(); delIdx.Clear();
            addExampleRect = Rectangle.Empty;
            editRect = Rectangle.Empty;
            deleteRect = Rectangle.Empty;

            if (Entry == null)
            {
                using (Font f = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular))
                    TextRenderer.DrawText(g, L.T("detail.empty"), f, ClientRectangle, Ui.Dim,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                return;
            }

            CommandItem en = Entry;
            int padX = Ui.S(26);
            int w = Width - padX * 2 - ScrollW;

            using (Font fH1 = Ui.F("Microsoft YaHei UI", 17f, FontStyle.Bold))
            using (Font fBody = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular))
            using (Font fTag = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
            using (Font fSec = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Bold))
            using (Font fMono = Ui.F("Consolas", 9.5f, FontStyle.Regular))
            {
                int y = Ui.S(22);

                TextRenderer.DrawText(g, en.DisplayName(), fH1, new Rectangle(padX, y, w - Ui.S(240), Ui.S(36)), Ui.Text,
                    TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                int ax = padX + w;
                using (Font fBtn = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
                {
                    Size ds = TextRenderer.MeasureText(L.T("btn.delete"), fBtn);
                    int dw = ds.Width + Ui.S(20);
                    ActionButton(g, L.T("btn.delete"), Ui.Danger, ref deleteRect, ax - dw, y + Ui.S(4));
                    ax -= dw + Ui.S(8);
                    Size es = TextRenderer.MeasureText(L.T("btn.edit"), fBtn);
                    int ew = es.Width + Ui.S(20);
                    ActionButton(g, L.T("btn.edit"), Ui.Accent, ref editRect, ax - ew, y + Ui.S(4));
                    ax -= ew + Ui.S(8);
                    string favText = en.Favorite ? L.T("btn.faved") : L.T("btn.fav");
                    Size fs = TextRenderer.MeasureText(favText, fBtn);
                    int fw = fs.Width + Ui.S(20);
                    Rectangle fr = new Rectangle(ax - fw, y + Ui.S(4), fw, Ui.S(24));
                    Ui.Fill(g, Color.FromArgb(20, 28, 23), fr, Ui.S(4));
                    Ui.Stroke(g, Color.FromArgb(50, en.Favorite ? Ui.Accent2 : Ui.Accent), fr, Ui.S(4), 1f);
                    TextRenderer.DrawText(g, favText, fBtn, fr, en.Favorite ? Ui.Accent2 : Ui.Accent,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    headerFavRect = fr;
                }
                y += Ui.S(42);

                int bx = padX;
                string path = string.IsNullOrEmpty(CatPath) ? L.T("status.uncat") : CatPath;
                string exBadge = L.T("badge.examples", en.Examples.Count);
                int bw1 = TextRenderer.MeasureText(path, fTag).Width + Ui.S(16);
                int bw2 = TextRenderer.MeasureText(exBadge, fTag).Width + Ui.S(16);
                if (bw1 > w)
                {
                    while (path.Length > 3 && TextRenderer.MeasureText(path + "…", fTag).Width + Ui.S(16) > w)
                        path = path.Substring(0, path.Length - 1);
                    path += "…";
                    bw1 = TextRenderer.MeasureText(path, fTag).Width + Ui.S(16);
                }
                bx += Badge(g, path, Ui.Accent2, bx, y, fTag) + Ui.S(8);
                if (bx + bw2 - Ui.S(8) > padX + w)
                {
                    bx = padX;
                    y += Ui.S(26);
                }
                bx += Badge(g, exBadge, Ui.Green, bx, y, fTag) + Ui.S(8);
                y += Ui.S(34);

                if (!string.IsNullOrEmpty(en.DisplayBrief()))
                {
                    SectionTitle(g, L.T("section.brief"), padX, y, w, fSec, null);
                    y += Ui.S(26);
                    y += DrawWrapped(g, en.DisplayBrief(), fBody, Ui.Text, padX, y, w);
                    y += Ui.S(14);
                }

                if (!string.IsNullOrEmpty(en.Syntax))
                {
                    SectionTitle(g, L.T("section.syntax"), padX, y, w, fSec, en.Syntax);
                    y += Ui.S(26);
                    int sh = Syntax.Measure(g, en.Syntax, fMono, w - Ui.S(24));
                    Rectangle box = new Rectangle(padX, y, w, sh + Ui.S(20));
                    Ui.Fill(g, Ui.CodeBg, box, Ui.S(6));
                    Ui.Stroke(g, Ui.Line, box, Ui.S(6), 1f);
                    Syntax.Draw(g, en.Syntax, fMono, box.X + Ui.S(12), box.Y + Ui.S(10), w - Ui.S(24), false);
                    lineRects.Add(box); linePayload.Add(en.Syntax);
                    y += box.Height + Ui.S(18);
                }

                SectionTitle(g, L.T("section.examples"), padX, y, w, fSec, null);
                string addTxt = L.T("section.examplesAdd");
                Size addSize = TextRenderer.MeasureText(addTxt, fTag);
                int addW = addSize.Width + Ui.S(18);
                Rectangle ar = new Rectangle(padX + w - addW, y - Ui.S(4), addW, Ui.S(22));
                Ui.Fill(g, Color.FromArgb(20, 40, 31), ar, Ui.S(4));
                Ui.Stroke(g, Color.FromArgb(46, 90, 68), ar, Ui.S(4), 1f);
                TextRenderer.DrawText(g, addTxt, fTag, ar, Ui.Accent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                addExampleRect = ar;
                y += Ui.S(28);

                if (addingExample)
                {
                    int gap = Ui.S(8);
                    int qAddW = Ui.S(58), cancelW = Ui.S(56);
                    int fieldTotal = w - Ui.S(24) - qAddW - cancelW - gap * 3;
                    if (fieldTotal < Ui.S(200)) fieldTotal = Ui.S(200);
                    int cmdW = fieldTotal * 58 / 100;
                    int descW = fieldTotal - cmdW;
                    quickRect = new Rectangle(padX, y, w, Ui.S(38));
                    quickCmdRect = new Rectangle(padX + Ui.S(12), y + Ui.S(5), cmdW, Ui.S(28));
                    quickDescRect = new Rectangle(quickCmdRect.Right + gap, y + Ui.S(5), descW, Ui.S(28));
                    quickAddRect = new Rectangle(quickDescRect.Right + gap, y + Ui.S(4), qAddW, Ui.S(30));
                    quickCancelRect = new Rectangle(quickAddRect.Right + gap, y + Ui.S(4), cancelW, Ui.S(30));
                    Ui.Fill(g, Color.FromArgb(18, 30, 24), quickRect, Ui.S(6));
                    Ui.Stroke(g, Color.FromArgb(40, 70, 55), quickRect, Ui.S(6), 1f);
                    y += quickRect.Height + Ui.S(10);
                }
                else
                {
                    quickRect = Rectangle.Empty;
                    HideQuick();
                }

                if (en.Examples.Count == 0)
                {
                    exBoxRect = Rectangle.Empty;
                    exContentH = 0;
                    exViewH = 0;
                    exScroll = 0;
                    Rectangle eb = new Rectangle(padX, y, w, Ui.S(46));
                    Ui.Fill(g, Ui.CodeBg, eb, Ui.S(6));
                    Ui.Stroke(g, Ui.Line, eb, Ui.S(6), 1f);
                    TextRenderer.DrawText(g, L.T("examples.empty"), fTag, eb, Ui.Dim,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    y += eb.Height + Ui.S(18);
                }
                else
                {
                    int btnW = Ui.S(56);
                    int btnH = Ui.S(24);
                    int starW = Ui.S(26);
                    int starGap = Ui.S(6);
                    int delW = Ui.S(46);
                    int langGap = Ui.S(6);
                    using (Font fDesc = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular))
                    using (Font fLang = Ui.F("Microsoft YaHei UI", 7.5f, FontStyle.Regular))
                    {
                        List<int> codeHeights = new List<int>();
                        List<Size> descSizes = new List<Size>();
                        List<string> langs = new List<string>();
                        List<int> badgeWs = new List<int>();
                        int maxBadgeW = 0;
                        for (int i = 0; i < en.Examples.Count; i++)
                        {
                            string lang = Syntax.Detect(en.Examples[i].Cmd);
                            int bw = TextRenderer.MeasureText(lang, fLang).Width + Ui.S(10);
                            langs.Add(lang);
                            badgeWs.Add(bw);
                            if (bw > maxBadgeW) maxBadgeW = bw;
                        }
                        int innerAvail = w - Ui.S(24) - btnW - Ui.S(14) - starW - starGap - delW - starGap - maxBadgeW - langGap;
                        bool showBadge = innerAvail >= Ui.S(110);
                        int innerW = showBadge ? innerAvail
                            : w - Ui.S(24) - btnW - Ui.S(14) - starW - starGap - delW - starGap;
                        if (innerW < Ui.S(80)) innerW = Ui.S(80);
                        int hh = 0;
                        for (int i = 0; i < en.Examples.Count; i++)
                        {
                            int ch = Syntax.Measure(g, en.Examples[i].Cmd, fMono, innerW);
                            string desc = en.Examples[i].DisplayDesc();
                            Size sd = string.IsNullOrEmpty(desc) ? Size.Empty
                                : TextRenderer.MeasureText(g, desc, fDesc, new Size(w - Ui.S(48), int.MaxValue), TextFormatFlags.WordBreak);
                            int rowH = ch + (sd.Height > 0 ? Ui.S(5) + sd.Height : 0);
                            codeHeights.Add(ch);
                            descSizes.Add(sd);
                            hh += Math.Max(rowH, btnH) + Ui.S(14);
                        }

                        int exTotal = hh + Ui.S(12);
                        int viewH = Math.Min(exTotal, Ui.S(320));
                        int maxScroll = Math.Max(0, exTotal - viewH);
                        exScroll = Math.Max(0, Math.Min(exScroll, maxScroll));
                        exContentH = exTotal;
                        exViewH = viewH;
                        Rectangle box = new Rectangle(padX, y, w, viewH);
                        exBoxRect = box;
                        Ui.Fill(g, Ui.CodeBg, box, Ui.S(6));

                        using (Bitmap view = new Bitmap(Math.Max(1, w), Math.Max(1, viewH)))
                        using (Graphics vg = Graphics.FromImage(view))
                        {
                            vg.Clear(Ui.CodeBg);
                            vg.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                            int ly = Ui.S(8) - exScroll;
                            for (int i = 0; i < en.Examples.Count; i++)
                            {
                                Syntax.Draw(vg, en.Examples[i].Cmd, fMono, Ui.S(12), ly, innerW, false);

                                int delX = w - Ui.S(12) - btnW - starGap - starW - starGap - delW;
                                Rectangle dr2 = new Rectangle(delX, ly, delW, btnH);
                                Ui.Fill(vg, Color.FromArgb(32, 24, 24), dr2, Ui.S(4));
                                Ui.Stroke(vg, Color.FromArgb(58, 42, 42), dr2, Ui.S(4), 1f);
                                TextRenderer.DrawText(vg, L.T("btn.delete"), fTag, dr2, Color.FromArgb(205, 140, 140),
                                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                                delRects.Add(new Rectangle(box.X + delX, box.Y + ly, delW, btnH));
                                delIdx.Add(i);

                                Rectangle sr = new Rectangle(w - Ui.S(12) - btnW - starGap - starW, ly, starW, btnH);
                                Ui.Fill(vg, Color.FromArgb(24, 34, 28), sr, Ui.S(4));
                                Ui.Stroke(vg, Color.FromArgb(42, 58, 48), sr, Ui.S(4), 1f);
                                bool starOn = en.Examples[i].Favorite;
                                using (Font fStar = Ui.F("Microsoft YaHei UI", 10.5f, FontStyle.Regular))
                                    TextRenderer.DrawText(vg, starOn ? "★" : "☆", fStar, sr,
                                        starOn ? Ui.Accent2 : Ui.Dim,
                                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                                starRects.Add(new Rectangle(box.X + sr.X, box.Y + ly, starW, btnH));
                                starIdx.Add(i);

                                Rectangle br = new Rectangle(w - btnW - Ui.S(12), ly, btnW, btnH);
                                Ui.Fill(vg, Color.FromArgb(24, 34, 28), br, Ui.S(4));
                                Ui.Stroke(vg, Color.FromArgb(42, 58, 48), br, Ui.S(4), 1f);
                                TextRenderer.DrawText(vg, L.T("btn.copy"), fTag, br, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                                btnRects.Add(new Rectangle(box.X + br.X, box.Y + ly, btnW, btnH));
                                btnPayload.Add(en.Examples[i].Cmd);

                                if (showBadge)
                                {
                                    Rectangle badge = new Rectangle(delX - langGap - badgeWs[i], ly + Ui.S(3), badgeWs[i], Ui.S(18));
                                    Ui.Fill(vg, Color.FromArgb(18, 38, 29), badge, Ui.S(4));
                                    Ui.Stroke(vg, Color.FromArgb(40, 78, 58), badge, Ui.S(4), 1f);
                                    TextRenderer.DrawText(vg, langs[i], fLang, badge, Ui.Accent,
                                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                                }

                                if (descSizes[i].Height > 0)
                                {
                                    Rectangle drect = new Rectangle(Ui.S(12), ly + codeHeights[i] + Ui.S(5), w - Ui.S(48), descSizes[i].Height);
                                    TextRenderer.DrawText(vg, en.Examples[i].DisplayDesc(), fDesc, drect, Ui.ListText,
                                        TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                                }

                                int rowH = codeHeights[i] + (descSizes[i].Height > 0 ? Ui.S(5) + descSizes[i].Height : 0);
                                ly += Math.Max(rowH, btnH) + Ui.S(14);
                            }
                            g.DrawImage(view, box.X, box.Y);
                        }
                        Ui.Stroke(g, Ui.Line, box, Ui.S(6), 1f);

                        if (exTotal > viewH)
                        {
                            Rectangle track, thumb;
                            ExBar(out track, out thumb);
                            Ui.Fill(g, Color.FromArgb(14, 22, 18), track, Ui.S(2));
                            Ui.Fill(g, Color.FromArgb(60, 100, 80), thumb, Ui.S(2));
                        }
                        y += box.Height + Ui.S(18);
                    }
                }

                if (!string.IsNullOrEmpty(en.Tags))
                {
                    SectionTitle(g, L.T("section.tags"), padX, y, w, fSec, null);
                    y += Ui.S(26);
                    string[] tags = en.Tags.Split(new char[] { ',', '，' }, StringSplitOptions.RemoveEmptyEntries);
                    int tx = padX;
                    int th = Ui.S(24);
                    foreach (string t in tags)
                    {
                        string tt = t.Trim();
                        if (tt.Length == 0) continue;
                        Size s3 = TextRenderer.MeasureText(tt, fTag);
                        int cw = s3.Width + Ui.S(16);
                        if (tx + cw > padX + w) { tx = padX; y += th + Ui.S(6); }
                        Rectangle tr = new Rectangle(tx, y, cw, th);
                        Ui.Fill(g, Color.FromArgb(20, 29, 24), tr, Ui.S(4));
                        TextRenderer.DrawText(g, tt, fTag, tr, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        tagRects.Add(tr); tagPayload.Add(tt);
                        tx += cw + Ui.S(6);
                    }
                    y += th + Ui.S(18);
                }

                if (!string.IsNullOrEmpty(en.DisplayNote()))
                {
                    SectionTitle(g, L.T("section.note"), padX, y, w, fSec, null);
                    y += Ui.S(26);
                    y += DrawWrapped(g, en.DisplayNote(), fBody, Ui.Muted, padX, y, w);
                    y += Ui.S(10);
                }

                contentH = y + Ui.S(30);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && page != null) { page.Dispose(); page = null; }
            base.Dispose(disposing);
        }
    }

    public class StatusBar : Control
    {
        public string LeftText = "";
        public List<string> Items = new List<string>();

        public StatusBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(14, 20, 17);
            Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);
            int padX = Ui.S(20);
            int gap = Ui.S(22);

            using (Font f = Font)
            {
                Size ls = TextRenderer.MeasureText(LeftText ?? "", f);
                int leftW = Math.Min(ls.Width + Ui.S(2), Math.Max(Ui.S(60), Width / 2));
                Rectangle lr = new Rectangle(padX, 0, leftW, Height);
                TextRenderer.DrawText(g, LeftText ?? "", f, lr, Ui.Dim,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                // 从右往左排，右侧留白固定；放不下的条目自动省略
                int right = Width - padX;
                int minX = lr.Right + gap;
                for (int i = Items.Count - 1; i >= 0; i--)
                {
                    Size s = TextRenderer.MeasureText(Items[i], f);
                    int x = right - s.Width;
                    if (x < minX) break;
                    TextRenderer.DrawText(g, Items[i], f, new Rectangle(x, 0, s.Width, Height), Ui.Muted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    right = x - gap;
                }
            }
        }
    }
}
