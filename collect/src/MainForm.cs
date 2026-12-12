using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    public class MainForm : Form
    {
        TextBox search;
        Panel searchBox, netBox;
        TextBox netInput;
        Panel top, leftP, splitP;
        List<ChipBar> chipRows = new List<ChipBar>();
        List<string> selPath = new List<string>();
        ResultList list;
        DetailView detail;
        Label status, brand, subLabel;
        FlatBtn btnNew, btnCats, btnData, btnRef, btnLang;
        Timer toastTimer = new Timer();

        public bool SaveWindowSizeOnClose = true;
        List<CommandItem> current = new List<CommandItem>();
        int leftW = 470;
        bool dragging = false;
        int dragStartX = 0, dragStartW = 0;

        const int BaseW = 1180;
        const int BaseH = 800;

        public MainForm()
        {
            AutoScaleMode = AutoScaleMode.None;
            Application.AddMessageFilter(new WheelRouter(this));
            Text = L.T("app.window");
            BackColor = Ui.Bg;
            ForeColor = Ui.Text;
            StartPosition = FormStartPosition.CenterScreen;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
            ClientSize = new Size(BaseW, BaseH);
            MinimumSize = new Size(900, 620);
            DoubleBuffered = true;
            KeyPreview = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Store.Load();

            top = new Panel();
            top.BackColor = Ui.PanelBg;
            top.Paint += TopPaint;
            Controls.Add(top);

            brand = new Label();
            brand.Text = L.T("app.title");
            brand.Font = Ui.F("Microsoft YaHei UI", 14f, FontStyle.Bold);
            brand.ForeColor = Ui.Text;
            brand.AutoSize = true;
            brand.BackColor = Color.Transparent;
            top.Controls.Add(brand);

            subLabel = new Label();
            subLabel.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            subLabel.ForeColor = Ui.Dim;
            subLabel.AutoSize = true;
            subLabel.BackColor = Color.Transparent;
            top.Controls.Add(subLabel);

            btnNew = new FlatBtn();
            btnNew.Primary = true;
            btnNew.Click += delegate { NewCommand(); };
            top.Controls.Add(btnNew);

            btnCats = new FlatBtn();
            btnCats.Click += delegate { ManageCategories(); };
            top.Controls.Add(btnCats);

            btnData = new FlatBtn();
            btnData.Click += delegate { OpenDataDialog(); };
            top.Controls.Add(btnData);

            btnRef = new FlatBtn();
            btnRef.Click += delegate { OpenReference(); };
            top.Controls.Add(btnRef);

            btnLang = new FlatBtn();
            btnLang.Click += delegate { ToggleLang(); };
            top.Controls.Add(btnLang);

            searchBox = new Panel();
            searchBox.BackColor = Ui.PanelBg;
            searchBox.Paint += SearchBoxPaint;
            top.Controls.Add(searchBox);

            search = new TextBox();
            search.BorderStyle = BorderStyle.None;
            search.BackColor = Color.FromArgb(11, 17, 14);
            search.ForeColor = Ui.Text;
            search.Font = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular);
            search.TextChanged += OnSearch;
            search.KeyDown += SearchKeyDown;
            search.GotFocus += delegate { searchBox.Invalidate(); };
            search.LostFocus += delegate { searchBox.Invalidate(); };
            searchBox.Controls.Add(search);
            search.HandleCreated += delegate { ApplyCue(); };

            netBox = new Panel();
            netBox.BackColor = Ui.PanelBg;
            netBox.Paint += NetBoxPaint;
            top.Controls.Add(netBox);

            netInput = new TextBox();
            netInput.BorderStyle = BorderStyle.None;
            netInput.BackColor = Color.FromArgb(11, 17, 14);
            netInput.ForeColor = Ui.Text;
            netInput.Font = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular);
            netInput.KeyDown += NetInputKeyDown;
            netInput.GotFocus += delegate { netBox.Invalidate(); };
            netInput.LostFocus += delegate { netBox.Invalidate(); };
            netInput.HandleCreated += delegate { Dlg.SetCue(netInput, L.T("net.cue")); };
            netBox.Controls.Add(netInput);

            status = new Label();
            status.BackColor = Color.FromArgb(14, 20, 17);
            status.ForeColor = Ui.Dim;
            status.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.AutoEllipsis = true;
            Controls.Add(status);

            detail = new DetailView();
            detail.TagClicked += delegate
            {
                search.Text = detail.TagClickedArg;
                search.Focus();
                search.SelectionStart = search.Text.Length;
            };
            detail.EditRequested += delegate { EditCommand(); };
            detail.DeleteRequested += delegate { DeleteCommand(); };
            detail.FavoriteRequested += delegate { ToggleFavoriteSelected(); };
            detail.ExampleAddRequested += delegate(string cmd, string desc) { AddExampleFromDetail(cmd, desc); };
            detail.ExampleDeleteRequested += delegate(int idx) { DeleteExampleFromSelected(idx); };
            Controls.Add(detail);

            leftP = new Panel();
            leftP.BackColor = Ui.Bg;
            Controls.Add(leftP);

            list = new ResultList();
            list.NavUp += delegate
            {
                if (chipRows.Count > 0) chipRows[chipRows.Count - 1].Focus();
            };
            list.SelectionChanged += delegate { ShowSelected(); };
            leftP.Controls.Add(list);

            splitP = new Panel();
            splitP.BackColor = Color.FromArgb(10, 14, 12);
            splitP.Cursor = Cursors.VSplit;
            splitP.MouseDown += delegate(object s, MouseEventArgs e) { dragging = true; dragStartX = Cursor.Position.X; dragStartW = leftW; };
            splitP.MouseMove += delegate(object s, MouseEventArgs e)
            {
                if (!dragging) return;
                int nw = dragStartW + (Cursor.Position.X - dragStartX);
                nw = Math.Max(Ui.S(280), Math.Min(nw, ClientSize.Width - Ui.S(380)));
                if (nw != leftW) { leftW = nw; Relayout(); }
            };
            splitP.MouseUp += delegate { dragging = false; };
            splitP.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen p = new Pen(Color.FromArgb(28, 38, 32)))
                    e.Graphics.DrawLine(p, 0, 0, 0, splitP.Height);
            };
            Controls.Add(splitP);

            toastTimer.Interval = 200;
            toastTimer.Tick += delegate
            {
                if (detail.ToastActive) detail.Invalidate();
                else toastTimer.Stop();
            };

            KeyDown += FormKeyDown;
            Resize += delegate { Relayout(); };
            FormClosing += delegate
            {
                // 记住客户手动调整后的窗口尺寸，下次启动按这个尺寸打开
                if (SaveWindowSizeOnClose && WindowState == FormWindowState.Normal)
                {
                    Store.Data.WinW = ClientSize.Width;
                    Store.Data.WinH = ClientSize.Height;
                    Store.Save();
                }
            };
            Shown += delegate
            {
                Ui.K = RealDpi() / 96f;
                ApplyMinSize();
                leftW = Ui.S(470);
                RestoreWindowSize();
                UpdateTexts();
                BuildChips(null);
                Relayout();
                CenterOnScreen();
                ApplyDarkTitle();
                RefreshList(true);
                search.Focus();
            };
            DpiChanged += delegate
            {
                Ui.K = RealDpi() / 96f;
                ApplyMinSize();
                leftW = Ui.S(470);
                FitSize();
                BuildChips(selPath);
                Relayout();
                CenterOnScreen();
                Invalidate(true);
            };
        }

        // ---------- 尺寸与窗口 ----------
        void FitSize()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int w = Math.Min(Ui.S(BaseW), wa.Width - Ui.S(60));
            int h = Math.Min(Ui.S(BaseH), wa.Height - Ui.S(60));
            ClientSize = new Size(Math.Max(Ui.S(760), w), Math.Max(Ui.S(520), h));
        }

        // 最小尺寸按 DPI 缩放（高 DPI 下不会缩到界面挤成一团），但不超出当前屏幕
        void ApplyMinSize()
        {
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            int mw = Math.Min(Ui.S(900), wa.Width - Ui.S(20));
            int mh = Math.Min(Ui.S(620), wa.Height - Ui.S(20));
            MinimumSize = new Size(mw, mh);
        }

        // 优先用上次退出时记住的窗口尺寸；没有记录或尺寸异常时按屏幕自适应
        void RestoreWindowSize()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int w = Store.Data.WinW, h = Store.Data.WinH;
            if (w > Ui.S(600) && h > Ui.S(420))
            {
                int minW = Math.Max(Ui.S(760), MinimumSize.Width - Ui.S(16));
                int minH = Math.Max(Ui.S(520), MinimumSize.Height - Ui.S(40));
                ClientSize = new Size(
                    Math.Max(minW, Math.Min(w, wa.Width - Ui.S(20))),
                    Math.Max(minH, Math.Min(h, wa.Height - Ui.S(20))));
                return;
            }
            FitSize();
        }

        [DllImport("user32.dll")] static extern int GetDpiForWindow(IntPtr h);
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(CPoint p);
        [StructLayout(LayoutKind.Sequential)] public struct CPoint { public int X, Y; }

        class WheelRouter : IMessageFilter
        {
            MainForm f;
            public WheelRouter(MainForm form) { f = form; }
            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != 0x020A) return false;
                int delta = (short)((long)m.WParam >> 16);
                CPoint p;
                p.X = Cursor.Position.X;
                p.Y = Cursor.Position.Y;
                IntPtr h = WindowFromPoint(p);
                if (h == IntPtr.Zero) return false;
                Control c = Control.FromHandle(h);
                if (c == null) return false;
                if (c == f.detail) { f.detail.WheelAt(Cursor.Position, delta); return true; }
                if (c == f.list) { f.list.WheelBy(delta); return true; }
                return false;
            }
        }

        int RealDpi()
        {
            try { int d = GetDpiForWindow(this.Handle); if (d > 0) return d; } catch { }
            return 96;
        }

        void CenterOnScreen()
        {
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            int x = wa.X + (wa.Width - Width) / 2;
            int y = wa.Y + (wa.Height - Height) / 2;
            if (x < wa.X) x = wa.X;
            if (y < wa.Y) y = wa.Y;
            Location = new Point(x, y);
        }

        void ApplyDarkTitle()
        {
            try { int v = 1; DwmSetWindowAttribute(Handle, 20, ref v, 4); } catch { }
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        // ---------- 动态多级分类条 ----------
        void BuildChips(List<string> keep)
        {
            foreach (ChipBar b in chipRows)
            {
                top.Controls.Remove(b);
                b.Dispose();
            }
            chipRows.Clear();

            List<string> want = keep ?? new List<string>();
            selPath = new List<string>();

            string parentId = "";
            int row = 0;
            while (true)
            {
                List<Category> kids = Store.Children(parentId);
                if (row > 0 && kids.Count == 0) break;

                ChipBar bar = new ChipBar();
                ApplyRowStyle(bar, row);

                ChipBar.Chip allChip = new ChipBar.Chip(L.T("chip.all"));
                allChip.Key = "";
                allChip.Count = Store.CountIn(parentId);
                bar.Chips.Add(allChip);

                foreach (Category c in kids)
                {
                    ChipBar.Chip ch = new ChipBar.Chip(c.DisplayName());
                    ch.Key = "CAT:" + c.Id;
                    ch.Count = Store.CountIn(c.Id);
                    bar.Chips.Add(ch);
                }

                string wantedKey = row < want.Count ? want[row] : "";
                int sel = 0;
                if (!string.IsNullOrEmpty(wantedKey))
                {
                    // selPath 里存的是纯分类 Id，点击标签传入的是 "CAT:Id"，两种都要能匹配
                    string wantId = wantedKey.StartsWith("CAT:") ? wantedKey.Substring(4) : wantedKey;
                    for (int i = 0; i < bar.Chips.Count; i++)
                    {
                        string kid = bar.Chips[i].Key.StartsWith("CAT:") ? bar.Chips[i].Key.Substring(4) : "";
                        if (kid == wantId) { sel = i; break; }
                    }
                }
                bar.Selected = sel;
                bar.KeyIdx = sel;

                string chosen = bar.Chips[sel].Key.StartsWith("CAT:") ? bar.Chips[sel].Key.Substring(4) : "";
                selPath.Add(chosen);

                int rowIndex = row;
                ChipBar rowBar = bar;
                bar.Changed += delegate { OnChipChanged(rowIndex, rowBar); };
                bar.CommandDropped += delegate(string cmdId, string catId) { MoveCommandToCategory(cmdId, catId); };

                top.Controls.Add(bar);
                chipRows.Add(bar);

                if (string.IsNullOrEmpty(chosen)) break;
                parentId = chosen;
                row++;
                if (row > 12) break; // 分类层级保护
            }
        }

        void ApplyRowStyle(ChipBar bar, int row)
        {
            if (row == 0)
            {
                bar.BackColor = Color.FromArgb(23, 51, 42);
                bar.SelFill = Color.FromArgb(18, 85, 63);
                bar.SelText = Color.FromArgb(110, 231, 183);
                bar.BorderCol = Color.FromArgb(35, 71, 58);
            }
            else if (row == 1)
            {
                bar.BackColor = Color.FromArgb(20, 44, 38);
                bar.SelFill = Color.FromArgb(14, 74, 74);
                bar.SelText = Color.FromArgb(94, 234, 212);
                bar.BorderCol = Color.FromArgb(28, 60, 55);
            }
            else if (row == 2)
            {
                bar.BackColor = Color.FromArgb(25, 36, 29);
                bar.SelFill = Color.FromArgb(74, 55, 26);
                bar.SelText = Color.FromArgb(251, 191, 36);
                bar.BorderCol = Color.FromArgb(52, 46, 34);
            }
            else
            {
                bar.BackColor = Color.FromArgb(22, 31, 26);
                bar.SelFill = Color.FromArgb(66, 32, 48);
                bar.SelText = Color.FromArgb(251, 113, 133);
                bar.BorderCol = Color.FromArgb(58, 38, 46);
            }
        }

        void OnChipChanged(int row, ChipBar bar)
        {
            List<string> want = new List<string>();
            for (int i = 0; i < row && i < selPath.Count; i++) want.Add(selPath[i]);
            string key = bar.Selected >= 0 && bar.Selected < bar.Chips.Count ? bar.Chips[bar.Selected].Key : "";
            want.Add(key);
            BuildChips(want);
            Relayout();
            RefreshList(false);
        }

        string FilterCategoryId()
        {
            string id = "";
            foreach (string s in selPath) if (!string.IsNullOrEmpty(s)) id = s;
            return id;
        }

        // ---------- 布局 ----------
        void Relayout()
        {
            if (top == null) return;
            detail.InvalidatePage();
            int statusH = Ui.S(30);
            int W = ClientSize.Width, H = ClientSize.Height;
            leftW = Math.Max(Ui.S(280), Math.Min(leftW, W - Ui.S(380)));
            leftW = Math.Min(leftW, (int)(W * 0.45));

            int rowX = Ui.S(18), rowW = W - Ui.S(36), rowGap = Ui.S(10);
            int rowY = Ui.S(106);
            foreach (ChipBar bar in chipRows)
            {
                bar.SetBounds(rowX, rowY, rowW, Ui.S(30));
                int rh = bar.RequiredHeight();
                bar.SetBounds(rowX, rowY, rowW, rh);
                rowY += rh + rowGap;
            }
            int topH = rowY + Ui.S(2);

            top.SetBounds(0, 0, W, topH);
            status.SetBounds(0, H - statusH, W, statusH);
            leftP.SetBounds(0, topH, leftW, H - topH - statusH);
            splitP.SetBounds(leftW, topH, Ui.S(5), H - topH - statusH);
            detail.SetBounds(leftW + Ui.S(5), topH, W - leftW - Ui.S(5), H - topH - statusH);
            list.SetBounds(0, Ui.S(6), leftP.Width, leftP.Height - Ui.S(6));

            // 右侧按钮组：窗口变窄时按比例收窄，始终从右边往左排，保证不压到标题
            int bh = Ui.S(32), by = Ui.S(12);
            int gap = Ui.S(8);
            int baseLang = Ui.S(66), baseRef = Ui.S(96), baseData = Ui.S(112), baseCats = Ui.S(104), baseNew = Ui.S(126);
            int baseTotal = baseLang + baseRef + baseData + baseCats + baseNew + gap * 4;
            int titleMin = Ui.S(210);
            int btnAvail = W - Ui.S(48) - titleMin;
            double k = 1.0;
            if (btnAvail > 0 && baseTotal > btnAvail) k = Math.Max(0.55, (double)btnAvail / baseTotal);
            int wLang = (int)(baseLang * k), wRef = (int)(baseRef * k), wData = (int)(baseData * k);
            int wCats = (int)(baseCats * k), wNew = (int)(baseNew * k);

            int xr = W - Ui.S(24);
            btnLang.SetBounds(xr - wLang, by, wLang, bh); xr -= wLang + gap;
            btnRef.SetBounds(xr - wRef, by, wRef, bh); xr -= wRef + gap;
            btnData.SetBounds(xr - wData, by, wData, bh); xr -= wData + gap;
            btnCats.SetBounds(xr - wCats, by, wCats, bh); xr -= wCats + gap;
            btnNew.SetBounds(xr - wNew, by, wNew, bh);
            float btnFontSize = k < 0.8 ? 8f : 9f;
            btnNew.Font = Ui.F("Microsoft YaHei UI", btnFontSize, FontStyle.Regular);
            btnCats.Font = Ui.F("Microsoft YaHei UI", btnFontSize, FontStyle.Regular);
            btnData.Font = Ui.F("Microsoft YaHei UI", btnFontSize, FontStyle.Regular);
            btnRef.Font = Ui.F("Microsoft YaHei UI", btnFontSize, FontStyle.Regular);
            btnLang.Font = Ui.F("Microsoft YaHei UI", btnFontSize, FontStyle.Regular);

            // 标题占剩余空间：放不下就自动缩小字号，再放不下用省略号
            int titleW = Math.Max(Ui.S(90), btnNew.Left - Ui.S(24) - Ui.S(16));
            float fs = 14f;
            Font bf = Ui.F("Microsoft YaHei UI", fs, FontStyle.Bold);
            while (fs > 10.5f && TextRenderer.MeasureText(brand.Text, bf).Width > titleW)
            {
                fs -= 0.5f;
                bf = Ui.F("Microsoft YaHei UI", fs, FontStyle.Bold);
            }
            int bw = Math.Min(titleW, TextRenderer.MeasureText(brand.Text, bf).Width + Ui.S(2));
            brand.Font = bf;
            brand.AutoSize = false;
            brand.AutoEllipsis = true;
            brand.TextAlign = ContentAlignment.MiddleLeft;
            brand.SetBounds(Ui.S(24), Ui.S(10), bw, Ui.S(28));

            subLabel.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            int subW = TextRenderer.MeasureText(subLabel.Text, subLabel.Font).Width;
            bool subFits = brand.Right + Ui.S(14) + subW <= btnNew.Left - Ui.S(8);
            subLabel.Visible = subFits;
            if (subFits) subLabel.Location = new Point(brand.Right + Ui.S(14), Ui.S(22));

            // 搜索框与「IP / 端口检测」各占一半
            int boxGap = Ui.S(10);
            int boxTotal = W - Ui.S(48);
            int halfW = (boxTotal - boxGap) / 2;
            searchBox.SetBounds(Ui.S(24), Ui.S(54), halfW, Ui.S(40));
            search.Font = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular);
            search.Width = searchBox.Width - Ui.S(64);
            search.Location = new Point(Ui.S(46), (searchBox.Height - search.PreferredHeight) / 2);

            netBox.SetBounds(searchBox.Right + boxGap, Ui.S(54), boxTotal - halfW - boxGap, Ui.S(40));
            netInput.Font = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular);
            netInput.Width = netBox.Width - Ui.S(64);
            netInput.Location = new Point(Ui.S(46), (netBox.Height - netInput.PreferredHeight) / 2);

            searchBox.Invalidate();
            top.Invalidate();
        }

        void ApplyCue()
        {
            try
            {
                if (search.IsHandleCreated)
                    SendMessage(search.Handle, 0x1501, (IntPtr)1, L.T("search.hint"));
                if (netInput != null && netInput.IsHandleCreated)
                    SendMessage(netInput.Handle, 0x1501, (IntPtr)1, L.T("net.cue"));
            }
            catch { }
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        void UpdateTexts()
        {
            Text = L.T("app.window");
            string sub = L.T("app.subtitle");
            subLabel.Text = (sub.Length > 0 ? sub + " · " : "") + AppInfo.Version + " · " + AppInfo.Author;
            btnNew.Text = L.T("btn.newCmd");
            btnCats.Text = L.T("btn.categories");
            btnData.Text = L.T("btn.data");
            btnRef.Text = L.T("btn.reference");
            btnLang.Text = L.Code == "zh" ? L.T("btn.lang") : L.T("btn.lang");
            btnNew.Invalidate();
            btnCats.Invalidate();
            btnData.Invalidate();
            btnRef.Invalidate();
            btnLang.Invalidate();
            ApplyCue();
            detail.ApplyLanguage();
            status.Text = "";
        }

        void TopPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(Color.FromArgb(28, 38, 32)))
                g.DrawLine(pen, 0, top.Height - 1, top.Width, top.Height - 1);
        }

        void SearchBoxPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Rectangle r = new Rectangle(0, 0, searchBox.Width - 1, searchBox.Height - 1);
            int rad = searchBox.Height / 2 - 1;
            Ui.Fill(g, Color.FromArgb(11, 17, 14), r, rad);
            Ui.Stroke(g, search.Focused ? Ui.Accent : Ui.Line, r, rad, 1.2f);

            int cy = searchBox.Height / 2;
            int lensR = Ui.S(6);
            int cx = Ui.S(20);
            Rectangle lens = new Rectangle(cx - lensR, cy - lensR - Ui.S(1), lensR * 2, lensR * 2);
            using (Pen pen = new Pen(search.Focused ? Color.FromArgb(130, 235, 190) : Ui.Dim, 1.6f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawEllipse(pen, lens);
                g.DrawLine(pen, lens.Right - Ui.S(2), lens.Bottom - Ui.S(1), lens.Right + Ui.S(3), lens.Bottom + Ui.S(4));
            }
        }

        void NetBoxPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Rectangle r = new Rectangle(0, 0, netBox.Width - 1, netBox.Height - 1);
            int rad = netBox.Height / 2 - 1;
            Ui.Fill(g, Color.FromArgb(11, 17, 14), r, rad);
            Ui.Stroke(g, netInput.Focused ? Ui.Accent : Ui.Line, r, rad, 1.2f);

            int cy = netBox.Height / 2;
            int cx = Ui.S(20);
            int gr = Ui.S(6);
            Rectangle globe = new Rectangle(cx - gr, cy - gr, gr * 2, gr * 2);
            using (Pen pen = new Pen(netInput.Focused ? Color.FromArgb(130, 235, 190) : Ui.Dim, 1.4f))
            {
                g.DrawEllipse(pen, globe);
                g.DrawEllipse(pen, new Rectangle(cx - gr / 2, cy - gr, gr, gr * 2));
                g.DrawLine(pen, globe.Left, cy, globe.Right, cy);
            }
        }

        void NetInputKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                StartNetCheck();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                netInput.Clear();
                e.Handled = true;
            }
        }

        void StartNetCheck()
        {
            string t = netInput.Text.Trim();
            if (t.Length == 0) { netInput.Focus(); return; }
            using (NetCheckForm f = new NetCheckForm(t)) f.ShowDialog(this);
        }

        // ---------- 搜索与列表 ----------
        void OnSearch(object sender, EventArgs e)
        {
            searchBox.Invalidate();
            RefreshList(false);
        }

        void SearchKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                list.Focus();
                list.MoveSel(0);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (list.Items.Count > 0) CopyName(list.Items[0]);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                search.Clear();
                e.Handled = true;
            }
        }

        void CopyName(CommandItem en)
        {
            if (en == null) return;
            try
            {
                string txt = string.IsNullOrEmpty(en.Syntax) ? en.DisplayName() : en.Syntax;
                Clipboard.SetText(txt);
                detail.ShowToast(L.T("toast.copied"));
                toastTimer.Start();
            }
            catch { }
        }

        void RefreshList(bool resetScroll)
        {
            string q = search.Text.Trim().ToLowerInvariant();
            IEnumerable<CommandItem> src = Store.Data.Commands;

            string filterId = FilterCategoryId();
            if (!string.IsNullOrEmpty(filterId))
            {
                Category fc = Store.Cat(filterId);
                if (fc != null && fc.IsFavorites)
                {
                    src = src.Where(x => x.Favorite);
                }
                else
                {
                    HashSet<string> ids = Store.SubtreeIds(filterId);
                    src = src.Where(x => ids.Contains(x.CatId ?? ""));
                }
            }

            string[] tokens = q.Length == 0 ? new string[0]
                : q.Split(new char[] { ' ', '　', ',', '，', '/', '|' }, StringSplitOptions.RemoveEmptyEntries);

            List<CommandItem> res;
            if (tokens.Length == 0)
            {
                res = src.OrderBy(x => Store.PathOf(x.CatId), StringComparer.CurrentCulture)
                         .ThenBy(x => x.Name, StringComparer.CurrentCulture)
                         .ToList();
            }
            else
            {
                List<KeyValuePair<CommandItem, int>> scored = new List<KeyValuePair<CommandItem, int>>();
                foreach (CommandItem en in src)
                {
                    string blob = Store.Blob(en);
                    bool ok = true;
                    int score = 0;
                    string nameLow = en.DisplayName().ToLowerInvariant();
                    string briefLow = en.DisplayBrief().ToLowerInvariant();
                    string tagLow = en.Tags.ToLowerInvariant();
                    string pathLow = Store.PathOf(en.CatId).ToLowerInvariant();
                    foreach (string t in tokens)
                    {
                        if (blob.IndexOf(t, StringComparison.Ordinal) < 0) { ok = false; break; }
                        if (nameLow == t) score += 140;
                        else if (nameLow.StartsWith(t)) score += 110;
                        else if (nameLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 85;
                        else if (tagLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 55;
                        else if (briefLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 42;
                        else if (pathLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 32;
                        else score += 12;
                    }
                    if (ok) scored.Add(new KeyValuePair<CommandItem, int>(en, score));
                }
                res = scored.OrderByDescending(x => x.Value)
                            .ThenBy(x => x.Key.Name, StringComparer.CurrentCulture)
                            .Select(x => x.Key).ToList();
            }

            current = res;
            list.SetItems(res, !resetScroll);
            ShowSelected();
            UpdateStatus();
        }

        void ShowSelected()
        {
            CommandItem en = list.SelectedItem;
            detail.SetEntry(en, en == null ? "" : Store.PathOf(en.CatId));
            UpdateStatus();
        }

        void UpdateStatus()
        {
            status.Text = "    " + L.T("status.text", Store.Data.Commands.Count, current == null ? 0 : current.Count);
        }

        // ---------- 命令操作 ----------
        string DefaultCatForNew()
        {
            string id = FilterCategoryId();
            return id;
        }

        void NewCommand()
        {
            using (CommandForm f = new CommandForm(null, DefaultCatForNew()))
            {
                f.ShowDialog(this);
                if (!f.Saved) return;
            }
            BuildChips(selPath);
            Relayout();
            RefreshList(true);
            SelectCommandByNewest();
        }

        void SelectCommandByNewest()
        {
            if (list.Items.Count == 0) return;
            CommandItem newest = list.Items.OrderByDescending(x => x.Updated).First();
            int idx = list.Items.IndexOf(newest);
            if (idx >= 0)
            {
                list.Selected = idx;
                list.EnsureVisible();
                list.Invalidate();
                ShowSelected();
            }
        }

        void EditCommand()
        {
            CommandItem en = list.SelectedItem;
            if (en == null) return;
            using (CommandForm f = new CommandForm(en, en.CatId))
            {
                f.ShowDialog(this);
                if (!f.Saved) return;
            }
            BuildChips(selPath);
            Relayout();
            RefreshList(false);
            ShowSelected();
        }

        void DeleteCommand()
        {
            CommandItem en = list.SelectedItem;
            if (en == null) return;
            if (!Dlg.Confirm(this, L.T("msg.deleteCmd", en.Name))) return;
            Store.RemoveCommand(en);
            BuildChips(selPath);
            Relayout();
            RefreshList(false);
        }

        void ToggleFavoriteSelected()
        {
            CommandItem en = list.SelectedItem;
            if (en == null) return;
            bool fav = Store.ToggleFavorite(en);
            BuildChips(selPath);
            Relayout();
            RefreshList(false);
            detail.ShowToast(fav ? L.T("toast.faved") : L.T("toast.unfaved"));
            toastTimer.Start();
        }

        void AddExampleFromDetail(string cmd, string desc)
        {
            CommandItem en = list.SelectedItem;
            if (en == null) return;
            ExampleItem ex = new ExampleItem(cmd, "");
            if (!string.IsNullOrEmpty(desc))
            {
                if (L.Code == "en") ex.DescEn = desc;
                else ex.Desc = desc;
            }
            en.Examples.Add(ex);
            en.Updated = DateTime.Now.Ticks;
            Store.Save();
            detail.RefreshContent();
            detail.ScrollExamplesToEnd();
            detail.ShowToast(L.T("toast.exampleAdded"));
            toastTimer.Start();
        }

        void DeleteExampleFromSelected(int index)
        {
            CommandItem en = list.SelectedItem;
            if (en == null) return;
            if (index < 0 || index >= en.Examples.Count) return;
            en.Examples.RemoveAt(index);
            en.Updated = DateTime.Now.Ticks;
            Store.Save();
            detail.RefreshContent();
            detail.ShowToast(L.T("toast.exampleDeleted"));
            toastTimer.Start();
        }

        void ManageCategories()
        {
            using (CategoryForm f = new CategoryForm()) f.ShowDialog(this);
            BuildChips(selPath);
            Relayout();
            RefreshList(false);
        }

        void MoveCommandToCategory(string commandId, string catId)
        {
            Store.MoveCommand(commandId, catId);
            BuildChips(selPath);
            Relayout();
            RefreshList(false);
            detail.ShowToast(L.T("toast.moved"));
        }

        void OpenDataDialog()
        {
            string id = FilterCategoryId();
            using (DataForm f = new DataForm(id, Store.PathOf(id)))
            {
                f.ShowDialog(this);
                if (f.Changed)
                {
                    BuildChips(selPath);
                    Relayout();
                    RefreshList(true);
                }
            }
        }

        void OpenReference()
        {
            using (ReferenceForm f = new ReferenceForm()) f.ShowDialog(this);
        }

        void ToggleLang()
        {
            L.Toggle();
            Store.Save();
            UpdateTexts();
            BuildChips(selPath);
            Relayout();
            RefreshList(true);
        }

        // 供预览/自检：切换一次语言
        public void ToggleLanguageForTest()
        {
            ToggleLang();
        }

        public void OpenExampleAddForTest()
        {
            detail.BeginAdd();
        }

        public void SearchForTest(string q)
        {
            search.Text = q;
            RefreshList(true);
        }

        public void ScrollExamplesForTest()
        {
            detail.ScrollExamplesToEnd();
        }

        // 测试用：模拟点击第 row 行的第 index 个分类标签
        public void ClickChipForTest(int row, int index)
        {
            if (row < 0 || row >= chipRows.Count) return;
            ChipBar b = chipRows[row];
            if (index < 0 || index >= b.Chips.Count) return;
            b.Selected = index;
            b.KeyIdx = index;
            OnChipChanged(row, b);
        }

        // ---------- 快捷键 ----------
        void FormKeyDown(object sender, KeyEventArgs e)
        {
            bool inChips = chipRows.Any(b => b.Focused);
            bool inNet = netInput != null && netInput.Focused;
            if (e.Control && e.KeyCode == Keys.F) { search.Focus(); search.SelectAll(); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.N) { NewCommand(); e.Handled = true; }
            else if (e.KeyCode == Keys.Escape && inNet)
            {
                // 在 IP 检测框里按 Esc 只清空该框，不影响搜索
                netInput.Clear();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                if (search.Text.Length > 0) search.Clear();
                search.Focus();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F1) { ShowAbout(); e.Handled = true; }
            else if (e.KeyCode == Keys.Down && !inChips && !inNet && !list.Focused) { list.Focus(); list.MoveSel(1); e.Handled = true; }
            else if (e.KeyCode == Keys.Up && !inChips && !inNet && !list.Focused) { list.Focus(); list.MoveSel(-1); e.Handled = true; }
            else if (e.KeyCode == Keys.Enter && !search.Focused && !inNet && !inChips)
            {
                if (list.SelectedItem != null) CopyName(list.SelectedItem);
                e.Handled = true;
            }
        }

        void ShowAbout()
        {
            using (AboutForm f = new AboutForm())
                f.ShowDialog(this);
        }

        // ---------- 演示数据（仅预览用，不写盘） ----------
        public void LoadDemo()
        {
            List<Category> cats = Store.Data.Categories;
            string fileCat = cats.FirstOrDefault(c => c.Name == "文件与目录") != null ? cats.First(c => c.Name == "文件与目录").Id : "";
            string procCat = cats.FirstOrDefault(c => c.Name == "进程与服务") != null ? cats.First(c => c.Name == "进程与服务").Id : "";
            string netCat = cats.FirstOrDefault(c => c.Name == "配置与诊断") != null ? cats.First(c => c.Name == "配置与诊断").Id : "";

            Store.Data.Commands.Add(Demo("查看端口占用", "Check port usage", netCat, "查看某个端口被哪个进程占用", "Find which process is using a port", "ss -tulnp | grep <端口>",
                new string[] { "ss -tulnp || 列出所有监听端口 || List all listening ports", "lsof -i :8080 || 查看 8080 端口被谁占用 || See who is using port 8080", "netstat -ano | findstr :8080 || Windows 下查端口占用 || Port usage check on Windows" },
                "端口,port,占用,监听,listen,排查", "排查服务起不来、端口冲突时先用这条。", "Use this first when a service won't start or ports conflict."));
            Store.Data.Commands.Add(Demo("按时间列出文件", "List files by time", fileCat, "按修改时间排序查看目录内容", "List directory contents sorted by modification time", "ls -ltr [目录]",
                new string[] { "ls -ltr || 从旧到新按时间排列 || Oldest first by modification time", "ls -ltrh /var/log || 日志目录常用，带可读大小 || Handy for log directories, human-readable sizes", "ls -alh --time-style=long-iso || 显示完整时间 || Show full timestamps" },
                "文件,file,时间,time,排序,日志", "看日志最新改动时，最新的排在最后一行。", "When watching logs, the newest change sits on the last line."));
            Store.Data.Commands.Add(Demo("查看进程内存占用", "Top memory processes", procCat, "找出最吃内存的进程", "Find the processes using the most memory", "ps aux --sort=-%mem | head",
                new string[] { "ps aux --sort=-%mem | head -n 10 || 内存占用前十 || Top 10 by memory usage", "ps aux --sort=-%cpu | head -n 10 || CPU 占用前十 || Top 10 by CPU usage", "top -o %MEM || 动态查看内存排序 || Live view sorted by memory" },
                "进程,process,内存,memory,CPU,排序", "排查卡顿、OOM 时快速定位大户。", "Find the biggest hogs when the system lags or runs out of memory."));
            Store.Data.Commands.Add(Demo("批量重命名文件", "Batch rename files", fileCat, "按规则批量改名", "Rename a batch of files by pattern", "for f in *.txt; do mv \"$f\" \"${f%.txt}.md\"; done",
                new string[] { "rename 's/.txt$/.md/' *.txt || Perl rename 写法 || Perl rename syntax", "for f in *.log; do mv \"$f\" \"${f%.log}.bak\"; done || 批量改后缀 || Batch change extension" },
                "批量,batch,重命名,rename,循环", "先 echo 预览一遍再真正执行，避免改错。", "Preview with echo before running for real."));
            Store.Data.Commands.Add(Demo("查找大文件", "Find large files", fileCat, "找出占空间的大文件", "Find large files taking up disk space", "find <目录> -type f -size +100M -exec ls -lh {} \\;",
                new string[] { "find / -type f -size +500M 2>/dev/null || 全盘找 500M 以上的文件 || Find files over 500M across the disk", "du -h --max-depth=1 | sort -hr | head || 看哪个目录最占空间 || See which directories use the most space" },
                "磁盘,disk,大文件,空间,size", "磁盘告警时先定位再清理，不要直接 rm。", "Locate before deleting when disk alerts fire; never rm blindly."));
            Store.Data.Commands.Add(Demo("Docker 查看容器日志", "Docker container logs", "", "实时跟踪容器输出", "Follow container output in real time", "docker logs -f --tail 100 <容器名>",
                new string[] { "docker logs -f --tail 100 web || 跟踪最后 100 行 || Follow the last 100 lines", "docker logs --since 10m web || 只看最近 10 分钟 || Only the last 10 minutes" },
                "docker,日志,logs,容器,container", "容器起不来时先看日志，再看 docker inspect。", "Check logs first, then docker inspect."));
            Store.Data.Commands.Add(Demo("语法高亮示例", "Syntax highlight demo", "", "演示命令类型识别与代码高亮", "Demo of command detection and syntax highlighting", "ls -al",
                new string[] {
                    "ls -al || 列出全部文件（含隐藏文件） || List all files including hidden ones",
                    "Get-Process | Sort-Object CPU -Descending || PowerShell 按 CPU 排序进程 || PowerShell: sort processes by CPU",
                    "SELECT * FROM users WHERE age > 18; || SQL 查询成年用户 || SQL: query adult users",
                    "<div class=\"card\">Hello</div> || HTML 片段 || An HTML snippet",
                    "git commit -m \"fix: update\" || Git 提交一次改动 || Git: commit a change",
                    "python3 -m http.server 8000 || Python 起一个临时服务器 || Python: temporary web server",
                    "{\"name\": \"cmd\", \"version\": 1} || JSON 配置片段 || A JSON snippet"
                },
                "示例,syntax,highlight,shell,sql,html", "给命令自动识别类型并上色。", "Detect the command type and colorize it."));
            if (Store.Data.Commands.Count > 0)
                Store.Data.Commands[Store.Data.Commands.Count - 1].Favorite = true;
            UpdateStatus();
        }

        CommandItem Demo(string name, string nameEn, string catId, string brief, string briefEn, string syntax, string[] examples, string tags, string note, string noteEn)
        {
            CommandItem c = new CommandItem();
            c.Name = name;
            c.NameEn = nameEn;
            c.CatId = catId;
            c.Brief = brief;
            c.BriefEn = briefEn;
            c.Syntax = syntax;
            c.Tags = tags;
            c.Note = note;
            c.NoteEn = noteEn;
            foreach (string s in examples)
            {
                string[] parts = s.Split(new string[] { "||" }, 3, StringSplitOptions.None);
                string cmd = parts[0].Trim();
                string zh = parts.Length > 1 ? parts[1].Trim() : "";
                string en = parts.Length > 2 ? parts[2].Trim() : "";
                c.Examples.Add(new ExampleItem(cmd, zh, en));
            }
            return c;
        }
    }
}
