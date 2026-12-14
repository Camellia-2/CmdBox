using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    // 产品信息集中放这里，改版本号/作者只改这一处
    public static class AppInfo
    {
        public const string Version = "v1.0.0";
        public const string Author = "by Camellia";
        public const string ProductName = "CMD Box_Collect";
        public const string ChineseName = "命令盒子集";
    }

    public static class Ui
    {
        public static float K = 1f;
        public static int S(int v) { return (int)Math.Round(v * K); }
        public static int S(float v) { return (int)Math.Round(v * K); }

        public static readonly Color Bg = Color.FromArgb(12, 17, 15);
        public static readonly Color PanelBg = Color.FromArgb(18, 26, 22);
        public static readonly Color Card = Color.FromArgb(23, 34, 28);
        public static readonly Color Hover = Color.FromArgb(19, 29, 24);
        public static readonly Color Line = Color.FromArgb(33, 47, 39);
        public static readonly Color Text = Color.FromArgb(228, 240, 232);
        public static readonly Color Muted = Color.FromArgb(136, 155, 144);
        public static readonly Color Dim = Color.FromArgb(99, 117, 106);
        public static readonly Color Accent = Color.FromArgb(52, 211, 153);
        public static readonly Color Accent2 = Color.FromArgb(232, 184, 107);
        public static readonly Color Green = Color.FromArgb(110, 231, 183);
        public static readonly Color CodeBg = Color.FromArgb(8, 12, 10);
        public static readonly Color Danger = Color.FromArgb(240, 120, 120);
        public static readonly Color ListText = Color.FromArgb(110, 170, 135);

        public static Font F(string family, float size, FontStyle style)
        {
            try { return new Font(family, size, style); }
            catch (ArgumentException) { return new Font(FontFamily.GenericSansSerif, size, style); }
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

    public static class L
    {
        public static string Code = "zh";          // zh / en

        static readonly Dictionary<string, string> Zh = new Dictionary<string, string>
        {
            {"app.title", "CMD Box_Collect"},
            {"app.subtitle", "命令盒子集"},
            {"app.window", "CMD Box_Collect · 命令盒子集"},
            {"search.hint", "搜索命令名称、用途或关键词   ·   支持空格分词，如：端口 监听"},
            {"btn.newCmd", "＋ 新建命令"},
            {"btn.categories", "分类管理"},
            {"btn.lang", "EN"},
            {"chip.all", "全部"},
            {"list.empty.title", "还没有命令"},
            {"list.empty.sub", "点击右上角「新建命令」收录第一条命令\r\n也可以先在「分类管理」里搭好分类"},
            {"detail.empty", "在左侧选择一条命令查看详情\r\n或点击右上角「新建命令」开始收录"},
            {"section.brief", "用途"},
            {"section.syntax", "语法"},
            {"section.examples", "常用命令（复制即用）"},
            {"section.tags", "关键词"},
            {"section.note", "说明"},
            {"btn.copy", "复制"},
            {"btn.edit", "编辑"},
            {"btn.delete", "删除"},
            {"btn.fav", "收藏"},
            {"btn.faved", "已收藏"},
            {"toast.faved", "已加入我的收藏"},
            {"toast.unfaved", "已取消收藏"},
            {"cat.fav.delete", "「我的收藏」是系统分类，不能删除。"},
            {"toast.copied", "已复制到剪贴板"},
            {"status.text", "共 {0} 条    当前 {1} 条"},
            {"status.total", "共 {0} 条    当前 {1} 条"},
            {"status.select", "↑↓ 选择"},
            {"status.copy", "{0} 复制命令"},
            {"status.search", "{0} 搜索"},
            {"status.fav", "{0} 我的收藏"},
            {"status.clear", "Esc 清空"},
            {"status.about", "{0} 帮助"},
            {"dlg.newCmd", "新建命令"},
            {"dlg.editCmd", "编辑命令"},
            {"field.name", "命令名称"},
            {"field.category", "所属分类"},
            {"field.brief", "用途（一句话说明它是干什么的）"},
            {"field.syntax", "语法模板"},
            {"field.examples", "常用命令（每行一条）"},
            {"field.examplesHint", "格式：命令 => 说明。用「 => 」把命令和说明分开（两边留空格），例如：ls -al => 列出全部文件（含隐藏文件）。\r\n只写命令、不写说明也可以。"},
            {"section.examplesAdd", "＋ 添加"},
            {"examples.empty", "还没有常用命令，点右上角「添加」新增一条"},
            {"toast.exampleAdded", "已添加一条常用命令"},
            {"toast.exampleDeleted", "已删除这条常用命令"},
            {"toast.needCmd", "请先输入命令"},
            {"dlg.addExample", "添加常用命令"},
            {"field.exampleCmd", "命令"},
            {"field.exampleDesc", "说明（可选）"},
            {"field.exampleDescEn", "Description (English, optional)"},
            {"field.exampleCmdPh", "例如：ls -al"},
            {"field.exampleDescPh", "例如：列出全部文件（含隐藏文件）"},
            {"field.tags", "关键词（多个用逗号分隔）"},
            {"field.note", "详细说明"},
            {"field.namePh", "例如：查看端口占用"},
            {"field.briefPh", "例如：查看某个端口被哪个进程占用"},
            {"field.syntaxPh", "例如：ss -tulnp | grep <端口>"},
            {"field.examplesPh", "ss -tulnp || 列出所有监听端口\nlsof -i :8080 || 查看 8080 端口被谁占用"},
            {"btn.ok", "保存"},
            {"btn.add", "添加"},
            {"btn.cancel", "取消"},
            {"btn.manage", "管理分类…"},
            {"cat.title", "分类管理"},
            {"cat.newRoot", "新建一级分类"},
            {"cat.newChild", "新建子分类"},
            {"cat.rename", "重命名"},
            {"cat.delete", "删除"},
            {"cat.close", "关闭"},
            {"cat.prompt.new", "分类名称"},
            {"cat.prompt.rename", "新的分类名称"},
            {"cat.confirm.delete", "删除分类「{0}」？\r\n它下面的子分类会移到上一级，命令会变为未分类。"},
            {"cat.uncategorized", "未分类"},
            {"cat.empty", "还没有分类，点「新建一级分类」开始"},
            {"cmd.err.name", "请先填写命令名称。"},
            {"msg.confirm", "确定"},
            {"msg.deleteCmd", "删除命令「{0}」？"},
            {"badge.custom", "自定义"},
            {"badge.examples", "累计 {0} 条"},
            {"detail.empty.cat", "这个分类下还没有命令"},
            {"status.uncat", "未分类"},
            {"btn.data", "导入导出"},
            {"btn.reference", "对照表"},
            {"btn.keys", "快捷键"},
            {"hk.title", "快捷键设置"},
            {"hk.tip", "点一下右侧输入框，然后直接按下新的组合键即可（需带 Ctrl / Alt / Shift，或使用 F1–F12）。"},
            {"hk.about", "打开帮助窗口"},
            {"hk.search", "聚焦搜索框"},
            {"hk.fav", "跳到我的收藏"},
            {"hk.save", "保存"},
            {"hk.reset", "恢复默认"},
            {"hk.invalid", "快捷键无效：请使用带 Ctrl / Alt / Shift 的组合，或 F1–F12 功能键。"},
            {"hk.dup", "快捷键冲突：{0} 已被其它功能占用，请换一个。"},
            {"ref.title", "对照表"},
            {"ref.subtitle", "Linux 目录结构 与 常用端口速查"},
            {"ref.searchCue", "搜索目录或端口，如 boot、3389"},
            {"ref.dirs", "Linux 目录结构"},
            {"ref.ports", "常用端口"},
            {"ref.hint", "滚轮或拖动右侧滚动条查看全部"},
            {"net.title", "IP / 端口检测"},
            {"net.cue", "输入 IP[:端口]，回车测延迟与端口连通"},
            {"net.needInput", "请输入 IP 或域名"},
            {"net.target", "目标："},
            {"net.ports", "端口："},
            {"net.resolving", "正在解析域名…"},
            {"net.resolved", "解析结果："},
            {"net.resolveFail", "解析失败：{0}"},
            {"net.noAddress", "没有解析到地址"},
            {"net.pingStart", "Ping 4 次："},
            {"net.pingItem", "第 {0} 次：{1} ms"},
            {"net.pingItemFail", "第 {0} 次：{1}"},
            {"net.pingSum", "丢包 {0}/{1}，最小 {2} ms，平均 {3} ms，最大 {4} ms"},
            {"net.pingSumFail", "4 次 Ping 全部失败"},
            {"net.portDefault", "未指定端口，默认检测 80 / 443"},
            {"net.tcpStart", "TCP 端口连通性："},
            {"net.tcpItem", "端口 {0}：{1}（{2} ms）"},
            {"net.tcpOk", "连接成功"},
            {"net.tcpFail", "连接失败"},
            {"net.tcpTimeout", "连接超时"},
            {"net.localNote", "以上为本机网络探测结果（本地出口），与 ping.pe 的多节点结果不同。"},
            {"net.err", "检测失败：{0}"},
            {"net.checking", "正在检测…"},
            {"net.done", "检测完成"},
            {"net.doneFail", "检测结束（有失败项）"},
            {"net.copy", "复制结果"},
            {"net.copied", "已复制"},
            {"net.desc", "本窗口检测什么：从你当前这台电脑发起 —— 解析域名 → Ping 4 次（延迟、丢包）→ TCP 端口连通性，结果只代表本机出口。\r\n需要全球多节点结果时，点下方「ping.pe 多节点检测」：ping.pe 可查多节点 Ping（延迟/丢包/抖动）、TCP 端口可达性、MTR 路由追踪、BGP 路由、DNS 记录，结果在浏览器里实时展示。"},
            {"net.peCheck", "ping.pe 多节点检测"},
            {"net.peMtr", "MTR 路由追踪"},
            {"toast.moved", "已移动到新分类"},
            {"data.title", "导入 / 导出 / 备份"},
            {"data.export", "导出"},
            {"data.scope", "导出范围"},
            {"data.format", "文件格式"},
            {"data.scope.all", "全部命令"},
            {"data.scope.current", "当前分类"},
            {"data.doExport", "导出到文件…"},
            {"data.exportDone", "已导出 {1} 条命令：\r\n{0}"},
            {"data.import", "导入"},
            {"data.pickFile", "选择文件并预览…"},
            {"data.previewEmpty", "尚未选择导入文件"},
            {"data.confirmImport", "确认导入"},
            {"data.backup", "备份"},
            {"data.exportAll", "一键导出全部"},
            {"data.restore", "从备份恢复…"},
            {"data.openBackup", "打开备份文件夹"},
            {"data.backupNote", "每次保存前会自动把上一版数据备份到 backup 文件夹，最多保留最近 30 份。"},
            {"data.err", "无法读取该文件：{0}"},
            {"data.previewFormat", "格式："},
            {"data.previewFile", "文件："},
            {"data.importSummary", "共 {0} 条，将新增 {1} 条，重名跳过 {2} 条"},
            {"data.dupes", "重名：{0}"},
            {"data.categoryNote", "分类路径不存在时会自动按路径创建（可跨级）。"},
            {"data.importDone", "导入完成"},
            {"data.importDoneCount", "已导入 {0} 条命令。"},
            {"data.noBackup", "备份文件夹还是空的，先编辑或保存一次数据就会生成备份。"},
            {"data.restoreConfirm", "备份含 {0} 条命令、{1} 个分类。\r\n恢复会覆盖当前数据（当前数据会先自动备份），继续？"},
            {"data.restoreDone", "已从备份恢复。"},
            {"data.mdExportedAt", "导出时间"},
            {"data.mdCount", "命令数"},
            {"data.mdNameEn", "英文名"},
            {"data.mdBrief", "用途"},
            {"data.mdSyntax", "语法"},
            {"data.mdTags", "关键词"},
            {"data.mdFav", "收藏"},
            {"data.mdExamples", "常用命令"},
            {"data.mdNote", "说明"}
        };

        static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            {"app.title", "CMD Box_Collect"},
            {"app.subtitle", ""},
            {"app.window", "CMD Box_Collect"},
            {"search.hint", "Search name, purpose or tags   ·   Space separates keywords, e.g. port listen"},
            {"btn.newCmd", "+ New Command"},
            {"btn.categories", "Categories"},
            {"btn.lang", "中文"},
            {"chip.all", "All"},
            {"list.empty.title", "No commands yet"},
            {"list.empty.sub", "Click \"New Command\" at the top right to add your first one\r\nor build your category tree first in \"Categories\""},
            {"detail.empty", "Select a command on the left to see details\r\nor click \"New Command\" to start collecting"},
            {"section.brief", "Purpose"},
            {"section.syntax", "Syntax"},
            {"section.examples", "Examples (click to copy)"},
            {"section.tags", "Keywords"},
            {"section.note", "Notes"},
            {"btn.copy", "Copy"},
            {"btn.edit", "Edit"},
            {"btn.delete", "Delete"},
            {"btn.fav", "Favorite"},
            {"btn.faved", "Favorited"},
            {"toast.faved", "Added to favorites"},
            {"toast.unfaved", "Removed from favorites"},
            {"cat.fav.delete", "\"Favorites\" is a system category and cannot be deleted."},
            {"toast.copied", "Copied to clipboard"},
            {"status.text", "{0} total    {1} shown"},
            {"status.total", "{0} total    {1} shown"},
            {"status.select", "↑↓ select"},
            {"status.copy", "{0} copy"},
            {"status.search", "{0} search"},
            {"status.fav", "{0} favorites"},
            {"status.clear", "Esc clear"},
            {"status.about", "{0} help"},
            {"dlg.newCmd", "New Command"},
            {"dlg.editCmd", "Edit Command"},
            {"field.name", "Command name"},
            {"field.category", "Category"},
            {"field.brief", "Purpose (one sentence)"},
            {"field.syntax", "Syntax template"},
            {"field.examples", "Examples (one per line)"},
            {"field.examplesHint", "Format: command => note. Separate them with \" => \" (with spaces), e.g. ls -al => list all files including hidden ones.\r\nThe note is optional."},
            {"section.examplesAdd", "+ Add"},
            {"examples.empty", "No examples yet. Click \"Add\" at the top right to create one"},
            {"toast.exampleAdded", "Example added"},
            {"toast.exampleDeleted", "Example deleted"},
            {"toast.needCmd", "Enter a command first"},
            {"dlg.addExample", "Add example"},
            {"field.exampleCmd", "Command"},
            {"field.exampleDesc", "Note (optional)"},
            {"field.exampleDescEn", "Description (English, optional)"},
            {"field.exampleCmdPh", "e.g. ls -al"},
            {"field.exampleDescPh", "e.g. list all files including hidden ones"},
            {"field.tags", "Keywords (comma separated)"},
            {"field.note", "Notes"},
            {"field.namePh", "e.g. Check port usage"},
            {"field.briefPh", "e.g. Find which process is using a port"},
            {"field.syntaxPh", "e.g. ss -tulnp | grep <port>"},
            {"field.examplesPh", "ss -tulnp || list all listening ports\nlsof -i :8080 || who is using port 8080"},
            {"btn.ok", "Save"},
            {"btn.add", "Add"},
            {"btn.cancel", "Cancel"},
            {"btn.manage", "Manage categories…"},
            {"cat.title", "Categories"},
            {"cat.newRoot", "New top-level"},
            {"cat.newChild", "New subcategory"},
            {"cat.rename", "Rename"},
            {"cat.delete", "Delete"},
            {"cat.close", "Close"},
            {"cat.prompt.new", "Category name"},
            {"cat.prompt.rename", "New category name"},
            {"cat.confirm.delete", "Delete category \"{0}\"?\r\nIts subcategories move up one level, its commands become uncategorized."},
            {"cat.uncategorized", "Uncategorized"},
            {"cat.empty", "No categories yet. Click \"New top-level\" to begin"},
            {"cmd.err.name", "Please enter a command name."},
            {"msg.confirm", "Confirm"},
            {"msg.deleteCmd", "Delete command \"{0}\"?"},
            {"badge.custom", "Custom"},
            {"badge.examples", "{0} total"},
            {"detail.empty.cat", "No commands in this category yet"},
            {"status.uncat", "Uncategorized"},
            {"btn.data", "Import/Export"},
            {"btn.reference", "Cheat sheet"},
            {"btn.keys", "Keys"},
            {"hk.title", "Shortcut settings"},
            {"hk.tip", "Click a box on the right, then press the new combination (include Ctrl / Alt / Shift, or use F1–F12)."},
            {"hk.about", "Open Help"},
            {"hk.search", "Focus search"},
            {"hk.fav", "Go to Favorites"},
            {"hk.save", "Save"},
            {"hk.reset", "Defaults"},
            {"hk.invalid", "Invalid shortcut: use a Ctrl / Alt / Shift combination, or F1–F12."},
            {"hk.dup", "Shortcut conflict: {0} is already used by another action."},
            {"ref.title", "Cheat sheet"},
            {"ref.subtitle", "Linux directory structure and common ports"},
            {"ref.searchCue", "Search folder or port, e.g. boot, 3389"},
            {"ref.dirs", "Linux directories"},
            {"ref.ports", "Common ports"},
            {"ref.hint", "Scroll or drag the bar to see everything"},
            {"net.title", "IP / Port check"},
            {"net.cue", "IP[:port] + Enter → ping & port test"},
            {"net.needInput", "Please enter an IP or domain"},
            {"net.target", "Target:"},
            {"net.ports", "Ports:"},
            {"net.resolving", "Resolving domain…"},
            {"net.resolved", "Resolved:"},
            {"net.resolveFail", "Resolve failed: {0}"},
            {"net.noAddress", "no address found"},
            {"net.pingStart", "Ping x4:"},
            {"net.pingItem", "Try {0}: {1} ms"},
            {"net.pingItemFail", "Try {0}: {1}"},
            {"net.pingSum", "Loss {0}/{1}, min {2} ms, avg {3} ms, max {4} ms"},
            {"net.pingSumFail", "All 4 pings failed"},
            {"net.portDefault", "No port given, checking 80 / 443"},
            {"net.tcpStart", "TCP connectivity:"},
            {"net.tcpItem", "Port {0}: {1} ({2} ms)"},
            {"net.tcpOk", "connected"},
            {"net.tcpFail", "failed"},
            {"net.tcpTimeout", "timed out"},
            {"net.localNote", "Results are from this machine only, unlike ping.pe multi-node checks."},
            {"net.err", "Check failed: {0}"},
            {"net.checking", "Checking…"},
            {"net.done", "Check finished"},
            {"net.doneFail", "Check finished with failures"},
            {"net.copy", "Copy result"},
            {"net.copied", "Copied"},
            {"net.desc", "What this window does: tests from this PC only — resolve DNS → 4 pings (latency/loss) → TCP port reachability.\r\nFor worldwide results click \"ping.pe multi-node\": ping.pe offers multi-node ping (latency/loss/jitter), TCP port checks, MTR, BGP and DNS lookups, shown live in your browser."},
            {"net.peCheck", "ping.pe multi-node"},
            {"net.peMtr", "MTR trace"},
            {"toast.moved", "Moved to the new category"},
            {"data.title", "Import / Export / Backup"},
            {"data.export", "Export"},
            {"data.scope", "Scope"},
            {"data.format", "Format"},
            {"data.scope.all", "All commands"},
            {"data.scope.current", "Current category"},
            {"data.doExport", "Export to file…"},
            {"data.exportDone", "Exported {1} commands:\r\n{0}"},
            {"data.import", "Import"},
            {"data.pickFile", "Choose file & preview…"},
            {"data.previewEmpty", "No import file selected"},
            {"data.confirmImport", "Confirm import"},
            {"data.backup", "Backup"},
            {"data.exportAll", "Export everything"},
            {"data.restore", "Restore from backup…"},
            {"data.openBackup", "Open backup folder"},
            {"data.backupNote", "Before each save the previous data file is copied into the backup folder, keeping the latest 30 copies."},
            {"data.err", "Cannot read this file: {0}"},
            {"data.previewFormat", "Format: "},
            {"data.previewFile", "File: "},
            {"data.importSummary", "{0} total, {1} new, {2} duplicates skipped"},
            {"data.dupes", "Duplicates: {0}"},
            {"data.categoryNote", "Missing category paths will be created automatically (multi-level supported)."},
            {"data.importDone", "Import finished"},
            {"data.importDoneCount", "Imported {0} commands."},
            {"data.noBackup", "The backup folder is empty. Edit or save once to create a backup."},
            {"data.restoreConfirm", "Backup contains {0} commands and {1} categories.\r\nRestoring overwrites current data (a backup of current data is created first). Continue?"},
            {"data.restoreDone", "Restored from backup."},
            {"data.mdExportedAt", "Exported"},
            {"data.mdCount", "Commands"},
            {"data.mdNameEn", "English name"},
            {"data.mdBrief", "Purpose"},
            {"data.mdSyntax", "Syntax"},
            {"data.mdTags", "Keywords"},
            {"data.mdFav", "Favorite"},
            {"data.mdExamples", "Examples"},
            {"data.mdNote", "Notes"}
        };

        public static string T(string key)
        {
            Dictionary<string, string> d = Code == "en" ? En : Zh;
            string v;
            return d.TryGetValue(key, out v) ? v : key;
        }

        // 指定语言取词条（编辑窗口内部切语言用，不影响全局界面语言）
        public static string TIn(string code, string key)
        {
            Dictionary<string, string> d = code == "en" ? En : Zh;
            string v;
            return d.TryGetValue(key, out v) ? v : key;
        }

        public static string T(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        public static void Set(string code)
        {
            if (code != "zh" && code != "en") code = "zh";
            Code = code;
        }

        public static void Toggle()
        {
            Set(Code == "zh" ? "en" : "zh");
        }
    }
}
