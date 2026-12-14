using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    public class ExampleItem
    {
        public string Cmd { get; set; }
        public string Desc { get; set; }
        public string DescEn { get; set; }
        // 早期只能收藏整条命令，后来加了示例级收藏，旧数据缺这个字段也能读
        public bool Favorite { get; set; }
        public ExampleItem() { Cmd = ""; Desc = ""; DescEn = ""; }
        public ExampleItem(string cmd, string desc)
        {
            Cmd = cmd ?? "";
            Desc = desc ?? "";
            DescEn = "";
        }
        public ExampleItem(string cmd, string desc, string descEn)
        {
            Cmd = cmd ?? "";
            Desc = desc ?? "";
            DescEn = descEn ?? "";
        }

        public string DisplayDesc()
        {
            if (L.Code == "en") return string.IsNullOrEmpty(DescEn) ? (Desc ?? "") : DescEn;
            return string.IsNullOrEmpty(Desc) ? (DescEn ?? "") : Desc;
        }
    }

    public class CommandItem
    {
        public string Id { get; set; }
        public string CatId { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public string Brief { get; set; }
        public string BriefEn { get; set; }
        public string Syntax { get; set; }
        public List<ExampleItem> Examples { get; set; }
        public string Tags { get; set; }
        public string Note { get; set; }
        public string NoteEn { get; set; }
        public bool Favorite { get; set; }
        public long Updated { get; set; }

        public CommandItem()
        {
            Id = Guid.NewGuid().ToString("N");
            CatId = "";
            Name = "";
            NameEn = "";
            Brief = "";
            BriefEn = "";
            Syntax = "";
            Examples = new List<ExampleItem>();
            Tags = "";
            Note = "";
            NoteEn = "";
            Favorite = false;
            Updated = DateTime.Now.Ticks;
        }

        // 界面语言优先，缺失时回退另一种语言
        static string Pick(string zh, string en)
        {
            if (L.Code == "en") return string.IsNullOrEmpty(en) ? (zh ?? "") : en;
            return string.IsNullOrEmpty(zh) ? (en ?? "") : zh;
        }

        public string DisplayName() { return Pick(Name, NameEn); }
        public string DisplayBrief() { return Pick(Brief, BriefEn); }
        public string DisplayNote() { return Pick(Note, NoteEn); }
    }

    public class Category
    {
        public string Id { get; set; }
        public string ParentId { get; set; }
        public string Name { get; set; }
        public string NameEn { get; set; }
        public int Sort { get; set; }
        public bool IsFavorites { get; set; }

        public Category()
        {
            Id = Guid.NewGuid().ToString("N");
            ParentId = "";
            Name = "";
            NameEn = "";
            IsFavorites = false;
        }

        public string DisplayName()
        {
            if (L.Code == "en" && !string.IsNullOrEmpty(NameEn)) return NameEn;
            return Name;
        }
    }

    public class AppData
    {
        public int Version { get; set; }
        public string Lang { get; set; }
        public List<Category> Categories { get; set; }
        public List<CommandItem> Commands { get; set; }
        // 上次退出时的窗口尺寸（客户区），0 表示还没记录
        public int WinW { get; set; }
        public int WinH { get; set; }
        // 自定义快捷键（字符串形式，如 "F1"、"Ctrl+F"）
        public string KeyAbout { get; set; }
        public string KeySearch { get; set; }
        public string KeyFav { get; set; }

        public AppData()
        {
            Version = 1;
            Lang = "zh";
            Categories = new List<Category>();
            Commands = new List<CommandItem>();
        }
    }

    public static class Store
    {
        public static AppData Data = new AppData();
        public static string FilePath = "";

        public const string DataFileName = "CMD Box_Collect.data.json";
        // 历史版本用过的文件名，升级时自动迁移
        static readonly string[] OldDataFileNames = new string[]
        {
            "CMD Box Collect.data.json",
            "CMDBoxCollect.data.json"
        };

        // 数据固定放在当前 Windows 用户的 %APPDATA%\CMD Box_Collect\，
        // 不读取 exe 旁边的任何数据文件：exe 剪切到任何位置/任何盘都用同一份数据
        public static string ResolvePath()
        {
            string p = Path.Combine(AppDataDir(), DataFileName);
            try
            {
                Directory.CreateDirectory(AppDataDir());
                MigrateOldData(p);
                FileStream probe = new FileStream(p, FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite);
                probe.Close();
                return p;
            }
            catch (Exception)
            {
                // 用户目录不可写的极端情况：退回 exe 目录，保证程序还能用
                return Path.Combine(Application.StartupPath, DataFileName);
            }
        }

        public static string AppDataDir()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CMD Box_Collect");
        }

        // 只从旧版本的用户目录迁移数据（exe 旁边的文件一律不读）
        static void MigrateOldData(string newPath)
        {
            try
            {
                if (File.Exists(newPath) && new FileInfo(newPath).Length > 0) return;
                string appDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                foreach (string oldName in OldDataFileNames)
                {
                    string[] candidates = new string[]
                    {
                        Path.Combine(Path.Combine(appDir, "CMD Box Collect"), oldName),
                        Path.Combine(Path.Combine(appDir, "CMDBoxCollect"), oldName)
                    };
                    foreach (string src in candidates)
                    {
                        if (!File.Exists(src)) continue;
                        if (new FileInfo(src).Length == 0) continue;
                        File.Copy(src, newPath, true);
                        return;
                    }
                }
            }
            catch (IOException) { /* 迁移失败就算了，按新数据启动 */ }
            catch (UnauthorizedAccessException) { }
        }

        public static void Load()
        {
            FilePath = ResolvePath();
            bool fresh = !File.Exists(FilePath) || new FileInfo(FilePath).Length == 0;
            if (!fresh)
            {
                try
                {
                    string json = File.ReadAllText(FilePath, Encoding.UTF8);
                    AppData d = new JavaScriptSerializer().Deserialize<AppData>(json);
                    if (d != null)
                    {
                        Data = d;
                        if (Data.Categories == null) Data.Categories = new List<Category>();
                        if (Data.Commands == null) Data.Commands = new List<CommandItem>();
                        foreach (CommandItem c in Data.Commands)
                        {
                            if (c.Examples == null) c.Examples = new List<ExampleItem>();
                            if (c.Id == null) c.Id = Guid.NewGuid().ToString("N");
                        }
                    }
                }
                catch (Exception)
                {
                    try { File.Copy(FilePath, FilePath + ".bad", true); } catch (IOException) { }
                    Data = new AppData();
                    fresh = true;
                }
            }
            if (fresh)
            {
                Data = new AppData();
                Seed();
                Save();
            }
            else
            {
                EnsureFavoritesCategory();
            }
            if (Data.Lang == "en" || Data.Lang == "zh") L.Code = Data.Lang;
            else if (string.IsNullOrEmpty(Data.Lang)) Data.Lang = L.Code;
            if (string.IsNullOrEmpty(Data.KeyAbout)) Data.KeyAbout = Hotkey.DefAbout;
            if (string.IsNullOrEmpty(Data.KeySearch)) Data.KeySearch = Hotkey.DefSearch;
            if (string.IsNullOrEmpty(Data.KeyFav)) Data.KeyFav = Hotkey.DefFav;
        }

        // 旧数据升级：确保存在“我的收藏”这个系统分类
        static void EnsureFavoritesCategory()
        {
            if (Data.Categories.Any(c => c.IsFavorites)) return;
            Category f = Data.Categories.FirstOrDefault(c =>
                c.Name == "我的收藏" || c.NameEn == "Favorites");
            if (f != null)
            {
                f.IsFavorites = true;
                Save();
                return;
            }
            Category fc = NewCat("我的收藏", "Favorites", "");
            fc.IsFavorites = true;
            Save();
        }

        // 首次启动只给一套空分类骨架，命令库为空
        static void Seed()
        {
            Category common = NewCat("常用", "Common", "");
            Category sys = NewCat("系统", "System", common.Id);
            NewCat("文件与目录", "Files & Directories", sys.Id);
            NewCat("进程与服务", "Processes & Services", sys.Id);
            Category net = NewCat("网络", "Network", common.Id);
            NewCat("配置与诊断", "Config & Diagnostics", net.Id);
            Category fav = NewCat("我的收藏", "Favorites", "");
            fav.IsFavorites = true;
        }

        static Category NewCat(string name, string nameEn, string parent)
        {
            Category c = new Category();
            c.Name = name;
            c.NameEn = nameEn;
            c.ParentId = parent;
            c.Sort = Data.Categories.Count;
            Data.Categories.Add(c);
            return c;
        }

        public static void Save()
        {
            try
            {
                Data.Lang = L.Code;
                BackupBeforeWrite();
                JavaScriptSerializer js = new JavaScriptSerializer();
                string json = js.Serialize(Data);
                File.WriteAllText(FilePath, json, new UTF8Encoding(false));
                PruneBackups();
            }
            catch (Exception)
            {
                // TODO: 这里一直静默失败，用户得等下次启动才发现没存上，应该弹个提示
            }
        }

        public static string BackupDir
        {
            get
            {
                string dir = Path.GetDirectoryName(FilePath);
                if (string.IsNullOrEmpty(dir)) dir = Application.StartupPath;
                return Path.Combine(dir, "backup");
            }
        }

        const int KeepBackups = 30;

        static void BackupBeforeWrite()
        {
            try
            {
                if (string.IsNullOrEmpty(FilePath) || !File.Exists(FilePath)) return;
                if (new FileInfo(FilePath).Length == 0) return;
                Directory.CreateDirectory(BackupDir);
                string name = "CMD Box_Collect-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".json";
                File.Copy(FilePath, Path.Combine(BackupDir, name), true);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        // 新旧两种备份命名都算（升级前生成的旧备份仍然可见、可恢复）
        static string[] AllBackupFiles()
        {
            List<string> all = new List<string>();
            try
            {
                if (!Directory.Exists(BackupDir)) return all.ToArray();
                all.AddRange(Directory.GetFiles(BackupDir, "CMD Box_Collect-*.json"));
                all.AddRange(Directory.GetFiles(BackupDir, "CMD Box Collect-*.json"));
                all.AddRange(Directory.GetFiles(BackupDir, "CMDBoxCollect-*.json"));
                all.Sort(StringComparer.Ordinal);
            }
            catch (IOException) { }
            return all.ToArray();
        }

        static void PruneBackups()
        {
            try
            {
                string[] files = AllBackupFiles();
                if (files.Length <= KeepBackups) return;
                for (int i = 0; i < files.Length - KeepBackups; i++)
                {
                    try { File.Delete(files[i]); }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
            catch (Exception) { }
        }

        public static List<string> ListBackups()
        {
            List<string> res = new List<string>();
            string[] files = AllBackupFiles();
            for (int i = files.Length - 1; i >= 0; i--) res.Add(files[i]);
            return res;
        }

        public static bool RestoreFromBackup(string path, out string error)
        {
            error = "";
            try
            {
                string json = File.ReadAllText(path, Encoding.UTF8);
                AppData d = new JavaScriptSerializer().Deserialize<AppData>(json);
                if (d == null || d.Commands == null) { error = "empty"; return false; }
                if (d.Categories == null) d.Categories = new List<Category>();
                Data = d;
                Save();
                return true;
            }
            catch (Exception ex) { error = ex.Message; return false; }
        }

        public static bool IsDescendant(string maybeChildId, string maybeAncestorId)
        {
            Category c = Cat(maybeChildId);
            int guard = 0;
            while (c != null && guard++ < 64)
            {
                if ((c.ParentId ?? "") == maybeAncestorId) return true;
                c = Cat(c.ParentId);
            }
            return false;
        }

        public static bool MoveCategory(string id, string newParentId, int insertIndex)
        {
            Category c = Cat(id);
            if (c == null) return false;
            if (id == newParentId) return false;
            if (IsDescendant(newParentId, id)) return false;   // 不能塞进自己的子树
            string oldParent = c.ParentId ?? "";
            int oldIndex = Children(oldParent).FindIndex(x => x.Id == id);
            c.ParentId = newParentId ?? "";
            List<Category> siblings = Children(c.ParentId);
            siblings.RemoveAll(x => x.Id == id);
            if (oldParent == (newParentId ?? "") && oldIndex >= 0 && oldIndex < insertIndex) insertIndex--;
            if (insertIndex < 0 || insertIndex > siblings.Count) insertIndex = siblings.Count;
            siblings.Insert(insertIndex, c);
            for (int i = 0; i < siblings.Count; i++) siblings[i].Sort = i;
            Save();
            return true;
        }

        public static void MoveCommand(string commandId, string catId)
        {
            CommandItem c = Data.Commands.FirstOrDefault(x => x.Id == commandId);
            if (c == null) return;
            Category target = Cat(catId);
            if (target != null && target.IsFavorites)
            {
                if (!c.Favorite)
                {
                    c.Favorite = true;
                    c.Updated = DateTime.Now.Ticks;
                    Save();
                }
                return;
            }
            if ((c.CatId ?? "") == (catId ?? "")) return;
            c.CatId = catId ?? "";
            c.Updated = DateTime.Now.Ticks;
            Save();
        }

        public static Category Cat(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return Data.Categories.FirstOrDefault(c => c.Id == id);
        }

        public static List<Category> Children(string parentId)
        {
            string pid = parentId ?? "";
            return Data.Categories
                .Where(c => (c.ParentId ?? "") == pid)
                .OrderBy(c => c.Sort).ThenBy(c => c.DisplayName(), StringComparer.CurrentCulture)
                .ToList();
        }

        public static string PathOf(string catId)
        {
            if (string.IsNullOrEmpty(catId)) return "";
            List<string> parts = new List<string>();
            Category c = Cat(catId);
            int guard = 0;
            while (c != null && guard++ < 32)
            {
                parts.Insert(0, c.DisplayName());
                c = Cat(c.ParentId);
            }
            return string.Join(" / ", parts.ToArray());
        }

        public static HashSet<string> SubtreeIds(string catId)
        {
            HashSet<string> ids = new HashSet<string>();
            if (string.IsNullOrEmpty(catId)) return ids;
            Category root = Cat(catId);
            if (root == null) return ids;
            Queue<Category> q = new Queue<Category>();
            q.Enqueue(root);
            while (q.Count > 0)
            {
                Category c = q.Dequeue();
                if (ids.Contains(c.Id)) continue;
                ids.Add(c.Id);
                foreach (Category ch in Children(c.Id)) q.Enqueue(ch);
            }
            return ids;
        }

        public static int CountIn(string catId)
        {
            if (string.IsNullOrEmpty(catId)) return Data.Commands.Count;
            Category fc = Cat(catId);
            if (fc != null && fc.IsFavorites) return Data.Commands.Count(HasAnyFavorite);
            HashSet<string> ids = SubtreeIds(catId);
            return Data.Commands.Count(x => ids.Contains(x.CatId ?? ""));
        }

        public static Category FavoritesCategory()
        {
            return Data.Categories.FirstOrDefault(c => c.IsFavorites);
        }

        public static bool ToggleFavorite(CommandItem c)
        {
            if (c == null) return false;
            c.Favorite = !c.Favorite;
            c.Updated = DateTime.Now.Ticks;
            Save();
            return c.Favorite;
        }

        // 命令本身被收藏，或其中任意一条常用命令被收藏，都算进了「我的收藏」
        public static bool HasAnyFavorite(CommandItem c)
        {
            if (c == null) return false;
            if (c.Favorite) return true;
            if (c.Examples == null) return false;
            foreach (ExampleItem e in c.Examples) if (e.Favorite) return true;
            return false;
        }

        public static bool ToggleExampleFavorite(CommandItem c, int index)
        {
            if (c == null || c.Examples == null) return false;
            if (index < 0 || index >= c.Examples.Count) return false;
            ExampleItem e = c.Examples[index];
            e.Favorite = !e.Favorite;
            c.Updated = DateTime.Now.Ticks;
            Save();
            return e.Favorite;
        }

        // 从根到该分类的 Id 列表，用于定位分类条
        public static List<string> IdPath(string catId)
        {
            List<string> parts = new List<string>();
            Category c = Cat(catId);
            int guard = 0;
            while (c != null && guard++ < 32)
            {
                parts.Insert(0, c.Id);
                c = Cat(c.ParentId);
            }
            return parts;
        }

        public static void AddCategory(string parentId, string name)
        {
            Category c = new Category();
            c.Name = name.Trim();
            c.NameEn = "";
            c.ParentId = parentId ?? "";
            c.Sort = Data.Categories.Count;
            Data.Categories.Add(c);
            Save();
        }

        public static void RenameCategory(string id, string name)
        {
            Category c = Cat(id);
            if (c == null) return;
            c.Name = name.Trim();
            c.NameEn = "";
            Save();
        }

        public static void DeleteCategory(string id)
        {
            Category c = Cat(id);
            if (c == null || c.IsFavorites) return;
            string parent = c.ParentId ?? "";
            foreach (Category ch in Data.Categories.Where(x => (x.ParentId ?? "") == id).ToList())
                ch.ParentId = parent;
            foreach (CommandItem cmd in Data.Commands.Where(x => (x.CatId ?? "") == id))
                cmd.CatId = parent;
            Data.Categories.Remove(c);
            Save();
        }

        public static void RemoveCommand(CommandItem cmd)
        {
            Data.Commands.Remove(cmd);
            Save();
        }

        public static string Blob(CommandItem c)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(c.Name).Append(' ');
            sb.Append(c.NameEn).Append(' ');
            sb.Append(c.Brief).Append(' ');
            sb.Append(c.BriefEn).Append(' ');
            sb.Append(c.Syntax).Append(' ');
            sb.Append(c.Tags).Append(' ');
            sb.Append(c.Note).Append(' ');
            sb.Append(c.NoteEn).Append(' ');
            sb.Append(PathOf(c.CatId)).Append(' ');
            foreach (ExampleItem e in c.Examples) sb.Append(e.Cmd).Append(' ').Append(e.Desc).Append(' ');
            return sb.ToString().ToLowerInvariant();
        }
    }

    public static class Hotkey
    {
        public const string DefAbout = "F1";
        public const string DefSearch = "Ctrl+F";
        public const string DefFav = "Ctrl+G";

        public static string About { get { return Norm(Store.Data.KeyAbout, DefAbout); } }
        public static string Search { get { return Norm(Store.Data.KeySearch, DefSearch); } }
        public static string Fav { get { return Norm(Store.Data.KeyFav, DefFav); } }

        static string Norm(string s, string def) { return string.IsNullOrEmpty(s) ? def : s; }

        public static bool Match(KeyEventArgs e, string spec)
        {
            Keys key; bool ctrl, alt, shift;
            if (!Parse(spec, out key, out ctrl, out alt, out shift)) return false;
            return e.KeyCode == key && e.Control == ctrl && e.Alt == alt && e.Shift == shift;
        }

        public static bool Parse(string spec, out Keys key, out bool ctrl, out bool alt, out bool shift)
        {
            key = Keys.None; ctrl = alt = shift = false;
            if (string.IsNullOrEmpty(spec)) return false;
            foreach (string raw in spec.Split('+'))
            {
                string t = raw.Trim();
                if (t.Length == 0) continue;
                string tl = t.ToLowerInvariant();
                if (tl == "ctrl" || tl == "control") ctrl = true;
                else if (tl == "alt") alt = true;
                else if (tl == "shift") shift = true;
                else
                {
                    Keys k;
                    if (t.Length == 1 && char.IsLetter(t[0])) k = (Keys)(int)char.ToUpperInvariant(t[0]);
                    else if (t.Length == 1 && char.IsDigit(t[0])) k = (Keys)(int)t[0];
                    else if (!Enum.TryParse(t, true, out k)) return false;
                    key = k;
                }
            }
            return key != Keys.None;
        }

        // 把按键事件转成 "Ctrl+F" 这样的字符串；只按下修饰键时返回空
        public static string FromEvent(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.Menu) return "";
            StringBuilder sb = new StringBuilder();
            if (e.Control) sb.Append("Ctrl+");
            if (e.Alt) sb.Append("Alt+");
            if (e.Shift) sb.Append("Shift+");
            sb.Append(e.KeyCode.ToString());
            return sb.ToString();
        }

        // 规范化，用于判断两个快捷键是否相同（忽略大小写/顺序）
        public static string Canon(string spec)
        {
            Keys key; bool ctrl, alt, shift;
            if (!Parse(spec, out key, out ctrl, out alt, out shift))
                return (spec ?? "").Trim().ToUpperInvariant();
            return (ctrl ? "CTRL+" : "") + (alt ? "ALT+" : "") + (shift ? "SHIFT+" : "") + key.ToString().ToUpperInvariant();
        }

        public static bool Same(string a, string b) { return Canon(a) == Canon(b); }

        // 有效快捷键：必须带修饰键，或者是 F1-F24
        public static bool Valid(string spec)
        {
            Keys key; bool ctrl, alt, shift;
            if (!Parse(spec, out key, out ctrl, out alt, out shift)) return false;
            if (ctrl || alt || shift) return true;
            return key >= Keys.F1 && key <= Keys.F24;
        }
    }
}
