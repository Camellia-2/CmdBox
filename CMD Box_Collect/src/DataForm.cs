using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    public class DataForm : Form
    {
        string scopeCatId;
        int scopeSel = 0, formatSel = 0;
        FlatBtn[] scopeBtns;
        FlatBtn[] formatBtns;
        TextBox preview;
        Label fileLabel, noteLabel;
        FlatBtn confirmBtn;
        ImportPreview pending;
        public bool Changed = false;

        public DataForm(string currentCatId, string currentCatPath)
        {
            scopeCatId = currentCatId ?? "";

            Text = L.T("data.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);

            int W = Ui.S(760);
            int H = Math.Min(Ui.S(700), Screen.PrimaryScreen.WorkingArea.Height - Ui.S(60));
            if (H < Ui.S(560)) H = Ui.S(560);
            ClientSize = new Size(W, H);
            int pad = Ui.S(28);
            int cw = W - pad * 2;

            int y = Ui.S(20);
            AddSection(L.T("data.export"), pad, y);
            y += Ui.S(34);

            Controls.Add(Dlg.Caption(L.T("data.scope"), pad, y));
            Controls.Add(Dlg.Caption(L.T("data.format"), pad + Ui.S(340), y));
            y += Ui.S(22);

            List<FlatBtn> sb = new List<FlatBtn>();
            FlatBtn bAll = Dlg.Button(L.T("data.scope.all"), pad, y, Ui.S(130), Ui.S(30), true, (s, e) => { scopeSel = 0; RefreshToggles(); });
            sb.Add(bAll);
            Controls.Add(bAll);
            if (!string.IsNullOrEmpty(scopeCatId))
            {
                FlatBtn bCur = Dlg.Button(L.T("data.scope.current") + " · " + currentCatPath, pad + Ui.S(138), y, Ui.S(190), Ui.S(30), false, (s, e) => { scopeSel = 1; RefreshToggles(); });
                sb.Add(bCur);
                Controls.Add(bCur);
            }
            scopeBtns = sb.ToArray();

            List<FlatBtn> fb = new List<FlatBtn>();
            string[] fmts = new string[] { "JSON", "CSV", "TXT", "MD" };
            for (int i = 0; i < fmts.Length; i++)
            {
                int idx = i;
                FlatBtn b = Dlg.Button(fmts[i], pad + Ui.S(340) + Ui.S(56) * i, y, Ui.S(52), Ui.S(30), i == 0, (s, e) => { formatSel = idx; RefreshToggles(); });
                fb.Add(b);
                Controls.Add(b);
            }
            formatBtns = fb.ToArray();

            Controls.Add(Dlg.Button(L.T("data.doExport"), pad + Ui.S(568), y, cw - Ui.S(568), Ui.S(30), true, (s, e) => { DoExport(); }));
            y += Ui.S(54);

            AddSection(L.T("data.import"), pad, y);
            y += Ui.S(34);
            Controls.Add(Dlg.Button(L.T("data.pickFile"), pad, y, Ui.S(200), Ui.S(30), false, (s, e) => { PickImport(); }));
            fileLabel = Dlg.Caption(L.T("data.previewEmpty"), pad + Ui.S(216), y + Ui.S(7));
            fileLabel.AutoSize = false;
            fileLabel.SetBounds(pad + Ui.S(216), y + Ui.S(7), cw - Ui.S(216), Ui.S(20));
            Controls.Add(fileLabel);
            y += Ui.S(42);

            preview = Dlg.Box(true, true, Ui.S(150));
            preview.ReadOnly = true;
            preview.ScrollBars = ScrollBars.Vertical;
            preview.SetBounds(pad, y, cw, Ui.S(150));
            preview.HandleCreated += (s, e) => { Dlg.DarkControl(preview); };
            preview.Text = "";
            Controls.Add(preview);
            y += Ui.S(164);

            confirmBtn = Dlg.Button(L.T("data.confirmImport"), pad, y, Ui.S(160), Ui.S(32), true, (s, e) => { DoImport(); });
            confirmBtn.Enabled = false;
            Controls.Add(confirmBtn);
            y += Ui.S(50);

            AddSection(L.T("data.backup"), pad, y);
            y += Ui.S(34);
            int bw = Ui.S(210), gap = Ui.S(12);
            Controls.Add(Dlg.Button(L.T("data.exportAll"), pad, y, bw, Ui.S(32), false, (s, e) => { ExportAll(); }));
            Controls.Add(Dlg.Button(L.T("data.restore"), pad + bw + gap, y, bw, Ui.S(32), false, (s, e) => { RestoreBackup(); }));
            Controls.Add(Dlg.Button(L.T("data.openBackup"), pad + (bw + gap) * 2, y, bw, Ui.S(32), false, (s, e) => { OpenBackupFolder(); }));
            y += Ui.S(46);

            noteLabel = Dlg.Caption(L.T("data.backupNote"), pad, y);
            noteLabel.AutoSize = true;
            Controls.Add(noteLabel);

            Controls.Add(Dlg.Button(L.T("cat.close"), W - pad - Ui.S(90), H - Ui.S(50), Ui.S(90), Ui.S(34), false, (s, e) => { Close(); }));

            Shown += (s, e) => { Dlg.DarkTitle(this); };
        }

        void AddSection(string text, int x, int y)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.ForeColor = Ui.Accent;
            l.BackColor = Color.Transparent;
            l.Font = Ui.F("Microsoft YaHei UI", 10f, FontStyle.Bold);
            l.Location = new Point(x, y);
            Controls.Add(l);
        }

        void RefreshToggles()
        {
            for (int i = 0; i < scopeBtns.Length; i++) { scopeBtns[i].Primary = i == scopeSel; scopeBtns[i].Invalidate(); }
            for (int i = 0; i < formatBtns.Length; i++) { formatBtns[i].Primary = i == formatSel; formatBtns[i].Invalidate(); }
        }

        void DoExport()
        {
            int fi = formatSel;
            string ext = fi == 0 ? ".json" : fi == 1 ? ".csv" : fi == 2 ? ".txt" : ".md";
            string scopeId = scopeSel == 1 ? scopeCatId : "";
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = fi == 0 ? "JSON (*.json)|*.json" : fi == 1 ? "CSV (*.csv)|*.csv"
                    : fi == 2 ? "TXT (*.txt)|*.txt" : "Markdown (*.md)|*.md";
                sfd.FileName = "CMD Box_Collect-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ext;
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    ExportBundle b = DataIO.BuildBundle(scopeId);
                    string text = fi == 0 ? DataIO.ToJson(b) : fi == 1 ? DataIO.ToCsv(b)
                        : fi == 2 ? DataIO.ToTxt(b) : DataIO.ToMarkdown(b);
                    File.WriteAllText(sfd.FileName, text, new UTF8Encoding(fi != 0));
                    MessageBox.Show(this, L.T("data.exportDone", sfd.FileName, b.Commands.Count), Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, L.T("data.err", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        void ExportAll()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "JSON (*.json)|*.json|Markdown (*.md)|*.md";
                sfd.FileName = "CMD Box_Collect-all-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    ExportBundle b = DataIO.BuildBundle("");
                    bool md = Path.GetExtension(sfd.FileName).ToLowerInvariant() == ".md";
                    string text = md ? DataIO.ToMarkdown(b) : DataIO.ToJson(b);
                    File.WriteAllText(sfd.FileName, text, new UTF8Encoding(md));
                    MessageBox.Show(this, L.T("data.exportDone", sfd.FileName, b.Commands.Count), Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, L.T("data.err", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        void PickImport()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "支持的文件 (*.json;*.csv;*.txt;*.md)|*.json;*.csv;*.txt;*.md|所有文件 (*.*)|*.*";
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    pending = DataIO.ReadPreview(ofd.FileName);
                    fileLabel.Text = Path.GetFileName(ofd.FileName);
                    RenderPreview(false);
                    confirmBtn.Enabled = pending != null && pending.NewCount > 0;
                }
                catch (Exception ex)
                {
                    pending = null;
                    preview.Text = "";
                    fileLabel.Text = L.T("data.previewEmpty");
                    confirmBtn.Enabled = false;
                    MessageBox.Show(this, L.T("data.err", ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        void RenderPreview(bool done)
        {
            if (pending == null) { preview.Text = ""; return; }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(L.T("data.previewFormat") + " " + pending.Format);
            sb.AppendLine(L.T("data.previewFile") + " " + Path.GetFileName(pending.FilePath));
            sb.AppendLine(L.T("data.importSummary", pending.Total, pending.NewCount, pending.Total - pending.NewCount));
            if (pending.DupNames.Count > 0)
                sb.AppendLine(L.T("data.dupes", string.Join("、", pending.DupNames.ToArray())));
            sb.AppendLine(L.T("data.categoryNote"));
            if (done) sb.AppendLine("— " + L.T("data.importDone"));
            preview.Text = sb.ToString().Replace("\n", "\r\n");
        }

        void DoImport()
        {
            if (pending == null) return;
            int added = DataIO.Merge(pending);
            Changed = true;
            confirmBtn.Enabled = false;
            RenderPreview(true);
            MessageBox.Show(this, L.T("data.importDoneCount", added), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        void RestoreBackup()
        {
            List<string> files = Store.ListBackups();
            if (files.Count == 0)
            {
                MessageBox.Show(this, L.T("data.noBackup"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.InitialDirectory = Store.BackupDir;
                ofd.Filter = "JSON (*.json)|*.json|所有文件 (*.*)|*.*";
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                int cmds = 0, cats = 0;
                try
                {
                    AppData d = new JavaScriptSerializer().Deserialize<AppData>(File.ReadAllText(ofd.FileName, Encoding.UTF8));
                    if (d != null) { cmds = d.Commands == null ? 0 : d.Commands.Count; cats = d.Categories == null ? 0 : d.Categories.Count; }
                }
                catch (Exception) { /* 读不出来就按 0 条显示，让用户自己决定 */ }
                if (!Dlg.Confirm(this, L.T("data.restoreConfirm", cmds, cats))) return;
                string err;
                if (!Store.RestoreFromBackup(ofd.FileName, out err))
                {
                    MessageBox.Show(this, L.T("data.err", err), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                Changed = true;
                MessageBox.Show(this, L.T("data.restoreDone"), Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        void OpenBackupFolder()
        {
            try
            {
                Directory.CreateDirectory(Store.BackupDir);
                Process.Start("explorer.exe", "\"" + Store.BackupDir + "\"");
            }
            catch (Exception) { }
        }
    }
}
