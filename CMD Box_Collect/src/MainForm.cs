using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Diagnostics;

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
        StatusBar status;
        Label brand, subLabel;
        FlatBtn btnNew, btnCats, btnData, btnRef, btnLang, btnKeys;
        Timer toastTimer = new Timer();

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
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch (ArgumentException) { /* 图标取不出来就用默认的 */ }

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
            btnNew.Click += (s, e) => { NewCommand(); };
            top.Controls.Add(btnNew);

            btnCats = new FlatBtn();
            btnCats.Click += (s, e) => { ManageCategories(); };
            top.Controls.Add(btnCats);

            btnData = new FlatBtn();
            btnData.Click += (s, e) => { OpenDataDialog(); };
            top.Controls.Add(btnData);

            btnRef = new FlatBtn();
            btnRef.Click += (s, e) => { OpenReference(); };
            top.Controls.Add(btnRef);

            btnLang = new FlatBtn();
            btnLang.Click += (s, e) => { ToggleLang(); };
            top.Controls.Add(btnLang);

            btnKeys = new FlatBtn();
            btnKeys.Click += (s, e) => { OpenHotkeys(); };
            top.Controls.Add(btnKeys);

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
            search.GotFocus += (s, e) => { searchBox.Invalidate(); };
            search.LostFocus += (s, e) => { searchBox.Invalidate(); };
            searchBox.Controls.Add(search);
            search.HandleCreated += (s, e) => { ApplyCue(); };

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
            netInput.GotFocus += (s, e) => { netBox.Invalidate(); };
            netInput.LostFocus += (s, e) => { netBox.Invalidate(); };
            netInput.HandleCreated += (s, e) => { Dlg.SetCue(netInput, L.T("net.cue")); };
            netBox.Controls.Add(netInput);

            status = new StatusBar();
            Controls.Add(status);

            detail = new DetailView();
            detail.TagClicked += (s, e) =>
            {
                search.Text = detail.TagClickedArg;
                search.Focus();
                search.SelectionStart = search.Text.Length;
            };
            detail.EditRequested += (s, e) => { EditCommand(); };
            detail.DeleteRequested += (s, e) => { DeleteCommand(); };
            detail.FavoriteRequested += (s, e) => { ToggleFavoriteSelected(); };
            detail.ExampleAddRequested += (string cmd, string desc) => { AddExampleFromDetail(cmd, desc); };
            detail.ExampleDeleteRequested += (int idx) => { DeleteExampleFromSelected(idx); };
            detail.ExampleFavoriteRequested += (int idx) => { ToggleExampleFavoriteSelected(idx); };
            Controls.Add(detail);

            leftP = new Panel();
            leftP.BackColor = Ui.Bg;
            Controls.Add(leftP);

            list = new ResultList();
            list.NavUp += (s, e) =>
            {
                if (chipRows.Count > 0) chipRows[chipRows.Count - 1].Focus();
            };
            list.SelectionChanged += (s, e) => { ShowSelected(); };
            leftP.Controls.Add(list);

            splitP = new Panel();
            splitP.BackColor = Color.FromArgb(10, 14, 12);
            splitP.Cursor = Cursors.VSplit;
            splitP.MouseDown += (object s, MouseEventArgs e) => { dragging = true; dragStartX = Cursor.Position.X; dragStartW = leftW; };
            splitP.MouseMove += (object s, MouseEventArgs e) =>
            {
                if (!dragging) return;
                int nw = dragStartW + (Cursor.Position.X - dragStartX);
                nw = Math.Max(Ui.S(280), Math.Min(nw, ClientSize.Width - Ui.S(380)));
                if (nw != leftW) { leftW = nw; Relayout(); }
            };
            splitP.MouseUp += (s, e) => { dragging = false; };
            splitP.Paint += (object s, PaintEventArgs e) =>
            {
                using (Pen p = new Pen(Color.FromArgb(28, 38, 32)))
                    e.Graphics.DrawLine(p, 0, 0, 0, splitP.Height);
            };
            Controls.Add(splitP);

            toastTimer.Interval = 200;
            toastTimer.Tick += (s, e) =>
            {
                if (detail.ToastActive) detail.Invalidate();
                else toastTimer.Stop();
            };

            KeyDown += FormKeyDown;
            Resize += (s, e) => { Relayout(); };
            FormClosing += (s, e) =>
            {
                // 记住手动调整后的窗口尺寸，下次启动按这个打开
                if (WindowState == FormWindowState.Normal)
                {
                    Store.Data.WinW = ClientSize.Width;
                    Store.Data.WinH = ClientSize.Height;
                    Store.Save();
                }
            };
            Shown += (s, e) =>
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
            DpiChanged += (s, e) =>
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

        void FitSize()
        {
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int w = Math.Min(Ui.S(BaseW), wa.Width - Ui.S(60));
            int h = Math.Min(Ui.S(BaseH), wa.Height - Ui.S(60));
            ClientSize = new Size(Math.Max(Ui.S(760), w), Math.Max(Ui.S(520), h));
        }

        // 最小尺寸跟着 DPI 走，但不能超过屏幕
        void ApplyMinSize()
        {
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            int mw = Math.Min(Ui.S(900), wa.Width - Ui.S(20));
            int mh = Math.Min(Ui.S(620), wa.Height - Ui.S(20));
            MinimumSize = new Size(mw, mh);
        }

        // 上次退出时的窗口尺寸，没记录或者数值不对就按屏幕自适应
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
            try
            {
                int d = GetDpiForWindow(this.Handle);
                if (d > 0) return d;
            }
            catch (EntryPointNotFoundException)
            {
                // Win7 没这个 API
            }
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
            try
            {
                int v = 1;
                DwmSetWindowAttribute(Handle, 20, ref v, 4);
            }
            catch (DllNotFoundException) { }
        }

        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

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
                    // selPath 存的是分类 Id，点击传进来的是 CAT:Id，两种都认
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
                bar.Changed += (s, e) => { OnChipChanged(rowIndex, rowBar); };
                bar.CommandDropped += (string cmdId, string catId) => { MoveCommandToCategory(cmdId, catId); };

                top.Controls.Add(bar);
                chipRows.Add(bar);

                if (string.IsNullOrEmpty(chosen)) break;
                parentId = chosen;
                row++;
                if (row > 12) break; // 分类层级保护
            }
        }

        // 分类层级现在最多四种颜色，再深就归到最后一档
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

            // 按钮从右往左排，窗口窄了按比例缩小
            int bh = Ui.S(32), by = Ui.S(12);
            int gap = Ui.S(8);
            int baseLang = Ui.S(66), baseKeys = Ui.S(92), baseRef = Ui.S(96);
            int baseData = Ui.S(112), baseCats = Ui.S(104), baseNew = Ui.S(126);
            int baseTotal = baseLang + baseKeys + baseRef + baseData + baseCats + baseNew + gap * 5;
            int titleMin = Ui.S(210);
            int btnAvail = W - Ui.S(48) - titleMin;
            double k = 1.0;
            if (btnAvail > 0 && baseTotal > btnAvail) k = Math.Max(0.55, (double)btnAvail / baseTotal);
            int wLang = (int)(baseLang * k), wKeys = (int)(baseKeys * k), wRef = (int)(baseRef * k);
            int wData = (int)(baseData * k), wCats = (int)(baseCats * k), wNew = (int)(baseNew * k);

            int xr = W - Ui.S(24);
            btnKeys.SetBounds(xr - wKeys, by, wKeys, bh); xr -= wKeys + gap;
            btnLang.SetBounds(xr - wLang, by, wLang, bh); xr -= wLang + gap;
            btnRef.SetBounds(xr - wRef, by, wRef, bh); xr -= wRef + gap;
            btnData.SetBounds(xr - wData, by, wData, bh); xr -= wData + gap;
            btnCats.SetBounds(xr - wCats, by, wCats, bh); xr -= wCats + gap;
            btnNew.SetBounds(xr - wNew, by, wNew, bh);
            float btnFontSize = k < 0.8 ? 8f : 9f;
            foreach (FlatBtn b in new FlatBtn[] { btnNew, btnCats, btnData, btnRef, btnLang, btnKeys })
                b.Font = Ui.F("Microsoft YaHei UI", btnFontSize, FontStyle.Regular);

            int availW = Math.Max(Ui.S(90), btnNew.Left - Ui.S(8) - Ui.S(24));

            float fs = 14f;
            Font bf = Ui.F("Microsoft YaHei UI", fs, FontStyle.Bold);
            while (fs > 9.5f && TextRenderer.MeasureText(brand.Text, bf).Width > availW)
            {
                fs -= 0.5f;
                bf = Ui.F("Microsoft YaHei UI", fs, FontStyle.Bold);
            }
            int bw = Math.Min(availW, TextRenderer.MeasureText(brand.Text, bf).Width + Ui.S(2));
            brand.Font = bf;
            brand.AutoSize = false;
            brand.AutoEllipsis = true;
            brand.TextAlign = ContentAlignment.MiddleLeft;
            brand.SetBounds(Ui.S(24), Ui.S(2), bw, Ui.S(28));

            float subFs = 8.5f;
            Font sf = Ui.F("Microsoft YaHei UI", subFs, FontStyle.Regular);
            while (subFs > 7f && TextRenderer.MeasureText(subLabel.Text, sf).Width > availW)
            {
                subFs -= 0.5f;
                sf = Ui.F("Microsoft YaHei UI", subFs, FontStyle.Regular);
            }
            subLabel.Font = sf;
            subLabel.AutoSize = false;
            subLabel.AutoEllipsis = true;
            subLabel.TextAlign = ContentAlignment.MiddleLeft;
            subLabel.Visible = true;
            subLabel.SetBounds(Ui.S(24), Ui.S(28), availW, Ui.S(18));

            // 搜索框和 IP 检测各占一半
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
            catch (Exception ex) { Debug.WriteLine("设置提示文字失败: " + ex.Message); }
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
            btnLang.Text = L.T("btn.lang");
            btnKeys.Text = L.T("btn.keys");
            btnNew.Invalidate();
            btnCats.Invalidate();
            btnData.Invalidate();
            btnRef.Invalidate();
            btnLang.Invalidate();
            btnKeys.Invalidate();
            ApplyCue();
            detail.ApplyLanguage();
            UpdateStatus();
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
            catch (ExternalException ex) { Debug.WriteLine("复制失败: " + ex.Message); }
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
                    src = src.Where(Store.HasAnyFavorite);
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
            status.LeftText = L.T("status.total", Store.Data.Commands.Count, current == null ? 0 : current.Count);
            status.Items = new List<string>
            {
                L.T("status.select"),
                L.T("status.copy", "Enter"),
                L.T("status.search", Hotkey.Search),
                L.T("status.fav", Hotkey.Fav),
                L.T("status.clear"),
                L.T("status.about", Hotkey.About)
            };
            status.Invalidate();
        }

        void NewCommand()
        {
            using (CommandForm f = new CommandForm(null, FilterCategoryId()))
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

        // 单条示例收藏，命令本身也会跟着进「我的收藏」
        void ToggleExampleFavoriteSelected(int index)
        {
            CommandItem en = list.SelectedItem;
            if (en == null) return;
            bool fav = Store.ToggleExampleFavorite(en, index);
            BuildChips(selPath);
            Relayout();
            RefreshList(false);
            detail.RefreshContent();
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

        void FormKeyDown(object sender, KeyEventArgs e)
        {
            bool inChips = chipRows.Any(b => b.Focused);
            bool inNet = netInput != null && netInput.Focused;
            if (Hotkey.Match(e, Hotkey.Search)) { search.Focus(); search.SelectAll(); e.Handled = true; }
            else if (Hotkey.Match(e, Hotkey.Fav)) { GoFavorites(); e.Handled = true; }
            else if (Hotkey.Match(e, Hotkey.About)) { ShowAbout(); e.Handled = true; }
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

        // 快捷键：直接跳到「我的收藏」
        void GoFavorites()
        {
            Category fav = Store.FavoritesCategory();
            if (fav == null) return;
            BuildChips(Store.IdPath(fav.Id));
            Relayout();
            RefreshList(true);
        }

        void OpenHotkeys()
        {
            using (HotkeyForm f = new HotkeyForm())
                if (f.ShowDialog(this) == DialogResult.OK) UpdateStatus();
        }

    }
}
