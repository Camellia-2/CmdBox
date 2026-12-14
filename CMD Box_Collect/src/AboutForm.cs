using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    // F1 帮助窗口，正文不能选中，路径后面带复制按钮
    public class AboutForm : Form
    {
        public const string RepoUrl = "https://github.com/Camellia-2/CmdBox";

        const int WinW = 560;
        const int PadX = 30;

        class Part
        {
            public string Text;
            public string Copy;
        }

        static Part P(string t) { return new Part { Text = t, Copy = null }; }
        static Part T(string visible, string copy) { return new Part { Text = visible, Copy = copy }; }

        static readonly Part[][] HelpItems = new Part[][]
        {
            new Part[]
            {
                P("首次运行 CMD Box_Collect.exe 单文件后，数据固定读写在 "),
                T("%APPDATA%\\CMD Box_Collect", "%APPDATA%\\CMD Box_Collect"),
                P(" 路径下")
            },
            new Part[]
            {
                P("CMD Box_Collect.data.json（你的数据）与 backup\\（自动备份文件夹）在同一目录下生成")
            },
            new Part[]
            {
                P("exe 无论剪切到 D 盘、E 盘、还是 U 盘、任意目录，读的都是同一份 %APPDATA% 数据")
            },
            new Part[]
            {
                P("exe 旁边即使放了数据文件也不会被读取、不会被修改，程序也不会在旁边生成任何文件")
            },
            new Part[]
            {
                P("只有 %APPDATA% 本身不可写的极端情况，才会退回 .exe 所在目录，保障正常运行（正常情况不会触发）")
            },
            new Part[]
            {
                P("换电脑时，需要把 "),
                T("%APPDATA%", "%APPDATA%"),
                P(" 路径下的 "),
                T("CMD Box_Collect", "CMD Box_Collect"),
                P(" 整个文件夹拷贝到新电脑的 %APPDATA% 路径下使用")
            },
            new Part[]
            {
                P("或使用「导入导出」自动备份迁移数据")
            },
            new Part[]
            {
                P("Markdown 导出文件末尾有一行不可见的 <!-- CMD Box_Collect-Data: ... --> 注释，保留它才能无损导回")
            },
            new Part[]
            {
                P("一键导出全部：可选 JSON 或 Markdown 作为整库备份")
            },
            new Part[]
            {
                P("JSON 备份建议使用 Chrome / Edge 直接拖入查看，或用 VS Code、Notepad++ 打开")
            }
        };

        static readonly Part[][] HelpItemsEn = new Part[][]
        {
            new Part[]
            {
                P("On first run, the single-file CMD Box_Collect.exe keeps all data in "),
                T("%APPDATA%\\CMD Box_Collect", "%APPDATA%\\CMD Box_Collect"),
                P(".")
            },
            new Part[]
            {
                P("CMD Box_Collect.data.json (your data) and backup\\ (automatic backups) are created in the same folder.")
            },
            new Part[]
            {
                P("Move the exe to D:, E:, a USB drive or any folder — it always reads the same %APPDATA% data.")
            },
            new Part[]
            {
                P("A data file placed next to the exe is never read or modified, and no files are created beside it.")
            },
            new Part[]
            {
                P("Only if %APPDATA% itself is not writable does it fall back to the exe folder, just to keep running (never in normal use).")
            },
            new Part[]
            {
                P("To move to a new PC, copy the whole "),
                T("CMD Box_Collect", "CMD Box_Collect"),
                P(" folder under "),
                T("%APPDATA%", "%APPDATA%"),
                P(" to the same path on the new machine.")
            },
            new Part[]
            {
                P("Or migrate your data with Import / Export or the automatic backups.")
            },
            new Part[]
            {
                P("Markdown exports end with an invisible <!-- CMD Box_Collect-Data: ... --> comment — keep it to restore losslessly.")
            },
            new Part[]
            {
                P("Export everything in one click: choose JSON or Markdown as a full backup.")
            },
            new Part[]
            {
                P("For JSON backups, drag the file into Chrome / Edge to view it, or open it with VS Code or Notepad++.")
            }
        };

        class Run
        {
            public string Text;
            public Font Font;
            public Color Color;
            public int X, Y, H;
        }

        class Chip
        {
            public Rectangle Rect;
            public string Value;
        }

        static readonly Color BodyColor = Color.FromArgb(200, 215, 205);
        static readonly Color NoteBlue = Color.FromArgb(96, 165, 250);
        static readonly Color TokenColor = Ui.Accent;

        readonly List<Run> runs = new List<Run>();
        readonly List<Chip> chips = new List<Chip>();
        readonly List<int> bulletFirstY = new List<int>();

        Image logo;
        Rectangle btnClose;
        Rectangle btnHelpTag;
        bool dragging;
        bool hoverClose;
        bool closePressed;
        Point dragPos;

        Font fName, fVer, fTitle, fWarn, fNote, fItem, fSmall, fUrl, fTag;

        Timer toastTimer;
        string toastText = "";
        Rectangle toastRect;
        int hoverChip = -1;
        int copiedChip = -1;
        Run urlRun;
        bool hoverUrl;

        int x0, ay, asz, yDivider, yTitle, yWarn, warnX, titleX, listTop, footerLine;

        public AboutForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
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
            catch (Exception) { }

            LayoutContent();

            using (GraphicsPath p = Ui.Round(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), Ui.S(14)))
                Region = new Region(p);
            btnClose = new Rectangle(ClientSize.Width - Ui.S(50), Ui.S(18), Ui.S(30), Ui.S(30));
            btnHelpTag = new Rectangle(btnClose.Left - Ui.S(68), Ui.S(20), Ui.S(56), Ui.S(26));

            toastTimer = new Timer();
            toastTimer.Interval = 1200;
            toastTimer.Tick += (s, e) =>
            {
                toastTimer.Stop();
                copiedChip = -1;
                toastText = "";
                Invalidate();
            };
        }

        // MeasureText 会多算一段内边距，这里改用 GDI+ 量字宽
        static Graphics measureG;
        static readonly StringFormat Typo = CreateTypo();

        static StringFormat CreateTypo()
        {
            StringFormat sf = StringFormat.GenericTypographic.Clone() as StringFormat;
            sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
            sf.Trimming = StringTrimming.None;
            return sf;
        }

        static Graphics MG
        {
            get
            {
                if (measureG == null) measureG = Graphics.FromHwnd(IntPtr.Zero);
                return measureG;
            }
        }

        static int TextWidth(string s, Font f)
        {
            if (string.IsNullOrEmpty(s)) return 0;
            return (int)Math.Round(MG.MeasureString(s, f, int.MaxValue, Typo).Width);
        }

        static int TextHeight(Font f)
        {
            return (int)Math.Ceiling(MG.MeasureString("测Ag", f, int.MaxValue, Typo).Height);
        }

        static Size MeasureNoPad(string s, Font f)
        {
            return new Size(TextWidth(s, f), TextHeight(f));
        }

        static int LineHeight(Font f)
        {
            return TextHeight(f) + 4;
        }

        Run AddPlainLine(string text, Font f, Color c, int x, int y, int h)
        {
            Run r = new Run();
            r.Text = text;
            r.Font = f;
            r.Color = c;
            r.X = x;
            r.Y = y;
            r.H = h;
            runs.Add(r);
            return r;
        }

        int AddRichParagraph(Part[] parts, Font f, int x, int y, int maxW, int h)
        {
            int cx = x, cy = y;
            int right = x + maxW;

            for (int pi = 0; pi < parts.Length; pi++)
            {
                Part p = parts[pi];
                Color c = p.Copy == null ? BodyColor : TokenColor;
                string s = p.Text;
                int i = 0;
                while (i < s.Length)
                {
                    int fit = 0, w = 0;
                    while (i + fit < s.Length)
                    {
                        int w2 = TextWidth(s.Substring(i, fit + 1), f);
                        if (cx + w2 > right && fit > 0) break;
                        fit++;
                        w = w2;
                    }
                    if (fit == 0)
                    {
                        fit = 1;
                        w = TextWidth(s.Substring(i, 1), f);
                    }
                    if (i + fit < s.Length && s[i + fit] != ' ')
                    {
                        int sp = s.LastIndexOf(' ', i + fit - 1, fit);
                        if (sp > i)
                        {
                            fit = sp - i + 1;
                            w = TextWidth(s.Substring(i, fit), f);
                        }
                    }
                    AddPlainLine(s.Substring(i, fit), f, c, cx, cy, h);
                    cx += w;
                    i += fit;
                    if (i < s.Length) { cy += h; cx = x; }
                }

                if (p.Copy != null)
                {
                    int cw = Ui.S(18), gap = Ui.S(4), ch2 = Ui.S(16);
                    if (cx + gap + cw > right && cx > x && cx + gap + cw > Ui.S(WinW) - Ui.S(10))
                    {
                        cy += h;
                        cx = x;
                    }
                    Chip chip = new Chip();
                    chip.Rect = new Rectangle(cx + gap, cy + (h - ch2) / 2, cw, ch2);
                    chip.Value = p.Copy;
                    chips.Add(chip);
                    cx = chip.Rect.Right;
                }
            }

            return cy + h;
        }

        void LayoutContent()
        {
            fName = Ui.F("Microsoft YaHei UI", 14f, FontStyle.Bold);
            fVer = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            fTitle = Ui.F("Microsoft YaHei UI", 11.5f, FontStyle.Bold);
            fWarn = Ui.F("Microsoft YaHei UI", 8.7f, FontStyle.Regular);
            fItem = Ui.F("Microsoft YaHei UI", 8.6f, FontStyle.Regular);
            fSmall = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            fUrl = Ui.F("Microsoft YaHei UI", 8.2f, FontStyle.Regular);
            fTag = Ui.F("Microsoft YaHei UI", 8.7f, FontStyle.Bold);

            x0 = Ui.S(PadX);
            ay = Ui.S(22);
            asz = Ui.S(80);
            int tx = x0 + asz + Ui.S(22);

            bool en = L.Code == "en";

            int hName = LineHeight(fName), hVer = LineHeight(fVer);
            AddPlainLine(AppInfo.ProductName, fName, Ui.Text, tx, ay + Ui.S(2), hName);
            int vy = ay + Ui.S(38);
            AddPlainLine(AppInfo.Version, fVer, Ui.Accent, tx, vy, hVer);
            int vw = MeasureNoPad(AppInfo.Version, fVer).Width;
            AddPlainLine("·   " + (en ? "Command Box Collection" : AppInfo.ChineseName), fVer, Ui.Dim,
                tx + vw + Ui.S(10), vy, hVer);
            AddPlainLine(en ? "Author   Camellia" : "作者   Camellia", fVer, Ui.Muted, tx, ay + Ui.S(60), hVer);

            yDivider = ay + asz + Ui.S(16);

            string title = en ? "Data, Backup & Migration" : "数据、备份与迁移";
            string warn = en ? "Read this carefully" : "以下内容认真看";
            int hTitle = LineHeight(fTitle), hWarn = LineHeight(fWarn);
            yTitle = yDivider + Ui.S(14);
            titleX = x0 + Ui.S(24);
            AddPlainLine(title, fTitle, Ui.Text, titleX, yTitle, hTitle);
            int titleW = MeasureNoPad(title, fTitle).Width;
            yWarn = yTitle + (hTitle - hWarn) / 2;
            warnX = titleX + titleW + Ui.S(30);
            AddPlainLine(warn, fWarn, Ui.Accent2, warnX, yWarn, hWarn);

            string note = en ? "(paths below copy with one click)" : "（以下路径和文件夹名称可快速复制粘贴到地址栏）";
            int noteX = warnX + MeasureNoPad(warn, fWarn).Width + Ui.S(6);
            int avail = Ui.S(WinW) - noteX - Ui.S(14);
            float size = 8.7f;
            Font fTry = Ui.F("Microsoft YaHei UI", size, FontStyle.Regular);
            while (size > 6.0f && MeasureNoPad(note, fTry).Width > avail)
            {
                fTry.Dispose();
                size -= 0.2f;
                fTry = Ui.F("Microsoft YaHei UI", size, FontStyle.Regular);
            }
            fNote = fTry;
            int hNote = LineHeight(fNote);
            AddPlainLine(note, fNote, NoteBlue, noteX, yWarn + (hWarn - hNote) / 2, hNote);

            int hItem = LineHeight(fItem);
            int textW = Ui.S(WinW) - x0 * 2 - Ui.S(16);
            listTop = yTitle + hTitle + Ui.S(12);
            int cy = listTop;
            Part[][] items = en ? HelpItemsEn : HelpItems;
            for (int i = 0; i < items.Length; i++)
            {
                bulletFirstY.Add(cy);
                cy = AddRichParagraph(items[i], fItem, x0 + Ui.S(16), cy, textW, hItem);
                cy += Ui.S(6);
            }

            int hSmall = LineHeight(fSmall);
            footerLine = cy + Ui.S(14);
            int fy = footerLine + Ui.S(12);
            AddPlainLine(en ? "© 2026 Camellia  All rights reserved" : "© 2026 Camellia  保留所有权利",
                fSmall, Ui.Dim, x0, fy, hSmall);
            AddPlainLine(en ? "GitHub repo:  Camellia-2/CmdBox" : "GitHub 仓库：  Camellia-2/CmdBox",
                fSmall, Ui.Accent, x0, fy + Ui.S(21), hSmall);
            urlRun = AddPlainLine(RepoUrl, fUrl, NoteBlue, x0, fy + Ui.S(41), LineHeight(fUrl));

            int bottom = fy + Ui.S(41) + LineHeight(fUrl) + Ui.S(12);
            ClientSize = new Size(Ui.S(WinW), bottom);
        }

        void CopyChip(Chip chip, int index)
        {
            if (chip == null) return;
            try { Clipboard.SetText(chip.Value); }
            catch (ExternalException) { }
            copiedChip = index;
            toastText = L.Code == "en" ? "Copied" : "已复制";
            int tw = MeasureNoPad(toastText, fSmall).Width + Ui.S(16);
            int th = Ui.S(22);
            int tx2 = chip.Rect.Right + Ui.S(6);
            if (tx2 + tw > ClientSize.Width - Ui.S(10)) tx2 = chip.Rect.Left - Ui.S(6) - tw;
            int ty2 = chip.Rect.Y + chip.Rect.Height / 2 - th / 2;
            ty2 = Math.Max(Ui.S(4), Math.Min(ty2, ClientSize.Height - th - Ui.S(4)));
            toastRect = new Rectangle(tx2, ty2, tw, th);
            toastTimer.Stop();
            toastTimer.Start();
            Invalidate();
        }

        int ChipAt(Point p)
        {
            for (int i = 0; i < chips.Count; i++)
                if (chips[i].Rect.Contains(p)) return i;
            return -1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            Rectangle full = new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            Ui.Fill(g, Ui.PanelBg, full, Ui.S(14));
            Ui.Stroke(g, Color.FromArgb(38, 52, 44), full, Ui.S(14), 1f);

            int x = x0;
            Rectangle avatar = new Rectangle(x, ay, asz, asz);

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
                Ui.Fill(g, Color.FromArgb(26, 40, 33), avatar, asz / 2);
            }
            using (GraphicsPath ring = new GraphicsPath())
            {
                ring.AddEllipse(avatar);
                using (Pen p = new Pen(Color.FromArgb(70, 110, 90), 1.4f)) g.DrawPath(p, ring);
            }

            int fy = yTitle + Ui.S(4);
            using (Pen p = new Pen(Color.FromArgb(232, 86, 86), 1.6f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, x + Ui.S(3), fy + Ui.S(2), x + Ui.S(3), fy + Ui.S(16));
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(232, 86, 86)))
            {
                g.FillPolygon(b, new Point[]
                {
                    new Point(x + Ui.S(4), fy + Ui.S(2)),
                    new Point(x + Ui.S(17), fy + Ui.S(6)),
                    new Point(x + Ui.S(4), fy + Ui.S(11))
                });
            }

            int wy = yWarn + Ui.S(1);
            using (GraphicsPath tri = new GraphicsPath())
            {
                tri.AddPolygon(new Point[]
                {
                    new Point(warnX - Ui.S(11), wy),
                    new Point(warnX - Ui.S(4), wy + Ui.S(13)),
                    new Point(warnX - Ui.S(18), wy + Ui.S(13))
                });
                using (Pen p = new Pen(Ui.Accent2, 1.2f)) g.DrawPath(p, tri);
            }
            using (Pen p = new Pen(Ui.Accent2, 1.2f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, warnX - Ui.S(11), wy + Ui.S(4), warnX - Ui.S(11), wy + Ui.S(8));
            }
            using (SolidBrush b = new SolidBrush(Ui.Accent2))
                g.FillEllipse(b, warnX - Ui.S(12), wy + Ui.S(10), Ui.S(2), Ui.S(2));

            Ui.Fill(g, Color.FromArgb(26, 40, 33), btnHelpTag, Ui.S(6));
            Ui.Stroke(g, Color.FromArgb(46, 66, 55), btnHelpTag, Ui.S(6), 1f);
            TextRenderer.DrawText(g, L.Code == "en" ? "HELP" : "帮助", fTag, btnHelpTag,
                Ui.Accent, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            using (Pen p = new Pen(Color.FromArgb(30, 42, 35)))
                g.DrawLine(p, x0, yDivider, ClientSize.Width - x0, yDivider);

            foreach (int by in bulletFirstY)
            {
                using (SolidBrush b = new SolidBrush(Ui.Accent))
                    g.FillEllipse(b, x0 + Ui.S(3), by + Ui.S(10), Ui.S(5), Ui.S(5));
            }

            foreach (Run r in runs)
            {
                Color c = r == urlRun ? (hoverUrl ? Color.FromArgb(155, 205, 255) : NoteBlue) : r.Color;
                using (SolidBrush b = new SolidBrush(c))
                    g.DrawString(r.Text, r.Font, b, new PointF(r.X, r.Y), Typo);
            }

            if (urlRun != null && hoverUrl)
            {
                int uy = urlRun.Y + urlRun.H - Ui.S(3);
                using (Pen p = new Pen(Color.FromArgb(155, 205, 255), 1f))
                    g.DrawLine(p, urlRun.X, uy, urlRun.X + TextWidth(urlRun.Text, urlRun.Font), uy);
            }

            for (int i = 0; i < chips.Count; i++)
                DrawChip(g, chips[i], i);

            using (Pen p = new Pen(Color.FromArgb(30, 42, 35)))
                g.DrawLine(p, x0, footerLine, ClientSize.Width - x0, footerLine);

            if (hoverClose) Ui.Fill(g, Color.FromArgb(30, 45, 36), btnClose, Ui.S(8));
            int ccx = btnClose.X + btnClose.Width / 2, ccy = btnClose.Y + btnClose.Height / 2;
            int cd = Ui.S(5);
            using (Pen p = new Pen(Color.FromArgb(170, 190, 175), 1.6f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                g.DrawLine(p, ccx - cd, ccy - cd, ccx + cd, ccy + cd);
                g.DrawLine(p, ccx - cd, ccy + cd, ccx + cd, ccy - cd);
            }

            if (toastText.Length > 0)
            {
                Ui.Fill(g, Color.FromArgb(24, 40, 33), toastRect, Ui.S(6));
                Ui.Stroke(g, Color.FromArgb(52, 92, 72), toastRect, Ui.S(6), 1f);
                TextRenderer.DrawText(g, toastText, fSmall, toastRect, Ui.Accent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }

        void DrawChip(Graphics g, Chip chip, int index)
        {
            bool hover = index == hoverChip;
            bool done = index == copiedChip;
            Ui.Fill(g, hover ? Color.FromArgb(58, 30, 30) : Color.FromArgb(32, 24, 24), chip.Rect, Ui.S(5));
            Ui.Stroke(g, done ? Color.FromArgb(200, 90, 85) : Color.FromArgb(96, 48, 45), chip.Rect, Ui.S(5), 1f);

            int cx = chip.Rect.X + chip.Rect.Width / 2;
            int cy = chip.Rect.Y + chip.Rect.Height / 2;
            int s = Ui.S(4);
            Color ink = done ? Color.FromArgb(255, 150, 140)
                             : (hover ? Color.FromArgb(255, 135, 125) : Color.FromArgb(232, 86, 86));
            using (Pen p = new Pen(ink, 1.1f))
            {
                if (done)
                {
                    p.StartCap = LineCap.Round;
                    p.EndCap = LineCap.Round;
                    g.DrawLines(p, new Point[]
                    {
                        new Point(cx - s, cy),
                        new Point(cx - Ui.S(1), cy + Ui.S(3)),
                        new Point(cx + s + Ui.S(1), cy - Ui.S(3))
                    });
                }
                else
                {
                    g.DrawRectangle(p, cx - s, cy - s + Ui.S(1), s + Ui.S(1), s + Ui.S(1));
                    g.DrawRectangle(p, cx - s + Ui.S(1), cy - s - Ui.S(1), s + Ui.S(1), s + Ui.S(1));
                }
            }
        }

        Rectangle UrlRect()
        {
            if (urlRun == null) return Rectangle.Empty;
            return new Rectangle(urlRun.X, urlRun.Y, TextWidth(urlRun.Text, urlRun.Font), urlRun.H);
        }

        void OpenRepo()
        {
            try { Process.Start(RepoUrl); }
            catch (Exception)
            {
                // 没装浏览器或者系统不让打开链接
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
            if (e.Button != MouseButtons.Left) return;
            if (btnClose.Contains(e.Location))
            {
                closePressed = true;
                dragging = false;
                return;
            }
            closePressed = false;
            if (urlRun != null && UrlRect().Contains(e.Location))
            {
                dragging = false;
                OpenRepo();
                return;
            }
            if (!btnHelpTag.Contains(e.Location))
            {
                int ci = ChipAt(e.Location);
                if (ci >= 0)
                {
                    dragging = false;
                    CopyChip(chips[ci], ci);
                    return;
                }
            }
            dragging = true;
            dragPos = new Point(e.X, e.Y);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hc = btnClose.Contains(e.Location);
            if (hc != hoverClose) { hoverClose = hc; Invalidate(); }
            int ci = ChipAt(e.Location);
            if (ci != hoverChip) { hoverChip = ci; Invalidate(); }
            bool hu = urlRun != null && UrlRect().Contains(e.Location);
            if (hu != hoverUrl) { hoverUrl = hu; Invalidate(); }
            Cursor = (hc || ci >= 0 || hu) ? Cursors.Hand : Cursors.Default;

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
            if (closePressed && btnClose.Contains(e.Location)) Close();
            closePressed = false;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoverChip != -1) { hoverChip = -1; Invalidate(); }
            if (hoverUrl) { hoverUrl = false; Invalidate(); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Font f in new Font[] { fName, fVer, fTitle, fWarn, fNote, fItem, fSmall, fUrl, fTag })
                    if (f != null) f.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
