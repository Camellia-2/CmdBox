using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    // ---------- 对照表：Linux 目录结构 + 常用端口（只读） ----------
    public class RefRow
    {
        public bool Folder;     // true=目录图标，false=端口徽标
        public string Badge;    // 端口号
        public string Title;
        public string Desc;
    }

    public class RefList : Control
    {
        List<RefRow> rows = new List<RefRow>();
        int scroll = 0;
        int contentH = 0;
        bool drag = false;
        int grab = 0;

        public RefList()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Ui.Bg;
        }

        public void SetRows(List<RefRow> list)
        {
            rows = list ?? new List<RefRow>();
            scroll = 0;
            Invalidate();
        }

        public void ScrollBy(int dy)
        {
            int ns = Math.Max(0, Math.Min(scroll + dy, MaxScroll()));
            if (ns != scroll) { scroll = ns; Invalidate(); }
        }

        int MaxScroll() { return Math.Max(0, contentH - Height + Ui.S(12)); }
        int ScrollW { get { return Ui.S(10); } }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ScrollBy(-e.Delta / 120 * Ui.S(70));
        }

        void Bar(out Rectangle track, out Rectangle thumb)
        {
            track = Rectangle.Empty;
            thumb = Rectangle.Empty;
            if (contentH <= Height) return;
            int th = Height - Ui.S(8);
            track = new Rectangle(Width - Ui.S(9), Ui.S(4), Ui.S(4), th);
            int thumbH = Math.Max(Ui.S(30), th * Height / Math.Max(1, contentH));
            int max = Math.Max(1, contentH - Height);
            thumb = new Rectangle(track.X, Ui.S(4) + (int)((float)scroll / max * (th - thumbH)), Ui.S(4), thumbH);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            Rectangle track, thumb;
            Bar(out track, out thumb);
            Rectangle hit = new Rectangle(track.X - Ui.S(4), track.Y, track.Width + Ui.S(8), track.Height);
            if (!track.IsEmpty && hit.Contains(e.Location))
            {
                if (thumb.Contains(e.Location)) { drag = true; grab = e.Y - thumb.Y; }
                else ScrollBy(e.Y < thumb.Y ? -Height + Ui.S(40) : Height - Ui.S(40));
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Rectangle track, thumb;
            Bar(out track, out thumb);
            if (drag)
            {
                int avail = track.Height - thumb.Height;
                int pos = e.Y - track.Y - grab;
                int max = Math.Max(0, contentH - Height);
                scroll = avail <= 0 ? 0 : Math.Max(0, Math.Min((int)((float)pos / avail * max), max));
                Invalidate();
                return;
            }
            bool overBar = !track.IsEmpty && new Rectangle(track.X - Ui.S(4), track.Y, track.Width + Ui.S(8), track.Height).Contains(e.Location);
            Cursor = overBar ? Cursors.SizeNS : Cursors.Default;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            drag = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Ui.Bg);
            if (Width <= 0 || Height <= 0) return;

            int padX = Ui.S(12);
            int iconW = Ui.S(48);
            int textX, textW;

            using (Font fTitle = Ui.F("Consolas", 9.5f, FontStyle.Bold))
            using (Font fDesc = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular))
            using (Font fBadge = Ui.F("Consolas", 8f, FontStyle.Bold))
            {
                // 先量出最宽的端口徽标（如 137-139 / 67/68），整列按它对齐，避免与标题叠字
                int badgeMax = 0;
                foreach (RefRow r in rows)
                {
                    if (r.Folder) continue;
                    Size bs = TextRenderer.MeasureText(r.Badge ?? "", fBadge);
                    badgeMax = Math.Max(badgeMax, Math.Max(Ui.S(34), bs.Width + Ui.S(10)));
                }
                if (badgeMax > 0) iconW = Math.Max(iconW, badgeMax + Ui.S(12));
                textX = padX + iconW;
                textW = Width - ScrollW - textX - Ui.S(10);
                if (textW < Ui.S(80)) textW = Ui.S(80);

                int y = Ui.S(6) - scroll;
                foreach (RefRow r in rows)
                {
                    Size sd = string.IsNullOrEmpty(r.Desc) ? Size.Empty
                        : TextRenderer.MeasureText(g, r.Desc, fDesc, new Size(textW, int.MaxValue), TextFormatFlags.WordBreak);
                    int titleH = Ui.S(20);
                    int rowH = Ui.S(14) + titleH + (sd.Height > 0 ? Ui.S(2) + sd.Height : 0) + Ui.S(12);

                    if (y + rowH >= 0 && y <= Height)
                    {
                        DrawIcon(g, r, padX, y + Ui.S(14), iconW - Ui.S(12), fBadge);

                        Rectangle tr = new Rectangle(textX, y + Ui.S(12), textW, titleH);
                        TextRenderer.DrawText(g, r.Title, fTitle, tr, Ui.Text,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

                        if (sd.Height > 0)
                        {
                            Rectangle dr = new Rectangle(textX, y + Ui.S(14) + titleH + Ui.S(2), textW, sd.Height);
                            // 说明文字用和主界面「常用命令（复制即用）」标题一致的琥珀色
                            TextRenderer.DrawText(g, r.Desc, fDesc, dr, Ui.Accent2,
                                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                        }

                        using (Pen p = new Pen(Color.FromArgb(26, 38, 31)))
                            g.DrawLine(p, padX, y + rowH - 1, Width - ScrollW - Ui.S(6), y + rowH - 1);
                    }
                    y += rowH;
                }
                contentH = y + scroll + Ui.S(8);

                Rectangle track, thumb;
                Bar(out track, out thumb);
                if (!track.IsEmpty)
                {
                    Ui.Fill(g, Color.FromArgb(14, 20, 17), track, Ui.S(2));
                    Ui.Fill(g, Color.FromArgb(52, 78, 63), thumb, Ui.S(2));
                }
            }
        }

        void DrawIcon(Graphics g, RefRow r, int x, int y, int w, Font fBadge)
        {
            if (r.Folder)
            {
                int fw = Ui.S(26), fh = Ui.S(20);
                Rectangle body = new Rectangle(x, y + Ui.S(4), fw, fh - Ui.S(4));
                using (GraphicsPath p = Ui.Round(body, Ui.S(4)))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(30, 74, 56)))
                    g.FillPath(b, p);
                Rectangle tab = new Rectangle(x + Ui.S(2), y, fw - Ui.S(9), Ui.S(8));
                using (GraphicsPath p = Ui.Round(tab, Ui.S(3)))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(40, 100, 76)))
                    g.FillPath(b, p);
                using (Pen pen = new Pen(Color.FromArgb(60, 160, 120), 1f))
                using (GraphicsPath p = Ui.Round(body, Ui.S(4)))
                    g.DrawPath(pen, p);
            }
            else
            {
                string label = r.Badge ?? "";
                Size s = TextRenderer.MeasureText(label, fBadge);
                int bw = Math.Max(Ui.S(34), s.Width + Ui.S(10));
                Rectangle br = new Rectangle(x, y + Ui.S(3), bw, Ui.S(22));
                Ui.Fill(g, Color.FromArgb(18, 38, 29), br, Ui.S(5));
                Ui.Stroke(g, Color.FromArgb(40, 78, 58), br, Ui.S(5), 1f);
                TextRenderer.DrawText(g, label, fBadge, br, Ui.Accent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }
    }

    public class ReferenceForm : Form
    {
        RefList list;
        FlatBtn tabDirs, tabPorts;
        int active = 0;
        Panel sBox;
        TextBox sInput;
        List<RefRow> dirsCache, portsCache;

        public ReferenceForm()
        {
            Text = L.T("ref.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);

            int W = Ui.S(780);
            int H = Math.Min(Ui.S(760), Screen.PrimaryScreen.WorkingArea.Height - Ui.S(60));
            if (H < Ui.S(520)) H = Ui.S(520);
            ClientSize = new Size(W, H);
            int pad = Ui.S(24);

            Label title = new Label();
            title.Text = L.T("ref.title");
            title.AutoSize = true;
            title.ForeColor = Ui.Accent;
            title.BackColor = Color.Transparent;
            title.Font = Ui.F("Microsoft YaHei UI", 13f, FontStyle.Bold);
            title.Location = new Point(pad, Ui.S(16));
            Controls.Add(title);

            Label sub = new Label();
            sub.Text = L.T("ref.subtitle");
            sub.AutoSize = true;
            sub.ForeColor = Ui.Dim;
            sub.BackColor = Color.Transparent;
            sub.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            sub.Location = new Point(pad, Ui.S(46));
            Controls.Add(sub);

            int ty = Ui.S(74);
            tabDirs = Dlg.Button(L.T("ref.dirs"), pad, ty, Ui.S(170), Ui.S(32), true, delegate { SetTab(0); });
            Controls.Add(tabDirs);
            tabPorts = Dlg.Button(L.T("ref.ports"), pad + Ui.S(178), ty, Ui.S(150), Ui.S(32), false, delegate { SetTab(1); });
            Controls.Add(tabPorts);

            Label hint = new Label();
            hint.Text = L.T("ref.hint");
            hint.AutoSize = true;
            hint.ForeColor = Ui.Dim;
            hint.BackColor = Color.Transparent;
            hint.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            hint.Location = new Point(pad + Ui.S(344), ty + Ui.S(9));
            Controls.Add(hint);

            sBox = new Panel();
            sBox.BackColor = Ui.PanelBg;
            sBox.Paint += SearchPaint;
            sBox.SetBounds(pad, ty + Ui.S(42), W - pad * 2, Ui.S(36));
            Controls.Add(sBox);

            sInput = new TextBox();
            sInput.BorderStyle = BorderStyle.None;
            sInput.BackColor = Color.FromArgb(11, 17, 14);
            sInput.ForeColor = Ui.Text;
            sInput.Font = Ui.F("Microsoft YaHei UI", 10.5f, FontStyle.Regular);
            sInput.SetBounds(Ui.S(40), (sBox.Height - sInput.PreferredHeight) / 2, sBox.Width - Ui.S(60), sInput.PreferredHeight);
            sInput.TextChanged += delegate { ApplyFilter(); };
            sInput.KeyDown += delegate(object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) { sInput.Clear(); e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.Down) { list.Focus(); e.Handled = true; }
            };
            sInput.GotFocus += delegate { sBox.Invalidate(); };
            sInput.LostFocus += delegate { sBox.Invalidate(); };
            sInput.HandleCreated += delegate { Dlg.SetCue(sInput, L.T("ref.searchCue")); };
            sBox.Controls.Add(sInput);

            dirsCache = BuildDirs();
            portsCache = BuildPorts();

            list = new RefList();
            list.SetBounds(pad, ty + Ui.S(86), W - pad * 2, H - (ty + Ui.S(86)) - Ui.S(66));
            Controls.Add(list);

            FlatBtn close = Dlg.Button(L.T("cat.close"), W - pad - Ui.S(96), H - Ui.S(50), Ui.S(96), Ui.S(34), false, delegate { Close(); });
            Controls.Add(close);

            Shown += delegate { Dlg.DarkTitle(this); sInput.Focus(); };
            SetTab(0);
        }

        void SearchPaint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, sBox.Width - 1, sBox.Height - 1);
            int rad = sBox.Height / 2 - 1;
            Ui.Fill(g, Color.FromArgb(11, 17, 14), r, rad);
            Ui.Stroke(g, sInput.Focused ? Ui.Accent : Ui.Line, r, rad, 1.2f);

            int cy = sBox.Height / 2;
            int lensR = Ui.S(5);
            int cx = Ui.S(20);
            Rectangle lens = new Rectangle(cx - lensR, cy - lensR - Ui.S(1), lensR * 2, lensR * 2);
            using (Pen pen = new Pen(sInput.Focused ? Color.FromArgb(130, 235, 190) : Ui.Dim, 1.5f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawEllipse(pen, lens);
                g.DrawLine(pen, lens.Right - Ui.S(2), lens.Bottom - Ui.S(1), lens.Right + Ui.S(2), lens.Bottom + Ui.S(3));
            }
        }

        void ApplyFilter()
        {
            string q = (sInput.Text ?? "").Trim().ToLowerInvariant();
            if (q.Length == 0)
            {
                SetTabVisual(active);
                list.SetRows(active == 0 ? dirsCache : portsCache);
                return;
            }
            List<RefRow> dirHits = new List<RefRow>();
            List<RefRow> portHits = new List<RefRow>();
            foreach (RefRow r in dirsCache) if (Match(r, q)) dirHits.Add(r);
            foreach (RefRow r in portsCache) if (Match(r, q)) portHits.Add(r);
            List<RefRow> res = new List<RefRow>();
            res.AddRange(dirHits);
            res.AddRange(portHits);
            // 命中只在另一页时，把标签高亮切过去，避免“看着目录页却在显示端口”
            if (dirHits.Count == 0 && portHits.Count > 0) SetTabVisual(1);
            else if (portHits.Count == 0 && dirHits.Count > 0) SetTabVisual(0);
            list.SetRows(res);
        }

        static bool Match(RefRow r, string q)
        {
            if (!string.IsNullOrEmpty(r.Title) && r.Title.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) >= 0) return true;
            if (!string.IsNullOrEmpty(r.Badge) && r.Badge.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) >= 0) return true;
            if (!string.IsNullOrEmpty(r.Desc) && r.Desc.ToLowerInvariant().IndexOf(q, StringComparison.Ordinal) >= 0) return true;
            return false;
        }

        public void ShowPortsForTest() { SetTab(1); }

        public void SetSearchForTest(string q) { sInput.Text = q; ApplyFilter(); }

        void SetTabVisual(int i)
        {
            tabDirs.Primary = i == 0;
            tabPorts.Primary = i == 1;
            tabDirs.Invalidate();
            tabPorts.Invalidate();
        }

        void SetTab(int i)
        {
            active = i;
            SetTabVisual(i);
            ApplyFilter();
            list.Focus();
        }

        static string P(string zh, string en)
        {
            if (L.Code == "en") return string.IsNullOrEmpty(en) ? zh : en;
            return string.IsNullOrEmpty(zh) ? en : zh;
        }

        static RefRow Dir(string title, string zh, string en)
        {
            RefRow r = new RefRow();
            r.Folder = true;
            r.Title = title;
            r.Desc = StripLabel(P(zh, en));
            return r;
        }

        static RefRow Port(string port, string title, string zh, string en)
        {
            RefRow r = new RefRow();
            r.Folder = false;
            r.Badge = port;
            r.Title = title;
            r.Desc = StripLabel(P(zh, en));
            return r;
        }

        // 去掉描述开头与标题重复的「根目录：」「基础命令：」这类前缀
        static string StripLabel(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            int i = s.IndexOf('：');
            if (i > 0 && i <= 12) return s.Substring(i + 1).Trim();
            int j = s.IndexOf(": ", StringComparison.Ordinal);
            if (j > 0 && j <= 26) return s.Substring(j + 2).Trim();
            return s;
        }

        static List<RefRow> BuildDirs()
        {
            List<RefRow> l = new List<RefRow>();
            l.Add(Dir("/", "根目录：整个文件系统的起点，所有目录都从这里展开。", "Root of the filesystem; everything starts here."));
            l.Add(Dir("/bin", "基础命令：所有用户都能用的命令（ls、cp、cat），通常链接到 /usr/bin。", "Essential commands for all users (ls, cp, cat), usually linked to /usr/bin."));
            l.Add(Dir("/sbin", "管理员命令：系统管理类命令（shutdown、fdisk、iptables），一般需要 root。", "System administration commands (shutdown, fdisk, iptables), usually root-only."));
            l.Add(Dir("/boot", "启动文件：内核 vmlinuz、initramfs 以及 GRUB 引导配置。", "Kernel vmlinuz, initramfs and GRUB boot configuration."));
            l.Add(Dir("/dev", "设备文件：硬盘、终端、串口等设备的文件化表示（sda、tty、null）。", "Device files: disks, terminals, serial ports (sda, tty, null)."));
            l.Add(Dir("/etc", "配置文件：系统和服务的配置，如 nginx、ssh、passwd、fstab。", "System and service configuration such as nginx, ssh, passwd, fstab."));
            l.Add(Dir("/etc/nginx", "Nginx 配置：主配置 nginx.conf 与站点目录 sites-available / conf.d。", "Nginx config: nginx.conf plus site dirs sites-available / conf.d."));
            l.Add(Dir("/etc/ssh", "SSH 配置：服务端 sshd_config 与客户端 ssh_config。", "SSH config: server sshd_config and client ssh_config."));
            l.Add(Dir("/home", "用户主目录：普通用户的家目录，每个用户一个子目录。", "Home directories for regular users, one subdirectory each."));
            l.Add(Dir("/root", "超级用户主目录：root 的家目录，普通用户无权进入。", "Home directory of root; not accessible to regular users."));
            l.Add(Dir("/lib", "库文件：系统启动和基础命令依赖的共享库（libc、ld-linux）。", "Shared libraries needed by boot and basic commands (libc, ld-linux)."));
            l.Add(Dir("/lib64", "64 位库：64 位系统上的库文件目录，32 位系统可能没有。", "Libraries on 64-bit systems; may be absent on 32-bit."));
            l.Add(Dir("/media", "自动挂载：系统自动挂载的可移动介质（U 盘、光驱）。", "Auto-mounted removable media such as USB drives and CD-ROMs."));
            l.Add(Dir("/mnt", "手动挂载：临时挂载磁盘、网络共享的挂载点。", "Manual mount points for disks or network shares."));
            l.Add(Dir("/opt", "第三方软件：额外安装的独立软件包，如 /opt/google、/opt/lampp。", "Extra third-party software packages, e.g. /opt/google."));
            l.Add(Dir("/proc", "进程与内核信息：虚拟文件系统，读取进程、内存、CPU 等运行状态。", "Virtual fs exposing processes, memory and CPU state."));
            l.Add(Dir("/sys", "设备与内核参数：虚拟文件系统，查看和调整设备、内核参数。", "Virtual fs for devices and kernel parameters."));
            l.Add(Dir("/run", "运行时数据：系统运行期间的 PID、套接字等，重启后清空。", "Runtime data such as PIDs and sockets; cleared on reboot."));
            l.Add(Dir("/srv", "服务数据：网站、FTP 等服务对外提供的数据目录。", "Data served by web or FTP services."));
            l.Add(Dir("/tmp", "临时文件：所有用户可写的临时文件，重启后可能被清空。", "World-writable temporary files, possibly cleared on reboot."));
            l.Add(Dir("/usr", "用户程序：系统软件主体，含 /usr/bin、/usr/lib、/usr/share、/usr/local。", "User programs: /usr/bin, /usr/lib, /usr/share, /usr/local."));
            l.Add(Dir("/usr/local", "本地安装：手动编译或本地安装的程序，通常优先于系统包。", "Locally installed programs, usually preferred over system packages."));
            l.Add(Dir("/var", "可变数据：经常变化的数据，如日志、缓存、数据库、邮件队列。", "Variable data: logs, caches, databases, mail queues."));
            l.Add(Dir("/var/log", "系统日志：排查问题的第一站，如 syslog、auth.log、nginx 日志。", "System logs and the first stop for troubleshooting."));
            l.Add(Dir("/var/www", "网站根目录：常见的 Web 站点文件存放位置（Nginx / Apache）。", "Conventional web root for Nginx / Apache."));
            l.Add(Dir("/var/lib", "程序状态：数据库文件、软件包状态等需要持久化的数据。", "Persistent application state such as databases and package state."));
            return l;
        }

        static List<RefRow> BuildPorts()
        {
            List<RefRow> l = new List<RefRow>();
            l.Add(Port("20/21", "FTP", "20 传数据、21 传控制命令。", "File Transfer Protocol: 20 for data, 21 for control."));
            l.Add(Port("22", "SSH / SFTP", "加密远程登录、文件传输与端口转发。", "Encrypted remote login, file transfer and port forwarding."));
            l.Add(Port("23", "Telnet", "明文远程登录，不安全，建议用 SSH 替代。", "Plain-text remote login; insecure, use SSH instead."));
            l.Add(Port("25", "SMTP", "邮件发送，服务器之间投递邮件。", "Mail transfer between servers."));
            l.Add(Port("53", "DNS", "域名解析，UDP 查询为主，区域传送用 TCP。", "Domain name resolution; UDP queries, TCP for zone transfer."));
            l.Add(Port("67/68", "DHCP", "自动分配 IP 地址，67 服务端、68 客户端。", "Dynamic IP assignment: 67 server, 68 client."));
            l.Add(Port("69", "TFTP", "简单文件传输，常用于网络设备刷机。", "Trivial file transfer, often used for network devices."));
            l.Add(Port("80", "HTTP", "网站默认端口，明文访问。", "Default website port, unencrypted."));
            l.Add(Port("110", "POP3", "接收邮件，下载到本地后通常删除服务端副本。", "Receive mail; downloads and usually removes server copies."));
            l.Add(Port("123", "NTP", "网络时间同步，保证服务器时间一致。", "Network time synchronization."));
            l.Add(Port("137-139", "NetBIOS", "旧版 Windows 局域网名称与文件共享。", "Legacy Windows LAN name and file sharing."));
            l.Add(Port("143", "IMAP", "接收邮件，支持多端同步。", "Receive mail with multi-device sync."));
            l.Add(Port("161/162", "SNMP", "设备监控与告警上报，161 查询、162 Trap。", "Device monitoring: 161 queries, 162 traps."));
            l.Add(Port("389", "LDAP", "目录服务，常见于统一账号认证。", "Directory service, commonly used for unified authentication."));
            l.Add(Port("443", "HTTPS", "加密网站访问，现代网站默认端口。", "Encrypted web traffic; the modern default."));
            l.Add(Port("445", "SMB", "Windows 文件共享与打印共享。", "Windows file and printer sharing."));
            l.Add(Port("465", "SMTPS", "加密邮件发送（SSL）。", "Encrypted mail submission over SSL."));
            l.Add(Port("514", "Syslog", "日志集中上报，设备把日志发到日志服务器。", "Centralized log collection."));
            l.Add(Port("587", "SMTP 提交", "邮件客户端提交发信，STARTTLS 加密。", "Mail client submission with STARTTLS."));
            l.Add(Port("636", "LDAPS", "加密的 LDAP 目录服务。", "LDAP over SSL/TLS."));
            l.Add(Port("873", "rsync", "文件同步与增量备份服务。", "File synchronization and incremental backup."));
            l.Add(Port("993", "IMAPS", "加密的 IMAP 收信。", "IMAP over SSL/TLS."));
            l.Add(Port("995", "POP3S", "加密的 POP3 收信。", "POP3 over SSL/TLS."));
            l.Add(Port("1080", "SOCKS", "SOCKS 代理，常用于科学上网与跳板。", "SOCKS proxy, often used for tunnels."));
            l.Add(Port("1433", "SQL Server", "微软 SQL Server 数据库。", "Microsoft SQL Server database."));
            l.Add(Port("1521", "Oracle", "Oracle 数据库监听端口。", "Oracle database listener."));
            l.Add(Port("2049", "NFS", "网络文件系统，Linux 之间共享目录。", "Network File System for sharing directories between Linux hosts."));
            l.Add(Port("2375", "Docker API", "未加密的 Docker 远程 API，切勿暴露公网。", "Unencrypted Docker remote API; never expose it publicly."));
            l.Add(Port("2376", "Docker TLS", "加密的 Docker 远程 API。", "Docker remote API over TLS."));
            l.Add(Port("3000", "前端 / Node", "常见的前端、Node.js 开发服务器。", "Common frontend / Node.js dev server."));
            l.Add(Port("3306", "MySQL", "MySQL / MariaDB 数据库。", "MySQL / MariaDB database."));
            l.Add(Port("3389", "RDP", "Windows 远程桌面。", "Windows Remote Desktop."));
            l.Add(Port("5432", "PostgreSQL", "PostgreSQL 数据库。", "PostgreSQL database."));
            l.Add(Port("5672", "RabbitMQ", "RabbitMQ 的 AMQP 消息队列。", "RabbitMQ AMQP message queue."));
            l.Add(Port("6379", "Redis", "Redis 缓存与键值存储。", "Redis cache and key-value store."));
            l.Add(Port("8080", "HTTP 备用", "Tomcat、代理或备用 HTTP 服务常用。", "Common Tomcat, proxy or alternate HTTP port."));
            l.Add(Port("8443", "HTTPS 备用", "备用 HTTPS 端口，常用于管理后台。", "Alternate HTTPS port, often for admin consoles."));
            l.Add(Port("9000", "PHP-FPM", "PHP-FPM 或 Portainer 管理面板。", "PHP-FPM or the Portainer admin panel."));
            l.Add(Port("9092", "Kafka", "Kafka 消息队列对外服务端口。", "Kafka broker client port."));
            l.Add(Port("9200", "Elasticsearch", "Elasticsearch 的 HTTP 查询接口。", "Elasticsearch HTTP API."));
            l.Add(Port("11211", "Memcached", "Memcached 内存缓存。", "Memcached in-memory cache."));
            l.Add(Port("27017", "MongoDB", "MongoDB 数据库。", "MongoDB database."));
            return l;
        }
    }
}
