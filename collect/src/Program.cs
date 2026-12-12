using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    static class Program
    {
        static void Log(string msg)
        {
            try
            {
                File.AppendAllText(Path.Combine(Application.StartupPath, "error.log"),
                    DateTime.Now.ToString("HH:mm:ss ") + msg + "\r\n");
            }
            catch { }
        }

        static void SaveShot(Form f, string path)
        {
            f.Show();
            Application.DoEvents();
            System.Threading.Thread.Sleep(400);
            Application.DoEvents();
            using (Bitmap bmp = new Bitmap(f.Width, f.Height))
            {
                f.DrawToBitmap(bmp, new Rectangle(0, 0, f.Width, f.Height));
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, ImageFormat.Png);
                    File.WriteAllBytes(path, ms.ToArray());
                }
            }
            f.Close();
        }

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += delegate(object s, System.Threading.ThreadExceptionEventArgs e) { Log("THREAD: " + e.Exception); };
            AppDomain.CurrentDomain.UnhandledException += delegate(object s, UnhandledExceptionEventArgs e) { Log("DOMAIN: " + e.ExceptionObject); };
            try
            {
                MainForm f = new MainForm();
                if (args != null && Array.IndexOf(args, "--shot") >= 0) f.SaveWindowSizeOnClose = false;

                if (args != null)
                {
                    foreach (string a in args)
                        if (a == "--demo") f.LoadDemo();
                    foreach (string a in args)
                        if (a.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase))
                            L.Set(a.Substring(7).Trim().ToLowerInvariant());
                    foreach (string a in args)
                        if (a.StartsWith("--search=", StringComparison.OrdinalIgnoreCase))
                            f.SearchForTest(a.Substring(9));

                    string shot = null;
                    for (int i = 0; i < args.Length - 1; i++)
                        if (args[i] == "--shot") shot = args[i + 1];

                    string dialog = null;
                    for (int i = 0; i < args.Length - 1; i++)
                        if (args[i] == "--shot-dialog") dialog = args[i + 1];

                    if (shot != null && dialog != null)
                    {
                        using (Graphics gg = f.CreateGraphics())
                            if (gg.DpiX > 0) Ui.K = gg.DpiX / 96f;
                        if (dialog == "command")
                        {
                            string cat = Store.Data.Categories.Count > 0 ? Store.Data.Categories[0].Id : "";
                            using (CommandForm d = new CommandForm(null, cat))
                            {
                                if (Array.IndexOf(args, "--editor-en") >= 0)
                                {
                                    d.Show();
                                    Application.DoEvents();
                                    d.SetEnglishForTest(true);
                                }
                                SaveShot(d, shot);
                            }
                        }
                        else if (dialog == "data")
                        {
                            string cat = Store.Data.Categories.Count > 0 ? Store.Data.Categories[0].Id : "";
                            using (DataForm d = new DataForm(cat, Store.PathOf(cat))) SaveShot(d, shot);
                        }
                        else if (dialog == "about")
                        {
                            using (AboutForm d = new AboutForm()) SaveShot(d, shot);
                        }
                        else if (dialog == "net")
                        {
                            string tgt = "";
                            for (int i = 0; i < args.Length - 1; i++)
                                if (args[i] == "--net-target") tgt = args[i + 1];
                            using (NetCheckForm d = new NetCheckForm(tgt))
                            {
                                d.Show();
                                Application.DoEvents();
                                DateTime until = DateTime.Now.AddSeconds(9);
                                while (!d.Finished && DateTime.Now < until)
                                {
                                    Application.DoEvents();
                                    System.Threading.Thread.Sleep(80);
                                }
                                Application.DoEvents();
                                SaveShot(d, shot);
                            }
                        }
                        else if (dialog == "reference")
                        {
                            using (ReferenceForm d = new ReferenceForm())
                            {
                                if (Array.IndexOf(args, "--ref-ports") >= 0) d.ShowPortsForTest();
                                for (int i = 0; i < args.Length - 1; i++)
                                    if (args[i] == "--ref-search") d.SetSearchForTest(args[i + 1]);
                                SaveShot(d, shot);
                            }
                        }
                        else
                        {
                            using (CategoryForm d = new CategoryForm()) SaveShot(d, shot);
                        }
                        return;
                    }

                    if (shot != null)
                    {
                        bool toggle = Array.IndexOf(args, "--toggle-lang") >= 0;
                        bool openAdd = Array.IndexOf(args, "--open-add") >= 0;
                        bool exEnd = Array.IndexOf(args, "--exscroll-end") >= 0;
                        bool chip = Array.IndexOf(args, "--chip") >= 0;
                        if (toggle || openAdd || exEnd || chip)
                        {
                            f.Show();
                            Application.DoEvents();
                            if (toggle) f.ToggleLanguageForTest();
                            if (openAdd) f.OpenExampleAddForTest();
                            if (exEnd) f.ScrollExamplesForTest();
                            for (int i = 0; i < args.Length - 1; i++)
                            {
                                if (args[i] != "--chip") continue;
                                string[] parts = args[i + 1].Split(':');
                                int r, x;
                                if (parts.Length == 2 && int.TryParse(parts[0], out r) && int.TryParse(parts[1], out x))
                                {
                                    f.ClickChipForTest(r, x);
                                    Application.DoEvents();
                                }
                            }
                            Application.DoEvents();
                        }
                        for (int i = 0; i < args.Length - 1; i++)
                        {
                            if (args[i] != "--size") continue;
                            string[] wh = args[i + 1].ToLowerInvariant().Split('x');
                            int sw, sh;
                            if (wh.Length == 2 && int.TryParse(wh[0], out sw) && int.TryParse(wh[1], out sh))
                            {
                                f.Show();
                                Application.DoEvents();
                                f.ClientSize = new Size(sw, sh);
                                Application.DoEvents();
                            }
                        }
                        SaveShot(f, shot);
                        return;
                    }
                }

                Application.Run(f);
            }
            catch (Exception ex)
            {
                Log("FATAL: " + ex);
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "CMD BOX COLLECT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
