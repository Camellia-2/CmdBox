using System;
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
                // 日志放到数据目录，程序目录保持只有 exe
                string dir = string.IsNullOrEmpty(Store.FilePath) ? Store.AppDataDir() : Path.GetDirectoryName(Store.FilePath);
                if (string.IsNullOrEmpty(dir)) dir = Application.StartupPath;
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "error.log"),
                    DateTime.Now.ToString("HH:mm:ss ") + msg + "\r\n");
            }
            catch (IOException)
            {
                // 写不了日志也没办法，不能让它影响主流程
            }
            catch (UnauthorizedAccessException) { }
        }

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => Log("THREAD: " + e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Log("DOMAIN: " + e.ExceptionObject);
            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                Log("FATAL: " + ex);
                if (IsRuntimeMissing(ex))
                {
                    // 系统里的 .NET Framework 太旧（缺少 4.7+ 成员），给出友好提示而不是报错堆栈
                    const string url = "https://dotnet.microsoft.com/download/dotnet-framework/net48";
                    DialogResult r = MessageBox.Show(
                        "CMD Box_Collect 需要 .NET Framework 4.8 才能运行。\r\n请安装后重新打开本软件。\r\n\r\n" +
                        "CMD Box_Collect requires .NET Framework 4.8.\r\n\r\n下载地址 / Download:\r\n" + url +
                        "\r\n\r\n现在打开下载页面吗？/ Open the download page now?",
                        "CMD BOX COLLECT", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (r == DialogResult.Yes)
                    {
                        try { System.Diagnostics.Process.Start(url); }
                        catch (Exception) { }
                    }
                    return;
                }
                MessageBox.Show(ex.Message + "\r\n\r\n" + ex.StackTrace, "CMD BOX COLLECT", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // .NET Framework 版本过低时，常见的是找不到某个成员 / 类型 / 程序集
        static bool IsRuntimeMissing(Exception ex)
        {
            if (ex is MissingMethodException || ex is MissingMemberException ||
                ex is TypeLoadException || ex is FileNotFoundException || ex is FileLoadException) return true;
            if (ex is System.Reflection.TargetInvocationException && ex.InnerException != null) return IsRuntimeMissing(ex.InnerException);
            string s = ex.GetType().FullName + " " + ex.Message;
            return s.IndexOf("System.Windows.Forms", StringComparison.Ordinal) >= 0
                && (s.IndexOf("not found", StringComparison.OrdinalIgnoreCase) >= 0
                    || s.IndexOf("找不到", StringComparison.Ordinal) >= 0
                    || s.IndexOf("Missing", StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
