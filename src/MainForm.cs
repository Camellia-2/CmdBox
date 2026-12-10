using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace LinuxCmdLookup
{
    // ---------- 主窗体 ----------
    public class MainForm : Form
    {
        TextBox search;
        Panel searchBox;
        Panel top, leftP, splitP;
        ChipBar chips, chipsSub, chipsSub2;
        ResultList list;
        DetailView detail;
        Label status, hintLabel, brand, totalLabel;
        Timer toastTimer = new Timer();

        List<Entry> current = new List<Entry>();
        int leftW = 470;
        bool dragging = false;
        int dragStartX = 0, dragStartW = 0;

        const int BaseW = 1180;
        const int BaseH = 800;

        public MainForm()
        {
            AutoScaleMode = AutoScaleMode.None;
            Application.AddMessageFilter(new WheelRouter(this));
            Text = "CMDBox v1.0.0 · by Camellia";
            BackColor = Ui.Bg;
            ForeColor = Ui.Text;
            StartPosition = FormStartPosition.CenterScreen;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
            ClientSize = new Size(BaseW, BaseH);
            MinimumSize = new Size(900, 600);
            DoubleBuffered = true;
            KeyPreview = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            DataStore.Load();

            // ---------- 顶部 ----------
            top = new Panel();
            top.BackColor = Ui.PanelBg;
            top.Paint += TopPaint;
            Controls.Add(top);

            brand = new Label();
            brand.Text = "CMDBox";
            brand.Font = Ui.F("Microsoft YaHei UI", 14f, FontStyle.Bold);
            brand.ForeColor = Ui.Text;
            brand.AutoSize = true;
            brand.BackColor = Color.Transparent;
            top.Controls.Add(brand);

            totalLabel = new Label();
            totalLabel.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            totalLabel.ForeColor = Ui.Dim;
            totalLabel.AutoSize = true;
            totalLabel.BackColor = Color.Transparent;
            top.Controls.Add(totalLabel);

            searchBox = new Panel();
            searchBox.BackColor = Ui.PanelBg;
            searchBox.Paint += SearchBoxPaint;
            top.Controls.Add(searchBox);

            search = new TextBox();
            search.BorderStyle = BorderStyle.None;
            search.BackColor = Color.FromArgb(16, 20, 28);
            search.ForeColor = Ui.Text;
            search.Font = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular);
            search.TextChanged += OnSearch;
            search.KeyDown += SearchKeyDown;
            search.GotFocus += delegate { searchBox.Invalidate(); };
            search.LostFocus += delegate { searchBox.Invalidate(); };
            searchBox.Controls.Add(search);

            hintLabel = new Label();
            hintLabel.Text = "搜索命令、工具或想做的事   ·   如：提权 / 抓包 / 看WiFi密码 / 定时关机";
            hintLabel.ForeColor = Ui.Dim;
            hintLabel.BackColor = Color.Transparent;
            hintLabel.AutoSize = true;
            hintLabel.Font = Ui.F("Microsoft YaHei UI", 10f, FontStyle.Regular);
            hintLabel.Click += delegate { search.Focus(); };
            searchBox.Controls.Add(hintLabel);
            hintLabel.BringToFront();

            chips = new ChipBar();
            chips.BackColor = Color.FromArgb(48, 60, 84);
            chips.TabIndex = 1;
            chips.Chips.Add(new ChipBar.Chip("全部"));
            chips.Chips.Add(new ChipBar.Chip("Debian"));
            chips.Chips.Add(new ChipBar.Chip("Ubuntu"));
            chips.Chips.Add(new ChipBar.Chip("Kali"));
            chips.Chips.Add(new ChipBar.Chip("Docker"));
            chips.Chips.Add(new ChipBar.Chip("Windows"));
            chips.Changed += delegate { BuildSubChips(); Relayout(); RefreshList(true); };
            chips.Activated += delegate { GoNextLevel(chipsSub, chipsSub2); };
            chips.NavDown += delegate { GoNextLevel(chipsSub, chipsSub2); };
            chips.NavUp += delegate { search.Focus(); };
            top.Controls.Add(chips);

            chipsSub = new ChipBar();
            chipsSub.BackColor = Color.FromArgb(36, 46, 64);
            chipsSub.TabIndex = 2;
            chipsSub.Visible = false;
            chipsSub.SelFill = Color.FromArgb(24, 66, 60);
            chipsSub.SelText = Color.FromArgb(86, 214, 160);
            chipsSub.BorderCol = Color.FromArgb(36, 54, 50);
            chipsSub.Changed += delegate { BuildThirdChips(); Relayout(); RefreshList(true); };
            chipsSub.Activated += delegate { GoNextLevel(chipsSub2, null); };
            chipsSub.NavUp += delegate { chips.Focus(); };
            chipsSub.NavDown += delegate { GoNextLevel(chipsSub2, null); };
            top.Controls.Add(chipsSub);

            chipsSub2 = new ChipBar();
            chipsSub2.BackColor = Color.FromArgb(27, 34, 48);
            chipsSub2.TabIndex = 3;
            chipsSub2.Visible = false;
            chipsSub2.SelFill = Color.FromArgb(74, 55, 26);
            chipsSub2.SelText = Color.FromArgb(255, 184, 107);
            chipsSub2.BorderCol = Color.FromArgb(52, 46, 34);
            chipsSub2.Changed += delegate { RefreshList(true); };
            chipsSub2.Activated += delegate { GoNextLevel(null, null); };
            chipsSub2.NavUp += delegate { if (chipsSub.Visible) chipsSub.Focus(); else chips.Focus(); };
            chipsSub2.NavDown += delegate { GoNextLevel(null, null); };
            top.Controls.Add(chipsSub2);

            // ---------- 状态栏 ----------
            status = new Label();
            status.BackColor = Color.FromArgb(19, 23, 31);
            status.ForeColor = Ui.Dim;
            status.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.Text = "";
            Controls.Add(status);

            // ---------- 详情 ----------
            detail = new DetailView();
            detail.TagClicked += delegate
            {
                search.Text = detail.TagClickedArg;
                search.Focus();
                search.SelectionStart = search.Text.Length;
            };
            Controls.Add(detail);

            // ---------- 列表 ----------
            leftP = new Panel();
            leftP.BackColor = Ui.Bg;
            Controls.Add(leftP);

            list = new ResultList();
            list.NavUp += delegate
            {
                if (chipsSub2.Visible && chipsSub2.Chips.Count > 0) chipsSub2.Focus();
                else if (chipsSub.Visible && chipsSub.Chips.Count > 0) chipsSub.Focus();
                else chips.Focus();
            };
            list.SelectionChanged += delegate
            {
                Entry e = list.Selected >= 0 && list.Selected < list.Items.Count ? list.Items[list.Selected] : null;
                detail.SetEntry(e);
                UpdateStatus();
            };
            leftP.Controls.Add(list);

            // ---------- 分隔条 ----------
            splitP = new Panel();
            splitP.BackColor = Color.FromArgb(13, 16, 22);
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
                using (Pen p = new Pen(Color.FromArgb(30, 37, 49)))
                    e.Graphics.DrawLine(p, 0, 0, 0, splitP.Height);
            };
            Controls.Add(splitP);

            toastTimer.Interval = 300;
            toastTimer.Tick += delegate
            {
                if (detail.ToastActive) detail.Invalidate();
                else toastTimer.Stop();
            };

            KeyDown += FormKeyDown;
            Resize += delegate { Relayout(); };
            Shown += delegate
            {
                Ui.K = RealDpi() / 96f;
                leftW = Ui.S(470);
                FitSize();
                BuildSubChips();
                Relayout();
                CenterOnScreen();
                ApplyDarkTitle();
                RefreshList(true);
                search.Focus();
            };
            DpiChanged += delegate
            {
                Ui.K = RealDpi() / 96f;
                leftW = Ui.S(470);
                FitSize();
                BuildSubChips();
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

        [DllImport("user32.dll")] static extern int GetDpiForWindow(IntPtr h);

        // ---------- 滚轮路由：滚哪个面板就滚哪个，不用先点一下 ----------
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(CPoint p);
        [StructLayout(LayoutKind.Sequential)] public struct CPoint { public int X, Y; }

        class WheelRouter : IMessageFilter
        {
            MainForm f;
            public WheelRouter(MainForm form) { f = form; }
            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg != 0x020A) return false; // WM_MOUSEWHEEL
                int delta = (short)((long)m.WParam >> 16);
                CPoint p;
                p.X = Cursor.Position.X;
                p.Y = Cursor.Position.Y;
                IntPtr h = WindowFromPoint(p);
                if (h == IntPtr.Zero) return false;
                Control c = Control.FromHandle(h);
                if (c == null) return false;
                if (c == f.detail) { f.detail.ScrollBy(-delta / 120 * Ui.S(80)); return true; }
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

        // 仅供自检：校验详情面板每条示例的复制按钮是否只复制这一条
        public string SelfTest()
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            string[] names = { "base64", "auditpol", "nmap", "hydra", "Get-Process", "netsh" };
            foreach (string nm in names)
            {
                Entry e = DataStore.All.Find(delegate(Entry x) { return x.Name == nm; });
                if (e == null) { sb.AppendLine("MISSING " + nm); continue; }
                detail.SetEntry(e);
                detail.PerformLayout();
                sb.AppendLine(detail.VerifyCopy());
            }

            sb.AppendLine("--- 筛选自检 ---");
            sb.AppendLine("--- 键盘导航自检 ---");
            chips.SimulateClick(0);
            chips.KeyIdx = 0;
            chips.SimulateKeyPress(Keys.Right);
            sb.AppendLine("一级右移 KeyIdx=" + chips.KeyIdx + " (期望 1)  二级已自动展开=" + chipsSub.Visible + " 二级项=" + chipsSub.Chips.Count);
            chips.SimulateKeyPress(Keys.Enter);
            sb.AppendLine("一级回车 Selected=" + chips.Selected + " subVisible=" + chipsSub.Visible + " list=" + list.Items.Count);
            chipsSub.KeyIdx = 0;
            chipsSub.SimulateKeyPress(Keys.Right);
            sb.AppendLine("二级右移 KeyIdx=" + chipsSub.KeyIdx + " (期望 1) Selected=" + chipsSub.Selected + " list=" + list.Items.Count + " 三级=" + chipsSub2.Chips.Count);
            chipsSub.SimulateKeyPress(Keys.Enter);
            sb.AppendLine("二级回车 Selected=" + chipsSub.Selected + " 三级=" + chipsSub2.Chips.Count);
            sb.AppendLine("--- 列表键盘自检 ---");
            int l0 = list.Selected;
            list.SimulateKeyPress(Keys.Down);
            int l1 = list.Selected;
            list.SimulateKeyPress(Keys.Down);
            sb.AppendLine("下移 " + l0 + " -> " + l1 + " -> " + list.Selected + " (期望递增)");
            list.SimulateKeyPress(Keys.End);
            sb.AppendLine("End 到末条 Selected=" + list.Selected + " / " + list.Items.Count);
            list.SimulateKeyPress(Keys.Home);
            sb.AppendLine("Home 回首条 Selected=" + list.Selected);
            chips.SimulateClick(3);
            sb.AppendLine("Kali: subVisible=" + chipsSub.Visible + " subChips=" + chipsSub.Chips.Count + " list=" + list.Items.Count);
            List<string> subs = new List<string>();
            foreach (ChipBar.Chip c in chipsSub.Chips) subs.Add(c.Text);
            sb.AppendLine("  子项=" + string.Join(" / ", subs.ToArray()));
            if (chipsSub.Chips.Count > 2)
            {
                chipsSub.SimulateClick(1);
                sb.AppendLine("  " + chipsSub.Chips[1].Text + " -> " + list.Items.Count);
                chipsSub.SimulateClick(2);
                sb.AppendLine("  " + chipsSub.Chips[2].Text + " -> " + list.Items.Count);
            }
            chips.SimulateClick(4);
            subs.Clear();
            foreach (ChipBar.Chip c in chipsSub.Chips) subs.Add(c.Text);
            sb.AppendLine("Docker: subVisible=" + chipsSub.Visible + " sub=" + string.Join(" / ", subs.ToArray()) + " list=" + list.Items.Count);
            if (chipsSub.Chips.Count > 2)
            {
                chipsSub.SimulateClick(1);
                sb.AppendLine("  " + chipsSub.Chips[1].Text + " -> " + list.Items.Count);
                chipsSub.SimulateClick(2);
                sb.AppendLine("  " + chipsSub.Chips[2].Text + " -> " + list.Items.Count);
            }
            chips.SimulateClick(5);
            subs.Clear();
            foreach (ChipBar.Chip c in chipsSub.Chips) subs.Add(c.Text);
            sb.AppendLine("Windows: subVisible=" + chipsSub.Visible + " sub=" + string.Join(" / ", subs.ToArray()) + " list=" + list.Items.Count);
            chipsSub.SimulateClick(1);
            sb.AppendLine("  CMD -> " + list.Items.Count);
            chipsSub.SimulateClick(2);
            sb.AppendLine("  PowerShell -> " + list.Items.Count);
            chipsSub.SimulateClick(3);
            sb.AppendLine("  系统工具 -> " + list.Items.Count + " 三级=" + chipsSub2.Chips.Count);
            chips.SimulateClick(1);
            sb.AppendLine("Debian: subVisible=" + chipsSub.Visible + " list=" + list.Items.Count);
            chips.SimulateClick(2);
            sb.AppendLine("Ubuntu: list=" + list.Items.Count);
            chips.SimulateClick(0);
            sb.AppendLine("全部: subVisible=" + chipsSub.Visible + " list=" + list.Items.Count);
            sb.AppendLine("--- 搜索自检 ---");
            string[] qs = { "看端口被谁占用", "抓包", "nmap", "看WiFi密码", "计划任务", "怎么看磁盘还剩多少空间" };
            foreach (string q in qs)
            {
                search.Text = q;
                Application.DoEvents();
                string first = list.Items.Count > 0 ? list.Items[0].Name : "-";
                sb.AppendLine("  [" + q + "] -> " + list.Items.Count + " 条, 首条=" + first);
            }
            search.Text = "";
            Application.DoEvents();
            return sb.ToString();
        }

        void detailContentDirty() { try { detail.InvalidatePage(); } catch { } }

        void Relayout()
        {            if (top == null) return;
            detailContentDirty();
            int statusH = Ui.S(30);
            int W = ClientSize.Width, H = ClientSize.Height;
            leftW = Math.Max(Ui.S(280), Math.Min(leftW, W - Ui.S(380)));
            leftW = Math.Min(leftW, (int)(W * 0.45));

            int rowX = Ui.S(18), rowW = W - Ui.S(36), rowGap = Ui.S(12);
            int rowY = Ui.S(106);
            chips.SetBounds(rowX, rowY, rowW, Ui.S(30));
            int ch = chips.RequiredHeight();
            chips.SetBounds(rowX, rowY, rowW, ch);
            int topH = rowY + ch + rowGap;
            if (chipsSub.Visible)
            {
                int subY = topH;
                chipsSub.SetBounds(rowX, subY, rowW, Ui.S(30));
                int sh = chipsSub.RequiredHeight();
                chipsSub.SetBounds(rowX, subY, rowW, sh);
                topH = subY + sh + rowGap;
                if (chipsSub2.Visible)
                {
                    int y2 = topH;
                    chipsSub2.SetBounds(rowX, y2, rowW, Ui.S(30));
                    int sh2 = chipsSub2.RequiredHeight();
                    chipsSub2.SetBounds(rowX, y2, rowW, sh2);
                    topH = y2 + sh2 + rowGap;
                }
            }

            top.SetBounds(0, 0, W, topH);
            status.SetBounds(0, H - statusH, W, statusH);
            leftP.SetBounds(0, topH, leftW, H - topH - statusH);
            splitP.SetBounds(leftW, topH, Ui.S(5), H - topH - statusH);
            detail.SetBounds(leftW + Ui.S(5), topH, W - leftW - Ui.S(5), H - topH - statusH);
            list.SetBounds(0, Ui.S(6), leftP.Width, leftP.Height - Ui.S(6));

            brand.Font = Ui.F("Microsoft YaHei UI", 14f, FontStyle.Bold);
            brand.Location = new Point(Ui.S(24), Ui.S(14));
            totalLabel.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            totalLabel.Location = new Point(brand.Right + Ui.S(16), Ui.S(26));

            searchBox.SetBounds(Ui.S(24), Ui.S(54), W - Ui.S(48), Ui.S(40));
            search.Font = Ui.F("Microsoft YaHei UI", 11f, FontStyle.Regular);
            search.Width = searchBox.Width - Ui.S(64);
            search.Location = new Point(Ui.S(46), (searchBox.Height - search.PreferredHeight) / 2);
            hintLabel.Font = Ui.F("Microsoft YaHei UI", 10f, FontStyle.Regular);
            hintLabel.Location = new Point(Ui.S(48), (searchBox.Height - hintLabel.Height) / 2);

            searchBox.Invalidate();
            top.Invalidate();
        }

        // ---------- 分类顺序 ----------
        static readonly string[] LinuxCatOrder = new string[] {
            "文件与目录","文本处理","权限与用户","进程与系统","服务与日志","网络配置与诊断",
            "网络配置","软件包管理","包管理与源","包管理扩展","归档压缩","安全与加密","开发调试",
            "系统配置","系统工具","安装与部署","发布与支持","虚拟化与容器","系统与版本"
        };
        static readonly string[] KaliCatOrder = new string[] {
            "信息收集","漏洞分析","Web 应用","密码攻击","无线攻击","嗅探与欺骗",
            "漏洞利用","后渗透与提权","隧道与代理","取证","逆向工程","社会工程",
            "硬件与射频","云与容器","数据库与凭据","报告与协作","杂项工具"
        };
        static readonly string[] KaliSysCatOrder = new string[] {
            "文件与目录","文本处理","权限与用户","进程与系统","服务与日志","网络配置与诊断",
            "软件包管理","归档压缩","安全与加密","开发调试",
            "版本与源","元包与安装","运行形态","桌面与本地化","目录与字典","外部工具对接"
        };
        static readonly string[] CmdCatOrder = new string[] {
            "文件与目录","文本处理","用户与权限","进程与服务","网络","磁盘与系统维护",
            "系统信息","批处理与实用","安全与证书","计划任务"
        };
        static readonly string[] PsCatOrder = new string[] {
            "文件与目录","文本处理","管道与筛选","进程与服务","网络","系统信息",
            "用户与权限","命令与帮助","安全与签名","远程管理"
        };
        static readonly string[] WinCatOrder = new string[] {
            "系统工具","注册表","事件日志","系统检测与磁盘"
        };

        static List<string> OrderCats(List<string> cats, string[] order)
        {
            List<string> res = new List<string>();
            foreach (string c in order) if (cats.Contains(c)) res.Add(c);
            cats.Sort();
            foreach (string c in cats) if (!res.Contains(c)) res.Add(c);
            return res;
        }

        int CountOs(string os) { return DataStore.All.Count(x => x.Os == os); }

        void AddChip(ChipBar bar, string text, string key, int count)
        {
            ChipBar.Chip c = new ChipBar.Chip(text);
            c.Key = key;
            c.Count = count;
            bar.Chips.Add(c);
        }

        // 根据一级分类生成二级分类
        void BuildSubChips()
        {
            chipsSub.Chips.Clear();
            chipsSub.Selected = 0;
            chipsSub.KeyIdx = 0;
            chipsSub2.Chips.Clear();
            chipsSub2.Selected = 0;
            chipsSub2.KeyIdx = 0;
            chipsSub2.Visible = false;

            int sel = chips.Selected;
            if (sel == 1 || sel == 2) // Debian / Ubuntu：全部 / 只看专有 / 各大类
            {
                string os = sel == 1 ? "Debian" : "Ubuntu";
                int prop = CountOs(os), tot = prop + CountOs("通用");
                AddChip(chipsSub, "全部", "ALL", tot);
                AddChip(chipsSub, "只看专有", "PROP", prop);
                List<string> cats = new List<string>();
                foreach (Entry e in DataStore.All)
                    if ((e.Os == os || e.Os == "通用") && !cats.Contains(e.Cat)) cats.Add(e.Cat);
                foreach (string c in OrderCats(cats, LinuxCatOrder))
                    AddChip(chipsSub, c, "CAT:" + c, DataStore.All.Count(x => x.Cat == c && (x.Os == os || x.Os == "通用")));
                chipsSub.Visible = true;
            }
            else if (sel == 3) // Kali：全部 / 只看专有 / 系统命令 / 软件工具（再进三级）
            {
                int propSys = CountOs("Kali"), com = CountOs("通用"), tool = CountOs("Kali工具");
                AddChip(chipsSub, "全部", "ALL", propSys + com + tool);
                AddChip(chipsSub, "只看专有", "PROP", propSys + tool);
                AddChip(chipsSub, "系统命令", "SYS", propSys + com);
                AddChip(chipsSub, "软件工具", "TOOL", tool);
                chipsSub.Visible = true;
                BuildThirdChips();
            }
            else if (sel == 4) // Docker：全部 / Docker 命令 / Docker Compose
            {
                AddChip(chipsSub, "全部", "ALL", CountOs("Docker"));
                AddChip(chipsSub, "Docker 命令", "CAT:Docker 命令", DataStore.All.Count(x => x.Os == "Docker" && x.Cat == "Docker 命令"));
                AddChip(chipsSub, "Docker Compose", "CAT:Docker Compose", DataStore.All.Count(x => x.Os == "Docker" && x.Cat == "Docker Compose"));
                chipsSub.Visible = true;
            }
            else if (sel == 5) // Windows：全部 / CMD / PowerShell / 系统工具（再进三级）
            {
                AddChip(chipsSub, "全部", "ALL", CountOs("CMD") + CountOs("PowerShell") + CountOs("Windows"));
                AddChip(chipsSub, "CMD", "OS:CMD", CountOs("CMD"));
                AddChip(chipsSub, "PowerShell", "OS:PowerShell", CountOs("PowerShell"));
                AddChip(chipsSub, "系统工具", "OS:Windows", CountOs("Windows"));
                chipsSub.Visible = true;
                BuildThirdChips();
            }
            else
            {
                chipsSub.Visible = false;
            }
            chipsSub.Invalidate();
        }

        // 键盘导航：回车/下键进入下一级，没有下级就落到列表
        void GoNextLevel(ChipBar a, ChipBar b)
        {
            if (a != null && a.Visible && a.Chips.Count > 0) { a.Focus(); a.Invalidate(); return; }
            if (b != null && b.Visible && b.Chips.Count > 0) { b.Focus(); b.Invalidate(); return; }
            if (list != null) list.Focus();
        }

        // 三级分类：Windows 的 CMD / PowerShell，Kali 的「系统命令」/「软件工具」
        void BuildThirdChips()
        {
            chipsSub2.Chips.Clear();
            chipsSub2.Selected = 0;
            chipsSub2.KeyIdx = 0;
            chipsSub2.Visible = false;

            string os = null;
            string[] order = null;
            bool withCommon = false;

            if (chips.Selected == 5 && chipsSub.Selected > 0 && chipsSub.Selected < chipsSub.Chips.Count)
            {
                string key = chipsSub.Chips[chipsSub.Selected].Key;
                if (key == "OS:CMD") { os = "CMD"; order = CmdCatOrder; }
                else if (key == "OS:PowerShell") { os = "PowerShell"; order = PsCatOrder; }
                else if (key == "OS:Windows") { os = "Windows"; order = WinCatOrder; }
            }
            else if (chips.Selected == 3 && chipsSub.Selected > 0 && chipsSub.Selected < chipsSub.Chips.Count)
            {
                string key = chipsSub.Chips[chipsSub.Selected].Key;
                if (key == "SYS") { os = "Kali"; order = KaliSysCatOrder; withCommon = true; }
                else if (key == "TOOL") { os = "Kali工具"; order = KaliCatOrder; }
            }

            if (os != null)
            {
                List<string> cats = new List<string>();
                int total = 0;
                foreach (Entry e in DataStore.All)
                {
                    bool hit = e.Os == os || (withCommon && e.Os == "通用");
                    if (!hit) continue;
                    total++;
                    if (!cats.Contains(e.Cat)) cats.Add(e.Cat);
                }
                AddChip(chipsSub2, "全部", "ALL", total);
                foreach (string c in OrderCats(cats, order))
                {
                    int n = 0;
                    foreach (Entry e in DataStore.All)
                        if (e.Cat == c && (e.Os == os || (withCommon && e.Os == "通用"))) n++;
                    AddChip(chipsSub2, c, "CAT:" + c, n);
                }
                chipsSub2.Visible = true;
            }
            chipsSub2.Invalidate();
        }

        void TopPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen pen = new Pen(Color.FromArgb(30, 37, 49)))
                g.DrawLine(pen, 0, top.Height - 1, top.Width, top.Height - 1);
        }

        void SearchBoxPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Rectangle r = new Rectangle(0, 0, searchBox.Width - 1, searchBox.Height - 1);
            int rad = searchBox.Height / 2 - 1;                 // 胶囊圆角，跟着高度走
            Ui.Fill(g, Color.FromArgb(16, 20, 28), r, rad);
            Ui.Stroke(g, search.Focused ? Ui.Accent : Ui.Line, r, rad, 1.2f);

            // 放大镜：整体在搜索框内部，不和边框打架
            int cy = searchBox.Height / 2;
            int lensR = Ui.S(6);
            int cx = Ui.S(20);
            Rectangle lens = new Rectangle(cx - lensR, cy - lensR - Ui.S(1), lensR * 2, lensR * 2);
            using (Pen pen = new Pen(search.Focused ? Color.FromArgb(130, 175, 235) : Ui.Dim, 1.6f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawEllipse(pen, lens);
                g.DrawLine(pen, lens.Right - Ui.S(2), lens.Bottom - Ui.S(1), lens.Right + Ui.S(3), lens.Bottom + Ui.S(4));
            }
        }

        void OnSearch(object sender, EventArgs e)
        {
            hintLabel.Visible = search.Text.Length == 0;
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

        void CopyName(Entry en)
        {
            if (en == null) return;
            try { Clipboard.SetText(en.Name); detail.ShowToast("已复制：" + en.Name); toastTimer.Start(); } catch { }
            status.Text = "  已复制命令：" + en.Name;
        }

        void RefreshList(bool resetScroll)
        {
            string q = search.Text.Trim();

            IEnumerable<Entry> src = DataStore.All;
            int topSel = chips.Selected;
            string subKey = chipsSub.Visible && chipsSub.Selected >= 0 && chipsSub.Selected < chipsSub.Chips.Count
                ? chipsSub.Chips[chipsSub.Selected].Key : "ALL";
            if (topSel == 1) src = src.Where(x => x.Os == "Debian" || x.Os == "通用");
            else if (topSel == 2) src = src.Where(x => x.Os == "Ubuntu" || x.Os == "通用");
            else if (topSel == 3) src = src.Where(x => x.Os == "Kali" || x.Os == "Kali工具" || x.Os == "通用");

            if (topSel >= 1 && topSel <= 3)
            {
                if (subKey == "PROP")
                {
                    string own = topSel == 1 ? "Debian" : topSel == 2 ? "Ubuntu" : "KALI";
                    if (own == "KALI") src = src.Where(x => x.Os == "Kali" || x.Os == "Kali工具");
                    else src = src.Where(x => x.Os == own);
                }
                else if (subKey == "SYS") src = src.Where(x => x.Os == "Kali" || x.Os == "通用");
                else if (subKey == "TOOL") src = src.Where(x => x.Os == "Kali工具");
                else if (subKey.StartsWith("CAT:"))
                {
                    string cat = subKey.Substring(4);
                    src = src.Where(x => x.Cat == cat);
                }
            }
            else if (topSel == 4)
            {
                src = src.Where(x => x.Os == "Docker");
                if (subKey.StartsWith("CAT:")) { string cat = subKey.Substring(4); src = src.Where(x => x.Cat == cat); }
            }
            else if (topSel == 5)
            {
                if (subKey == "OS:CMD") src = src.Where(x => x.Os == "CMD");
                else if (subKey == "OS:PowerShell") src = src.Where(x => x.Os == "PowerShell");
                else if (subKey == "OS:Windows") src = src.Where(x => x.Os == "Windows");
                else src = src.Where(x => x.Os == "CMD" || x.Os == "PowerShell" || x.Os == "Windows");
            }

            // 三级分类过滤（Kali 的「系统命令 / 软件工具」与 Windows 的 CMD / PowerShell 共用）
            if (chipsSub2.Visible && chipsSub2.Selected > 0 && chipsSub2.Selected < chipsSub2.Chips.Count)
            {
                string k2 = chipsSub2.Chips[chipsSub2.Selected].Key;
                if (k2.StartsWith("CAT:"))
                {
                    string cat2 = k2.Substring(4);
                    src = src.Where(x => x.Cat == cat2);
                }
            }

            string[] tokens = q.Length == 0 ? new string[0] : q.ToLowerInvariant().Split(new char[] { ' ', '　', ',', '/', '|' }, StringSplitOptions.RemoveEmptyEntries);
            List<Entry> res;
            if (q.Length == 0)
            {
                res = src.OrderBy(x => x.OsRank).ThenBy(x => x.Cat).ThenBy(x => x.Name).ToList();
            }
            else
            {
                List<KeyValuePair<Entry, int>> scored = new List<KeyValuePair<Entry, int>>();
                foreach (Entry en in src)
                {
                    int score = 0;
                    bool ok = true;
                    string nameLow = en.Name.ToLowerInvariant();
                    string briefLow = en.Brief.ToLowerInvariant();
                    string tagLow = en.Tags.ToLowerInvariant();
                    string catLow = en.Cat.ToLowerInvariant();
                    foreach (string t in tokens)
                    {
                        if (en.Blob.IndexOf(t, StringComparison.Ordinal) < 0) { ok = false; break; }
                        if (nameLow == t) score += 140;
                        else if (nameLow.StartsWith(t)) score += 110;
                        else if (nameLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 85;
                        else if (tagLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 55;
                        else if (briefLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 42;
                        else if (catLow.IndexOf(t, StringComparison.Ordinal) >= 0) score += 32;
                        else score += 12;
                    }
                    if (ok) scored.Add(new KeyValuePair<Entry, int>(en, score));
                }
                res = scored.OrderByDescending(x => x.Value).ThenBy(x => x.Key.Name).Select(x => x.Key).ToList();
            }

            // 模糊兜底：先把“怎么看/如何/查一下”这类口语词去掉再匹配，最后才用二元组
            if (q.Length > 0 && res.Count < 3)
            {
                string core = CoreQuery(q);
                if (core.Length >= 2 && core != q.Replace(" ", "").ToLowerInvariant())
                {
                    List<Entry> c2 = new List<Entry>();
                    foreach (Entry en in src)
                    {
                        string blob = en.Blob.Replace(" ", "").Replace("\t", "").ToLowerInvariant();
                        if (blob.IndexOf(core, StringComparison.Ordinal) >= 0) c2.Add(en);
                    }
                    if (c2.Count > 0)
                    {
                        List<Entry> merged0 = new List<Entry>(c2);
                        foreach (Entry en in res) if (!merged0.Contains(en)) merged0.Add(en);
                        res = merged0;
                    }
                }
                List<string> grams = MakeGrams(q);
                List<KeyValuePair<Entry, int>> fb = new List<KeyValuePair<Entry, int>>();
                foreach (Entry en in src)
                {
                    int sc = 0;
                    foreach (string gm in grams)
                        if (en.Blob.IndexOf(gm, StringComparison.Ordinal) >= 0) sc += 14;
                    string nameLow2 = en.Name.ToLowerInvariant();
                    foreach (string t in tokens)
                        if (t.Length >= 3 && Lev(nameLow2, t) <= 1) sc += 65;
                    if (sc >= 28) fb.Add(new KeyValuePair<Entry, int>(en, sc));
                }
                if (fb.Count > res.Count)
                {
                    List<Entry> merged = new List<Entry>(res);
                    foreach (KeyValuePair<Entry, int> kv in fb.OrderByDescending(x => x.Value))
                        if (!merged.Contains(kv.Key)) merged.Add(kv.Key);
                    res = merged;
                }
            }

            current = res;
            list.SetItems(res);
            totalLabel.Text = "v1.0.0 · by Camellia";
            totalLabel.Location = new Point(brand.Right + Ui.S(14), Ui.S(26));
            UpdateChipCounts();
            UpdateStatus();
            if (resetScroll) list.Invalidate();
        }

        // 去掉“怎么看 / 如何 / 查一下 / 我想 / 的 / 吗”这类口语词，只留核心词
        static string CoreQuery(string q)
        {
            string s = q.ToLowerInvariant();
            string[] fillers = {
                "我想知道", "我想", "我要", "帮我", "请", "怎么", "如何", "怎样", "咋", "什么样",
                "查看", "查一下", "查询", "看看", "看", "查", "一下", "命令", "是什么", "什么",
                "的", "吗", "呢", "啊", "呀", "了", "?", "？"
            };
            foreach (string f in fillers) s = s.Replace(f, "");
            StringBuilder b = new StringBuilder();
            foreach (char c in s) if (c != ' ' && c != '　') b.Append(c);
            return b.ToString();
        }

        static List<string> MakeGrams(string q)
        {
            StringBuilder clean = new StringBuilder();
            foreach (char c in q)
                if (char.IsLetterOrDigit(c)) clean.Append(char.ToLowerInvariant(c));
            List<string> list = new List<string>();
            string s = clean.ToString();
            for (int i = 0; i + 1 < s.Length; i++)
            {
                string g = s.Substring(i, 2);
                if (!list.Contains(g)) list.Add(g);
            }
            if (list.Count > 10) list = list.GetRange(list.Count - 10, 10);
            return list;
        }

        static int Lev(string a, string b)
        {
            int la = a.Length, lb = b.Length;
            if (Math.Abs(la - lb) > 2) return 9;
            int[] prev = new int[lb + 1];
            int[] cur = new int[lb + 1];
            for (int j = 0; j <= lb; j++) prev[j] = j;
            for (int i = 1; i <= la; i++)
            {
                cur[0] = i;
                for (int j = 1; j <= lb; j++)
                {
                    int cost = a[i - 1] == b[j - 1] ? 0 : 1;
                    int m = prev[j] + 1;
                    if (cur[j - 1] + 1 < m) m = cur[j - 1] + 1;
                    if (prev[j - 1] + cost < m) m = prev[j - 1] + cost;
                    cur[j] = m;
                }
                int[] t2 = prev; prev = cur; cur = t2;
            }
            return prev[lb];
        }

        void UpdateChipCounts()
        {
            int common = CountOs("通用");
            chips.Chips[0].Count = DataStore.All.Count;
            chips.Chips[1].Count = CountOs("Debian") + common;
            chips.Chips[2].Count = CountOs("Ubuntu") + common;
            chips.Chips[3].Count = CountOs("Kali") + CountOs("Kali工具") + common;
            chips.Chips[4].Count = CountOs("Docker");
            chips.Chips[5].Count = CountOs("CMD") + CountOs("PowerShell") + CountOs("Windows");
            chips.Invalidate();
        }

        void UpdateStatus()
        {
            if (current == null) return;
            status.Text = "   共 " + DataStore.All.Count + " 条    当前 " + current.Count + " 条         ↑↓ 选择    Enter 复制命令    Ctrl+F 搜索    Esc 清空    点击示例可复制    F1 关于";
        }

        void FormKeyDown(object sender, KeyEventArgs e)
        {
            bool inChips = chips.Focused || chipsSub.Focused || chipsSub2.Focused;
            if (e.Control && e.KeyCode == Keys.F) { search.Focus(); search.SelectAll(); e.Handled = true; }
            else if (e.KeyCode == Keys.Escape)
            {
                if (search.Text.Length > 0) { search.Clear(); }
                search.Focus();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F1) { ShowAbout(); e.Handled = true; }
            else if (e.KeyCode == Keys.Down && !inChips && !list.Focused) { list.Focus(); list.MoveSel(1); e.Handled = true; }
            else if (e.KeyCode == Keys.Up && !inChips && !list.Focused) { list.Focus(); list.MoveSel(-1); e.Handled = true; }
            else if (e.KeyCode == Keys.Enter && !search.Focused && !inChips)
            {
                if (list.Selected >= 0 && list.Selected < list.Items.Count) CopyName(list.Items[list.Selected]);
                e.Handled = true;
            }
        }

        void ShowAbout()
        {
            using (AboutForm f = new AboutForm())
            {
                f.ShowDialog(this);
            }
        }
    }
}
