using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace LinuxCmdLookup
{
    // ---------- 数据模型 ----------
    public class Entry
    {
        public string Os = "";
        public string Cat = "";
        public string Name = "";
        public string Brief = "";
        public string Syntax = "";
        public string[] Examples = new string[0];
        public string[] ExCmd = new string[0];
        public string[] ExDesc = new string[0];
        public string Tags = "";
        public string Note = "";
        public string Blob = "";
        public int OsRank = 9;

        public string InstallBadge()
        {
            if (Os != "Kali工具") return "";
            string n = Note;
            if (n.StartsWith("默认安装")) return "默认已装";
            if (n.StartsWith("需安装")) return "需安装";
            if (n.StartsWith("需下载")) return "需下载";
            return "";
        }

        public string NoteBody()
        {
            string n = Note;
            int i = n.IndexOf('；');
            if (Os == "Kali工具" && i > 0 && i < 40) return n.Substring(i + 1);
            return n;
        }
    }

    public static class DataStore
    {
        public static List<Entry> All = new List<Entry>();

        public static void Load()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            string res = null;
            foreach (string r in asm.GetManifestResourceNames())
                if (r.EndsWith("data.txt", StringComparison.OrdinalIgnoreCase)) res = r;
            if (res == null) return;

            string text;
            using (Stream s = asm.GetManifestResourceStream(res))
            using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
                text = sr.ReadToEnd();

            text = text.Replace("\r\n", "\n").Replace("\r", "\n");
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.TrimEnd();
                if (line.Length == 0 || line.StartsWith("#")) continue;
                string[] f = line.Split('\t');
                if (f.Length < 8) continue;
                Entry e = new Entry();
                e.Os = f[0].Trim();
                e.Cat = f[1].Trim();
                e.Name = f[2].Trim();
                e.Brief = f[3].Trim();
                e.Syntax = f[4].Trim();
                string ex = f[5].Trim();
                e.Examples = ex.Length == 0 ? new string[0] : ex.Split(new string[] { " ;;; " }, StringSplitOptions.RemoveEmptyEntries);
                // 每条示例可写成「命令 || 这条命令干什么」，拆开显示：上面命令，下面一句白话说明
                e.ExCmd = new string[e.Examples.Length];
                e.ExDesc = new string[e.Examples.Length];
                for (int i = 0; i < e.Examples.Length; i++)
                {
                    string item = e.Examples[i];
                    int bar = item.IndexOf("||", StringComparison.Ordinal);
                    if (bar > 0)
                    {
                        e.ExCmd[i] = item.Substring(0, bar).Trim();
                        e.ExDesc[i] = item.Substring(bar + 2).Trim();
                    }
                    else
                    {
                        e.ExCmd[i] = item.Trim();
                        e.ExDesc[i] = "";
                    }
                }
                e.Tags = f[6].Trim();
                e.Note = f[7].Trim();
                if (e.Name.Length == 0) continue;

                if (e.Os == "通用") e.OsRank = 0;
                else if (e.Os == "Debian") e.OsRank = 1;
                else if (e.Os == "Ubuntu") e.OsRank = 2;
                else if (e.Os == "Kali") e.OsRank = 3;
                else if (e.Os == "Kali工具") e.OsRank = 4;
                else if (e.Os == "CMD") e.OsRank = 5;
                else if (e.Os == "PowerShell") e.OsRank = 6;
                else if (e.Os == "Docker") e.OsRank = 7;
                else if (e.Os == "Windows") e.OsRank = 8;
                else e.OsRank = 9;

                e.Blob = (e.Os + " " + e.Cat + " " + e.Name + " " + e.Brief + " " + e.Syntax + " " +
                          string.Join(" ", e.Examples) + " " + e.Tags + " " + e.Note).ToLowerInvariant();
                All.Add(e);
            }
        }
    }

    public static class Ui
    {
        public static float K = 1f;
        public static int S(int v) { return (int)Math.Round(v * K); }
        public static int S(float v) { return (int)Math.Round(v * K); }

        public static readonly Color Bg = Color.FromArgb(15, 18, 24);
        public static readonly Color PanelBg = Color.FromArgb(22, 27, 36);
        public static readonly Color Card = Color.FromArgb(27, 34, 46);
        public static readonly Color Hover = Color.FromArgb(24, 30, 41);
        public static readonly Color Line = Color.FromArgb(36, 44, 58);
        public static readonly Color Text = Color.FromArgb(230, 237, 247);
        public static readonly Color Muted = Color.FromArgb(138, 147, 166);
        public static readonly Color Dim = Color.FromArgb(104, 114, 133);
        public static readonly Color Accent = Color.FromArgb(78, 161, 255);
        public static readonly Color Accent2 = Color.FromArgb(255, 184, 107);
        public static readonly Color Green = Color.FromArgb(86, 214, 160);
        public static readonly Color CodeBg = Color.FromArgb(11, 14, 20);

        public static Font F(string family, float size, FontStyle style)
        {
            try { return new Font(family, size, style); }
            catch { return new Font(FontFamily.GenericSansSerif, size, style); }
        }

        public static GraphicsPath Round(Rectangle r, int rad)
        {
            GraphicsPath p = new GraphicsPath();
            if (rad <= 0) { p.AddRectangle(r); return p; }
            int d = rad * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Fill(Graphics g, Color c, Rectangle r, int rad)
        {
            using (GraphicsPath p = Round(r, rad)) using (SolidBrush b = new SolidBrush(c)) g.FillPath(b, p);
        }

        public static void Stroke(Graphics g, Color c, Rectangle r, int rad, float w)
        {
            using (GraphicsPath p = Round(r, rad)) using (Pen pen = new Pen(c, w)) g.DrawPath(pen, p);
        }
    }

    // ---------- 结果列表（自绘，含自定义滚动条） ----------
    public class ResultList : Control
    {
        public List<Entry> Items = new List<Entry>();
        public int Selected = -1;
        int scroll = 0;
        int hover = -1;

        public event EventHandler SelectionChanged;
        public event EventHandler NavUp;      // 在第一条再按上键：退回上一排分类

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
                if (Selected <= 0 && NavUp != null) { NavUp(this, EventArgs.Empty); }
                else MoveSel(-1);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.PageDown) { MoveSel(page); e.Handled = true; }
            else if (e.KeyCode == Keys.PageUp) { MoveSel(-page); e.Handled = true; }
            else if (e.KeyCode == Keys.Home)
            {
                if (Items.Count > 0 && Selected != 0) { Selected = 0; scroll = 0; Invalidate(); if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty); }
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.End)
            {
                if (Items.Count > 0 && Selected != Items.Count - 1) { Selected = Items.Count - 1; EnsureVisible(); Invalidate(); if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty); }
                e.Handled = true;
            }
        }

        int ItemH { get { return Ui.S(74); } }
        int ScrollW { get { return Ui.S(8); } }
        int MaxScroll { get { return Math.Max(0, Items.Count * ItemH - Height); } }

        public void SetItems(List<Entry> list)
        {
            Items = list;
            scroll = 0;
            Selected = Items.Count > 0 ? 0 : -1;
            hover = -1;
            Invalidate();
            if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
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
                if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
            }
        }

        // 供自检：模拟按一次键（走真实键盘逻辑）
        public void SimulateKeyPress(Keys k)
        {
            OnKeyDown(new KeyEventArgs(k));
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

        // 供外部（滚轮转发）调用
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
            int idx = (e.Y + scroll) / ItemH;
            if (idx >= Items.Count) idx = -1;
            if (idx != hover) { hover = idx; Invalidate(); }
            Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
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
            int idx = (e.Y + scroll) / ItemH;
            if (idx >= 0 && idx < Items.Count && idx != Selected)
            {
                Selected = idx;
                Invalidate();
                if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
            }
        }

        Bitmap buf;

        // 自绘缓冲：整幅重画再贴图，滚动时不会残留旧内容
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
                    Rectangle r1 = new Rectangle(0, Height / 2 - Ui.S(40), Width, Ui.S(26));
                    TextRenderer.DrawText(g, "没有匹配的命令", f1, r1, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                    Rectangle r2 = new Rectangle(0, Height / 2 - Ui.S(8), Width, Ui.S(40));
                    TextRenderer.DrawText(g, "试试更短的词，或换一个说法\r\n例如：扫描 / 密码 / 抓包 / 提权", f2, r2, Ui.Dim, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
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
                    Entry en = Items[i];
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

                    // 名称
                    TextRenderer.DrawText(g, en.Name, fName,
                        new Rectangle(x, y, r.Width - Ui.S(120), Ui.S(24)),
                        sel ? Ui.Accent : Ui.Text, TextFormatFlags.Left | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                    // 右侧系统标签
                    string osTxt = en.Os;
                    Size osSize = TextRenderer.MeasureText(osTxt, fSmall);
                    Rectangle osRect = new Rectangle(r.Right - osSize.Width - Ui.S(12), y + Ui.S(3), osSize.Width + Ui.S(2), Ui.S(18));
                    Color osColor = OsColor(en.Os);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(30, osColor))) 
                    using (GraphicsPath p = Ui.Round(osRect, Ui.S(4))) g.FillPath(b, p);
                    TextRenderer.DrawText(g, osTxt, fSmall, osRect, osColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                    // 第二行：分类 + 简述
                    string second = en.Cat;
                    Rectangle r2 = new Rectangle(x, y + Ui.S(28), r.Width - Ui.S(30), Ui.S(20));
                    Size catSize = TextRenderer.MeasureText(second, fSmall);
                    TextRenderer.DrawText(g, second, fSmall, new Rectangle(x, y + Ui.S(29), catSize.Width + 2, Ui.S(18)), Ui.Accent2, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                    string brief = en.Brief;
                    if (brief.Length > 0)
                    {
                        Rectangle rb = new Rectangle(x + catSize.Width + Ui.S(10), y + Ui.S(28), r.Width - catSize.Width - Ui.S(44), Ui.S(20));
                        TextRenderer.DrawText(g, brief, fBrief, rb, Ui.Muted, TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                    }
                }
            }

            // 滚动条
            if (MaxScroll > 0)
            {
                int trackX = Width - ScrollW + Ui.S(1);
                int trackH = Height;
                int thumbH = Math.Max(Ui.S(36), (int)((float)Height * Height / (Items.Count * h)));
                int thumbY = (int)((float)scroll / MaxScroll * (trackH - thumbH));
                Rectangle tr = new Rectangle(trackX, 0, Ui.S(4), trackH);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(20, 25, 34))) g.FillRectangle(b, tr);
                Ui.Fill(g, Color.FromArgb(58, 70, 90), new Rectangle(trackX, thumbY, Ui.S(4), thumbH), Ui.S(2));
            }
        }

        public static Color OsColor(string os)
        {
            if (os == "通用") return Color.FromArgb(120, 180, 255);
            if (os == "Debian") return Color.FromArgb(215, 110, 145);
            if (os == "Ubuntu") return Color.FromArgb(233, 132, 62);
            if (os == "Kali") return Color.FromArgb(86, 214, 160);
            if (os == "Kali工具") return Color.FromArgb(178, 140, 255);
            if (os == "CMD") return Color.FromArgb(86, 200, 220);
            if (os == "PowerShell") return Color.FromArgb(95, 125, 235);
            if (os == "Docker") return Color.FromArgb(43, 176, 235);
            if (os == "Windows") return Color.FromArgb(140, 186, 255);
            return Ui.Muted;
        }
    }

    // ---------- 筛选标签栏（支持自动换行） ----------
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
        public int KeyIdx = 0;                 // 键盘焦点所在的 chip
        public event EventHandler Changed;
        public event EventHandler Activated;   // 回车确认进入
        public event EventHandler NavUp;       // 上键：交给上一层
        public event EventHandler NavDown;     // 下键：交给下一层

        // 各级菜单用不同颜色区分
        public Color SelFill = Color.FromArgb(38, 78, 128);
        public Color SelText = Color.FromArgb(78, 161, 255);
        public Color HoverFill = Color.FromArgb(32, 40, 53);
        public Color BorderCol;

        int hoverIdx = -1;

        public ChipBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Ui.PanelBg;
            BorderCol = Ui.Line;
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

        // ---------- 键盘操作：左右移动、上下换层、回车进入、Tab 条内切换 ----------
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            if (Chips.Count > 0) KeyIdx = Math.Max(0, Math.Min(Selected, Chips.Count - 1));
            Invalidate();
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);
            Invalidate();
        }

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
                // 左右走到哪个分类，就直接把它选上并展开下一级，不用再按回车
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
                int dir = e.KeyCode == Keys.Up ? -1 : 1;
                int best = -1, bestX = int.MaxValue, bestRow = int.MaxValue;
                using (Font f = CfgFont())
                {
                    List<Rectangle> rs = LayoutRects(f);
                    if (KeyIdx >= rs.Count) return;
                    Rectangle cur = rs[KeyIdx];
                    for (int i = 0; i < rs.Count; i++)
                    {
                        if (i == KeyIdx) continue;
                        int dy = rs[i].Y - cur.Y;
                        if (dir < 0 ? dy >= 0 : dy <= 0) continue;     // 不在目标方向
                        int rowAbs = Math.Abs(dy);
                        if (rowAbs > Ui.S(60)) continue;               // 只看相邻一行
                        int dx = Math.Abs(rs[i].X - cur.X);
                        if (best < 0 || rowAbs < bestRow || (rowAbs == bestRow && dx < bestX))
                        { best = i; bestRow = rowAbs; bestX = dx; }
                    }
                }
                if (best >= 0) { KeyIdx = best; Invalidate(); }
                else if (dir < 0) { if (NavUp != null) NavUp(this, EventArgs.Empty); }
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

        protected override bool ProcessDialogKey(Keys keyData)
        {
            return base.ProcessDialogKey(keyData);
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

        // 供自检：按索引模拟点击某个 chip（走真实命中逻辑）
        public void SimulateClick(int index)
        {
            using (Font f = CfgFont())
            {
                List<Rectangle> rs = LayoutRects(f);
                if (index < 0 || index >= rs.Count) return;
                Rectangle r = rs[index];
                OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, r.X + r.Width / 2, r.Y + r.Height / 2, 0));
            }
        }

        // 供自检：模拟按一次键（走真实键盘逻辑）
        public void SimulateKeyPress(Keys k)
        {
            OnKeyDown(new KeyEventArgs(k));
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
                    // 键盘焦点环：Tab / 方向键进来后，当前定位的 chip 描一圈亮边
                    if (Focused && i == KeyIdx)
                    {
                        Rectangle kr = Rectangle.Inflate(r, 1, 1);
                        Ui.Stroke(g, Color.FromArgb(210, 150, 195, 255), kr, Ui.S(14), 1.6f);
                    }
                }
            }
        }
    }
    // ---------- 详情面板（自绘，含滚动与点击复制） ----------
    public class DetailView : Control
    {
        public Entry Entry;
        public string StatusText = "";
        int scroll = 0;
        int contentH = 0;
        Bitmap page;
        int pageW, pageH;
        Entry pageEntry;
        bool pageDirty = true;

        List<Rectangle> btnRects = new List<Rectangle>();        List<string> btnPayload = new List<string>();
        List<Point> btnCursor = new List<Point>();
        List<Rectangle> lineRects = new List<Rectangle>();
        List<string> linePayload = new List<string>();
        List<Rectangle> tagRects = new List<Rectangle>();
        List<string> tagPayload = new List<string>();

        string toast = "";
        DateTime toastUntil = DateTime.MinValue;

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

        public void SetEntry(Entry e)
        {
            Entry = e;
            scroll = 0;
            contentH = 0;
            pageDirty = true;
            Invalidate();
        }

        // 仅供自检：重绘一次拿到按钮矩形，逐个模拟点击，校验剪贴板内容与单条示例一致
        public string VerifyCopy()
        {
            StringBuilder sb = new StringBuilder();
            btnRects.Clear(); btnPayload.Clear();
            using (Bitmap bmp = new Bitmap(Math.Max(1, Width), Math.Max(1, Height)))
            using (Graphics g = Graphics.FromImage(bmp))
                OnPaint(new PaintEventArgs(g, new Rectangle(0, 0, Width, Height)));
            int n = btnRects.Count, ok = 0;
            for (int i = 0; i < n; i++)
            {
                Rectangle r = btnRects[i];
                string want = btnPayload[i];
                try { Clipboard.SetText("__RESET__"); } catch { }
                OnMouseDown(new MouseEventArgs(MouseButtons.Left, 1, r.X + r.Width / 2, r.Y + r.Height / 2 - scroll, 0));
                string got = "";
                try { got = Clipboard.GetText(); } catch { }
                if (got == want && got.IndexOf(";;;") < 0) ok++;
                else sb.AppendLine("  MISMATCH #" + i + " want=[" + want + "] got=[" + got + "]");
            }
            sb.AppendLine("Entry=" + (Entry != null ? Entry.Name : "-") + " buttons=" + n + " ok=" + ok);
            return sb.ToString();
        }

        int ScrollW { get { return Ui.S(10); } }
        public int ContentH { get { return contentH; } }
        public int ScrollPos { get { return scroll; } }
        int MaxScroll { get { return Math.Max(0, contentH - Height + Ui.S(20)); } }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ScrollBy(-e.Delta / 120 * Ui.S(80));
        }

        string HitCopyText(Point p)
        {
            for (int i = 0; i < lineRects.Count; i++)
                if (lineRects[i].Contains(p)) return linePayload[i];
            return null;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Point q = new Point(e.X, e.Y + scroll);
            bool hand = false;
            for (int i = 0; i < btnRects.Count; i++) if (btnRects[i].Contains(q)) hand = true;
            for (int i = 0; i < lineRects.Count; i++) if (lineRects[i].Contains(q)) hand = true;
            for (int i = 0; i < tagRects.Count; i++) if (tagRects[i].Contains(q)) hand = true;
            Cursor = hand ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            Point q = new Point(e.X, e.Y + scroll);
            for (int i = 0; i < btnRects.Count; i++)
            {
                if (btnRects[i].Contains(q)) { Copy(btnPayload[i]); return; }
            }
            string t = HitCopyText(q);
            if (t != null) { Copy(t); return; }
            for (int i = 0; i < tagRects.Count; i++)
            {
                if (tagRects[i].Contains(q))
                {
                    EventHandler h = TagClicked;
                    if (h != null) { TagClickedArg = tagPayload[i]; h(this, EventArgs.Empty); }
                    return;
                }
            }
        }

        public event EventHandler TagClicked;
        public string TagClickedArg = "";

        void Copy(string s)
        {
            try { Clipboard.SetText(s); ShowToast("已复制到剪贴板"); }
            catch { }
        }

        int DrawWrapped(Graphics g, string text, Font f, Color c, int x, int y, int w)
        {
            if (text == null || text.Length == 0) return 0;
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
            using (Pen p = new Pen(Color.FromArgb(30, 38, 50)))
                g.DrawLine(p, x + tw + Ui.S(10), y + Ui.S(9), x + w, y + Ui.S(9));

            if (!string.IsNullOrEmpty(copyText))
            {
                string lbl = "复制";
                Size s = TextRenderer.MeasureText(lbl, f);
                Rectangle r = new Rectangle(x + w - s.Width - Ui.S(14), y - Ui.S(4), s.Width + Ui.S(14), Ui.S(22));
                Ui.Stroke(g, Ui.Line, r, Ui.S(4), 1f);
                TextRenderer.DrawText(g, lbl, f, r, Ui.Dim, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                btnRects.Add(r);
                btnPayload.Add(copyText);
            }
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
        }

        // 内容整页绘制到 page 位图（坐标不滚动），滚动时只贴不同的一段
        void EnsurePage()
        {
            int need = contentH > Ui.S(20) ? contentH + Ui.S(60) : Height;
            if (!pageDirty && page != null && pageW == Width && pageEntry == Entry && pageH >= contentH + Ui.S(6)) return;
            int want = Math.Max(Height, need);
            if (page == null || pageW != Width || pageH < want)
            {
                if (page != null) page.Dispose();
                page = new Bitmap(Math.Max(1, Width), Math.Max(1, want));
                pageW = Width;
                pageH = page.Height;
            }
            pageEntry = Entry;
            pageDirty = false;
            using (Graphics g = Graphics.FromImage(page))
            {
                g.Clear(Ui.Bg);
                RenderContent(g);
            }
            if (contentH + Ui.S(6) > pageH)
            {
                int want2 = contentH + Ui.S(80);
                if (page != null) page.Dispose();
                page = new Bitmap(Math.Max(1, Width), Math.Max(1, want2));
                pageW = Width;
                pageH = page.Height;
                using (Graphics g = Graphics.FromImage(page))
                {
                    g.Clear(Ui.Bg);
                    RenderContent(g);
                }
            }
        }

        // 滚动条 + 复制提示（不随内容滚动）
        void DrawChrome(Graphics g)
        {
            if (MaxScroll > 0)
            {
                int trackX = Width - ScrollW + Ui.S(2);
                int thumbH = Math.Max(Ui.S(40), (int)((float)Height * Height / Math.Max(1, contentH + Ui.S(20))));
                int thumbY = (int)((float)scroll / Math.Max(1, MaxScroll) * (Height - thumbH));
                Ui.Fill(g, Color.FromArgb(52, 64, 84), new Rectangle(trackX, thumbY, Ui.S(5), thumbH), Ui.S(2));
            }
            if (ToastActive && toast.Length > 0)
            {
                using (Font f = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular))
                {
                    Size s = TextRenderer.MeasureText(toast, f);
                    Rectangle r = new Rectangle(Width - s.Width - Ui.S(44), Height - Ui.S(52), s.Width + Ui.S(24), Ui.S(32));
                    Ui.Fill(g, Color.FromArgb(40, 90, 70), r, Ui.S(6));
                    TextRenderer.DrawText(g, toast, f, r, Color.FromArgb(190, 255, 220),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }
        }

        // 窗口尺寸/缩放变化时通知重排内容页
        public void InvalidatePage() { pageDirty = true; }

        // 滚轮/拖动时调用
        public void ScrollBy(int dy)
        {
            int ns = Math.Max(0, Math.Min(scroll + dy, MaxScroll));
            if (ns == scroll) return;
            scroll = ns;
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && page != null) { page.Dispose(); page = null; }
            base.Dispose(disposing);
        }

        void RenderContent(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            btnRects.Clear(); btnPayload.Clear();
            lineRects.Clear(); linePayload.Clear();
            tagRects.Clear(); tagPayload.Clear();

            if (Entry == null)
            {
                using (Font f = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular))
                    TextRenderer.DrawText(g, "在左侧选择一条命令查看详情", f, ClientRectangle, Ui.Dim,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            Entry en = Entry;
            int padX = Ui.S(26);
            int w = Width - padX * 2 - ScrollW;

            using (Font fH1 = Ui.F("Microsoft YaHei UI", 17f, FontStyle.Bold))
            using (Font fBody = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular))
            using (Font fTag = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
            using (Font fSec = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Bold))
            using (Font fMono = Ui.F("Consolas", 9.5f, FontStyle.Regular))
            {
                int y = Ui.S(22);

                // 名称
                TextRenderer.DrawText(g, en.Name, fH1, new Rectangle(padX, y, w, Ui.S(36)), Ui.Text,
                    TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                y += Ui.S(42);

                // 徽章行
                int bx = padX;
                bx += Badge(g, en.Os, ResultList.OsColor(en.Os), bx, y, fTag) + Ui.S(8);
                bx += Badge(g, en.Cat, Ui.Accent2, bx, y, fTag) + Ui.S(8);
                string ins = en.InstallBadge();
                if (ins.Length > 0) bx += Badge(g, ins, ins == "默认已装" ? Ui.Green : Ui.Muted, bx, y, fTag) + Ui.S(8);
                y += Ui.S(34);

                // 干什么用的
                if (en.Brief.Length > 0)
                {
                    SectionTitle(g, "用途", padX, y, w, fSec, null);
                    y += Ui.S(26);
                    y += DrawWrapped(g, en.Brief, fBody, Ui.Text, padX, y, w);
                    y += Ui.S(14);
                }

                // 语法
                if (en.Syntax.Length > 0 && en.Syntax != "-")
                {
                    SectionTitle(g, "语法", padX, y, w, fSec, en.Syntax);
                    y += Ui.S(26);
                    Size sz = TextRenderer.MeasureText(en.Syntax, fMono, new Size(w - Ui.S(24), int.MaxValue), TextFormatFlags.WordBreak);
                    Rectangle box = new Rectangle(padX, y, w, sz.Height + Ui.S(20));
                    Ui.Fill(g, Ui.CodeBg, box, Ui.S(6));
                    Ui.Stroke(g, Ui.Line, box, Ui.S(6), 1f);
                    TextRenderer.DrawText(g, en.Syntax, fMono, new Rectangle(box.X + Ui.S(12), box.Y + Ui.S(10), box.Width - Ui.S(24), sz.Height), Ui.Green,
                        TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                    lineRects.Add(box); linePayload.Add(en.Syntax);
                    y += box.Height + Ui.S(18);
                }

                // 示例
                if (en.Examples.Length > 0)
                {
                    SectionTitle(g, "常用命令（复制即用）", padX, y, w, fSec, null);
                    y += Ui.S(28);

                    int btnW = Ui.S(56);
                    int btnH = Ui.S(24);
                    int innerW = w - Ui.S(24) - btnW - Ui.S(14);
                    Font fDesc = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
                    List<Size> cmdSizes = new List<Size>();
                    List<Size> descSizes = new List<Size>();
                    int hh = 0;
                    for (int i = 0; i < en.Examples.Length; i++)
                    {
                        Size sc = TextRenderer.MeasureText(g, en.ExCmd[i], fMono, new Size(innerW, int.MaxValue), TextFormatFlags.WordBreak);
                        Size sd = en.ExDesc[i].Length == 0 ? Size.Empty
                            : TextRenderer.MeasureText(g, en.ExDesc[i], fDesc, new Size(w - Ui.S(48), int.MaxValue), TextFormatFlags.WordBreak);
                        cmdSizes.Add(sc);
                        descSizes.Add(sd);
                        int rowH = sc.Height + (sd.Height > 0 ? Ui.S(5) + sd.Height : 0);
                        hh += Math.Max(rowH, btnH) + Ui.S(14);
                    }
                    Rectangle box = new Rectangle(padX, y, w, hh + Ui.S(12));
                    Ui.Fill(g, Ui.CodeBg, box, Ui.S(6));
                    Ui.Stroke(g, Ui.Line, box, Ui.S(6), 1f);

                    int ly = box.Y + Ui.S(8);
                    for (int i = 0; i < en.Examples.Length; i++)
                    {
                        Rectangle tr = new Rectangle(box.X + Ui.S(12), ly, innerW, cmdSizes[i].Height);
                        TextRenderer.DrawText(g, en.ExCmd[i], fMono, tr, Ui.Text, TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

                        if (descSizes[i].Height > 0)
                        {
                            Rectangle dr = new Rectangle(box.X + Ui.S(12), tr.Bottom + Ui.S(5), w - Ui.S(48), descSizes[i].Height);
                            TextRenderer.DrawText(g, en.ExDesc[i], fDesc, dr, Color.FromArgb(86, 142, 114), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                        }

                        int rowH = cmdSizes[i].Height + (descSizes[i].Height > 0 ? Ui.S(5) + descSizes[i].Height : 0);
                        Rectangle br = new Rectangle(box.Right - btnW - Ui.S(12), ly, btnW, btnH);
                        Ui.Fill(g, Color.FromArgb(30, 40, 54), br, Ui.S(4));
                        Ui.Stroke(g, Color.FromArgb(48, 60, 78), br, Ui.S(4), 1f);
                        TextRenderer.DrawText(g, "复制", fTag, br, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                        btnRects.Add(br);
                        btnPayload.Add(en.ExCmd[i]);
                        ly += Math.Max(rowH, btnH) + Ui.S(14);
                    }
                    y += box.Height + Ui.S(18);
                }

                // 标签
                if (en.Tags.Length > 0)
                {
                    SectionTitle(g, "搜索关键词", padX, y, w, fSec, null);
                    y += Ui.S(26);
                    string[] tags = en.Tags.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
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
                        Ui.Fill(g, Color.FromArgb(26, 32, 43), tr, Ui.S(4));
                        TextRenderer.DrawText(g, tt, fTag, tr, Ui.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        tagRects.Add(tr); tagPayload.Add(tt);
                        tx += cw + Ui.S(6);
                    }
                    y += th + Ui.S(18);
                }

                // 备注
                string note = en.NoteBody();
                if (note.Length > 0 && note != "-")
                {
                    SectionTitle(g, "说明", padX, y, w, fSec, null);
                    y += Ui.S(26);
                    y += DrawWrapped(g, note, fBody, Ui.Muted, padX, y, w);
                    y += Ui.S(10);
                }

                contentH = y + Ui.S(30);
            }
        }
    }

    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                MainForm f = new MainForm();
                if (args != null && Array.IndexOf(args, "--selftest") >= 0)
                {
                    f.Show();
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(400);
                    Application.DoEvents();
                    string rep = f.SelfTest();
                    try { System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(), "cmdtool_selftest.txt"), rep, new System.Text.UTF8Encoding(false)); }
                    catch { }
                    f.Close();
                    return;
                }
                Application.Run(f);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "启动失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
