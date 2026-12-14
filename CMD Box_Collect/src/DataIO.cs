using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace CmdBoxCollect
{
    public class ExportCommand
    {
        public string CategoryPath { get; set; }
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

        public ExportCommand() { Examples = new List<ExampleItem>(); }
    }

    public class ExportBundle
    {
        public string App { get; set; }
        public int Version { get; set; }
        public string ExportedAt { get; set; }
        public List<ExportCommand> Commands { get; set; }
        public ExportBundle()
        {
            App = "CMD BOX COLLECT";
            Version = 1;
            Commands = new List<ExportCommand>();
        }
    }

    public class ImportItem : ExportCommand
    {
        public bool Keep = true;
    }

    public class ImportPreview
    {
        public string Format = "";
        public string FilePath = "";
        public List<ImportItem> Items = new List<ImportItem>();
        public int NewCount = 0;
        public List<string> DupNames = new List<string>();
        public int Total { get { return Items.Count; } }
    }

    public static class DataIO
    {
        public static ExportBundle BuildBundle(string scopeCatId)
        {
            ExportBundle b = new ExportBundle();
            b.ExportedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            HashSet<string> ids = string.IsNullOrEmpty(scopeCatId) ? null : Store.SubtreeIds(scopeCatId);
            foreach (CommandItem c in Store.Data.Commands)
            {
                if (ids != null && !ids.Contains(c.CatId ?? "")) continue;
                ExportCommand e = new ExportCommand();
                e.CategoryPath = Store.PathOf(c.CatId);
                e.Name = c.Name;
                e.NameEn = c.NameEn;
                e.Brief = c.Brief;
                e.BriefEn = c.BriefEn;
                e.Syntax = c.Syntax;
                e.Tags = c.Tags;
                e.Note = c.Note;
                e.NoteEn = c.NoteEn;
                e.Favorite = c.Favorite;
                foreach (ExampleItem x in c.Examples) e.Examples.Add(CloneExample(x));
                b.Commands.Add(e);
            }
            return b;
        }

        // 保留每条示例自己的收藏状态
        static ExampleItem CloneExample(ExampleItem x)
        {
            ExampleItem y = new ExampleItem(x.Cmd, x.Desc, x.DescEn);
            y.Favorite = x.Favorite;
            return y;
        }

        public static string ToJson(ExportBundle b)
        {
            return new JavaScriptSerializer().Serialize(b);
        }

        public static string ToCsv(ExportBundle b)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Category,Name,NameEn,Brief,BriefEn,Syntax,Examples,Tags,Note,NoteEn,Favorite");
            foreach (ExportCommand e in b.Commands)
                sb.AppendLine(string.Join(",", new string[] {
                    Csv(e.CategoryPath), Csv(e.Name), Csv(e.NameEn), Csv(e.Brief), Csv(e.BriefEn),
                    Csv(e.Syntax), Csv(EncodeExamples(e.Examples)), Csv(e.Tags), Csv(e.Note), Csv(e.NoteEn),
                    Csv(e.Favorite ? "1" : "0")
                }));
            return sb.ToString();
        }

        public static string ToTxt(ExportBundle b)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# CMD BOX COLLECT EXPORT\t" + b.ExportedAt);
            sb.AppendLine("# Category\tName\tNameEn\tBrief\tBriefEn\tSyntax\tExamples\tTags\tNote\tNoteEn\tFavorite");
            foreach (ExportCommand e in b.Commands)
                sb.AppendLine(string.Join("\t", new string[] {
                    Clean(e.CategoryPath), Clean(e.Name), Clean(e.NameEn), Clean(e.Brief), Clean(e.BriefEn),
                    Clean(e.Syntax), Clean(EncodeExamples(e.Examples)), Clean(e.Tags), Clean(e.Note), Clean(e.NoteEn),
                    e.Favorite ? "1" : "0"
                }));
            return sb.ToString();
        }

        // Markdown：可直接用 Obsidian / Typora / VS Code / GitHub 查看
        public static string ToMarkdown(ExportBundle b)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# " + AppInfo.ProductName + " · " + AppInfo.ChineseName);
            sb.AppendLine();
            sb.AppendLine("> " + L.T("data.mdExportedAt") + "：" + b.ExportedAt + "　·　" + L.T("data.mdCount") + "：" + b.Commands.Count);
            sb.AppendLine();

            string lastCat = null;
            foreach (ExportCommand e in b.Commands
                .OrderBy(x => string.IsNullOrEmpty(x.CategoryPath) ? "\uFFFF" : x.CategoryPath, StringComparer.CurrentCulture)
                .ThenBy(x => string.IsNullOrEmpty(x.Name) ? x.NameEn : x.Name, StringComparer.CurrentCulture))
            {
                string cat = string.IsNullOrEmpty(e.CategoryPath) ? L.T("status.uncat") : e.CategoryPath;
                if (cat != lastCat)
                {
                    sb.AppendLine("## " + cat);
                    sb.AppendLine();
                    lastCat = cat;
                }

                string name = string.IsNullOrEmpty(e.Name) ? e.NameEn : e.Name;
                sb.AppendLine("### " + name);
                sb.AppendLine();
                if (!string.IsNullOrEmpty(e.NameEn) && !string.Equals(e.NameEn, e.Name, StringComparison.Ordinal))
                {
                    sb.AppendLine("- **" + L.T("data.mdNameEn") + "**：" + e.NameEn);
                }
                string brief = string.IsNullOrEmpty(e.Brief) ? e.BriefEn : e.Brief;
                if (!string.IsNullOrEmpty(brief))
                    sb.AppendLine("- **" + L.T("data.mdBrief") + "**：" + MdLine(brief));
                if (!string.IsNullOrEmpty(e.Syntax))
                    sb.AppendLine("- **" + L.T("data.mdSyntax") + "**：`" + e.Syntax.Replace("`", "'") + "`");
                if (!string.IsNullOrEmpty(e.Tags))
                    sb.AppendLine("- **" + L.T("data.mdTags") + "**：" + MdLine(e.Tags));
                if (e.Favorite)
                    sb.AppendLine("- **" + L.T("data.mdFav") + "**：★");
                sb.AppendLine();

                if (e.Examples != null && e.Examples.Count > 0)
                {
                    sb.AppendLine("**" + L.T("data.mdExamples") + "**");
                    sb.AppendLine();
                    foreach (ExampleItem x in e.Examples)
                    {
                        string lang = Syntax.Detect(x.Cmd ?? "").ToLowerInvariant();
                        sb.AppendLine("```" + lang);
                        sb.AppendLine(x.Cmd ?? "");
                        sb.AppendLine("```");
                        string desc = x.DisplayDesc();
                        if (!string.IsNullOrEmpty(desc))
                        {
                            sb.AppendLine();
                            sb.AppendLine("> " + MdLine(desc));
                        }
                        sb.AppendLine();
                    }
                }

                string note = string.IsNullOrEmpty(e.Note) ? e.NoteEn : e.Note;
                if (!string.IsNullOrEmpty(note))
                {
                    sb.AppendLine("**" + L.T("data.mdNote") + "**");
                    sb.AppendLine();
                    foreach (string line in note.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n'))
                        sb.AppendLine("> " + line);
                    sb.AppendLine();
                }
            }

            // 机器可读区块：导入时优先解析它，保证无损往返
            sb.AppendLine("<!-- CMDBoxCollect-Data: " + Convert.ToBase64String(Encoding.UTF8.GetBytes(ToJson(b))) + " -->");
            return sb.ToString();
        }

        static string MdLine(string s)
        {
            return (s ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        static string Clean(string s)
        {
            return (s ?? "").Replace("\t", " ").Replace("\r", " ").Replace("\n", " ");
        }

        static string Csv(string s)
        {
            s = s ?? "";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        static string EncodeExamples(List<ExampleItem> list)
        {
            List<string> parts = new List<string>();
            foreach (ExampleItem e in list)
                parts.Add((e.Cmd ?? "") + " => " + (e.Desc ?? "") + " => " + (e.DescEn ?? ""));
            return string.Join(" ;;; ", parts.ToArray());
        }

        static List<ExampleItem> DecodeExamples(string s)
        {
            List<ExampleItem> list = new List<ExampleItem>();
            if (string.IsNullOrEmpty(s)) return list;
            foreach (string raw in s.Split(new string[] { " ;;; " }, StringSplitOptions.RemoveEmptyEntries))
            {
                string item = raw.Trim();
                if (item.Length == 0) continue;
                int i1 = item.IndexOf(" => ", StringComparison.Ordinal);
                int sep1 = 4;
                if (i1 < 0) { i1 = item.IndexOf("||", StringComparison.Ordinal); sep1 = 2; }
                if (i1 < 0) { list.Add(new ExampleItem(item, "")); continue; }
                string cmd = item.Substring(0, i1).Trim();
                string rest = item.Substring(i1 + sep1);
                int i2 = rest.IndexOf(" => ", StringComparison.Ordinal);
                int sep2 = 4;
                if (i2 < 0) { i2 = rest.IndexOf("||", StringComparison.Ordinal); sep2 = 2; }
                if (i2 < 0) list.Add(new ExampleItem(cmd, rest.Trim()));
                else list.Add(new ExampleItem(cmd, rest.Substring(0, i2).Trim(), rest.Substring(i2 + sep2).Trim()));
            }
            return list;
        }

        // 最早只支持 JSON，后来加了 CSV / TXT / Markdown，先按扩展名试，不行再挨个试
        public static ImportPreview ReadPreview(string path)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            string ext = Path.GetExtension(path).ToLowerInvariant();
            ImportPreview p = null;
            if (ext == ".json") p = ParseJson(text);
            else if (ext == ".csv") p = ParseCsv(text);
            else if (ext == ".txt") p = ParseTxt(text);
            else if (ext == ".md" || ext == ".markdown") p = ParseMarkdown(text);
            if (p == null) p = ParseJson(text);
            if (p == null) p = ParseCsv(text);
            if (p == null) p = ParseTxt(text);
            if (p == null) p = ParseMarkdown(text);
            if (p == null)
            {
                p = new ImportPreview();
                p.Format = "?";
                return p;
            }
            p.FilePath = path;
            ComputePreview(p);
            return p;
        }

        static ImportPreview ParseMarkdown(string text)
        {
            try
            {
                const string tag = "CMDBoxCollect-Data:";
                int at = text.IndexOf(tag, StringComparison.Ordinal);
                if (at < 0) return null;
                int start = at + tag.Length;
                int end = text.IndexOf("-->", start, StringComparison.Ordinal);
                if (end < 0) return null;
                string b64 = text.Substring(start, end - start).Trim();
                if (b64.Length == 0) return null;
                string json = Encoding.UTF8.GetString(Convert.FromBase64String(b64));
                ImportPreview p = ParseJson(json);
                if (p != null) p.Format = "Markdown";
                return p;
            }
            catch (Exception)
            {
                // Base64 或 JSON 坏了，当作不是这种格式
                return null;
            }
        }

        static ImportPreview ParseJson(string text)
        {
            try
            {
                ExportBundle b = new JavaScriptSerializer().Deserialize<ExportBundle>(text);
                if (b != null && b.Commands != null)
                {
                    ImportPreview p = new ImportPreview();
                    p.Format = "JSON";
                    foreach (ExportCommand e in b.Commands)
                        p.Items.Add(Clone(e));
                    return p;
                }
            }
            catch (Exception) { }

            try
            {
                AppData d = new JavaScriptSerializer().Deserialize<AppData>(text);
                if (d == null || d.Commands == null) return null;
                Dictionary<string, string> paths = new Dictionary<string, string>();
                if (d.Categories != null)
                {
                    foreach (Category c in d.Categories)
                    {
                        List<string> parts = new List<string>();
                        Category cur = c;
                        int guard = 0;
                        while (cur != null && guard++ < 32)
                        {
                            parts.Insert(0, string.IsNullOrEmpty(cur.Name) ? (cur.NameEn ?? "") : cur.Name);
                            cur = d.Categories.FirstOrDefault(x => x.Id == cur.ParentId);
                        }
                        paths[c.Id] = string.Join(" / ", parts.ToArray());
                    }
                }
                ImportPreview p = new ImportPreview();
                p.Format = "JSON";
                foreach (CommandItem c in d.Commands)
                {
                    ImportItem item = new ImportItem();
                    string path;
                    item.CategoryPath = paths.TryGetValue(c.CatId ?? "", out path) ? path : "";
                    item.Name = c.Name;
                    item.NameEn = c.NameEn;
                    item.Brief = c.Brief;
                    item.BriefEn = c.BriefEn;
                    item.Syntax = c.Syntax;
                    item.Tags = c.Tags;
                    item.Note = c.Note;
                    item.NoteEn = c.NoteEn;
                    item.Favorite = c.Favorite;
                    foreach (ExampleItem x in c.Examples) item.Examples.Add(CloneExample(x));
                    p.Items.Add(item);
                }
                return p;
            }
            catch (Exception) { return null; }
        }

        static ImportItem Clone(ExportCommand e)
        {
            ImportItem i = new ImportItem();
            i.CategoryPath = e.CategoryPath;
            i.Name = e.Name;
            i.NameEn = e.NameEn;
            i.Brief = e.Brief;
            i.BriefEn = e.BriefEn;
            i.Syntax = e.Syntax;
            i.Tags = e.Tags;
            i.Note = e.Note;
            i.NoteEn = e.NoteEn;
            i.Favorite = e.Favorite;
            if (e.Examples != null)
                foreach (ExampleItem x in e.Examples) i.Examples.Add(CloneExample(x));
            return i;
        }

        static ImportPreview ParseCsv(string text)
        {
            try
            {
                List<List<string>> rows = ParseCsvRows(text);
                if (rows.Count == 0) return null;
                int start = 0;
                if (rows[0].Count > 0 && rows[0][0].Trim().Equals("Category", StringComparison.OrdinalIgnoreCase)) start = 1;
                ImportPreview p = new ImportPreview();
                p.Format = "CSV";
                for (int i = start; i < rows.Count; i++)
                {
                    List<string> r = rows[i];
                    if (r.Count == 0) continue;
                    ImportItem item = FromColumns(r);
                    if (item != null) p.Items.Add(item);
                }
                return p.Items.Count > 0 ? p : null;
            }
            catch (Exception) { return null; }
        }

        static ImportPreview ParseTxt(string text)
        {
            try
            {
                ImportPreview p = new ImportPreview();
                p.Format = "TXT";
                string[] lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
                foreach (string raw in lines)
                {
                    string line = raw.TrimEnd();
                    if (line.Length == 0 || line.StartsWith("#")) continue;
                    if (line.IndexOf('\t') < 0) continue;
                    ImportItem item = FromColumns(new List<string>(line.Split('\t')));
                    if (item != null) p.Items.Add(item);
                }
                return p.Items.Count > 0 ? p : null;
            }
            catch (Exception) { return null; }
        }

        static ImportItem FromColumns(List<string> raw)
        {
            while (raw.Count < 11) raw.Add("");
            string cat = raw[0].Trim();
            string name = raw[1].Trim();
            string nameEn = raw[2].Trim();
            string brief = raw[3].Trim();
            string briefEn = raw[4].Trim();
            string syntax = raw[5].Trim();
            string examples = raw[6];
            string tags = raw[7].Trim();
            string note = raw[8].Trim();
            string noteEn = raw[9].Trim();
            string fav = raw[10].Trim();

            if (name.Length == 0 && nameEn.Length == 0) return null;

            ImportItem item = new ImportItem();
            item.CategoryPath = cat;
            item.Name = name;
            item.NameEn = nameEn;
            item.Brief = brief;
            item.BriefEn = briefEn;
            item.Syntax = syntax;
            item.Examples = DecodeExamples(examples);
            item.Tags = tags;
            item.Note = note;
            item.NoteEn = noteEn;
            item.Favorite = fav == "1" || fav.Equals("true", StringComparison.OrdinalIgnoreCase);
            return item;
        }

        static List<List<string>> ParseCsvRows(string text)
        {
            List<List<string>> rows = new List<List<string>>();
            List<string> row = new List<string>();
            StringBuilder field = new StringBuilder();
            bool inQuotes = false;
            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                if (inQuotes)
                {
                    if (ch == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                        else inQuotes = false;
                    }
                    else field.Append(ch);
                }
                else
                {
                    if (ch == '"') inQuotes = true;
                    else if (ch == ',') { row.Add(field.ToString()); field.Length = 0; }
                    else if (ch == '\n')
                    {
                        row.Add(field.ToString()); field.Length = 0;
                        rows.Add(row); row = new List<string>();
                    }
                    else if (ch == '\r') { }
                    else field.Append(ch);
                }
            }
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row);
            }
            return rows;
        }

        static void ComputePreview(ImportPreview p)
        {
            HashSet<string> names = new HashSet<string>();
            foreach (CommandItem c in Store.Data.Commands)
            {
                AddName(names, c.Name);
                AddName(names, c.NameEn);
            }
            p.NewCount = 0;
            p.DupNames.Clear();
            foreach (ImportItem item in p.Items)
            {
                string label = string.IsNullOrEmpty(item.Name) ? item.NameEn : item.Name;
                bool dup = (Names(item).Any(n => names.Contains(n)));
                item.Keep = !dup;
                if (dup)
                {
                    if (p.DupNames.Count < 20 && !string.IsNullOrEmpty(label)) p.DupNames.Add(label);
                }
                else
                {
                    p.NewCount++;
                    foreach (string n in Names(item)) names.Add(n);
                }
            }
        }

        static void AddName(HashSet<string> set, string name)
        {
            if (!string.IsNullOrEmpty(name)) set.Add(name.Trim().ToLowerInvariant());
        }

        static List<string> Names(ImportItem item)
        {
            List<string> res = new List<string>();
            if (!string.IsNullOrEmpty(item.Name)) res.Add(item.Name.Trim().ToLowerInvariant());
            if (!string.IsNullOrEmpty(item.NameEn)) res.Add(item.NameEn.Trim().ToLowerInvariant());
            return res;
        }

        public static int Merge(ImportPreview p)
        {
            int added = 0;
            foreach (ImportItem item in p.Items)
            {
                if (!item.Keep) continue;
                CommandItem c = new CommandItem();
                c.Name = item.Name ?? "";
                c.NameEn = item.NameEn ?? "";
                c.Brief = item.Brief ?? "";
                c.BriefEn = item.BriefEn ?? "";
                c.Syntax = item.Syntax ?? "";
                c.Tags = item.Tags ?? "";
                c.Note = item.Note ?? "";
                c.NoteEn = item.NoteEn ?? "";
                c.CatId = EnsureCategory(item.CategoryPath);
                c.Examples = item.Examples ?? new List<ExampleItem>();
                c.Favorite = item.Favorite;
                c.Updated = DateTime.Now.Ticks;
                Store.Data.Commands.Add(c);
                added++;
            }
            if (added > 0) Store.Save();
            return added;
        }

        static string EnsureCategory(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            string[] segs = path.Split(new string[] { " / " }, StringSplitOptions.RemoveEmptyEntries);
            string parent = "";
            foreach (string raw in segs)
            {
                string seg = raw.Trim();
                if (seg.Length == 0) continue;
                Category found = Store.Children(parent).FirstOrDefault(x =>
                    string.Equals(x.DisplayName(), seg, StringComparison.CurrentCultureIgnoreCase)
                    || string.Equals(x.Name, seg, StringComparison.CurrentCultureIgnoreCase)
                    || string.Equals(x.NameEn, seg, StringComparison.CurrentCultureIgnoreCase));
                if (found != null) { parent = found.Id; continue; }
                Category c = new Category();
                c.Name = seg;
                c.NameEn = L.Code == "en" ? seg : "";
                c.ParentId = parent;
                c.Sort = Store.Children(parent).Count;
                Store.Data.Categories.Add(c);
                parent = c.Id;
            }
            return parent;
        }
    }
}
