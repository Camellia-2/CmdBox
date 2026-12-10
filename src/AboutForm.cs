using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace LinuxCmdLookup
{
    // 关于窗口：自绘，暗色，头像 + 简介 + 版权 + 仓库
    public class AboutForm : Form
    {
        // 仓库地址：填好后这一处改就行（留空则显示“待补充”）
        public const string RepoUrl = "https://github.com/Camellia-2/CmdBox";

        Image logo;
        Rectangle btnClose;
        bool dragging;
        bool hoverClose;
        Point dragPos;

        public AboutForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(Ui.S(480), Ui.S(512));
            BackColor = Ui.PanelBg;
            DoubleBuffered = true;
            KeyPreview = true;
            ShowInTaskbar = false;
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream("about_logo.png"))
                    if (s != null) logo = Image.FromStream(s);
            }
            catch { }
            using (GraphicsPath p = Ui.Round(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), Ui.S(14)))
                Region = new Region(p);
            btnClose = new Rectangle(ClientSize.Width - Ui.S(50), Ui.S(18), Ui.S(30), Ui.S(30));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            Rectangle full = new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            Ui.Fill(g, Ui.PanelBg, full, Ui.S(14));
            Ui.Stroke(g, Color.FromArgb(44, 56, 76), full, Ui.S(14), 1f);

            int x = Ui.S(30);
            int ay = Ui.S(26), asz = Ui.S(92);
            Rectangle avatar = new Rectangle(x, ay, asz, asz);

            // 头像：圆形裁切 + 外圈
            if (logo != null)
            {
                using (GraphicsPath clip = new GraphicsPath())
                {
                    clip.AddEllipse(avatar);
                    GraphicsState st = g.Save();
                    g.SetClip(clip);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(logo, avatar);
                    g.Restore(st);
                }
            }
            else
            {
                Ui.Fill(g, Color.FromArgb(40, 50, 68), avatar, asz / 2);
            }
            using (GraphicsPath ring = new GraphicsPath())
            {
                ring.AddEllipse(avatar);
                using (Pen p = new Pen(Color.FromArgb(70, 96, 130), 1.4f)) g.DrawPath(p, ring);
            }

            int tx = x + asz + Ui.S(22);
            using (Font fName = Ui.F("Microsoft YaHei UI", 19f, FontStyle.Bold))
            using (Font fVer = Ui.F("Microsoft YaHei UI", 10f, FontStyle.Regular))
            using (Font fBody = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular))
            using (Font fSmall = Ui.F("Microsoft YaHei UI", 8.7f, FontStyle.Regular))
            using (Font fBullet = Ui.F("Microsoft YaHei UI", 9.3f, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, "CMDBox", fName, new Rectangle(tx, ay + Ui.S(2), Ui.S(260), Ui.S(34)),
                    Color.FromArgb(230, 238, 248), TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                Size vsz = TextRenderer.MeasureText("v1.0.0", fVer);
                TextRenderer.DrawText(g, "v1.0.0", fVer, new Rectangle(tx, ay + Ui.S(40), vsz.Width + Ui.S(4), Ui.S(20)),
                    Ui.Accent, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(g, "·  命令盒子", fVer, new Rectangle(tx + vsz.Width + Ui.S(10), ay + Ui.S(40), Ui.S(200), Ui.S(20)),
                    Ui.Dim, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(g, "作者   Camellia", fVer, new Rectangle(tx, ay + Ui.S(64), Ui.S(240), Ui.S(20)),
                    Ui.Muted, TextFormatFlags.Left | TextFormatFlags.NoPrefix);

                int lineY = ay + asz + Ui.S(16);
                using (Pen p = new Pen(Color.FromArgb(34, 43, 58)))
                    g.DrawLine(p, x, lineY, ClientSize.Width - x, lineY);

                int y = lineY + Ui.S(16);
                TextRenderer.DrawText(g, "把常用命令按系统、用途归好，每条写清干什么、怎么敲。", fBody,
                    new Rectangle(x, y, ClientSize.Width - x * 2, Ui.S(24)),
                    Color.FromArgb(200, 210, 224), TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                y += Ui.S(26);
                TextRenderer.DrawText(g, "单文件绿色版：不安装、不联网、不写注册表，拷走就能用。", fBody,
                    new Rectangle(x, y, ClientSize.Width - x * 2, Ui.S(24)),
                    Color.FromArgb(200, 210, 224), TextFormatFlags.Left | TextFormatFlags.NoPrefix);

                y += Ui.S(32);
                TextRenderer.DrawText(g, "运行环境：Windows 7 SP1 / 8.1 / 10 / 11，32 位与 64 位均可", fSmall,
                    new Rectangle(x, y, ClientSize.Width - x * 2, Ui.S(20)),
                    Ui.Dim, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                y += Ui.S(22);
                TextRenderer.DrawText(g, "依赖 .NET Framework 4.8（Win10 1903+ / Win11 已自带）", fSmall,
                    new Rectangle(x, y, ClientSize.Width - x * 2, Ui.S(20)),
                    Ui.Dim, TextFormatFlags.Left | TextFormatFlags.NoPrefix);

                y += Ui.S(40);
                string[] bullets = new string[]
                {
                    "三层分类 + 模糊搜索，一句人话就能找到命令",
                    "每条命令都带用途说明和可直接执行的用法，一键复制",
                    "鼠标与键盘都能操作：左右选分类，上下换层级",
                    "覆盖 Debian / Ubuntu / Kali / Docker / Windows"
                };
                for (int i = 0; i < bullets.Length; i++)
                {
                    int by = y + i * Ui.S(26);
                    using (SolidBrush b = new SolidBrush(Ui.Accent))
                        g.FillEllipse(b, x + Ui.S(2), by + Ui.S(9), Ui.S(5), Ui.S(5));
                    TextRenderer.DrawText(g, bullets[i], fBullet,
                        new Rectangle(x + Ui.S(16), by, ClientSize.Width - x * 2 - Ui.S(16), Ui.S(24)),
                        Ui.Muted, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                }

                int fy = ClientSize.Height - Ui.S(120);
                using (Pen p = new Pen(Color.FromArgb(34, 43, 58)))
                    g.DrawLine(p, x, fy - Ui.S(10), ClientSize.Width - x, fy - Ui.S(10));

                TextRenderer.DrawText(g, "© 2026 Camellia  保留所有权利", fSmall,
                    new Rectangle(x, fy, ClientSize.Width - x * 2, Ui.S(20)),
                    Ui.Dim, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                if (RepoUrl.Length > 0)
                {
                    TextRenderer.DrawText(g, "GitHub 仓库：  Camellia-2/CmdBox", fSmall,
                        new Rectangle(x, fy + Ui.S(22), ClientSize.Width - x * 2, Ui.S(20)),
                        Ui.Accent, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                    using (Font fUrl = Ui.F("Microsoft YaHei UI", 8.2f, FontStyle.Regular))
                        TextRenderer.DrawText(g, RepoUrl, fUrl,
                            new Rectangle(x, fy + Ui.S(44), ClientSize.Width - x * 2, Ui.S(18)),
                            Ui.Dim, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                }
                else
                {
                    TextRenderer.DrawText(g, "GitHub 仓库： 地址待补充", fSmall,
                        new Rectangle(x, fy + Ui.S(22), ClientSize.Width - x * 2, Ui.S(20)),
                        Ui.Dim, TextFormatFlags.Left | TextFormatFlags.NoPrefix);
                }
            }

            // 右上角关闭按钮
            if (hoverClose) Ui.Fill(g, Color.FromArgb(40, 50, 68), btnClose, Ui.S(8));
            int ccx = btnClose.X + btnClose.Width / 2, ccy = btnClose.Y + btnClose.Height / 2;
            int cd = Ui.S(5);
            using (Pen p = new Pen(Color.FromArgb(170, 185, 205), 1.6f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, ccx - cd, ccy - cd, ccx + cd, ccy + cd);
                g.DrawLine(p, ccx - cd, ccy + cd, ccx + cd, ccy - cd);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter) { Close(); e.Handled = true; }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                dragging = true;
                dragPos = new Point(e.X, e.Y);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hc = btnClose.Contains(e.Location);
            if (hc != hoverClose) { hoverClose = hc; Invalidate(); }
            Cursor = hc ? Cursors.Hand : Cursors.Default;
            if (dragging)
            {
                Point p = PointToScreen(e.Location);
                Location = new Point(p.X - dragPos.X, p.Y - dragPos.Y);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            dragging = false;
            if (btnClose.Contains(e.Location)) Close();
        }
    }
}
