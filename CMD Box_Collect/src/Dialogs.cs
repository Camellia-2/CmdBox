using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    public static class Dlg
    {
        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        static extern int SetWindowTheme(IntPtr hwnd, string appName, string idList);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public static void SetCue(TextBox t, string text)
        {
            try
            {
                if (t.IsHandleCreated) SendMessage(t.Handle, 0x1501, (IntPtr)1, text);
                else t.HandleCreated += (s, e) => { SendMessage(t.Handle, 0x1501, (IntPtr)1, text); };
            }
            catch (EntryPointNotFoundException) { }
        }

        public static void DarkTitle(Form f)
        {
            try
            {
                int v = 1;
                DwmSetWindowAttribute(f.Handle, 20, ref v, 4);
            }
            catch (DllNotFoundException) { }
        }

        public static void DarkControl(Control c)
        {
            try { SetWindowTheme(c.Handle, "DarkMode_Explorer", null); }
            catch (DllNotFoundException) { }
        }

        public static Label Caption(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.ForeColor = Ui.Muted;
            l.BackColor = Color.Transparent;
            l.Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
            l.Location = new Point(x, y);
            return l;
        }

        public static TextBox Box(bool mono, bool multi, int h)
        {
            TextBox t = new TextBox();
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Ui.CodeBg;
            t.ForeColor = Ui.Text;
            t.Font = mono ? Ui.F("Consolas", 9.5f, FontStyle.Regular) : Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            t.Multiline = multi;
            t.AcceptsReturn = multi;
            t.ScrollBars = ScrollBars.None;
            t.WordWrap = multi;
            t.Height = h;
            return t;
        }

        public static FlatBtn Button(string text, int x, int y, int w, int h, bool primary, EventHandler onClick)
        {
            FlatBtn b = new FlatBtn();
            b.Text = text;
            b.Primary = primary;
            b.Location = new Point(x, y);
            b.Size = new Size(w, h);
            b.Click += onClick;
            return b;
        }

        public static bool Confirm(IWin32Window owner, string message)
        {
            using (ConfirmForm f = new ConfirmForm(message))
                return f.ShowDialog(owner) == DialogResult.OK;
        }

        public static string Prompt(IWin32Window owner, string title, string caption, string initial)
        {
            using (InputForm f = new InputForm(title, caption, initial))
            {
                if (f.ShowDialog(owner) == DialogResult.OK) return f.Value;
                return null;
            }
        }
    }

    public class InputForm : Form
    {
        TextBox box;
        public string Value = "";

        public InputForm(string title, string caption, string initial)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
            ClientSize = new Size(Ui.S(420), Ui.S(168));

            Controls.Add(Dlg.Caption(caption, Ui.S(24), Ui.S(24)));
            box = Dlg.Box(false, false, Ui.S(30));
            box.SetBounds(Ui.S(24), Ui.S(52), Ui.S(372), Ui.S(30));
            box.Text = initial ?? "";
            Controls.Add(box);

            Controls.Add(Dlg.Button(L.T("btn.cancel"), Ui.S(220), Ui.S(108), Ui.S(80), Ui.S(32), false, (s, e) => { DialogResult = DialogResult.Cancel; }));
            FlatBtn ok = Dlg.Button(L.T("btn.ok"), Ui.S(316), Ui.S(108), Ui.S(80), Ui.S(32), true, (s, e) =>
            {
                Value = box.Text.Trim();
                if (Value.Length == 0) { box.Focus(); return; }
                DialogResult = DialogResult.OK;
            });
            Controls.Add(ok);
            AcceptButton = null;
            Shown += (s, e) => { Dlg.DarkTitle(this); box.Focus(); box.SelectAll(); };
            box.KeyDown += (object s, KeyEventArgs e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Value = box.Text.Trim();
                    if (Value.Length > 0) { DialogResult = DialogResult.OK; e.SuppressKeyPress = true; }
                }
            };
        }
    }

    public class ConfirmForm : Form
    {
        public ConfirmForm(string message)
        {
            Text = L.T("app.subtitle");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
            ClientSize = new Size(Ui.S(440), Ui.S(190));

            Label l = new Label();
            l.Text = message;
            l.ForeColor = Ui.Text;
            l.BackColor = Color.Transparent;
            l.Font = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            l.SetBounds(Ui.S(24), Ui.S(24), Ui.S(392), Ui.S(90));
            Controls.Add(l);

            Controls.Add(Dlg.Button(L.T("btn.cancel"), Ui.S(240), Ui.S(130), Ui.S(80), Ui.S(32), false, (s, e) => { DialogResult = DialogResult.Cancel; }));
            Controls.Add(Dlg.Button(L.T("msg.confirm"), Ui.S(336), Ui.S(130), Ui.S(80), Ui.S(32), true, (s, e) => { DialogResult = DialogResult.OK; }));
            Shown += (s, e) => { Dlg.DarkTitle(this); };
        }
    }

    public class CategoryForm : Form
    {
        TreeView tree;

        public CategoryForm()
        {
            Text = L.T("cat.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
            ClientSize = new Size(Ui.S(560), Ui.S(560));

            tree = new TreeView();
            tree.SetBounds(Ui.S(20), Ui.S(20), Ui.S(350), Ui.S(500));
            tree.BackColor = Ui.CodeBg;
            tree.ForeColor = Ui.Text;
            tree.BorderStyle = BorderStyle.FixedSingle;
            tree.HideSelection = false;
            tree.FullRowSelect = true;
            tree.ShowLines = true;
            tree.ShowPlusMinus = true;
            tree.ItemHeight = Ui.S(26);
            tree.Indent = Ui.S(20);
            tree.Font = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            tree.DrawMode = TreeViewDrawMode.OwnerDrawText;
            tree.DrawNode += (object s, DrawTreeNodeEventArgs e) =>
            {
                bool sel = (e.State & TreeNodeStates.Selected) != 0;
                Rectangle r = Rectangle.Inflate(e.Bounds, Ui.S(3), 0);
                if (sel)
                {
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(18, 85, 63)))
                        e.Graphics.FillRectangle(b, r);
                }
                Color c = sel ? Color.FromArgb(210, 255, 232) : Ui.Text;
                TextRenderer.DrawText(e.Graphics, e.Node.Text, tree.Font, e.Bounds, c,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            };
            tree.HandleCreated += (s, e) => { Dlg.DarkControl(tree); };
            tree.AllowDrop = true;
            tree.ItemDrag += (object s, ItemDragEventArgs e) =>
            {
                TreeNode n = e.Item as TreeNode;
                if (n != null && n.Tag != null) tree.DoDragDrop(n.Tag.ToString(), DragDropEffects.Move);
            };
            tree.DragEnter += (object s, DragEventArgs e) => { ApplyTreeDrag(e); };
            tree.DragOver += (object s, DragEventArgs e) => { ApplyTreeDrag(e); };
            tree.DragDrop += (object s, DragEventArgs e) =>
            {
                string id = e.Data != null ? e.Data.GetData(typeof(string)) as string : null;
                if (string.IsNullOrEmpty(id)) return;
                DropInfo d = ComputeDrop(tree.PointToClient(new Point(e.X, e.Y)), id);
                if (!d.Valid) return;
                if (Store.MoveCategory(id, d.ParentId, d.Index)) Reload(id);
            };
            Controls.Add(tree);

            int bx = Ui.S(392), bw = Ui.S(148);
            Controls.Add(Dlg.Button(L.T("cat.newRoot"), bx, Ui.S(20), bw, Ui.S(34), true, (s, e) => { NewCategory(""); }));
            Controls.Add(Dlg.Button(L.T("cat.newChild"), bx, Ui.S(64), bw, Ui.S(34), false, (s, e) =>
            {
                string pid = SelectedId();
                if (pid == null) { NewCategory(""); return; }
                NewCategory(pid);
            }));
            Controls.Add(Dlg.Button(L.T("cat.rename"), bx, Ui.S(108), bw, Ui.S(34), false, (s, e) => { RenameCategory(); }));
            Controls.Add(Dlg.Button(L.T("cat.delete"), bx, Ui.S(152), bw, Ui.S(34), false, (s, e) => { DeleteCategory(); }));
            Controls.Add(Dlg.Button(L.T("cat.close"), bx, Ui.S(486), bw, Ui.S(34), false, (s, e) => { Close(); }));

            Reload(null);
            Shown += (s, e) => { Dlg.DarkTitle(this); };
        }

        class DropInfo
        {
            public bool Valid;
            public string ParentId = "";
            public int Index = -1;
            public TreeNode Node;
        }

        DropInfo ComputeDrop(Point pt, string draggedId)
        {
            DropInfo d = new DropInfo();
            if (pt.X < 0 || pt.Y < 0 || pt.X > tree.ClientSize.Width || pt.Y > tree.ClientSize.Height) return d;
            TreeNode node = tree.GetNodeAt(pt);
            if (node == null)
            {
                d.Valid = true;
                d.ParentId = "";
                d.Index = tree.Nodes.Count;
                return d;
            }
            string targetId = node.Tag as string;
            if (string.IsNullOrEmpty(targetId)) return d;
            if (targetId == draggedId) return d;
            if (Store.IsDescendant(targetId, draggedId)) return d;   // 不能拖进自己的子树

            Rectangle row = node.Bounds;
            row.Width = Math.Max(row.Width, tree.ClientSize.Width - row.X);
            double rel = row.Height > 0 ? (pt.Y - row.Top) / (double)row.Height : 0.5;
            d.Node = node;
            if (rel > 0.28 && rel < 0.72)
            {
                d.Valid = true;
                d.ParentId = targetId;
                d.Index = -1;
                return d;
            }
            string parent = node.Parent != null ? (node.Parent.Tag as string) : "";
            List<Category> siblings = Store.Children(parent);
            int idx = siblings.FindIndex(x => x.Id == targetId);
            if (idx < 0) idx = 0;
            if (rel >= 0.72) idx++;
            d.Valid = true;
            d.ParentId = parent;
            d.Index = idx;
            return d;
        }

        void ApplyTreeDrag(DragEventArgs e)
        {
            string id = e.Data != null ? e.Data.GetData(typeof(string)) as string : null;
            if (string.IsNullOrEmpty(id)) { e.Effect = DragDropEffects.None; return; }
            DropInfo d = ComputeDrop(tree.PointToClient(new Point(e.X, e.Y)), id);
            e.Effect = d.Valid ? DragDropEffects.Move : DragDropEffects.None;
            if (d.Valid && d.Node != null && tree.SelectedNode != d.Node) tree.SelectedNode = d.Node;
        }

        string SelectedId()
        {
            return tree.SelectedNode != null ? (string)tree.SelectedNode.Tag : null;
        }

        void Reload(string selectId)
        {
            tree.BeginUpdate();
            tree.Nodes.Clear();
            AddNodes(tree.Nodes, "");
            tree.ExpandAll();
            tree.EndUpdate();
            if (selectId != null) SelectNode(tree.Nodes, selectId);
            else if (tree.Nodes.Count > 0) tree.SelectedNode = tree.Nodes[0];
        }

        void AddNodes(TreeNodeCollection nodes, string parentId)
        {
            foreach (Category c in Store.Children(parentId))
            {
                TreeNode n = new TreeNode(c.DisplayName());
                n.Tag = c.Id;
                nodes.Add(n);
                AddNodes(n.Nodes, c.Id);
            }
        }

        bool SelectNode(TreeNodeCollection nodes, string id)
        {
            foreach (TreeNode n in nodes)
            {
                if ((string)n.Tag == id) { tree.SelectedNode = n; n.Expand(); return true; }
                if (SelectNode(n.Nodes, id)) { n.Expand(); return true; }
            }
            return false;
        }

        void NewCategory(string parentId)
        {
            string name = Dlg.Prompt(this, L.T("cat.title"), L.T("cat.prompt.new"), "");
            if (string.IsNullOrEmpty(name)) return;
            Store.AddCategory(parentId, name);
            string id = Store.Data.Categories.Last().Id;
            Reload(id);
        }

        void RenameCategory()
        {
            string id = SelectedId();
            if (id == null) return;
            Category c = Store.Cat(id);
            if (c == null) return;
            string name = Dlg.Prompt(this, L.T("cat.title"), L.T("cat.prompt.rename"), c.Name);
            if (string.IsNullOrEmpty(name)) return;
            Store.RenameCategory(id, name);
            Reload(id);
        }

        void DeleteCategory()
        {
            string id = SelectedId();
            if (id == null) return;
            Category c = Store.Cat(id);
            if (c == null) return;
            if (c.IsFavorites)
            {
                MessageBox.Show(this, L.T("cat.fav.delete"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!Dlg.Confirm(this, L.T("cat.confirm.delete", c.DisplayName()))) return;
            Store.DeleteCategory(id);
            Reload(null);
        }
    }

    public class CommandForm : Form
    {
        class Choice
        {
            public string Id;
            public string Text;
            public override string ToString() { return Text; }
        }

        TextBox name, brief, syntax, examples, tags, note;
        Label nameLabel, briefLabel, noteLabel, categoryLabel, syntaxLabel, examplesLabel, examplesHint, tagsLabel;
        ComboBox cat;
        FlatBtn btnZh, btnEn, manageBtn, okBtn, cancelBtn;
        Panel body;
        CommandItem item;
        bool isNew;
        public bool Saved = false;

        bool english = false;
        string zhName = "", zhBrief = "", zhNote = "";
        string enName = "", enBrief = "", enNote = "";
        List<ExampleItem> exItems = new List<ExampleItem>();

        public CommandForm(CommandItem existing, string defaultCatId)
        {
            isNew = existing == null;
            english = L.Code == "en";
            item = existing ?? new CommandItem();
            if (isNew) item.CatId = defaultCatId ?? "";

            zhName = item.Name ?? "";
            zhBrief = item.Brief ?? "";
            zhNote = item.Note ?? "";
            enName = item.NameEn ?? "";
            enBrief = item.BriefEn ?? "";
            enNote = item.NoteEn ?? "";
            if (item.Examples != null)
                foreach (ExampleItem x in item.Examples)
                    exItems.Add(new ExampleItem(x.Cmd, x.Desc, x.DescEn));

            Text = isNew ? T("dlg.newCmd") : T("dlg.editCmd");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);

            int W = Ui.S(660);
            int wantH = Ui.S(792);
            int maxH = Screen.PrimaryScreen.WorkingArea.Height - Ui.S(60);
            int H = Math.Min(wantH, maxH);
            if (H < Ui.S(560)) H = Ui.S(560);
            ClientSize = new Size(W, H);

            int pad = Ui.S(24);
            int cw = Ui.S(612);

            body = new Panel();
            body.BackColor = Ui.PanelBg;
            body.SetBounds(0, 0, W, H - Ui.S(56));
            body.AutoScroll = true;
            body.HandleCreated += (s, e) => { Dlg.DarkControl(body); };
            Controls.Add(body);

            int y = Ui.S(18);

            nameLabel = Dlg.Caption(T("field.name"), pad, y);
            body.Controls.Add(nameLabel);

            btnZh = Dlg.Button("中文", W - pad - Ui.S(166), y - Ui.S(4), Ui.S(68), Ui.S(28), true, (s, e) => { SwitchLang(false); });
            btnEn = Dlg.Button("English", W - pad - Ui.S(90), y - Ui.S(4), Ui.S(90), Ui.S(28), false, (s, e) => { SwitchLang(true); });
            body.Controls.Add(btnZh);
            body.Controls.Add(btnEn);

            y += Ui.S(24);
            name = Dlg.Box(false, false, Ui.S(32));
            name.SetBounds(pad, y, cw, Ui.S(32));
            body.Controls.Add(name);
            y += Ui.S(48);

            categoryLabel = Dlg.Caption(T("field.category"), pad, y);
            body.Controls.Add(categoryLabel);
            y += Ui.S(24);
            cat = new ComboBox();
            cat.DropDownStyle = ComboBoxStyle.DropDownList;
            cat.FlatStyle = FlatStyle.Flat;
            cat.DrawMode = DrawMode.OwnerDrawFixed;
            cat.BackColor = Ui.CodeBg;
            cat.ForeColor = Ui.Text;
            cat.Font = Ui.F("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            cat.ItemHeight = Ui.S(22);
            cat.SetBounds(pad, y, Ui.S(452), Ui.S(30));
            cat.DrawItem += (object s, DrawItemEventArgs e) =>
            {
                bool isEdit = (e.State & DrawItemState.ComboBoxEdit) != 0;
                bool sel = !isEdit && e.Index >= 0 && (e.State & DrawItemState.Selected) != 0;
                using (SolidBrush b = new SolidBrush(sel ? Color.FromArgb(18, 85, 63) : Ui.CodeBg))
                    e.Graphics.FillRectangle(b, e.Bounds);
                string txt = e.Index >= 0 && e.Index < cat.Items.Count ? cat.Items[e.Index].ToString() : "";
                Rectangle r = new Rectangle(e.Bounds.X + Ui.S(4), e.Bounds.Y, e.Bounds.Width - Ui.S(8), e.Bounds.Height);
                TextRenderer.DrawText(e.Graphics, txt, cat.Font, r, Ui.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            };
            body.Controls.Add(cat);
            manageBtn = Dlg.Button(T("btn.manage"), pad + Ui.S(470), y, Ui.S(142), Ui.S(30), false, (s, e) =>
            {
                string old = L.Code;
                L.Code = english ? "en" : "zh";
                try { using (CategoryForm f = new CategoryForm()) f.ShowDialog(this); }
                finally { L.Code = old; }
                LoadCategories();
            });
            body.Controls.Add(manageBtn);
            y += Ui.S(46);

            briefLabel = Dlg.Caption(T("field.brief"), pad, y);
            body.Controls.Add(briefLabel);
            y += Ui.S(24);
            brief = Dlg.Box(false, true, Ui.S(56));
            brief.SetBounds(pad, y, cw, Ui.S(56));
            body.Controls.Add(brief);
            y += Ui.S(72);

            syntaxLabel = Dlg.Caption(T("field.syntax"), pad, y);
            body.Controls.Add(syntaxLabel);
            y += Ui.S(24);
            syntax = Dlg.Box(true, true, Ui.S(48));
            syntax.SetBounds(pad, y, cw, Ui.S(48));
            syntax.Text = item.Syntax ?? "";
            body.Controls.Add(syntax);
            y += Ui.S(66);

            examplesLabel = Dlg.Caption(T("field.examples"), pad, y);
            body.Controls.Add(examplesLabel);
            y += Ui.S(24);
            examples = Dlg.Box(true, true, Ui.S(150));
            examples.SetBounds(pad, y, cw, Ui.S(150));
            examples.ScrollBars = ScrollBars.Vertical;
            examples.HandleCreated += (s, e) => { Dlg.DarkControl(examples); };
            body.Controls.Add(examples);
            y += Ui.S(158);

            examplesHint = Dlg.Caption(T("field.examplesHint"), pad, y);
            examplesHint.AutoSize = false;
            examplesHint.SetBounds(pad, y, cw, Ui.S(44));
            examplesHint.ForeColor = Ui.Dim;
            examplesHint.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            body.Controls.Add(examplesHint);
            y += Ui.S(50);

            tagsLabel = Dlg.Caption(T("field.tags"), pad, y);
            body.Controls.Add(tagsLabel);
            y += Ui.S(24);
            tags = Dlg.Box(false, false, Ui.S(32));
            tags.SetBounds(pad, y, cw, Ui.S(32));
            tags.Text = item.Tags ?? "";
            body.Controls.Add(tags);
            y += Ui.S(50);

            noteLabel = Dlg.Caption(T("field.note"), pad, y);
            body.Controls.Add(noteLabel);
            y += Ui.S(24);
            note = Dlg.Box(false, true, Ui.S(96));
            note.SetBounds(pad, y, cw, Ui.S(96));
            body.Controls.Add(note);

            int by = H - Ui.S(50);
            cancelBtn = Dlg.Button(T("btn.cancel"), Ui.S(432), by, Ui.S(86), Ui.S(34), false, (s, e) => { DialogResult = DialogResult.Cancel; });
            okBtn = Dlg.Button(T("btn.ok"), Ui.S(528), by, Ui.S(108), Ui.S(34), true, (s, e) => { SaveAndClose(); });
            Controls.Add(cancelBtn);
            Controls.Add(okBtn);

            LoadLangFields();
            LoadExamplesText();
            UpdateTexts();
            LoadCategories();

            Shown += (s, e) =>
            {
                Dlg.DarkTitle(this);
                name.Focus();
                name.SelectAll();
            };
        }

        void SwitchLang(bool toEnglish)
        {
            if (english == toEnglish) return;
            CommitLangFields();
            CommitExampleDescriptions();
            english = toEnglish;
            LoadLangFields();
            LoadExamplesText();
            UpdateTexts();
            LoadCategories();
        }

        string T(string key)
        {
            return L.TIn(english ? "en" : "zh", key);
        }

        string CatName(Category c)
        {
            if (c == null) return "";
            if (english && !string.IsNullOrEmpty(c.NameEn)) return c.NameEn;
            return string.IsNullOrEmpty(c.Name) ? c.NameEn : c.Name;
        }

        void LoadExamplesText()
        {
            List<string> lines = new List<string>();
            foreach (ExampleItem e in exItems)
            {
                string desc = english ? e.DescEn : e.Desc;
                lines.Add(string.IsNullOrEmpty(desc) ? e.Cmd : e.Cmd + " => " + desc);
            }
            examples.Text = string.Join("\r\n", lines.ToArray());
        }

        void CommitExampleDescriptions()
        {
            List<ExampleItem> next = new List<ExampleItem>();
            string[] raw = examples.Text.Replace("\r\n", "\n").Split('\n');
            int di = 0;
            for (int i = 0; i < raw.Length; i++)
            {
                string line = raw[i].Trim();
                if (line.Length == 0) continue;
                ExampleItem item = di < exItems.Count ? exItems[di] : new ExampleItem();
                di++;
                string cmd, desc;
                SplitExampleLine(line, out cmd, out desc);
                item.Cmd = cmd;
                if (desc.Length > 0)
                {
                    if (english) item.DescEn = desc;
                    else item.Desc = desc;
                }
                next.Add(item);
            }
            exItems = next;
        }

        // 命令和说明用 " => " 分开，两边要留空格
        static void SplitExampleLine(string line, out string cmd, out string desc)
        {
            cmd = line.Trim();
            desc = "";
            int i = line.IndexOf(" => ", StringComparison.Ordinal);
            if (i < 0) return;
            cmd = line.Substring(0, i).Trim();
            desc = line.Substring(i + 4).Trim();
        }

        void CommitLangFields()
        {
            if (english)
            {
                enName = name.Text.Trim();
                enBrief = brief.Text.Trim();
                enNote = note.Text.Trim();
            }
            else
            {
                zhName = name.Text.Trim();
                zhBrief = brief.Text.Trim();
                zhNote = note.Text.Trim();
            }
        }

        void LoadLangFields()
        {
            name.Text = english ? enName : zhName;
            brief.Text = english ? enBrief : zhBrief;
            note.Text = english ? enNote : zhNote;
        }

        void UpdateTexts()
        {
            Text = isNew ? T("dlg.newCmd") : T("dlg.editCmd");
            nameLabel.Text = T("field.name");
            briefLabel.Text = T("field.brief");
            noteLabel.Text = T("field.note");
            categoryLabel.Text = T("field.category");
            syntaxLabel.Text = T("field.syntax");
            examplesLabel.Text = T("field.examples");
            examplesHint.Text = T("field.examplesHint");
            tagsLabel.Text = T("field.tags");
            manageBtn.Text = T("btn.manage");
            okBtn.Text = T("btn.ok");
            cancelBtn.Text = T("btn.cancel");
            btnZh.Primary = !english;
            btnEn.Primary = english;
            btnZh.Invalidate();
            btnEn.Invalidate();
            if (body != null) body.Invalidate();
        }

        void LoadCategories()
        {
            string keep = cat.SelectedItem != null ? ((Choice)cat.SelectedItem).Id : item.CatId;
            cat.Items.Clear();
            cat.Items.Add(new Choice { Id = "", Text = T("cat.uncategorized") });
            AddChoices("", "");
            int idx = 0;
            for (int i = 0; i < cat.Items.Count; i++)
                if (((Choice)cat.Items[i]).Id == (keep ?? "")) idx = i;
            cat.SelectedIndex = idx;
        }

        void AddChoices(string parentId, string prefix)
        {
            foreach (Category c in Store.Children(parentId))
            {
                string name = CatName(c);
                cat.Items.Add(new Choice { Id = c.Id, Text = prefix + name });
                AddChoices(c.Id, prefix + name + " / ");
            }
        }

        void SaveAndClose()
        {
            CommitLangFields();
            CommitExampleDescriptions();
            if (zhName.Length == 0 && enName.Length == 0)
            {
                MessageBox.Show(this, T("cmd.err.name"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                name.Focus();
                return;
            }
            item.Name = zhName;
            item.NameEn = enName;
            item.Brief = zhBrief;
            item.BriefEn = enBrief;
            item.Note = zhNote;
            item.NoteEn = enNote;
            item.Syntax = syntax.Text.Trim();
            item.Tags = tags.Text.Trim();
            item.CatId = cat.SelectedItem != null ? ((Choice)cat.SelectedItem).Id : "";
            item.Examples = new List<ExampleItem>();
            foreach (ExampleItem x in exItems)
                if (!string.IsNullOrEmpty(x.Cmd)) item.Examples.Add(new ExampleItem(x.Cmd, x.Desc, x.DescEn));
            item.Updated = DateTime.Now.Ticks;

            if (!Store.Data.Commands.Contains(item)) Store.Data.Commands.Add(item);
            Store.Save();
            Saved = true;
            DialogResult = DialogResult.OK;
        }
    }

    public class HotkeyForm : Form
    {
        TextBox boxAbout, boxSearch, boxFav;

        public HotkeyForm()
        {
            Text = L.T("hk.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);
            ClientSize = new Size(Ui.S(520), Ui.S(330));

            int x = Ui.S(24);
            int y = Ui.S(22);
            Label tip = Dlg.Caption(L.T("hk.tip"), x, y);
            tip.MaximumSize = new Size(ClientSize.Width - Ui.S(48), 0);
            tip.AutoSize = true;
            Controls.Add(tip);
            y += Ui.S(58);

            int rowH = Ui.S(52);
            int boxW = Ui.S(150);
            boxAbout = AddRow(x, y, boxW, L.T("hk.about"), Hotkey.About); y += rowH;
            boxSearch = AddRow(x, y, boxW, L.T("hk.search"), Hotkey.Search); y += rowH;
            boxFav = AddRow(x, y, boxW, L.T("hk.fav"), Hotkey.Fav); y += rowH;

            Controls.Add(Dlg.Button(L.T("hk.reset"), x, y + Ui.S(18), Ui.S(112), Ui.S(32), false, (s, e) =>
            {
                boxAbout.Text = Hotkey.DefAbout;
                boxSearch.Text = Hotkey.DefSearch;
                boxFav.Text = Hotkey.DefFav;
            }));
            Controls.Add(Dlg.Button(L.T("btn.cancel"), ClientSize.Width - Ui.S(196), y + Ui.S(18), Ui.S(80), Ui.S(32), false,
                (s, e) => { DialogResult = DialogResult.Cancel; }));
            Controls.Add(Dlg.Button(L.T("hk.save"), ClientSize.Width - Ui.S(104), y + Ui.S(18), Ui.S(80), Ui.S(32), true,
                (s, e) => { SaveAndClose(); }));

            Shown += (s, e) => { Dlg.DarkTitle(this); boxAbout.Focus(); };
        }

        TextBox AddRow(int x, int y, int boxW, string label, string value)
        {
            Label l = Dlg.Caption(label, x, y + Ui.S(7));
            l.AutoSize = true;
            Controls.Add(l);

            TextBox t = Dlg.Box(true, false, Ui.S(30));
            t.SetBounds(x + Ui.S(170), y, boxW, Ui.S(30));
            t.ReadOnly = true;
            t.Text = value;
            t.TabStop = true;
            t.ShortcutsEnabled = false;
            t.KeyDown += (object s, KeyEventArgs e) =>
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                string k = Hotkey.FromEvent(e);
                if (k.Length > 0) t.Text = k;
            };
            Controls.Add(t);
            return t;
        }

        void SaveAndClose()
        {
            string a = (boxAbout.Text ?? "").Trim();
            string s = (boxSearch.Text ?? "").Trim();
            string f = (boxFav.Text ?? "").Trim();
            if (!Hotkey.Valid(a) || !Hotkey.Valid(s) || !Hotkey.Valid(f))
            {
                MessageBox.Show(this, L.T("hk.invalid"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Hotkey.Same(a, s) || Hotkey.Same(a, f) || Hotkey.Same(s, f))
            {
                string dup = Hotkey.Same(a, s) || Hotkey.Same(a, f) ? a : s;
                MessageBox.Show(this, L.T("hk.dup", dup), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Store.Data.KeyAbout = a;
            Store.Data.KeySearch = s;
            Store.Data.KeyFav = f;
            Store.Save();
            DialogResult = DialogResult.OK;
        }
    }
}
