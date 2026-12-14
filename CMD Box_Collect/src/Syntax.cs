using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    // 命令类型识别 + 代码块高亮
    public static class Syntax
    {
        class Run
        {
            public string Text;
            public Color Color;
            public Run(string t, Color c) { Text = t; Color = c; }
        }

        static readonly Color Cyan = Color.FromArgb(118, 200, 230);
        static readonly Color Amber = Color.FromArgb(226, 190, 120);
        static readonly Color Purple = Color.FromArgb(205, 150, 220);
        static readonly Color Pink = Color.FromArgb(230, 150, 180);
        static readonly Color Comment = Color.FromArgb(120, 138, 126);

        static readonly HashSet<string> SqlKeywords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "select","from","where","insert","into","values","update","set","delete","create","alter","drop",
            "table","database","index","view","join","left","right","inner","outer","on","group","by","order",
            "having","limit","offset","and","or","not","null","is","as","distinct","count","sum","avg","min",
            "max","union","all","case","when","then","else","end","in","like","between","exists","primary","key",
            "foreign","references","default","unique","begin","commit","rollback","use","show","describe","explain"
        };

        static readonly string[] ShellCommands = new string[]
        {
            "ls","cd","pwd","grep","find","awk","sed","cat","echo","cp","mv","rm","mkdir","rmdir","chmod","chown",
            "tar","zip","unzip","curl","wget","ssh","scp","rsync","sudo","apt","apt-get","yum","dnf","pacman",
            "systemctl","service","ps","kill","killall","top","htop","df","du","mount","umount","ln","touch",
            "head","tail","less","more","sort","uniq","wc","cut","tr","xargs","tee","watch","journalctl","iptables",
            "ufw","firewall-cmd","ip","ss","netstat","lsof","env","export","source","alias","history","which",
            "whoami","id","uname","hostname","date","sleep","nohup","screen","tmux","vi","vim","nano","make",
            "gcc","g++","go","cargo","java","javac","mvn","gradle","docker","docker-compose","kubectl","git",
            "python","python3","pip","pip3","node","npm","npx","yarn","pnpm","bash","sh","zsh","powershell","pwsh"
        };

        // 这些正则原来每次都 new 一遍，命令一多就明显慢，改成静态的
        static readonly Regex ReHtml = new Regex(@"^<[a-zA-Z][^>]*>", RegexOptions.Compiled);
        static readonly Regex ReSql = new Regex(@"^(select|insert|update|delete|create|alter|drop|with|show|describe|explain)\b", RegexOptions.Compiled);
        static readonly Regex ReDocker = new Regex(@"^docker(-compose)?\b", RegexOptions.Compiled);
        static readonly Regex ReKube = new Regex(@"^(kubectl|helm|minikube)\b", RegexOptions.Compiled);
        static readonly Regex ReGit = new Regex(@"^git\b", RegexOptions.Compiled);
        static readonly Regex RePython = new Regex(@"^(python|python3|pip|pip3|conda)\b", RegexOptions.Compiled);
        static readonly Regex ReNode = new Regex(@"^(node|npm|npx|yarn|pnpm)\b", RegexOptions.Compiled);
        static readonly Regex RePsCmdlet = new Regex(@"^[A-Z][A-Za-z]+-[A-Z][A-Za-z]+", RegexOptions.Compiled);
        static readonly Regex ReCmd = new Regex(@"^(dir|copy|xcopy|del|erase|move|ren|md|mkdir|rd|rmdir|setx|cls|type|findstr|tasklist|taskkill|sc|reg|net|ipconfig|tracert|nslookup|where)\b", RegexOptions.Compiled);
        static readonly Regex ReCmdVar = new Regex(@"%[a-z_]+%", RegexOptions.Compiled);
        static readonly Regex ReNumber = new Regex(@"^-?\d+(\.\d+)?$", RegexOptions.Compiled);

        public static string Detect(string code)
        {
            string s = (code ?? "").Trim();
            if (s.Length == 0) return "Text";
            string lower = s.ToLowerInvariant();

            if (lower.StartsWith("<!doctype") || lower.StartsWith("<html") || ReHtml.IsMatch(s))
                return "HTML";
            if ((s.StartsWith("{") || s.StartsWith("[")) &&
                (s.Contains("\":") || s.Contains("\": ")))
                return "JSON";
            if (ReSql.IsMatch(lower)) return "SQL";
            if (ReDocker.IsMatch(lower)) return "Docker";
            if (ReKube.IsMatch(lower)) return "Kubernetes";
            if (ReGit.IsMatch(lower)) return "Git";
            if (RePython.IsMatch(lower)) return "Python";
            if (ReNode.IsMatch(lower)) return "Node.js";
            if (RePsCmdlet.IsMatch(s)) return "PowerShell";
            if (lower.StartsWith("powershell") || lower.StartsWith("pwsh") || lower.StartsWith("$"))
                return "PowerShell";
            if (ReCmd.IsMatch(lower) || (lower.Contains("%") && ReCmdVar.IsMatch(lower)))
                return "CMD";

            string first = lower.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)[0];
            first = first.TrimStart('.', '/');
            if (Array.IndexOf(ShellCommands, first) >= 0) return "Shell";
            if (lower.Contains("|") || lower.Contains("&&") || lower.Contains("||")) return "Shell";
            return "Command";
        }

        static List<Run> Tokenize(string code, string lang)
        {
            List<Run> runs = new List<Run>();
            int i = 0, n = code.Length;
            bool firstWord = true;
            while (i < n)
            {
                char c = code[i];
                if (char.IsWhiteSpace(c))
                {
                    int st = i;
                    while (i < n && char.IsWhiteSpace(code[i])) i++;
                    runs.Add(new Run(code.Substring(st, i - st), Ui.Text));
                    continue;
                }
                if ((lang == "Shell" || lang == "Python" || lang == "PowerShell" || lang == "Docker" || lang == "Git" || lang == "Kubernetes") && c == '#')
                {
                    runs.Add(new Run(code.Substring(i), Comment));
                    break;
                }
                if (lang == "SQL" && c == '-' && i + 1 < n && code[i + 1] == '-')
                {
                    runs.Add(new Run(code.Substring(i), Comment));
                    break;
                }
                if (lang == "HTML" && c == '<')
                {
                    int end = code.IndexOf('>', i);
                    if (end < 0) end = n - 1;
                    string tag = code.Substring(i, end - i + 1);
                    // 标签名高亮，引号里的属性值用琥珀色
                    if (tag.IndexOf('"') >= 0 || tag.IndexOf('\'') >= 0)
                    {
                        int q1 = tag.IndexOfAny(new char[] { '"', '\'' });
                        runs.Add(new Run(tag.Substring(0, q1), Ui.Accent));
                        int j = q1;
                        while (j < tag.Length)
                        {
                            char q = tag[j];
                            if (q == '"' || q == '\'')
                            {
                                int q2 = tag.IndexOf(q, j + 1);
                                if (q2 < 0) q2 = tag.Length - 1;
                                runs.Add(new Run(tag.Substring(j, q2 - j + 1), Amber));
                                j = q2 + 1;
                            }
                            else
                            {
                                int st = j;
                                while (j < tag.Length && tag[j] != '"' && tag[j] != '\'') j++;
                                runs.Add(new Run(tag.Substring(st, j - st), Ui.Accent));
                            }
                        }
                    }
                    else runs.Add(new Run(tag, Ui.Accent));
                    i = end + 1;
                    firstWord = false;
                    continue;
                }
                if (c == '"' || c == '\'')
                {
                    char q = c;
                    int st = i;
                    i++;
                    while (i < n && code[i] != q) i++;
                    if (i < n) i++;
                    runs.Add(new Run(code.Substring(st, i - st), Amber));
                    firstWord = false;
                    continue;
                }

                int start = i;
                while (i < n && !char.IsWhiteSpace(code[i])) i++;
                string word = code.Substring(start, i - start);
                string core = word.TrimEnd(',', ';', ')', ']');
                string tail = word.Substring(core.Length);
                Color col = Ui.Text;

                if (lang == "SQL" && SqlKeywords.Contains(core)) col = Ui.Accent;
                else if (core.StartsWith("-") && core.Length > 1) col = Cyan;
                else if (core.StartsWith("$") || (core.StartsWith("%") && core.EndsWith("%"))) col = Pink;
                else if (ReNumber.IsMatch(core)) col = Purple;
                else if (lang == "JSON" && word.StartsWith("\"")) col = Amber;
                else if (firstWord) { col = Ui.Accent; firstWord = false; }

                if (core.Length > 0) runs.Add(new Run(core, col));
                if (tail.Length > 0) runs.Add(new Run(tail, Ui.Text));
            }
            return runs;
        }

        static List<List<Run>> Wrap(Graphics g, List<Run> runs, Font font, int width)
        {
            List<List<Run>> lines = new List<List<Run>>();
            List<Run> line = new List<Run>();
            int x = 0;
            foreach (Run r in runs)
            {
                string text = r.Text;
                // 纯空白：放不下就不用换行
                if (text.Trim().Length == 0)
                {
                    int w = TextRenderer.MeasureText(g, text, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                    if (x + w <= width) { line.Add(r); x += w; }
                    continue;
                }
                string rest = text;
                while (rest.Length > 0)
                {
                    int w = TextRenderer.MeasureText(g, rest, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                    if (x + w <= width || line.Count == 0)
                    {
                        line.Add(new Run(rest, r.Color));
                        x += w;
                        rest = "";
                    }
                    else
                    {
                        // 逐字符塞满当前行
                        int cut = rest.Length;
                        while (cut > 1)
                        {
                            cut--;
                            int cw = TextRenderer.MeasureText(g, rest.Substring(0, cut), font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                            if (x + cw <= width) break;
                        }
                        if (cut <= 1)
                        {
                            lines.Add(line);
                            line = new List<Run>();
                            x = 0;
                            continue;
                        }
                        line.Add(new Run(rest.Substring(0, cut), r.Color));
                        rest = rest.Substring(cut);
                        lines.Add(line);
                        line = new List<Run>();
                        x = 0;
                    }
                }
            }
            if (line.Count > 0) lines.Add(line);
            if (lines.Count == 0) lines.Add(new List<Run>());
            return lines;
        }

        // 测量并绘制，返回占用高度
        public static int Draw(Graphics g, string code, Font font, int x, int y, int width, bool measureOnly)
        {
            string lang = Detect(code);
            List<Run> runs = Tokenize(code ?? "", lang);
            List<List<Run>> lines = Wrap(g, runs, font, width);
            int lineH = font.Height + Ui.S(2);
            if (!measureOnly)
            {
                int cy = y;
                foreach (List<Run> line in lines)
                {
                    int cx = x;
                    foreach (Run r in line)
                    {
                        int w = TextRenderer.MeasureText(g, r.Text, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                        if (r.Text.Trim().Length > 0)
                            TextRenderer.DrawText(g, r.Text, font, new Point(cx, cy), r.Color,
                                TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                        cx += w;
                    }
                    cy += lineH;
                }
            }
            return lines.Count * lineH;
        }

        public static int Measure(Graphics g, string code, Font font, int width)
        {
            return Draw(g, code, font, 0, 0, width, true);
        }
    }
}
