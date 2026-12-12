using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace CmdBoxCollect
{
    // ---------- IP / 端口探测（本机视角） ----------
    public static class NetCheck
    {
        public static bool ParseTarget(string input, out string host, out List<int> ports, out string err)
        {
            host = "";
            ports = new List<int>();
            err = "";
            string s = (input ?? "").Trim();
            if (s.Length == 0) { err = L.T("net.needInput"); return false; }

            s = s.Replace("https://", "").Replace("http://", "").Replace("HTTP://", "").Replace("HTTPS://", "");
            int slash = s.IndexOf('/');
            if (slash >= 0) s = s.Substring(0, slash);

            string portPart = "";
            int space = s.IndexOfAny(new char[] { ' ', '\t' });
            if (space > 0)
            {
                host = s.Substring(0, space).Trim();
                portPart = s.Substring(space + 1).Trim();
            }
            else
            {
                int c1 = s.IndexOf(':');
                if (c1 > 0 && s.IndexOf(':', c1 + 1) < 0)
                {
                    host = s.Substring(0, c1).Trim();
                    portPart = s.Substring(c1 + 1).Trim();
                }
                else host = s;
            }
            if (host.Length == 0) { err = L.T("net.needInput"); return false; }

            if (portPart.Length > 0)
            {
                foreach (string raw in portPart.Split(new char[] { ',', '，', ';', ' ', '/' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int p;
                    if (int.TryParse(raw.Trim(), out p) && p > 0 && p <= 65535 && !ports.Contains(p)) ports.Add(p);
                }
            }
            return true;
        }

        public static void Run(string input, Action<string> log, Action<bool> done)
        {
            try
            {
                string host;
                List<int> ports;
                string err;
                if (!ParseTarget(input, out host, out ports, out err))
                {
                    log(err);
                    done(false);
                    return;
                }

                log(L.T("net.target") + " " + host + (ports.Count > 0 ? "   " + L.T("net.ports") + " " + string.Join(", ", ports.Select(x => x.ToString()).ToArray()) : ""));
                log("");

                log(L.T("net.resolving"));
                IPAddress[] addrs;
                try
                {
                    addrs = Dns.GetHostAddresses(host);
                }
                catch (Exception ex)
                {
                    log(L.T("net.resolveFail", ex.Message));
                    done(false);
                    return;
                }
                if (addrs == null || addrs.Length == 0)
                {
                    log(L.T("net.resolveFail", L.T("net.noAddress")));
                    done(false);
                    return;
                }
                log(L.T("net.resolved") + " " + string.Join(", ", addrs.Select(a => a.ToString()).ToArray()));
                log("");

                // Ping
                log(L.T("net.pingStart"));
                Ping ping = new Ping();
                int sent = 4, recv = 0;
                long min = long.MaxValue, max = 0, sum = 0;
                for (int i = 1; i <= sent; i++)
                {
                    try
                    {
                        PingReply rep = ping.Send(host, 1500);
                        if (rep != null && rep.Status == IPStatus.Success)
                        {
                            recv++;
                            long ms = rep.RoundtripTime;
                            if (ms < min) min = ms;
                            if (ms > max) max = ms;
                            sum += ms;
                            log("  " + L.T("net.pingItem", i, ms.ToString()));
                        }
                        else
                        {
                            log("  " + L.T("net.pingItemFail", i, rep == null ? "?" : rep.Status.ToString()));
                        }
                    }
                    catch (Exception ex)
                    {
                        log("  " + L.T("net.pingItemFail", i, ex.Message));
                    }
                    Thread.Sleep(120);
                }
                if (recv > 0)
                    log(L.T("net.pingSum", sent - recv, sent, min, (sum / recv), max));
                else
                    log(L.T("net.pingSumFail", sent));
                log("");

                // TCP 端口
                if (ports.Count == 0)
                {
                    ports.Add(80);
                    ports.Add(443);
                    log(L.T("net.portDefault"));
                }
                log(L.T("net.tcpStart"));
                foreach (int port in ports)
                {
                    string state;
                    long ms = 0;
                    Stopwatch sw = Stopwatch.StartNew();
                    try
                    {
                        using (TcpClient c = new TcpClient())
                        {
                            IAsyncResult ar = c.BeginConnect(host, port, null, null);
                            if (!ar.AsyncWaitHandle.WaitOne(3000))
                            {
                                sw.Stop();
                                state = L.T("net.tcpTimeout");
                            }
                            else
                            {
                                c.EndConnect(ar);
                                sw.Stop();
                                state = L.T("net.tcpOk");
                                ms = sw.ElapsedMilliseconds;
                            }
                        }
                    }
                    catch (SocketException ex)
                    {
                        sw.Stop();
                        state = L.T("net.tcpFail") + "（" + ex.SocketErrorCode + "）";
                    }
                    catch (Exception ex)
                    {
                        sw.Stop();
                        state = L.T("net.tcpFail") + "（" + ex.Message + "）";
                    }
                    log("  " + L.T("net.tcpItem", port, state, ms.ToString()));
                }
                log("");
                log(L.T("net.localNote"));
                done(true);
            }
            catch (Exception ex)
            {
                log(L.T("net.err", ex.Message));
                done(false);
            }
        }
    }

    // ---------- 检测结果窗口 ----------
    public class NetCheckForm : Form
    {
        TextBox output;
        Label status;
        string target;
        public bool Finished = false;

        public NetCheckForm(string t)
        {
            target = (t ?? "").Trim();
            Text = L.T("net.title");
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Ui.PanelBg;
            ForeColor = Ui.Text;
            Font = Ui.F("Microsoft YaHei UI", 9f, FontStyle.Regular);

            int W = Ui.S(720);
            int H = Ui.S(600);
            ClientSize = new Size(W, H);
            int pad = Ui.S(24);

            Label title = new Label();
            title.Text = L.T("net.title") + " · " + target;
            title.AutoSize = true;
            title.ForeColor = Ui.Accent;
            title.BackColor = Color.Transparent;
            title.Font = Ui.F("Microsoft YaHei UI", 12f, FontStyle.Bold);
            title.Location = new Point(pad, Ui.S(14));
            Controls.Add(title);

            Label desc = new Label();
            desc.Text = L.T("net.desc");
            desc.AutoSize = false;
            desc.ForeColor = Ui.Muted;
            desc.BackColor = Color.Transparent;
            desc.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            desc.SetBounds(pad, Ui.S(40), W - pad * 2, Ui.S(68));
            Controls.Add(desc);

            status = new Label();
            status.Text = L.T("net.checking");
            status.AutoSize = true;
            status.ForeColor = Ui.Dim;
            status.BackColor = Color.Transparent;
            status.Font = Ui.F("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            status.Location = new Point(pad, Ui.S(112));
            Controls.Add(status);

            output = Dlg.Box(true, true, H - Ui.S(220));
            output.ReadOnly = true;
            output.ScrollBars = ScrollBars.Vertical;
            output.WordWrap = false;
            output.SetBounds(pad, Ui.S(136), W - pad * 2, H - Ui.S(206));
            output.HandleCreated += delegate { Dlg.DarkControl(output); };
            Controls.Add(output);

            FlatBtn copy = Dlg.Button(L.T("net.copy"), pad, H - Ui.S(54), Ui.S(110), Ui.S(32), false, delegate
            {
                try { Clipboard.SetText(output.Text); status.Text = L.T("net.copied"); }
                catch { }
            });
            Controls.Add(copy);

            FlatBtn pe = Dlg.Button(L.T("net.peCheck"), pad + Ui.S(120), H - Ui.S(54), Ui.S(170), Ui.S(32), true, delegate
            {
                OpenPingPe(false);
            });
            Controls.Add(pe);

            FlatBtn mtr = Dlg.Button(L.T("net.peMtr"), pad + Ui.S(300), H - Ui.S(54), Ui.S(130), Ui.S(32), false, delegate
            {
                OpenPingPe(true);
            });
            Controls.Add(mtr);

            FlatBtn close = Dlg.Button(L.T("cat.close"), W - pad - Ui.S(96), H - Ui.S(54), Ui.S(96), Ui.S(32), false, delegate { Close(); });
            Controls.Add(close);

            Shown += delegate { Dlg.DarkTitle(this); RunCheck(); };
        }

        // 在浏览器里用 ping.pe 做全球多节点检测（网站结果由网页端实时展示）
        void OpenPingPe(bool mtr)
        {
            string host;
            List<int> ports;
            string err;
            string url = "https://ping.pe/";
            if (NetCheck.ParseTarget(target, out host, out ports, out err))
            {
                bool v6 = host.IndexOf(':') >= 0 && !host.StartsWith("[");
                string h = v6 ? "[" + host + "]" : host;
                if (mtr) url = "https://mtr.ping.pe/" + h;
                else if (ports.Count > 0) url = "https://tcp.ping.pe/" + h + ":" + ports[0];
                else url = "https://ping.pe/" + h;
            }
            try { Process.Start(url); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void RunCheck()
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                NetCheck.Run(target,
                    delegate(string line) { Append(line); },
                    delegate(bool ok)
                    {
                        Append("");
                        Append(ok ? L.T("net.done") : L.T("net.doneFail"));
                        Finished = true;
                        SetStatus(ok ? L.T("net.done") : L.T("net.doneFail"));
                    });
            });
        }

        void Append(string line)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try
            {
                BeginInvoke((Action)delegate
                {
                    if (IsDisposed) return;
                    output.AppendText(line + "\r\n");
                });
            }
            catch { }
        }

        void SetStatus(string s)
        {
            if (IsDisposed || !IsHandleCreated) return;
            try { BeginInvoke((Action)delegate { if (!IsDisposed) status.Text = s; }); }
            catch { }
        }
    }
}
