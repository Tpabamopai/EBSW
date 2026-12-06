using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Runtime.InteropServices;
using System.IO.Compression;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

static class Program
{
    [STAThread]
    static void Main()
    {
        try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; } catch { }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        UI.SetStoreAuto();   // 先找到上次的应用存储目录，再读主题
        UI.LoadTheme();

        var cmd = Environment.GetCommandLineArgs();
        if (cmd.Length > 1 && cmd[1] == "/selftest")
        {
            var sb = new StringBuilder();
            try { var f = Web.ForgeMaven(); sb.AppendLine("forge: mc=" + f.Count + (f.ContainsKey("1.12.2") ? (" 1.12.2-builds=" + f["1.12.2"].Count) : " 1.12.2缺失")); } catch (Exception ex) { sb.AppendLine("forge ERR " + ex.Message); }
            try { var n = Web.NeoForgeMaven(); var ks = new List<string>(n.Keys); sb.AppendLine("neoforge: mc=" + n.Count + " sample=" + (ks.Count > 0 ? ks[0] : "none")); } catch (Exception ex) { sb.AppendLine("neoforge ERR " + ex.Message); }
            try { var g = Web.FabricGames(); var l = Web.FabricLoaders(); sb.AppendLine("fabric: games=" + g.Count + " loaders=" + l.Count + " installer=" + Web.FabricInstaller() + " 有1.12.2=" + g.Contains("1.12.2")); } catch (Exception ex) { sb.AppendLine("fabric ERR " + ex.Message); }
            try { var g = Web.QuiltGames(); var l = Web.QuiltLoaders(); sb.AppendLine("quilt: games=" + g.Count + " loaders=" + l.Count); } catch (Exception ex) { sb.AppendLine("quilt ERR " + ex.Message); }
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "srv_selftest.txt"), sb.ToString(), Encoding.UTF8);
            return;
        }
        if (cmd.Length > 1 && cmd[1] == "/themetest")
        {
        UI.LoadTheme();
            var tf = new ThemeForm();
            tf.Shown += (s, e) => { var tt = new System.Windows.Forms.Timer(); tt.Interval = 600; tt.Tick += (s2, e2) => { tt.Stop(); try { tf.TestSwitch(1, 1); } catch { } }; tt.Start(); };
            Application.Run(tf);
            return;
        }
        if (cmd.Length > 1 && cmd[1] == "/theme") { UI.LoadTheme(); Application.Run(new ThemeForm()); return; }
        if (cmd.Length > 1 && (cmd[1] == "/params" || cmd[1] == "/combotest")) { PageWindow.Show("选择加载器与版本", "参数预览", new LoaderForm(), 620, 830); return; }
        if (cmd.Length > 1 && cmd[1] == "/modsearch")
        {
            var sb2 = new StringBuilder();
            try
            {
                string q = cmd.Length > 2 ? cmd[2] : "jei";
                string v = cmd.Length > 3 ? cmd[3] : "1.12.2";
                string l = cmd.Length > 4 ? cmd[4] : "forge";
                var hits = ModApi.Search(q, v, l, true, 10);
                sb2.AppendLine("q=" + q + " mc=" + v + " loader=" + l + " hits=" + hits.Count);
                foreach (var h in hits)
                    sb2.AppendLine(" - " + h.Title + " | " + h.ServerSide + " | " + h.Downloads + " | " + h.Id + " | " + h.Desc);
                if (cmd.Length > 5 && cmd[5] == "dl" && hits.Count > 0)
                {
                    string p = ModApi.Download(hits[0], v, l, @"D:\modtest");
                    sb2.AppendLine("DL=" + p + " size=" + new FileInfo(p).Length);
                }
            }
            catch (Exception ex) { sb2.AppendLine("ERR " + ex.Message); }
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "modsearch.txt"), sb2.ToString(), Encoding.UTF8);
            return;
        }
        if (cmd.Length > 1 && cmd[1] == "/modopen")
        {
            string v2 = cmd.Length > 2 ? cmd[2] : "1.12.2";
            string l2 = cmd.Length > 3 ? cmd[3] : "forge";
            string d2 = cmd.Length > 4 ? cmd[4] : @"D:\测试";
            var mf3 = new MainForm();
            mf3.Shown += delegate { mf3.OpenModPageFor(d2, v2, l2); };
            Application.Run(mf3);
            return;
        }
        if (cmd.Length > 1 && cmd[1] == "/lan") { var ml = new MainForm(); ml.Shown += delegate { ml.ShowLanForTest(); }; Application.Run(ml); return; }
        if (cmd.Length > 2 && cmd[1] == "/javadl")
        {
            int jf = 25; int.TryParse(cmd[2], out jf);
            string jd = cmd.Length > 3 ? cmd[3] : Path.Combine(Path.GetTempPath(), "ebsw_java_" + jf);
            var sb3 = new StringBuilder();
            bool jok = false;
            try { jok = ToolboxPage.FetchJava(jf, jd, delegate (string s) { sb3.AppendLine(s); }); }
            catch (Exception ex) { sb3.AppendLine("ERR " + ex.Message); }
            sb3.AppendLine("OK=" + jok);
            sb3.AppendLine("java=" + File.Exists(Path.Combine(jd, "bin", "java.exe")));
            File.WriteAllText(Path.Combine(Path.GetTempPath(), "javadl.txt"), sb3.ToString(), Encoding.UTF8);
            return;
        }        if (cmd.Length > 1 && cmd[1] == "/recopen")
        {
            string rv = cmd.Length > 2 ? cmd[2] : "1.20.1";
            string rl = cmd.Length > 3 ? cmd[3] : "forge";
            string rd = cmd.Length > 4 ? cmd[4] : @"D:\服务器";
            var mrec = new MainForm();
            mrec.Shown += delegate { mrec.OpenModRecFor(rd, rv, rl); };
            Application.Run(mrec);
            return;
        }
        if (cmd.Length > 1 && cmd[1] == "/tools") { var mt = new MainForm(); mt.Shown += delegate { mt.OpenToolbox(); }; Application.Run(mt); return; }
        if (cmd.Length > 1 && cmd[1] == "/uihelp") { var mh = new MainForm(); mh.Shown += delegate { mh.ShowHelpForTest(); }; Application.Run(mh); return; }
        if (cmd.Length > 1 && cmd[1] == "/uifolder") { var mq = new MainForm(); mq.Shown += delegate { mq.ShowFolderForTest(); }; Application.Run(mq); return; }
        if (cmd.Length > 1 && cmd[1] == "/wizard")
        {
            string d4 = cmd.Length > 2 ? cmd[2] : @"D:\测试";
            var mf4 = new MainForm();
            mf4.Shown += delegate { mf4.OpenWizardFor(d4); };
            Application.Run(mf4);
            return;
        }
        if (cmd.Length > 1 && cmd[1] == "/modtest")
        {
            string v = cmd.Length > 2 ? cmd[2] : "1.12.2";
            string l = cmd.Length > 3 ? cmd[3] : "forge";
            ModWindow.Show(null, v, l, @"D:\服务器");
            return;
        }
        if (cmd.Length > 1 && cmd[1] == "/installui") { var pv = new InstallForm(@"D:\服务器", new LoaderForm(@"D:\服务器")); pv.previewOnly = true; PageWindow.Show("正在安装", @"D:\服务器", pv, 780, 560); return; }
        if (cmd.Length > 7 && cmd[1] == "/doinstall")
        {
            var o = new LoaderForm();
            o.Loader = cmd[3]; o.Mc = cmd[4]; o.LoaderVer = cmd[5];
            int memTmp = 2; int.TryParse(cmd[6], out memTmp); o.MemGb = memTmp;
            o.LoginMode = cmd[7];
            if (cmd.Length > 8) o.NetMode = cmd[8];
            if (cmd.Length > 9) o.NetPath = cmd[9];
            var f = new InstallForm(cmd[2], o);
            f.RunSilent();
            return;
        }

        Application.Run(new MainForm());
    }
}

class MainForm : SoftForm
{
    ChipLabel statusLbl;
    ChipLabel pathLbl;
    ChipLabel storeLbl, storeBtnOpen, storeBtnChg, storeBtnFollow;
    ChipLabel fixLbl;
    string lastDir = "";
    bool storeFixed = false;
    ModPage modPage;
    Control[] homeCtrls;
    ChipLabel navBack, navHome;
    readonly List<Panel> pageStack = new List<Panel>();
    Panel curPage;

    public MainForm() : base("EBSW", "End Brick Server Wizard · 选一个文件夹，其余的交给它")
    {
        ToolData.BumpRun();
        ClientSize = new Size(620, 604);

        var card = new Card();
        card.SetBounds(28, 92, 564, 252);

        card.Controls.Add(MakeStep(26, 22, "1", "选择保存位置", "例如 D:\\服务器，所有文件都会下到这里"));
        card.Controls.Add(MakeLine(24, 86));
        card.Controls.Add(MakeStep(26, 96, "2", "选择加载器与版本", "Forge · NeoForge · Fabric · Quilt"));
        card.Controls.Add(MakeLine(24, 160));
        card.Controls.Add(MakeStep(26, 170, "3", "自动安装", "下安装器、写 eula 与配置、生成「开始.bat」"));

        pathLbl = UI.Chip("上次安装位置：无", 30, 356, UI.F8, UI.Sub);

        storeLbl = UI.Chip("应用存储：—", 30, 382, UI.F8, UI.Sub);
        storeLbl.Cursor = Cursors.Hand;
        storeLbl.Click += (s, e) => OpenStore();

        storeBtnOpen = UI.Chip("打开", 476, 382, UI.F8, UI.Accent);
        storeBtnOpen.Cursor = Cursors.Hand;
        storeBtnOpen.Click += (s, e) => OpenStore();

        storeBtnChg = UI.Chip("更改", 518, 382, UI.F8, UI.Accent);
        storeBtnChg.Cursor = Cursors.Hand;
        storeBtnChg.Click += (s, e) => ChangeStore();

        storeBtnFollow = UI.Chip("跟随", 560, 382, UI.F8, UI.Sub);
        storeBtnFollow.Cursor = Cursors.Hand;
        storeBtnFollow.Click += (s, e) => FollowStore();

        fixLbl = UI.Chip("修复启动脚本", 430, 356, UI.F8, UI.Accent);
        fixLbl.Cursor = Cursors.Hand;
        fixLbl.Click += (s, e) => RepairStartBat();

        LoadLast();

        var goBtn = new SoftBtn("一键开服并联机", SoftBtn.Kind.Primary, UI.Bg);
        goBtn.SetBounds(28, 412, 135, 46);
        goBtn.Click += (s, e) => StartOneClick();

        var b1 = new SoftBtn("开始安装服务器", SoftBtn.Kind.Soft, UI.Bg);
        b1.SetBounds(171, 412, 135, 46);
        b1.Click += (s, e) => StartWizard();

        var modBtn = new SoftBtn("搜索服务器模组", SoftBtn.Kind.Secondary, UI.Bg);
        modBtn.SetBounds(314, 412, 135, 46);
        modBtn.Click += (s, e) => OpenModSearch();

        var toolBtn = new SoftBtn("工具箱", SoftBtn.Kind.Secondary, UI.Bg);
        toolBtn.SetBounds(457, 412, 135, 46);
        toolBtn.Click += (s, e) => OpenToolbox();

        var b2 = new SoftBtn("打开文件夹", SoftBtn.Kind.Secondary, UI.Bg);
        b2.SetBounds(28, 470, 180, 46);
        b2.Click += (s, e) => OpenLast();

        var b3 = new SoftBtn("说明", SoftBtn.Kind.Secondary, UI.Bg);
        b3.SetBounds(216, 470, 180, 46);
        b3.Click += (s, e) => { var hp = new HelpPage(); hp.Back = PopPage; PushPage(hp, 640, 580, "三步上手 · 开服、Java、模组"); };

        var b4 = new SoftBtn("退出", SoftBtn.Kind.Ghost, UI.Bg);
        b4.SetBounds(404, 470, 180, 46);
        b4.Click += (s, e) => Close();

        statusLbl = UI.Chip("就绪", 30, 542, UI.F8, Color.FromArgb(150, 155, 162));

        homeCtrls = new Control[] { card, pathLbl, storeLbl, storeBtnOpen, storeBtnChg, storeBtnFollow, fixLbl, b1, b2, b3, b4, goBtn, modBtn, toolBtn, statusLbl };
        Controls.AddRange(homeCtrls);

        navBack = UI.Chip("← 返回", 246, 20, UI.F8, UI.Accent);
        navBack.Cursor = Cursors.Hand;
        navBack.Click += (s, e) => PopPage();
        navHome = UI.Chip("⌂ 主页", 320, 20, UI.F8, UI.Accent);
        navHome.Cursor = Cursors.Hand;
        navHome.Click += (s, e) => GoHome();
        navBack.Visible = false;
        navHome.Visible = false;
        Head.Controls.Add(navBack);
        Head.Controls.Add(navHome);
        KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape && pageStack.Count > 0) { PopPage(); e.Handled = true; }
        };
    }

    public void OpenToolbox()
    {
        var tp = new ToolboxPage(lastDir);
        tp.Back = PopPage;
        PushPage(tp, 780, 700, "10 个小工具 · 清理、检查、分析、下载");
    }

    protected override void OpenTheme()
    {
        var tp = new ThemePage();
        tp.Back = PopPage;
        PushPage(tp, 560, 620, "主题模式、主题色、背景图");
    }

    string GuessLoader(string d)
    {
        try
        {
            if (Directory.GetFiles(d, "fabric-server-launch.jar", SearchOption.TopDirectoryOnly).Length > 0) return "fabric";
            if (Directory.GetFiles(d, "quilt-server-launch.jar", SearchOption.TopDirectoryOnly).Length > 0) return "quilt";
            foreach (var f2 in Directory.GetFiles(d, "*.jar", SearchOption.TopDirectoryOnly))
            {
                string n = Path.GetFileName(f2).ToLower();
                if (n.StartsWith("forge-") && !n.Contains("installer")) return "forge";
                if (n.StartsWith("neoforge-") && !n.Contains("installer")) return "neoforge";
            }
        }
        catch { }
        return "forge";
    }

    void OpenModSearch()
    {
        string d = lastDir;
        if (string.IsNullOrEmpty(d) || !Directory.Exists(d))
        {
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = "模组要装进哪个服务端？选它的目录";
                fbd.ShowNewFolderButton = false;
                try { if (Directory.Exists("D:\\")) fbd.SelectedPath = "D:\\"; } catch { }
                if (fbd.ShowDialog(this) != DialogResult.OK) return;
                d = fbd.SelectedPath;
            }
        }
        string mc = DetectMcOf(d);
        if (string.IsNullOrEmpty(mc)) mc = "1.12.2";
        string ldr = GuessLoader(d);
        OpenModPageFor(d, mc, ldr);
    }

    public void OpenModRecFor(string d, string mc, string ldr)
    {
        var mp = new ModPage(mc, ldr, d);
        mp.Back = PopPage;
        PushPage(mp, 780, 700, "只挑服务端能用的 · 数据来自 CurseForge 国内镜像");
        try { mp.BeginInvoke(new Action(mp.ShowRecommended)); } catch { mp.ShowRecommended(); }
    }

    public void OpenModPageFor(string d, string mc, string ldr)
    {
        var mp = new ModPage(mc, ldr, d);
        mp.Back = PopPage;
        PushPage(mp, 780, 700, "只挑服务端能用的 · 数据来自 CurseForge 国内镜像");
        try { mp.BeginInvoke(new Action(mp.Start)); } catch { mp.Start(); }
    }

    void PushPage(Panel p, int w, int h, string sub)
    {
        if (curPage != null) curPage.Visible = false;
        if (!object.Equals(p.Tag, "shifted"))
        {
            foreach (Control c in p.Controls) c.Top -= 82;
            p.Tag = "shifted";
        }
        if (!Controls.Contains(p)) Controls.Add(p);
        p.SetBounds(0, 82, w, h - 82);
        p.Visible = true;
        p.BringToFront();
        pageStack.Add(p);
        curPage = p;
        foreach (var c in homeCtrls) c.Visible = false;
        navBack.Visible = true;
        navHome.Visible = true;
        HeadSub.Text = sub;
        ClientSize = new Size(w, h);

    }
    public void SetHeadSub(string sub) { HeadSub.Text = sub.Length > 46 ? sub.Substring(0, 44) + "…" : sub; }

    void PopPage()
    {
        if (pageStack.Count == 0) { GoHome(); return; }
        var p = pageStack[pageStack.Count - 1];
        pageStack.RemoveAt(pageStack.Count - 1);
        p.Visible = false;
        if (pageStack.Count > 0)
        {
            var prev = pageStack[pageStack.Count - 1];
            prev.Visible = true;
            prev.BringToFront();
            curPage = prev;
            ClientSize = new Size(prev.Width, prev.Height + 82);
        }
        else GoHome();
    }

    void GoHome()
    {
        foreach (var p in pageStack) p.Visible = false;
        pageStack.Clear();
        curPage = null;
        foreach (var c in homeCtrls) c.Visible = true;
        navBack.Visible = false;
        navHome.Visible = false;
        HeadSub.Text = "选一个文件夹，其余的交给它";
        ToolData.BumpRun();
        ClientSize = new Size(620, 604);
    }
    Panel MakeStep(int x, int y, string num, string head, string desc)
    {
        var p = new Surface();
        p.SetBounds(x, y, 512, 56);
        p.BackColor = UI.CardBg;

        var d = new NumDot(num);
        d.Location = new Point(0, 4);

        var h = UI.L(head, 40, 2, UI.F10B, UI.Ink, UI.CardBg);
        var s = UI.L(desc, 41, 27, UI.F8, UI.Sub, UI.CardBg);

        p.Controls.AddRange(new Control[] { d, h, s });
        return p;
    }

    Panel MakeLine(int x, int y)
    {
        var l = new HairLine();
        l.SetBounds(x, y, 512, 1);
        l.BackColor = UI.Line;
        return l;
    }

    void OpenLast()
    {
        if (string.IsNullOrEmpty(lastDir) || !Directory.Exists(lastDir))
        {
            ShowFolderFor(@"D:\", "选服务器文件夹（里面应该有 开始.bat）", delegate (string d)
            {
                lastDir = d;
                SaveLast(lastDir);
                pathLbl.Text = "上次安装位置：" + lastDir;
                SyncStore();
                try { Process.Start("explorer.exe", "\"" + lastDir + "\""); } catch { }
            });
            return;
        }
        try { Process.Start("explorer.exe", "\"" + lastDir + "\""); } catch { }
    }

    static string SettingFile()
    {
        try
        {
            string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MC服务器安装向导");
            Directory.CreateDirectory(d);
            return Path.Combine(d, "last.txt");
        }
        catch { return Path.Combine(Path.GetTempPath(), "mc_last.txt"); }
    }

    void LoadLast()
    {
        try
        {
            string p = UI.StorePath("last.txt");
            if (File.Exists(p))
            {
                string s0 = File.ReadAllText(p).Trim();
                if (!string.IsNullOrEmpty(s0) && Directory.Exists(s0)) lastDir = s0;
            }
        }
        catch { }
        try
        {
            string f = SettingFile();
            if (File.Exists(f))
            {
                string s = File.ReadAllText(f).Trim();
                if (!string.IsNullOrEmpty(s) && Directory.Exists(s)) lastDir = s;
            }
        }
        catch { }

        if (string.IsNullOrEmpty(lastDir))
        {
            try
            {
                foreach (var d in Directory.GetDirectories("D:\\"))
                {
                    if (File.Exists(Path.Combine(d, "开始.bat"))) { lastDir = d; break; }
                }
            }
            catch { }
        }

        pathLbl.Text = string.IsNullOrEmpty(lastDir) ? "上次安装位置：无" : "上次安装位置：" + lastDir;
        SyncStore();
    }

    // 应用存储跟着服务器目录走：<目录>\启动器数据
    static string StoreMarkPath()
    {
        return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MC服务器安装向导", "store_manual.txt");
    }

    static string ReadStoreMark()
    {
        try
        {
            string p = StoreMarkPath();
            if (!File.Exists(p)) return "";
            return File.ReadAllText(p, Encoding.UTF8).Trim();
        }
        catch { return ""; }
    }

    static void WriteStoreMark(string dir)
    {
        try
        {
            string p = StoreMarkPath();
            if (string.IsNullOrEmpty(dir))
            {
                if (File.Exists(p)) File.Delete(p);
                return;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(p));
            File.WriteAllText(p, dir, Encoding.UTF8);
        }
        catch { }
    }

    void SyncStore()
    {
        string mark = ReadStoreMark();
        storeFixed = mark.Length > 0 && Directory.Exists(mark);
        if (mark.Length > 0 && !storeFixed) { WriteStoreMark(""); storeFixed = false; }
        if (storeFixed) UI.SetStore(mark, true);
        else if (!string.IsNullOrEmpty(lastDir) && Directory.Exists(lastDir))
            UI.SetStore(Path.Combine(lastDir, "启动器数据"), true);
        RefreshStoreLabel();
    }

    void RefreshStoreLabel()
    {
        if (storeLbl == null) return;
        string d = UI.StoreDir;
        if (d != null && d.Length > 34) d = d.Substring(0, 14) + "…" + d.Substring(d.Length - 18);
        storeLbl.Text = "应用存储：" + d;
        storeBtnChg.Text = storeFixed ? "更改" : "更改";
        storeBtnFollow.Enabled = storeFixed;
        storeBtnFollow.ForeColor = storeFixed ? UI.Accent : UI.Sub;
    }

    void ChangeStore()
    {
        string start = Directory.Exists(UI.StoreDir) ? UI.StoreDir : (Directory.Exists(@"D:\") ? @"D:\" : "");
        ShowFolderFor(start, "选应用存储位置（主题、背景图这些设置放这）", delegate (string pick)
        {
            if (pick.Length <= 3 && pick.EndsWith(":\\")) { statusLbl.Text = "别直接选盘符根目录，给它建个文件夹，比如 D:\\启动器数据"; return; }
            if (pick.StartsWith("C:", StringComparison.OrdinalIgnoreCase)) { statusLbl.Text = "存储请放 D 盘，C 盘不放这些文件"; return; }
            try
            {
                Directory.CreateDirectory(pick);
                UI.SetStore(pick, true);
                WriteStoreMark(pick);
                storeFixed = true;
                RefreshStoreLabel();
                statusLbl.Text = "应用存储已改为 " + pick;
            }
            catch (Exception ex) { statusLbl.Text = "改不了：" + ex.Message; }
        });
    }

    void FollowStore()
    {
        WriteStoreMark("");
        storeFixed = false;
        SyncStore();
        statusLbl.Text = "应用存储已改回跟随服务端目录";
    }

    // 从目录里认出 MC 版本（Fabric 启动器 jar 里的 install.properties 最准）
    static string DetectMcOf(string dir)
    {
        try
        {
            string fj = Path.Combine(dir, "fabric-server-launch.jar");
            if (File.Exists(fj))
            {
                using (var z = System.IO.Compression.ZipFile.OpenRead(fj))
                {
                    var e = z.GetEntry("install.properties");
                    if (e != null)
                    {
                        using (var sr = new StreamReader(e.Open()))
                        {
                            var m = Regex.Match(sr.ReadToEnd(), "game-version\\s*=\\s*(\\S+)");
                            if (m.Success) return m.Groups[1].Value.Trim();
                        }
                    }
                }
            }
        }
        catch { }
        try
        {
            foreach (string f in Directory.GetFiles(dir, "*.jar"))
            {
                string n = Path.GetFileName(f);
                var m = Regex.Match(n, @"^forge-(\d+\.\d+(?:\.\d+)?)-\d");
                if (m.Success) return m.Groups[1].Value;
                m = Regex.Match(n, @"^minecraft_server\.([\d.]+)\.jar$");
                if (m.Success) return m.Groups[1].Value;
            }
            string fab = Path.Combine(dir, ".fabric", "server");
            if (Directory.Exists(fab))
                foreach (string f in Directory.GetFiles(fab, "*-server.jar"))
                {
                    string n = Path.GetFileName(f);
                    return n.Substring(0, n.Length - "-server.jar".Length);
                }
        }
        catch { }
        return null;
    }

    void RepairStartBat()
    {
        if (string.IsNullOrEmpty(lastDir) || !Directory.Exists(lastDir))
        {
            MessageBox.Show("先选一个服务器目录（点「打开文件夹」选一下）。", "修复启动脚本", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string bat = Path.Combine(lastDir, "开始.bat");
        if (!File.Exists(bat))
        {
            MessageBox.Show("这个目录里没有「开始.bat」。", "修复启动脚本", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        string ver = DetectMcOf(lastDir);
        if (string.IsNullOrEmpty(ver))
        {
            MessageBox.Show("认不出这个服务端的 MC 版本，判断不了该用哪个 Java。\n可以重新跑一次安装向导。", "修复启动脚本", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        int need = Web.JavaMajorFor(ver);
        string java = InstallForm.FindJava(need);
        if (string.IsNullOrEmpty(java))
        {
            MessageBox.Show("Minecraft " + ver + " 需要 Java " + need + "，但本机没找到这个版本的 Java。\n先装一个 Java " + need + " 再来修。", "修复启动脚本", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            string text = File.ReadAllText(bat, Encoding.Default);
            string nl = "\"" + java + "\" ";
            string outp = Regex.Replace(text, "^(?:\\uFEFF)?\\s*(?:\"[^\"]*java\\.exe\"|\"[^\"]*\\\\java\\.exe\"|java)\\s+", nl, RegexOptions.Multiline);
            if (outp == text)
            {
                MessageBox.Show("这个 开始.bat 里没找到 java 启动行，没敢乱改。", "修复启动脚本", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            File.WriteAllText(bat, outp, Encoding.Default);
            int mj = 0;
            try { mj = InstallForm.JavaMajorOfPublic(java); } catch { }
            MessageBox.Show("已修好：Minecraft " + ver + " 需要 Java " + need + "，\n现在 开始.bat 指向：\n" + java + (mj > 0 ? "\n（该 Java 实测版本 " + mj + "）" : "") + "\n\n再双击一次 开始.bat 试试。",
                "修复启动脚本", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("修复失败：" + ex.Message, "修复启动脚本", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    void OpenStore()
    {
        try
        {
            Directory.CreateDirectory(UI.StoreDir);
            Process.Start("explorer.exe", "\"" + UI.StoreDir + "\"");
        }
        catch { }
    }

    static void SaveLast(string dir)
    {
        try { File.WriteAllText(SettingFile(), dir, Encoding.UTF8); } catch { }
        try
        {
            Directory.CreateDirectory(UI.StoreDir);
            File.WriteAllText(UI.StorePath("last.txt"), dir, Encoding.UTF8);
        }
        catch { }
    }

    void StartWizard()
    {
        ShowFolderFor(@"D:\", "第 1 步 · 选服务器保存位置", delegate (string dir)
        {
            if (!storeFixed) UI.SetStore(Path.Combine(dir, "启动器数据"), true);
            RefreshStoreLabel();
            BeginWizard(dir);
        });
    }

    void ShowFolderFor(string start, string sub, Action<string> done)
    {
        var fp = new FolderPickPage(start);
        fp.Picked = delegate (string d) { PopPage(); if (done != null) done(d); };
        fp.Cancel = PopPage;
        PushPage(fp, 660, 560, sub);
    }

    void StartOneClick()
    {
        if (!string.IsNullOrEmpty(lastDir) && Directory.Exists(lastDir) && File.Exists(Path.Combine(lastDir, "开始.bat")))
            OpenLan(lastDir);
        else ShowFolderFor(lastDir, "选服务器文件夹（里面有 开始.bat）", delegate (string d) { OpenLan(d); });
    }

    void OpenLan(string dir)
    {
        var lp = new LanPage(dir);
        lp.Back = PopPage;
        PushPage(lp, 780, 640, dir.Length > 46 ? dir.Substring(0, 44) + "…" : dir);
        SetHeadSub(lp.CurDir);
    }

    public void ShowFolderForPublic(string start, string sub, Action<string> done) { ShowFolderFor(start, sub, done); }



    public void ShowLanForTest() { OpenLan(@"D:\测试"); }

    public void ShowHelpForTest() { var hp = new HelpPage(); hp.Back = PopPage; PushPage(hp, 640, 580, "三步上手 · 开服、Java、模组"); }

    public void ShowFolderForTest() { ShowFolderFor(@"D:\", "第 1 步 · 选服务器保存位置", null); }

    public void OpenWizardFor(string dir)
    {
        BeginWizard(dir);
    }

    void BeginWizard(string dir)
    {
        var opt = new LoaderForm(dir);
        opt.OnCancel = PopPage;
        opt.OnMods = delegate (string ver, string ldr)
        {
            var mp = new ModPage(ver, ldr, dir);
            mp.Back = PopPage;
            PushPage(mp, 780, 700, "只挑服务端能用的 · 数据来自 CurseForge 国内镜像");
            try { mp.BeginInvoke(new Action(mp.Start)); } catch { mp.Start(); }
        };
        opt.OnConfirm = delegate
        {
            lastDir = dir;
            pathLbl.Text = "上次安装位置：" + dir;
            SaveLast(dir);
            var inst = new InstallForm(dir, opt);
            inst.OnClose = delegate
            {
                GoHome();
                statusLbl.Text = "完成于 " + DateTime.Now.ToString("HH:mm:ss");
            };
            PushPage(inst, 780, 560, dir.Length > 48 ? dir.Substring(0, 46) + "…" : dir);
        };
        PushPage(opt, 620, 830, "第 2 步 · 加载器、登录方式、联机工具");
        opt.StartLoad();
    }
}
static class Web
{
    public static string Get(string url, int timeoutMs)
    {
        var req = (HttpWebRequest)WebRequest.Create(url);
        req.Timeout = timeoutMs;
        req.ReadWriteTimeout = timeoutMs;
        req.UserAgent = "Mozilla/5.0";
        try { req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate; } catch { }
        using (var resp = req.GetResponse())
        using (var sr = new StreamReader(resp.GetResponseStream()))
            return sr.ReadToEnd();
    }

    // 该 MC 版本需要哪个 Java（优先问 Mojang 官方元数据，失败再用版本号表）
    public static int JavaMajorFor(string mc)
    {
        try
        {
            string man = Get("https://launchermeta.mojang.com/mc/game/version_manifest_v2.json", 15000);
            var m = Regex.Match(man, "\"id\"\\s*:\\s*\"" + Regex.Escape(mc) + "\"[^{}]*?\"url\"\\s*:\\s*\"([^\"]+)\"");
            if (m.Success)
            {
                string vj = Get(m.Groups[1].Value, 15000);
                var j = Regex.Match(vj, "\"javaVersion\"\\s*:\\s*\\{[^{}]*\"majorVersion\"\\s*:\\s*(\\d+)");
                if (j.Success)
                {
                    int r;
                    if (int.TryParse(j.Groups[1].Value, out r) && r > 0) return r;
                }
            }
        }
        catch { }
        try
        {
            var p = mc.Split('.');
            int a = int.Parse(p[0]);
            if (a >= 25) return 25;   // 新版本号制（如 26.3）需要 Java 25+
            if (a != 1) return 21;
            int minor = p.Length > 1 ? int.Parse(p[1]) : 0;
            int patch = p.Length > 2 ? int.Parse(p[2]) : 0;
            if (minor >= 21) return 21;
            if (minor == 20) return patch >= 5 ? 21 : 17;
            if (minor >= 17) return 17;
            return 8;
        }
        catch { return 21; }
    }

    public static Dictionary<string, List<string>> ForgeMaven()
    {
        var d = new Dictionary<string, List<string>>();
        string xml = Get("https://maven.minecraftforge.net/net/minecraftforge/forge/maven-metadata.xml", 20000);
        foreach (Match m in Regex.Matches(xml, "<version>([^<]+)</version>"))
        {
            string v = m.Groups[1].Value.Trim();
            int idx = v.IndexOf('-');
            if (idx <= 0) continue;
            string mc = v.Substring(0, idx);
            string b = v.Substring(idx + 1);
            if (b.Contains("-")) b = b.Split('-')[0];
            if (!Regex.IsMatch(mc, @"^1\.\d+(\.\d+)?$")) continue;
            if (!d.ContainsKey(mc)) d[mc] = new List<string>();
            if (!d[mc].Contains(b)) d[mc].Add(b);
        }
        return d;
    }

    public static Dictionary<string, List<string>> NeoForgeMaven()
    {
        var d = new Dictionary<string, List<string>>();
        string xml = Get("https://maven.creeperhost.net/net/neoforged/neoforge/maven-metadata.xml", 30000);
        foreach (Match m in Regex.Matches(xml, "<version>([^<]+)</version>"))
        {
            string v = m.Groups[1].Value.Trim();
            if (!Regex.IsMatch(v, @"^\d+\.\d+\.\d+$")) continue;
            var p = v.Split('.');
            string mc = "1." + p[0] + "." + p[1];
            if (!d.ContainsKey(mc)) d[mc] = new List<string>();
            d[mc].Add(v);
        }
        return d;
    }

    public static List<string> FabricGames()
    {
        string json = Get("https://meta.fabricmc.net/v2/versions/game", 15000);
        var list = new List<string>();
        foreach (Match m in Regex.Matches(json, "\"version\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"stable\"\\s*:\\s*true"))
            list.Add(m.Groups[1].Value);
        return list;
    }

    public static List<string> FabricLoaders()
    {
        string json = Get("https://meta.fabricmc.net/v2/versions/loader", 15000);
        var list = new List<string>();
        foreach (Match m in Regex.Matches(json, "\"version\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"stable\"\\s*:\\s*true"))
            list.Add(m.Groups[1].Value);
        return list;
    }

    public static string FabricInstaller()
    {
        string json = Get("https://meta.fabricmc.net/v2/versions/installer", 15000);
        var m = Regex.Match(json, "\"version\"\\s*:\\s*\"([^\"]+)\"[^}]*\"stable\"\\s*:\\s*true");
        if (!m.Success) m = Regex.Match(json, "\"version\":\"([^\"]+)\"");
        return m.Success ? m.Groups[1].Value : "1.0.1";
    }

    public static List<string> QuiltGames()
    {
        string json = Get("https://meta.quiltmc.org/v3/versions/game", 15000);
        var list = new List<string>();
        foreach (Match m in Regex.Matches(json, "\"version\"\\s*:\\s*\"([^\"]+)\"\\s*,\\s*\"stable\"\\s*:\\s*true"))
            list.Add(m.Groups[1].Value);
        return list;
    }

    public static List<string> QuiltLoaders()
    {
        string json = Get("https://meta.quiltmc.org/v3/versions/loader", 15000);
        var list = new List<string>();
        foreach (Match m in Regex.Matches(json, "\"version\"\\s*:\\s*\"([^\"]+)\""))
        {
            string v = m.Groups[1].Value;
            if (v.Contains("-")) continue;
            if (!list.Contains(v)) list.Add(v);
        }
        return list;
    }
}

class LoaderForm : Panel
{
    public Action OnConfirm, OnCancel;
    public Action<string, string> OnMods;
    public string Loader = "forge";
    public string Mc = "1.12.2";
    public string LoaderVer = "14.23.5.2859";
    public int MemGb = 4;
    public bool CopyExtra = false;
    public string SrcDir = "";
    public string LoginMode = "offline";
    public string Yggdrasil = "https://littleskin.cn/api/yggdrasil";
    public string NetMode = "none";
    public string NetPath = "";

    PillGroup loaderSeg;
    PillGroup netSeg;
    PillGroup loginSeg;
    ChipLabel loginHint;
    Combo mcBox = new Combo();
    Combo verBox = new Combo();
    Stepper memStep = new Stepper();
    Field yggField = new Field();
    Field netPathField = new Field();
    Field srcField = new Field();
    SoftBtn netPathBtn;
    SoftBtn srcBtn;
    CheckLine copyChk;
    ChipLabel netTip;
    ChipLabel skinTip;
    SoftBtn skinPackBtn;
    SoftBtn skinPageBtn;
    SoftBtn skinCopyBtn;
    ChipLabel netPathLbl;
    ChipLabel tip;
    string baseDir = "";
    string lastNet = "none";
    string current = "";
    Dictionary<string, List<string>> cache = new Dictionary<string, List<string>>();

    public LoaderForm() : this("") { }

    public LoaderForm(string srvDir)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = UI.Bg;
        baseDir = srvDir;
        Size = new Size(620, 830);

        var c1 = new Card();
        c1.SetBounds(28, 90, 564, 166);
        c1.Controls.Add(UI.L("加载器", 24, 16, UI.F8, UI.Sub, UI.CardBg));
        loaderSeg = new PillGroup("Forge", "NeoForge", "Fabric", "Quilt");
        loaderSeg.SetBounds(24, 42, 516, 36);
        loaderSeg.SelectedChanged += (s, e) => LoadVersions();
        c1.Controls.Add(loaderSeg);
        c1.Controls.Add(UI.L("MC 版本", 24, 92, UI.F8, UI.Sub, UI.CardBg));
        mcBox.SetBounds(24, 114, 170, 36);
        mcBox.SelectedIndexChanged += (s, e) => FillLoaderVers();
        c1.Controls.Add(mcBox);
        c1.Controls.Add(UI.L("加载器版本", 210, 92, UI.F8, UI.Sub, UI.CardBg));
        verBox.SetBounds(210, 114, 190, 36);
        c1.Controls.Add(verBox);
        c1.Controls.Add(UI.L("内存 (GB)", 416, 92, UI.F8, UI.Sub, UI.CardBg));
        memStep.SetBounds(416, 114, 124, 36);
        memStep.Minimum = 1;
        memStep.Maximum = 16;
        memStep.Value = 4;
        c1.Controls.Add(memStep);

        var c2 = new Card();
        c2.SetBounds(28, 264, 564, 214);
        c2.Controls.Add(UI.L("登录方式", 24, 16, UI.F8, UI.Sub, UI.CardBg));
        loginSeg = new PillGroup("离线登录", "第三方账号", "离线 + 皮肤");
        loginSeg.SetBounds(24, 42, 516, 36);
        loginSeg.SelectedChanged += (s, e) => UpdateLoginUI();
        c2.Controls.Add(loginSeg);
        c2.Controls.Add(UI.L("皮肤站地址", 24, 92, UI.F8, UI.Sub, UI.CardBg));
        yggField.SetBounds(104, 86, 436, 36);
        yggField.Text = "https://littleskin.cn/api/yggdrasil";
        c2.Controls.Add(yggField);
        loginHint = UI.L("", 24, 132, UI.F8, UI.Sub, UI.CardBg);
        c2.Controls.Add(loginHint);

        skinTip = UI.L("客户端皮肤包 zip（直接发朋友，解压进 mods）", 24, 166, UI.F8, UI.Sub, UI.CardBg);
        c2.Controls.Add(skinTip);
        skinPackBtn = new SoftBtn("打开包", SoftBtn.Kind.Soft, UI.CardBg);
        skinPackBtn.SetBounds(300, 160, 74, 30);
        skinPackBtn.Click += (s, e) => OpenSkinPack();
        c2.Controls.Add(skinPackBtn);
        skinPageBtn = new SoftBtn("下载页", SoftBtn.Kind.Secondary, UI.CardBg);
        skinPageBtn.SetBounds(382, 160, 74, 30);
        skinPageBtn.Click += (s, e) => { try { Process.Start("https://www.mcmod.cn/download/883.html"); } catch { } };
        c2.Controls.Add(skinPageBtn);
        skinCopyBtn = new SoftBtn("复制说明", SoftBtn.Kind.Secondary, UI.CardBg);
        skinCopyBtn.SetBounds(464, 160, 76, 30);
        skinCopyBtn.Click += (s, e) => CopySkinText();
        c2.Controls.Add(skinCopyBtn);

        var c3 = new Card();
        c3.SetBounds(28, 486, 564, 168);
        c3.Controls.Add(UI.L("联机软件（可选）", 24, 16, UI.F8, UI.Sub, UI.CardBg));
        netSeg = new PillGroup("不用", "陶瓦联机", "Campfire", "红石联机");
        netSeg.SetBounds(24, 42, 516, 36);
        netSeg.SelectedChanged += (s, e) => UpdateNetUI();
        c3.Controls.Add(netSeg);

        netPathLbl = UI.L("下载位置：", 24, 88, UI.F8, UI.Sub, UI.CardBg);
        c3.Controls.Add(netPathLbl);
        netPathField.SetBounds(104, 82, 346, 36);
        c3.Controls.Add(netPathField);
        netPathBtn = new SoftBtn("选择", SoftBtn.Kind.Soft, UI.CardBg);
        netPathBtn.SetBounds(458, 82, 82, 36);
        netPathBtn.Click += (s, e) => PickNetPath();
        c3.Controls.Add(netPathBtn);

        netTip = UI.L("", 24, 128, UI.F8, UI.Sub, UI.CardBg);
        c3.Controls.Add(netTip);

        var c4 = new Card();
        c4.SetBounds(28, 662, 564, 90);
        copyChk = new CheckLine("同时复制现有服务端的 mods / config");
        copyChk.SetBounds(24, 4, 400, 30);
        copyChk.Click += (s, e) =>
        {
            srcField.Enabled = copyChk.Checked;
            srcBtn.Enabled = copyChk.Checked;
        };
        c4.Controls.Add(copyChk);

        var modBtn = new SoftBtn("搜索服务器模组", SoftBtn.Kind.Soft, UI.CardBg);
        modBtn.SetBounds(430, 0, 130, 32);
        modBtn.Click += (s, e) =>
        {
            string ver = mcBox.SelectedItem;
            string ldr = CurrentLoader();
            if (OnMods != null) OnMods(string.IsNullOrEmpty(ver) ? "1.12.2" : ver, ldr);
        };
        c4.Controls.Add(modBtn);
        srcField.SetBounds(24, 42, 372, 36);
        srcField.Text = @"D:\服务器";
        srcField.Enabled = false;
        c4.Controls.Add(srcField);
        srcBtn = new SoftBtn("浏览", SoftBtn.Kind.Secondary, UI.CardBg);
        srcBtn.SetBounds(404, 42, 136, 36);
        srcBtn.Enabled = false;
        srcBtn.Click += (s, e) =>
        {
            using (var d = new FolderBrowserDialog())
            {
                d.Description = "选择现有服务端目录";
                if (Directory.Exists(srcField.Text)) d.SelectedPath = srcField.Text;
                if (d.ShowDialog() == DialogResult.OK) srcField.Text = d.SelectedPath;
            }
        };
        c4.Controls.Add(srcBtn);

        tip = UI.Chip("自动下载安装器并安装，最后生成「开始.bat」", 30, 772, UI.F8, UI.Sub);

        cancelBtnSetup();
        var ok = new SoftBtn("开始安装", SoftBtn.Kind.Primary, UI.Bg);
        ok.SetBounds(470, 764, 138, 44);
        ok.Click += (s, e) => OnOk();

        Controls.AddRange(new Control[] { c1, c2, c3, c4, tip, ok, cancelBtn });

        UpdateLoginUI();
        UpdateNetUI();

        var cl = Environment.GetCommandLineArgs();
        if (cl.Length > 2 && cl[1] == "/params")
        {
            if (cl[2] == "third") loginSeg.SelectedIndex = 1;
            else if (cl[2] == "both") loginSeg.SelectedIndex = 2;
            else if (cl[2] == "taowa") netSeg.SelectedIndex = 1;
            else if (cl[2] == "campfire") netSeg.SelectedIndex = 2;
            else if (cl[2] == "redstone") netSeg.SelectedIndex = 3;
        }

    }

    public void StartLoad()
    {
        LoadVersions();
        var a = Environment.GetCommandLineArgs();
        if (Array.IndexOf(a, "/combotest") >= 0) mcBox.ShowPopup();
    }

    SoftBtn cancelBtn;

    void cancelBtnSetup()
    {
        cancelBtn = new SoftBtn("取消", SoftBtn.Kind.Secondary, UI.Bg);
        cancelBtn.SetBounds(372, 764, 88, 44);
        cancelBtn.Click += (s, e) => { if (OnCancel != null) OnCancel(); };
    }

    void PickNetPath()
    {
        int mode = netSeg.SelectedIndex;
        if (mode == 2)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "程序|*.exe|所有文件|*.*";
                if (File.Exists(netPathField.Text)) ofd.InitialDirectory = Path.GetDirectoryName(netPathField.Text);
                else if (File.Exists(@"D:\Campfire\Campfire.exe")) ofd.InitialDirectory = @"D:\Campfire";
                if (ofd.ShowDialog(this) == DialogResult.OK) netPathField.Text = ofd.FileName;
            }
            return;
        }
        using (var fbd = new FolderBrowserDialog())
        {
            fbd.Description = "选择联机工具的下载位置（请选 D 盘）";
            fbd.ShowNewFolderButton = true;
            try
            {
                if (Directory.Exists(netPathField.Text)) fbd.SelectedPath = netPathField.Text;
                else fbd.SelectedPath = "D:\\";
            }
            catch { }
            if (fbd.ShowDialog(this) != DialogResult.OK) return;
            if (fbd.SelectedPath.StartsWith("C:", StringComparison.OrdinalIgnoreCase))
                MessageBox.Show("联机工具请放在 D 盘，C 盘不放这些文件。");
            else
                netPathField.Text = fbd.SelectedPath;
                netTip.Text = "已选下载位置：" + fbd.SelectedPath + "（会自动记住）";
        }
    }

    string SkinPackDir()
    {
        string root = string.IsNullOrEmpty(baseDir) ? @"D:\服务器" : baseDir;
        return Path.Combine(root, "客户端皮肤mod");
    }

    void OpenSkinPack()
    {
        string d = SkinPackDir();
        if (Directory.Exists(d)) { try { Process.Start("explorer.exe", "\"" + d + "\""); } catch { } return; }
        MessageBox.Show("装完之后才会在这里生成：\n" + d + "\n\n里面就是给朋友的皮肤包。");
    }

    void CopySkinText()
    {
        string mc = mcBox.SelectedItem == null ? "1.12.2" : mcBox.SelectedItem;
        string ld = CurrentLoader();
        string site = yggField.Text.Trim();
        if (site.Length == 0) site = "https://littleskin.cn/api/yggdrasil";
        var sb = new StringBuilder();
        sb.AppendLine("【" + mc + " · " + ld + " 服务器 上服前准备】");
        sb.AppendLine("1. 客户端装同版本 " + ld + "（" + mc + "）");
        sb.AppendLine("2. 下载万用皮肤补丁 CustomSkinLoader：https://www.mcmod.cn/download/883.html");
        sb.AppendLine("3. 把 CustomSkinLoader_Universal-*.jar 放进 .minecraft\\mods");
        sb.AppendLine("4. 皮肤站：https://littleskin.cn （上传皮肤，进服自动显示）");
        sb.AppendLine("5. 服务器皮肤站地址：" + site);
        sb.AppendLine("6. 离线 / 第三方账号都能进，装了上面的 mod 才有皮肤");
        sb.AppendLine("7. 现成的皮肤包（jar + 配置 + 说明，解压即用）：服务器目录\\客户端皮肤mod\\给朋友的皮肤包.zip");
        try
        {
            Clipboard.SetText(sb.ToString());
            tip.Text = "说明和链接已复制，直接发给朋友";
        }
        catch { MessageBox.Show("复制失败，可以手动复制：\n\n" + sb.ToString()); }
    }

    void UpdateLoginUI()
    {
        int i = loginSeg.SelectedIndex;
        yggField.Enabled = i >= 1;
        bool skinOn = i >= 1;
        skinTip.Text = skinOn
            ? "客户端皮肤包 zip（直接发朋友，解压进 mods）"
            : "选『第三方账号』或『离线 + 皮肤』后，这里会出现给朋友的皮肤包";
        skinPackBtn.Visible = skinOn;
        skinPageBtn.Visible = skinOn;
        skinCopyBtn.Visible = skinOn;
        if (i == 1) loginHint.Text = "必须用皮肤站账号登录，离线玩家进不来";
        else if (i == 2) loginHint.Text = "进服无门槛，客户端装皮肤 mod 后皮肤照显示";
        else loginHint.Text = "谁都能进，不用账号，皮肤是默认的 Steve / Alex";
    }

    static string NetKey(int mode)
    {
        if (mode == 1) return "net_taowa.txt";
        if (mode == 2) return "net_campfire.txt";
        if (mode == 3) return "net_redstone.txt";
        return "";
    }

    string SavedNetPath(int mode)
    {
        string k = NetKey(mode);
        if (k.Length == 0) return "";
        try
        {
            string p2 = UI.StorePath(k);
            if (!File.Exists(p2)) return "";
            string v = File.ReadAllText(p2, Encoding.UTF8).Trim();
            if (mode == 2) return File.Exists(v) ? v : "";
            return Directory.Exists(v) ? v : "";
        }
        catch { return ""; }
    }

    void SaveNetPath(int mode, string p2)
    {
        string k = NetKey(mode);
        if (k.Length == 0 || string.IsNullOrEmpty(p2)) return;
        try
        {
            Directory.CreateDirectory(UI.StoreDir);
            File.WriteAllText(UI.StorePath(k), p2, Encoding.UTF8);
        }
        catch { }
    }

    string DefaultNetPath(int mode)
    {
        string saved = SavedNetPath(mode);
        if (saved.Length > 0) return saved;
        string root = string.IsNullOrEmpty(baseDir) ? @"D:\服务器" : baseDir;
        if (mode == 1) return Path.Combine(root, "联机工具", "陶瓦联机");
        if (mode == 3) return Path.Combine(root, "联机工具", "红石联机mod");
        if (mode == 2) return @"D:\Campfire\Campfire.exe";
        return "";
    }

    void UpdateNetUI()
    {
        int mode = netSeg.SelectedIndex;
        bool needPath = mode != 0;
        netPathField.Enabled = needPath;
        netPathBtn.Enabled = needPath;
        netPathLbl.Enabled = needPath;

        string key = mode.ToString();
        if (key != lastNet)
        {
            netPathField.Text = needPath ? DefaultNetPath(mode) : "";
            lastNet = key;
        }

        netPathLbl.Text = mode == 2 ? "程序路径：" : "下载位置：";

        if (mode == 1)
            netTip.Text = "自动下载陶瓦联机（Terracotta 官方版）并解压到你选的位置";
        else if (mode == 3)
            netTip.Text = "红石联机是客户端 mod，会按所选 MC 版本下载到你选的位置";
        else if (mode == 2)
            netTip.Text = "需要指定 Campfire.exe；会放入「一键开服联机.exe」双击自动开服再建房";
        else
            netTip.Text = "不安装联机软件，只做服务端";
    }

    string CurrentLoader()
    {
        int i = loaderSeg.SelectedIndex;
        if (i == 1) return "neoforge";
        if (i == 2) return "fabric";
        if (i == 3) return "quilt";
        return "forge";
    }

    void LoadVersions()
    {
        current = CurrentLoader();
        Cursor = Cursors.WaitCursor;
        mcBox.Items.Clear();
        verBox.Items.Clear();
        try
        {
            if (current == "forge")
            {
                var f = Web.ForgeMaven();
                var keys = new List<string>(f.Keys);
                keys.Sort((a, b) => CompareVer(b, a));
                foreach (var k in keys) mcBox.Items.Add(k);
                _forge = f;
                SafeSelect(mcBox, "1.12.2");
            }
            else if (current == "neoforge")
            {
                var f = Web.NeoForgeMaven();
                var keys = new List<string>(f.Keys);
                keys.Sort((a, b) => CompareVer(b, a));
                foreach (var k in keys) mcBox.Items.Add(k);
                _neoforge = f;
                SafeSelect(mcBox, "1.21.1");
            }
            else if (current == "fabric")
            {
                _games = Web.FabricGames();
                _loaderVers = Web.FabricLoaders();
                if (_games.Count == 0) _games = FallbackGames();
                if (_loaderVers.Count == 0) _loaderVers = new List<string> { "0.16.9" };
                foreach (var g in _games) mcBox.Items.Add(g);
                SafeSelect(mcBox, "1.12.2");
            }
            else
            {
                _games = Web.QuiltGames();
                _loaderVers = Web.QuiltLoaders();
                if (_games.Count == 0) _games = FallbackGames();
                if (_loaderVers.Count == 0) _loaderVers = new List<string> { "0.26.0" };
                foreach (var g in _games) mcBox.Items.Add(g);
                SafeSelect(mcBox, "1.20.1");
            }
            mcBox.Invalidate();
        }
        catch (Exception ex)
        {
            tip.Text = "获取版本列表失败：" + ex.Message;
        }
        Cursor = Cursors.Default;
    }

    Dictionary<string, List<string>> _forge;
    Dictionary<string, List<string>> _neoforge;
    List<string> _games;
    List<string> _loaderVers;

    static void SafeSelect(Combo cb, string prefer)
    {
        if (cb.Items.Count == 0) return;
        int i = cb.Items.IndexOf(prefer);
        cb.SelectedIndex = i >= 0 ? i : 0;
    }

    static List<string> FallbackGames()
    {
        return new List<string> { "1.21.1", "1.20.4", "1.20.1", "1.19.4", "1.19.2", "1.18.2", "1.17.1", "1.16.5", "1.15.2", "1.14.4", "1.12.2", "1.8.9" };
    }

    void FillLoaderVers()
    {
        verBox.Items.Clear();
        string mc = mcBox.SelectedItem;
        if (mc == null) return;
        try
        {
            if (current == "forge")
            {
                List<string> l;
                if (_forge != null && _forge.TryGetValue(mc, out l))
                {
                    l = new List<string>(l);
                    l.Sort((a, b) => CompareVer(a, b));
                    l.Reverse();
                    foreach (var x in l) verBox.Items.Add(x);
                }
            }
            else if (current == "neoforge")
            {
                List<string> l;
                if (_neoforge != null && _neoforge.TryGetValue(mc, out l))
                {
                    var c = new List<string>(l);
                    c.Sort((a, b) => CompareVer(a, b));
                    c.Reverse();
                    foreach (var x in c) verBox.Items.Add(x);
                }
            }
            else
            {
                if (_loaderVers != null)
                    foreach (var x in _loaderVers) verBox.Items.Add(x);
            }
            if (verBox.Items.Count > 0) verBox.SelectedIndex = 0;
            else verBox.SelectedIndex = -1;
        }
        catch { }
    }

    public static int CompareVer(string a, string b)
    {
        var pa = a.Split('.');
        var pb = b.Split('.');
        for (int i = 0; i < 4; i++)
        {
            int na = 0, nb = 0;
            if (i < pa.Length) int.TryParse(pa[i], out na);
            if (i < pb.Length) int.TryParse(pb[i], out nb);
            if (na != nb) return na < nb ? -1 : 1;
        }
        return 0;
    }

    void OnOk()
    {
        Loader = current;
        Mc = mcBox.SelectedItem;
        LoaderVer = verBox.SelectedItem;
        MemGb = memStep.Value;
        CopyExtra = copyChk.Checked;
        SrcDir = srcField.Text;
        LoginMode = loginSeg.SelectedIndex == 1 ? "third" : (loginSeg.SelectedIndex == 2 ? "both" : "offline");
        Yggdrasil = string.IsNullOrEmpty(yggField.Text.Trim()) ? "https://littleskin.cn/api/yggdrasil" : yggField.Text.Trim();
        int nm = netSeg.SelectedIndex;
        NetMode = nm == 1 ? "taowa" : (nm == 2 ? "campfire" : (nm == 3 ? "redstone" : "none"));
        NetPath = netPathField.Text.Trim();
        if (NetMode != "none") SaveNetPath(nm, NetPath);
        if (LoginMode != "offline" && !Yggdrasil.StartsWith("http"))
        {
            MessageBox.Show("皮肤站地址要以 http 开头，例如 https://littleskin.cn/api/yggdrasil");
            return;
        }
        if (string.IsNullOrEmpty(Mc)) { MessageBox.Show("请选择 MC 版本"); return; }
        if (string.IsNullOrEmpty(LoaderVer)) { MessageBox.Show("请选择加载器版本"); return; }
        if (OnConfirm != null) OnConfirm();
    }
}
class InstallForm : Panel
{
    public Action OnClose;
    string dir, loader, mc, lver, srcDir;
    int memGb;
    bool copyExtra;
    string loginMode = "offline";
    string ygg = "https://littleskin.cn/api/yggdrasil";
    string netMode = "none";
    string netPath = "";

    LogView log = new LogView();
    ThinBar bar = new ThinBar();
    ChipLabel status;
    string javaPath = "";
    public bool previewOnly = false;

    public InstallForm(string d, LoaderForm o)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = UI.Bg;
        dir = d; loader = o.Loader; mc = o.Mc; lver = o.LoaderVer; memGb = o.MemGb; copyExtra = o.CopyExtra; srcDir = o.SrcDir;
        loginMode = o.LoginMode; ygg = o.Yggdrasil;
        netMode = o.NetMode; netPath = o.NetPath;

        Size = new Size(780, 560);

        var card = new Card();
        card.SetBounds(28, 96, 724, 396);

        status = UI.L("准备中…", 24, 18, UI.F9, UI.Ink, UI.CardBg);
        bar.SetBounds(24, 48, 676, 8);
        log.SetBounds(24, 74, 676, 296);

        card.Controls.AddRange(new Control[] { status, bar, log });

        var bOpen = new SoftBtn("打开文件夹", SoftBtn.Kind.Secondary, UI.Bg);
        bOpen.SetBounds(504, 508, 122, 44);
        bOpen.Click += (s, e) => { try { Process.Start("explorer.exe", "\"" + dir + "\""); } catch { } };

        var bClose = new SoftBtn("关闭", SoftBtn.Kind.Primary, UI.Bg);
        bClose.SetBounds(636, 508, 116, 44);
        bClose.Click += (s, e) => { if (OnClose != null) OnClose(); };

        Controls.AddRange(new Control[] { card, bOpen, bClose });

        HandleCreated += (s, e) =>
        {
            if (previewOnly)
            {
                Log("安装位置：" + dir);
                Log("加载器：forge  版本：14.23.5.2864  MC：1.12.2");
                Log("使用 Java：D:\\meixiyuan\\meta\\java_versions\\mojang-jre-legacy\\javaw.exe");
                Log("下载 https://maven.minecraftforge.net/.../forge-1.12.2-14.23.5.2864-installer.jar");
                Stat("执行安装器 --installServer（耗时较长，请等）…");
                Prog(35);
                return;
            }
            ThreadPool.QueueUserWorkItem(_ => Run());
        };
    }
    void Log(string s)
    {
        try
        {
            if (silent) { silentLog.AppendLine("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + s); try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "srv_install_log.txt"), silentLog.ToString(), Encoding.UTF8); } catch { } return; }
            if (InvokeRequired) { BeginInvoke(new Action<string>(Log), s); return; }
            log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + s + "\r\n");
        }
        catch { }
    }

    public bool silent = false;
    StringBuilder silentLog = new StringBuilder();

    public void RunSilent()
    {
        silent = true;
        Run();
        try { File.WriteAllText(Path.Combine(Path.GetTempPath(), "srv_install_log.txt"), silentLog.ToString(), Encoding.UTF8); } catch { }
    }

    void Stat(string s)
    {
        try
        {
            if (silent) return;
            if (InvokeRequired) { BeginInvoke(new Action<string>(Stat), s); return; }
            status.Text = s;
        }
        catch { }
    }

    void Prog(int p)
    {
        try
        {
            if (silent) return;
            if (InvokeRequired) { BeginInvoke(new Action<int>(Prog), p); return; }
            bar.Value = Math.Max(0, Math.Min(100, p));
        }
        catch { }
    }

    void Download(string url, string file)
    {
        Log("下载 " + url);
        var req = (HttpWebRequest)WebRequest.Create(url);
        req.UserAgent = "Mozilla/5.0";
        req.Timeout = 60000;
        req.ReadWriteTimeout = 60000;
        try { req.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate; } catch { }
        using (var resp = req.GetResponse())
        using (var s = resp.GetResponseStream())
        using (var f = new FileStream(file, FileMode.Create, FileAccess.Write))
        {
            long total = resp.ContentLength;
            byte[] buf = new byte[81920];
            long read = 0;
            int n;
            int lastPct = -1;
            while ((n = s.Read(buf, 0, buf.Length)) > 0)
            {
                f.Write(buf, 0, n);
                read += n;
                if (total > 0)
                {
                    int pct = (int)(read * 100 / total);
                    if (pct != lastPct) { lastPct = pct; Prog(pct); }
                }
            }
        }
        Log("完成 " + Path.GetFileName(file) + " (" + (new FileInfo(file).Length / 1024) + " KB)");
    }
    void Run()
    {
        try
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            Log("安装位置：" + dir);
            Log("加载器：" + loader + "  版本：" + lver + "  MC：" + mc);
            Prog(2);

            int need = NeedJavaMajor();
            Stat("查找 Java（需要 " + need + "+）…");
            javaPath = FindJava(need);
            Log(javaPath == null ? "警告：未找到合适 Java，可能失败" : "使用 Java：" + javaPath);
            Prog(6);

            if (loader == "forge" || loader == "neoforge")
            {
                string ver = loader == "forge" ? mc + "-" + lver : lver;
                string url = loader == "forge"
                    ? "https://maven.minecraftforge.net/net/minecraftforge/forge/" + ver + "/forge-" + ver + "-installer.jar"
                    : "https://maven.creeperhost.net/net/neoforged/neoforge/" + lver + "/neoforge-" + lver + "-installer.jar";
                string file = Path.Combine(dir, Path.GetFileName(url).Replace(":%2F", ""));
                file = Path.Combine(dir, loader == "forge" ? "forge-" + ver + "-installer.jar" : "neoforge-" + lver + "-installer.jar");
                if (!File.Exists(file)) Download(url, file); else Log("安装器已存在，跳过下载");
                Prog(50);

                Stat("执行安装器 --installServer（耗时较长，请等）…");
                RunJava("-jar \"" + file + "\" --installServer", dir);
                Prog(80);
                WriteStartBat(ver);
            }
            else if (loader == "fabric")
            {
                string inst = Web.FabricInstaller();
                string url = "https://meta.fabricmc.net/v2/versions/loader/" + mc + "/" + lver + "/" + inst + "/server/jar";
                string file = Path.Combine(dir, "fabric-server-launch.jar");
                Download(url, file);
                Prog(80);
                WriteBatSimple("fabric-server-launch.jar");
            }
            else
            {
                Stat("下载 Quilt 安装器…");
                string file = Path.Combine(dir, "quilt-installer.jar");
                Download("https://quiltmc.org/api/v1/download-latest-installer/java-universal", file);
                Prog(55);
                Stat("安装 Quilt 服务端…");
                RunJava("install server \"" + dir + "\" " + lver + " --download-server", dir);
                Prog(80);
                if (File.Exists(Path.Combine(dir, "quilt-server-launch.jar"))) WriteBatSimple("quilt-server-launch.jar");
                else Log("警告：没找到 quilt-server-launch.jar，请查看上面的安装输出");
            }

            string eula = Path.Combine(dir, "eula.txt");
            if (!File.Exists(eula))
                File.WriteAllText(eula, "#By changing the setting below to TRUE you are indicating your agreement to our EULA (https://aka.ms/MinecraftEULA).\r\neula=true\r\n", Encoding.ASCII);
            Log("已写 eula.txt");

            string props = Path.Combine(dir, "server.properties");
            if (!File.Exists(props))
            {
                File.WriteAllText(props, "online-mode=false\r\nserver-port=25565\r\nmax-players=20\r\ndifficulty=2\r\nlevel-name=world\r\nmotd=A Minecraft Server\r\ngamemode=0\r\npvp=true\r\n", Encoding.Default);
                Log("已生成 server.properties");
            }
            SetProperty(props, "online-mode", loginMode == "third" ? "true" : "false");
            Log("登录方式：" + (loginMode == "third" ? "第三方登录（online-mode=true，只认 " + ygg + " 的账号）" : (loginMode == "both" ? "离线登录 + 第三方皮肤（online-mode=false）" : "离线登录（online-mode=false）")));

            if (loginMode == "third")
            {
                Stat("下载 authlib-injector…");
                string aj = Path.Combine(dir, "authlib-injector.jar");
                if (!File.Exists(aj)) Download(AuthlibUrl(), aj);
                else Log("authlib-injector.jar 已存在，跳过");
            }
            else if (loginMode == "both")
            {
                Stat("准备客户端皮肤包…");
                PrepareSkinPack();
            }

            if (netMode != "none") PrepareNetTool();

            if (copyExtra) CopyExtraFiles();

            Prog(100);
            Stat("完成");
            Log("=== 安装完成，双击「开始.bat」启动 ===");
            if (!silent)
            {
                if (InvokeRequired) BeginInvoke(new Action(Done)); else Done();
            }
        }
        catch (Exception ex)
        {
            Log("错误：" + ex.Message);
            try { BeginInvoke(new Action(() => MessageBox.Show("安装失败：\r\n" + ex.Message, "出错", MessageBoxButtons.OK, MessageBoxIcon.Error))); }
            catch { }
        }
    }

    void Done()
    {
        Stat("安装完成 · 点「打开文件夹」看看，双击「开始.bat」启动");
    }

    int NeedJavaMajor()
    {
        return Web.JavaMajorFor(mc);
    }

    static int ParseJavaVer(string s)
    {
        var m = Regex.Match(s, "version \"(\\d+)(\\.(\\d+))?");
        if (!m.Success) return 0;
        int a;
        if (!int.TryParse(m.Groups[1].Value, out a)) return 0;
        if (a == 1)
        {
            int b = 0;
            if (m.Groups[3].Success) int.TryParse(m.Groups[3].Value, out b);
            return b;
        }
        return a;
    }

    static int JavaMajorOf(string exe)
    {
        try
        {
            var psi = new ProcessStartInfo(exe, "-version");
            psi.RedirectStandardError = true; psi.RedirectStandardOutput = true;
            psi.UseShellExecute = false; psi.CreateNoWindow = true;
            using (var p = Process.Start(psi))
            {
                string s = p.StandardError.ReadToEnd();
                p.WaitForExit(6000);
                return ParseJavaVer(s);
            }
        }
        catch { return 0; }
    }

    public static int JavaMajorOfPublic(string exe) { return JavaMajorOf(exe); }
    public static string FindJava(int need)
    {
        var cands = new List<string>();
        try
        {
            string jh = Environment.GetEnvironmentVariable("JAVA_HOME");
            if (!string.IsNullOrEmpty(jh)) cands.Add(Path.Combine(jh, @"bin\java.exe"));
        }
        catch { }
        cands.Add("java");
        foreach (var root in new string[] { @"D:\meixiyuan\meta\java_versions", @"C:\Program Files\Java", @"C:\Program Files (x86)\Java", @"D:\Program Files\Java", @"C:\Program Files\Eclipse Adoptium" })
        {
            try
            {
                if (!Directory.Exists(root)) continue;
                foreach (var d in Directory.GetDirectories(root))
                    foreach (var sub in new string[] { @"bin\java.exe", @"\bin\java.exe" })
                    {
                        string j = Path.Combine(d, sub.TrimStart('\\'));
                        if (File.Exists(j) && !cands.Contains(j)) cands.Add(j);
                    }
            }
            catch { }
        }

        string best = null; int bestMajor = 0;
        foreach (var c in cands)
        {
            if (c != "java" && !File.Exists(c)) continue;
            int mj = JavaMajorOf(c);
            if (mj < need) continue;
            if (mj == need) return c;
            if (best == null || mj < bestMajor) { best = c; bestMajor = mj; }
        }
        return best;
    }

    void RunJava(string args, string workdir)
    {
        string exe = string.IsNullOrEmpty(javaPath) ? "java" : javaPath;
        Log("执行：" + exe + " " + args);
        var psi = new ProcessStartInfo(exe, args);
        psi.WorkingDirectory = workdir;
        psi.UseShellExecute = false;
        psi.RedirectStandardOutput = true; psi.RedirectStandardError = true;
        psi.CreateNoWindow = true;
        using (var p = new Process())
        {
            p.StartInfo = psi;
            p.OutputDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) Log("  " + e.Data); };
            p.ErrorDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) Log("  " + e.Data); };
            p.Start();
            p.BeginOutputReadLine(); p.BeginErrorReadLine();
            p.WaitForExit();
            Log("退出码：" + p.ExitCode);
        }
    }

    void WriteStartBat(string ver)
    {
        string exe = string.IsNullOrEmpty(javaPath) ? "java" : javaPath;
        int xms = Math.Max(1, memGb / 2);
        var sb = new StringBuilder();
        sb.AppendLine("@echo off");
        sb.AppendLine("cd /d %~dp0");

        bool modern = loader == "neoforge" || IsModernMc();
        if (modern)
        {
            string argsFile = loader == "forge"
                ? @"libraries\net\minecraftforge\forge\" + ver + @"\win_args.txt"
                : @"libraries\net\neoforged\neoforge\" + ver + @"\win_args.txt";
            string jvm = Path.Combine(dir, "user_jvm_args.txt");
            if (!File.Exists(jvm)) File.WriteAllText(jvm, "-Xmx" + memGb + "G -Xms" + xms + "G\r\n", Encoding.ASCII);
            sb.AppendLine("\"" + exe + "\" " + JaPrefix() + "@user_jvm_args.txt @\"" + argsFile + "\" nogui");
        }
        else
        {
            string jar = FindForgeJar(ver);
            sb.AppendLine("\"" + exe + "\" " + JaPrefix() + "-Xmx" + memGb + "G -Xms" + xms + "G -jar \"" + Path.GetFileName(jar) + "\" nogui");
        }
        sb.AppendLine("pause");
        string bat = Path.Combine(dir, "开始.bat");
        File.WriteAllText(bat, sb.ToString(), Encoding.Default);
        Log("已生成：" + bat);
    }

    void WriteBatSimple(string jarName)
    {
        string exe = string.IsNullOrEmpty(javaPath) ? "java" : javaPath;
        int xms = Math.Max(1, memGb / 2);
        var sb = new StringBuilder();
        sb.AppendLine("@echo off");
        sb.AppendLine("cd /d %~dp0");
        sb.AppendLine("\"" + exe + "\" " + JaPrefix() + "-Xmx" + memGb + "G -Xms" + xms + "G -jar \"" + jarName + "\" nogui");
        sb.AppendLine("pause");
        string bat = Path.Combine(dir, "开始.bat");
        File.WriteAllText(bat, sb.ToString(), Encoding.Default);
        Log("已生成：" + bat);
    }

    string JaPrefix()
    {
        if (loginMode != "third") return "";
        return "-javaagent:authlib-injector.jar=" + ygg + " ";
    }

    static string AuthlibUrl()
    {
        try
        {
            string json = Web.Get("https://authlib-injector.yushi.moe/artifact/latest.json", 15000);
            var m = Regex.Match(json, "\"download_url\"\\s*:\\s*\"([^\"]+)\"");
            if (m.Success) return m.Groups[1].Value;
        }
        catch { }
        return "https://authlib-injector.yushi.moe/artifact/56/authlib-injector-1.2.8.jar";
    }

    static void SetProperty(string file, string key, string val)
    {
        var lines = new List<string>();
        if (File.Exists(file)) lines.AddRange(File.ReadAllLines(file, Encoding.Default));
        bool found = false;
        for (int i = 0; i < lines.Count; i++)
        {
            if (lines[i].TrimStart().StartsWith(key + "=")) { lines[i] = key + "=" + val; found = true; }
        }
        if (!found) lines.Add(key + "=" + val);
        File.WriteAllLines(file, lines.ToArray(), Encoding.Default);
    }

    void PrepareSkinPack()
    {
        string pack = Path.Combine(dir, "客户端皮肤mod");
        Directory.CreateDirectory(pack);
        string jar = Path.Combine(pack, "CustomSkinLoader_Universal-15.1.jar");
        try
        {
            if (!File.Exists(jar))
            {
                string local = @"D:\服务器\客户端皮肤mod\CustomSkinLoader_Universal-15.1.jar";
                if (File.Exists(local)) File.Copy(local, jar, true);
                else Download("https://github.com/xfl03/MCCustomSkinLoader/releases/download/v15.1/CustomSkinLoader_Universal-15.1.jar", jar);
            }
            Log("客户端皮肤 mod：" + jar);
        }
        catch (Exception ex) { Log("皮肤 mod 准备失败：" + ex.Message); }

        string api = ygg.TrimEnd('/');
        string cfg = "{\r\n  \"version\": \"15.0\",\r\n  \"buildNumber\": 15,\r\n  \"loadlist\": [\r\n    {\r\n      \"name\": \"LittleSkin\",\r\n      \"type\": \"MojangAPI\",\r\n      \"apiRoot\": \"" + api + "/\",\r\n      \"sessionRoot\": \"" + api + "/sessionserver\"\r\n    }\r\n  ],\r\n  \"enableDynamicSkull\": true,\r\n  \"enableTransparentSkin\": true,\r\n  \"forceIgnoreHttpsCertificate\": false,\r\n  \"forceLoadAllTextures\": false,\r\n  \"enableCape\": true,\r\n  \"useLocalProfileCache\": true,\r\n  \"threadPoolSize\": 8,\r\n  \"enableLogStdOut\": false,\r\n  \"cacheExpiry\": 30,\r\n  \"forceUpdateSkull\": false\r\n}";
        File.WriteAllText(Path.Combine(pack, "CustomSkinLoader.json"), cfg, Encoding.UTF8);
        File.WriteAllText(Path.Combine(pack, "说明.txt"),
            "1. 把 CustomSkinLoader_Universal-15.1.jar 放进客户端 mods 文件夹\r\n" +
            "2. 把 CustomSkinLoader.json 放进客户端 Config 文件夹（没有就新建）\r\n" +
            "3. 皮肤按游戏名从皮肤站拉取，名字要和皮肤站上的角色名一致\r\n" +
            "4. 客户端要和服务器同一个 MC 版本 + 对应 Forge\r\n", Encoding.UTF8);
        try
        {
            string zip = Path.Combine(pack, "给朋友的皮肤包.zip");
            if (File.Exists(zip)) File.Delete(zip);
            using (var zs = new FileStream(zip, FileMode.Create))
            using (var za = new System.IO.Compression.ZipArchive(zs, System.IO.Compression.ZipArchiveMode.Create))
            {
                string[] names = new string[] { "CustomSkinLoader_Universal-15.1.jar", "CustomSkinLoader.json", "说明.txt" };
                foreach (var name in names)
                {
                    string src = Path.Combine(pack, name);
                    if (!File.Exists(src)) continue;
                    var entry = za.CreateEntry(name, System.IO.Compression.CompressionLevel.Optimal);
                    using (var es = entry.Open())
                    using (var fs = File.OpenRead(src))
                        fs.CopyTo(es);
                }
            }
            Log("已打包给朋友的皮肤包：" + zip);
        }
        catch (Exception ex) { Log("打包皮肤包失败：" + ex.Message); }

        Log("已生成客户端皮肤包：" + pack);
    }

    void RunProc(string exe, string args, string workdir)
    {
        Log("执行：" + exe + " " + args);
        var psi = new ProcessStartInfo(exe, args);
        if (!string.IsNullOrEmpty(workdir)) psi.WorkingDirectory = workdir;
        psi.UseShellExecute = false;
        psi.RedirectStandardOutput = true; psi.RedirectStandardError = true;
        psi.CreateNoWindow = true;
        using (var p = new Process())
        {
            p.StartInfo = psi;
            p.OutputDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) Log("  " + e.Data); };
            p.ErrorDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) Log("  " + e.Data); };
            p.Start();
            p.BeginOutputReadLine(); p.BeginErrorReadLine();
            p.WaitForExit();
            Log("退出码：" + p.ExitCode);
        }
    }

    string DownloadTerracotta(string customDir)
    {
        string exeDir = string.IsNullOrEmpty(customDir) ? Path.Combine(dir, "联机工具", "陶瓦联机") : customDir;
        Directory.CreateDirectory(exeDir);

        string exist = FindFirst(exeDir, "*.exe");
        if (exist != null) { Log("陶瓦联机已存在：" + exist); return exist; }
        Log("下载位置：" + exeDir);

        string url = null;
        try
        {
            string json = Web.Get("https://api.github.com/repos/burningtnt/Terracotta/releases/latest", 20000);
            var m = Regex.Match(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]*windows-x86_64-pkg\\.tar\\.gz)\"");
            if (m.Success) url = m.Groups[1].Value;
        }
        catch (Exception ex) { Log("查询最新版本失败：" + ex.Message); }
        if (url == null) url = "https://github.com/burningtnt/Terracotta/releases/download/v0.4.2/terracotta-0.4.2-windows-x86_64-pkg.tar.gz";

        string pkg = Path.Combine(exeDir, "terracotta.tar.gz");
        Download(url, pkg);
        try { RunProc("tar", "-xzf \"" + pkg + "\" -C \"" + exeDir + "\"", exeDir); }
        catch (Exception ex) { Log("解压失败：" + ex.Message); }
        try { if (File.Exists(pkg)) File.Delete(pkg); } catch { }

        string exe = FindFirst(exeDir, "*.exe");
        if (exe != null) { Log("陶瓦联机已就绪：" + exe); return exe; }
        Log("解压后没找到 exe，请手动打开 " + exeDir);
        return null;
    }

    string FindFirst(string root, string pattern)
    {
        try
        {
            var files = Directory.GetFiles(root, pattern, SearchOption.AllDirectories);
            return files.Length > 0 ? files[0] : null;
        }
        catch { return null; }
    }

    void DownloadRedstone(string customDir)
    {
        try
        {
            string json;
            try { json = Web.Get("https://mod.mcimirror.top/modrinth/v2/project/redstoneonline/version", 20000); }
            catch { json = Web.Get("https://api.modrinth.com/v2/project/redstoneonline/version", 20000); }
            string[] chunks = json.Split(new string[] { "},{" }, StringSplitOptions.None);
            foreach (var c in chunks)
            {
                if (c.IndexOf("\"" + mc + "\"", StringComparison.Ordinal) < 0) continue;
                var m = Regex.Match(c, "\"url\"\\s*:\\s*\"([^\"]+\\.jar)\"");
                if (!m.Success) continue;
                string d2 = string.IsNullOrEmpty(customDir) ? Path.Combine(dir, "联机工具", "红石联机mod") : customDir;
                Directory.CreateDirectory(d2);
                string f2 = Path.Combine(d2, Uri.UnescapeDataString(Path.GetFileName(m.Groups[1].Value)));
                Download(m.Groups[1].Value, f2);
                Log("红石联机 mod 已下载：" + f2 + "（放进客户端 mods 即可）");
                return;
            }
            Log("没找到适配 " + mc + " 的红石联机 mod（它只支持 1.20.1 及以上）");
        }
        catch (Exception ex) { Log("红石联机 mod 下载失败：" + ex.Message); }
    }

    static string FindCampfire()
    {
        string[] cand = new string[]
        {
            @"D:\Campfire\Campfire.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Campfire\Campfire.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Campfire\Campfire.exe")
        };
        foreach (string c in cand) { try { if (File.Exists(c)) return c; } catch { } }
        try
        {
            foreach (string d in Directory.GetDirectories(@"D:\"))
            {
                string c = Path.Combine(d, "Campfire.exe");
                if (File.Exists(c)) return c;
            }
        }
        catch { }
        return "";
    }

    // 一键开服联机.exe（便携版，放进服务器目录后双击即可开服+建房）
    const string OneClickExeB64 = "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V2luZG93cwBHZXRXaW5kb3dUaHJlYWRQcm9jZXNzSWQAU3lzdGVtLlRleHQAU3RyaW5nQnVpbGRlcgBHZXRXaW5kb3dUZXh0AEdldENsYXNzTmFtZQBGaW5kTWFpbldpbmRvdwAuY3RvcgBFdmVudEFyZ3MAT25TaG93bgBBY3Rpb24AVWkAU2V0U3RlcABGYWlsAFNldENsaXAAV29yawBSZWFkUG9ydABQb3J0T3BlbgBSdW5CYXQAU3lzdGVtLkNvbGxlY3Rpb25zLkdlbmVyaWMARGljdGlvbmFyeWAyAFNuYXBzaG90VGVybWluYWxzAE1pbmltaXplV25kAFNlcnZlclJlYWR5AFJlYWRTaGFyZWQATG9jYXRlQ2FtcGZpcmUARW5zdXJlQ2FtcGZpcmVQYXRoAEVuc3VyZUNhbXBmaXJlAEZvY3VzAFVJQXV0b21hdGlvbkNsaWVudABTeXN0ZW0uV2luZG93cy5BdXRvbWF0aW9uAEF1dG9tYXRpb25FbGVtZW50AFJvb3QARmluZABGaW5kQnV0dG9uAEludm9rZUVsAENyZWF0ZVJvb20AQ2FtcGZpcmVEaXIASW52b2tlAElBc3luY1Jlc3VsdABBc3luY0NhbGxiYWNrAEJlZ2luSW52b2tlAEVuZEludm9rZQBoAGNtZABjYgBsAHBpZABTeXN0ZW0uUnVudGltZS5JbnRlcm9wU2VydmljZXMAT3V0QXR0cmlidXRlAHMAbgBlAGEAc3RlcABkZXRhaWwAcmVhc29uAGFkdmljZQBwAG1zAGNvbnNvbGVXbmQAcGF0aAB0aW1lb3V0U2VjAHJvb3QAaWQAbmFtZXMAUGFyYW1BcnJheUF0dHJpYnV0ZQBlbABod25kAG9iamVjdABtZXRob2QAY2FsbGJhY2sAcmVzdWx0AFN5c3RlbS5SdW50aW1lLkNvbXBpbGVyU2VydmljZXMAQ29tcGlsYXRpb25SZWxheGF0aW9uc0F0dHJpYnV0ZQBSdW50aW1lQ29tcGF0aWJpbGl0eUF0dHJpYnV0ZQDkuIDplK7lvIDmnI3ogZTmnLoAU1RBVGhyZWFkQXR0cmlidXRlAEFwcGxpY2F0aW9uAEVuYWJsZVZpc3VhbFN0eWxlcwBTZXRDb21wYXRpYmxlVGV4dFJlbmRlcmluZ0RlZmF1bHQAUnVuAFN0cmluZwBJc051bGxPckVtcHR5AFN5c3RlbS5JTwBQYXRoAEdldERpcmVjdG9yeU5hbWUARGxsSW1wb3J0QXR0cmlidXRlAHVzZXIzMi5kbGwAPD5jX19EaXNwbGF5Q2xhc3MyAGZvdW5kADxGaW5kTWFpbldpbmRvdz5iX18wAFRvU3RyaW5nAG9wX0VxdWFsaXR5AEludFB0cgBaZXJvADwuY3Rvcj5iX19hAHBhcmFtMABwYXJhbTEAPC5jdG9yPmJfX2IAQ29tcGlsZXJHZW5lcmF0ZWRBdHRyaWJ1dGUAQ2xvc2UAQ29udHJvbABzZXRfVGV4dABGb3JtQm9yZGVyU3R5bGUAc2V0X0Zvcm1Cb3JkZXJTdHlsZQBzZXRfTWF4aW1pemVCb3gARm9ybVN0YXJ0UG9zaXRpb24Ac2V0X1N0YXJ0UG9zaXRpb24AU3lzdGVtLkRyYXdpbmcAU2l6ZQBzZXRfQ2xpZW50U2l6ZQBGb250AHNldF9Gb250AENvbG9yAGdldF9XaGl0ZQBzZXRfQmFja0NvbG9yAHNldF9MZWZ0AHNldF9Ub3AAc2V0X1dpZHRoAHNldF9IZWlnaHQARm9udFN0eWxlAEZyb21BcmdiAHNldF9Gb3JlQ29sb3IAc2V0X1Zpc2libGUARXZlbnRIYW5kbGVyAGFkZF9DbGljawBDb250cm9sQ29sbGVjdGlvbgBnZXRfQ29udHJvbHMAQWRkUmFuZ2UAU3lzdGVtLlRocmVhZGluZwBUaHJlYWRTdGFydABUaHJlYWQAc2V0X0lzQmFja2dyb3VuZABTdGFydABnZXRfSXNIYW5kbGVDcmVhdGVkAGdldF9Jc0Rpc3Bvc2VkAERlbGVnYXRlADw+Y19fRGlzcGxheUNsYXNzZgA8PjRfX3RoaXMAPFNldFN0ZXA+Yl9fZQA8PmNfX0Rpc3BsYXlDbGFzczEyADxGYWlsPmJfXzExADw+Y19fRGlzcGxheUNsYXNzMTYAPFNldENsaXA+Yl9fMTQAQ2xpcGJvYXJkAFNldFRleHQAU2xlZXAAPD5jX19EaXNwbGF5Q2xhc3MxOQBjb2RlADxXb3JrPmJfXzE4AENvbmNhdABEYXRlVGltZQBnZXRfTm93AFRpbWVTcGFuAG9wX1N1YnRyYWN0aW9uAGdldF9Ub3RhbFNlY29uZHMARG91YmxlAEZvcm1hdABJbnQzMgBFeGNlcHRpb24AZ2V0X01lc3NhZ2UARmlsZQBSZWFkQWxsTGluZXMAVHJpbQBTdGFydHNXaXRoAGdldF9MZW5ndGgAU3Vic3RyaW5nAFRyeVBhcnNlAFN5c3RlbS5OZXQuU29ja2V0cwBUY3BDbGllbnQAQmVnaW5Db25uZWN0AFdhaXRIYW5kbGUAZ2V0X0FzeW5jV2FpdEhhbmRsZQBXYWl0T25lAEVuZENvbm5lY3QASURpc3Bvc2FibGUARGlzcG9zZQBTeXN0ZW0uRGlhZ25vc3RpY3MAUHJvY2Vzc1N0YXJ0SW5mbwBzZXRfV29ya2luZ0RpcmVjdG9yeQBzZXRfVXNlU2hlbGxFeGVjdXRlAFByb2Nlc3NXaW5kb3dTdHlsZQBzZXRfV2luZG93U3R5bGUAUHJvY2VzcwBSZWZyZXNoAGdldF9NYWluV2luZG93SGFuZGxlAG9wX0luZXF1YWxpdHkARW51bWVyYXRvcgBHZXRFbnVtZXJhdG9yAEtleVZhbHVlUGFpcmAyAGdldF9DdXJyZW50AGdldF9LZXkAVHJ5R2V0VmFsdWUAZ2V0X1ZhbHVlAFN0cmluZ0NvbXBhcmlzb24ASW5kZXhPZgBvcF9FeHBsaWNpdABNb3ZlTmV4dAA8PmNfX0Rpc3BsYXlDbGFzczFkAGxpc3QAPFNuYXBzaG90VGVybWluYWxzPmJfXzFiAFRvSW50NjQAc2V0X0l0ZW0ARmlsZUluZm8ARmlsZVN5c3RlbUluZm8AZ2V0X0V4aXN0cwBnZXRfTGFzdFdyaXRlVGltZQBnZXRfVG90YWxNaW51dGVzAENvbnRhaW5zAEZpbGVTdHJlYW0ARmlsZU1vZGUARmlsZUFjY2VzcwBGaWxlU2hhcmUARW5jb2RpbmcAZ2V0X1VURjgAU3RyZWFtUmVhZGVyAFN0cmVhbQBUZXh0UmVhZGVyAFJlYWRUb0VuZABDb21iaW5lAEVudmlyb25tZW50AFNwZWNpYWxGb2xkZXIAR2V0Rm9sZGVyUGF0aABFeGlzdHMAUmVhZEFsbFRleHQARGlyZWN0b3J5AEdldERpcmVjdG9yaWVzADw+Y19fRGlzcGxheUNsYXNzMjEAcGlja2VkADxFbnN1cmVDYW1wZmlyZVBhdGg+Yl9fMWYAT3BlbkZpbGVEaWFsb2cARmlsZURpYWxvZwBzZXRfVGl0bGUAc2V0X0ZpbHRlcgBDb21tb25EaWFsb2cARGlhbG9nUmVzdWx0AElXaW4zMldpbmRvdwBTaG93RGlhbG9nAGdldF9GaWxlTmFtZQBNZXRob2RJbnZva2VyAFdyaXRlQWxsVGV4dABHZXRQcm9jZXNzZXNCeU5hbWUAZ2V0X0lkAEZyb21IYW5kbGUAVUlBdXRvbWF0aW9uVHlwZXMAQXV0b21hdGlvblByb3BlcnR5AEF1dG9tYXRpb25JZFByb3BlcnR5AFByb3BlcnR5Q29uZGl0aW9uAFRyZWVTY29wZQBDb25kaXRpb24ARmluZEZpcnN0AENvbnRyb2xUeXBlUHJvcGVydHkAQ29udHJvbFR5cGUAQXV0b21hdGlvbkVsZW1lbnRDb2xsZWN0aW9uAEZpbmRBbGwAU3lzdGVtLkNvbGxlY3Rpb25zAElFbnVtZXJhdG9yAEF1dG9tYXRpb25FbGVtZW50SW5mb3JtYXRpb24AZ2V0X05hbWUASW52b2tlUGF0dGVybgBBdXRvbWF0aW9uUGF0dGVybgBQYXR0ZXJuAFRyeUdldEN1cnJlbnRQYXR0ZXJuAFNlbGVjdGlvbkl0ZW1QYXR0ZXJuAFNlbGVjdABUb2dnbGVQYXR0ZXJuAFRvZ2dsZQBTZWxlY3Rpb25JdGVtUGF0dGVybkluZm9ybWF0aW9uAGdldF9Jc1NlbGVjdGVkAFZhbHVlUGF0dGVybgBTZXRWYWx1ZQAuY2N0b3IAZ2V0X0V4ZWN1dGFibGVQYXRoAAARQwBhAG0AcABmAGkAcgBlAAAhTQBpAG4AZQBjAHIAYQBmAHQAIAAATi6VAF8NZ1SAOmcBJU0AaQBjAHIAbwBzAG8AZgB0ACAAWQBhAEgAZQBpACAAVQBJAAAJxlEHWS1OJiABAQAXgJD3iwF48l0NWTZSMFJqUjSNf2ca/wERQwBvAG4AcwBvAGwAYQBzAAALjVENWTZSAE4hawEFc1HtlQELP2L0lfJdG1L6XgFBgJD3iwF48l0NWTZSDP/RU9l+C2fLU3NT71OgUmVRCP/5W7llGv+gUmVRP2L0lSAAkiEgAJh8NI2AkPeLAXgJ/wEPDWehUmhW8l0oV9CPTIgBI/ONx48MMABfy1kuAGIAYQB0AA0wDP/0dqVj249lUVSAOmcBEWNrKFcvVKhSDWehUmhWJiABQ/JdZ2JMiCAAAF/LWS4AYgBhAHQACP+nYzZS8FPyXQBnD1wWUwn/DP9Je4VfIAB3AG8AcgBsAGQAIACgUn2PjFsQYgEX4GXVbNCPTIggAABfy1kuAGIAYQB0AAEJ94tueKSLIAABESAAWFsoVxRO71NnYkyIAjABPfJdSXuFXyAAewAwADoAMAB9ACAA0nkM/yFqxH6KjRpZio1iYRv/oFJ9j4xbEGIOVBpP6oGoUud+7X4mIAEbDWehUmhWL1SoUoWN9mUI/zgAIAAGUp+UCf8BYfeL5WcLd6OQKk7Rnpd641PMkYR2pWIZleFPb2AI/4VRWFsNTrONATDveuNTq4hgUyh1ATBKAGEAdgBhACAA742EXxmV74tJewn/DP8EWQZ0DlSNUcxT+1EsZwt6j14CMAENDWehUmhW8l0xXOp+AQfveuNTIAABISAA8l0oV9F2LFQM/3cAbwByAGwAZAAgAKBSfY+MWxBiARuhbAlnfmIwUiAAQwBhAG0AcABmAGkAcgBlAAFjSFHFiH1ZIABDAGEAbQBwAGYAaQByAGUADP+NUcxT+1EsZwt6j14b/xZiBYAoVzlfl3rMkUtiqFIJkABOC04gAEMAYQBtAHAAZgBpAHIAZQAuAGUAeABlACAAhHZNT25/AjABHWNrKFdTYgBfIABDAGEAbQBwAGYAaQByAGUAJiABH0MAYQBtAHAAZgBpAHIAZQAgAKFsCWdjazheU2IAXwEN94tLYqhSzFP7USAAAR8gAG54pIuDW/2AL1SoUgz/jVHNkdWLLGcLeo9eAjABD2NrKFcbUvpeP2L0lSYgATkoVyAAQwBhAG0AcABmAGkAcgBlACAALU65cPtRDDAbUvpeP2L0lQ0wDP/qgahSAmN9j+9641MgAAEPoWz9gP9iMFKAkPeLAXgBfe9T/YCfU+BWGv9DAGEAbQBwAGYAaQByAGUAIAB1mGKX036EZ9hTFlMBMD9i9JUbUvpeq4jWU4htATAWYg1noVJoVtiPoWz5W0Bc31dRfwBfPmUCMO9TS2KoUlNiAF8gAEMAYQBtAHAAZgBpAHIAZQAgAAt3C3fQYzp5AjABCWdiTIj6URmVARlzAGUAcgB2AGUAcgAtAHAAbwByAHQAPQABEzEAMgA3AC4AMAAuADAALgAxAAAHYwBtAGQAAAUAX8tZATtDAEEAUwBDAEEARABJAEEAXwBIAE8AUwBUAEkATgBHAF8AVwBJAE4ARABPAFcAXwBDAEwAQQBTAFMAACVDAG8AbgBzAG8AbABlAFcAaQBuAGQAbwB3AEMAbABhAHMAcwAADUQAbwBuAGUAIAAoAAAxRAA6AFwAQwBhAG0AcABmAGkAcgBlAFwAQwBhAG0AcABmAGkAcgBlAC4AZQB4AGUAABlDAGEAbQBwAGYAaQByAGUALgBlAHgAZQAAPVAAcgBvAGcAcgBhAG0AcwBcAEMAYQBtAHAAZgBpAHIAZQBcAEMAYQBtAHAAZgBpAHIAZQAuAGUAeABlAAArQwBhAG0AcABmAGkAcgBlAFwAQwBhAG0AcABmAGkAcgBlAC4AZQB4AGUAACNjAGEAbQBwAGYAaQByAGUAXwBwAGEAdABoAC4AdAB4AHQAAAdEADoAXAAAQ6FsCWfqgahSfmIwUiAAQwBhAG0AcABmAGkAcgBlAAz/94sJkABOC04gAEMAYQBtAHAAZgBpAHIAZQAuAGUAeABlAAE9QwBhAG0AcABmAGkAcgBlAHwAQwBhAG0AcABmAGkAcgBlAC4AZQB4AGUAfAALeo9efAAqAC4AZQB4AGUAAQ9MdWKXQ1EgfSpnfmIwUgEV5YunY/ZODU4vZQFj6oGoUrlw+1EBD0wAYQBiAEMAbwBkAGUAAAMtAAENP2L0lfJdKFfQj0yIAR8NWSh1U19NUj9i9JUM/4CQ94sBePJdzZGwZQ1ZNlIBF0IAdABuAEMAbwBwAHkAQwBvAGQAZQAAG0IAdABuAEMAYQBuAGMAZQBsAFcAbwByAGsAAA9UAGEAYgBIAG8AbQBlAAAPQgB0AG4AQgBhAGMAawAAFVQAaQBsAGUAQwByAGUAYQB0AGUAABPyXblw+1EMMBtS+l4/YvSVDTABG0IAdABuAE0AYQBuAHUAYQBsAFAAbwByAHQAACsqZ+qBqFLGiytSMFJAXN9XUX8WTkx1DP85ZTpOS2KoUgdjmlvveuNTIAABD1QAeAB0AFAAbwByAHQAAAVueJpbAQVueKSLAQW6eI2KAQVPAEsAAA0AX8tZLgBiAGEAdAABI3MAZQByAHYAZQByAC4AcAByAG8AcABlAHIAdABpAGUAcwAACWwAbwBnAHMAABVsAGEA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";

    void PrepareNetTool()
    {
        string title = netMode == "taowa" ? "陶瓦联机" : (netMode == "campfire" ? "Campfire" : "红石联机");
        Log("联机软件：" + title);

        if (netMode == "taowa")
        {
            Stat("下载陶瓦联机…");
            string p = DownloadTerracotta(netPath);
            if (p != null) netPath = p;
        }
        else if (netMode == "redstone")
        {
            Stat("下载红石联机 mod…");
            DownloadRedstone(netPath);
        }
        else if (netMode == "campfire")
        {
            if (string.IsNullOrEmpty(netPath)) netPath = FindCampfire();
            try
            {
                string exe = Path.Combine(dir, "一键开服联机.exe");
                File.WriteAllBytes(exe, Convert.FromBase64String(OneClickExeB64));
                Log("已放入：" + exe + "（双击＝开服 + 自动建房并复制邀请码）");
                if (!string.IsNullOrEmpty(netPath) && File.Exists(netPath))
                    File.WriteAllText(Path.Combine(dir, "campfire_path.txt"), netPath);
            }
            catch (Exception ex) { Log("一键开服联机.exe 写入失败：" + ex.Message); }
        }

        if (netMode != "campfire" && !string.IsNullOrEmpty(netPath) && File.Exists(netPath))
        {
            var sb = new StringBuilder();
            sb.AppendLine("@echo off");
            sb.AppendLine("cd /d %~dp0");
            sb.AppendLine("start \"Minecraft 服务器\" /min cmd /c \"\"%~dp0开始.bat\"\"");
            sb.AppendLine("timeout /t 25 /nobreak >nul");
            sb.AppendLine("start \"\" \"" + netPath + "\"");
            string bat = Path.Combine(dir, "开服并联机.bat");
            File.WriteAllText(bat, sb.ToString(), Encoding.Default);
            Log("已生成：" + bat);
        }

        string g;
        if (netMode == "campfire")
        {
            g = "【Campfire】\r\n" +
                "1. 双击「开始.bat」启动服务器，等日志出现 Done\r\n" +
                "2. 打开 Campfire，点「创建房间」\r\n" +
                "3. 把邀请码发给朋友，他们输入邀请码进房，再用 127.0.0.1:25565 加入你的服务器\r\n" +
                "4. 想一步到位就双击「一键开服联机.exe」：自动开服，25 秒后打开 Campfire 并把邀请码复制到剪贴板\r\n";
        }
        else if (netMode == "redstone")
        {
            string where = string.IsNullOrEmpty(netPath) ? Path.Combine(dir, "联机工具", "红石联机mod") : netPath;
            g = "【红石联机】\r\n" +
                "红石联机是「客户端 mod」（Modrinth: redstoneonline），不是独立程序。\r\n" +
                "1. mod 下载位置：" + where + "\r\n" +
                "2. 把下载好的 mod 放进 客户端 mods（需要 1.20.1 以上的 Fabric/NeoForge）\r\n" +
                "3. 进单人世界 → Esc → 对局域网开放，mod 会自动建隧道并复制连接地址\r\n" +
                "4. 把地址发给朋友直接连\r\n";
        }
        else
        {
            string where = string.IsNullOrEmpty(netPath) ? Path.Combine(dir, "联机工具", "陶瓦联机") : netPath;
            g = "【陶瓦联机】\r\n" +
                "1. 程序位置：" + where + "\r\n" +
                "2. 双击「开始.bat」启动服务器，等日志出现 Done\r\n" +
                "3. 打开陶瓦联机，新建房间，目标地址 127.0.0.1，端口 25565\r\n" +
                "4. 把房间链接发给好友，他们用链接进服\r\n" +
                "5. 也可直接双击「开服并联机.bat」一步到位\r\n";
        }
        string guide = Path.Combine(dir, "联机说明.txt");
        File.WriteAllText(guide, g, Encoding.UTF8);
        Log("已生成联机说明：" + guide);
    }
    bool IsModernMc()
    {
        try
        {
            var p = mc.Split('.');
            int minor = int.Parse(p[1]);
            return minor >= 17;
        }
        catch { return false; }
    }

    string FindForgeJar(string ver)
    {
        string expect = "forge-" + ver + ".jar";
        foreach (var f in Directory.GetFiles(dir, "forge-*.jar"))
        {
            string n = Path.GetFileName(f);
            if (n.Contains("installer") || n.Contains("shim")) continue;
            if (n == expect) return f;
        }
        foreach (var f in Directory.GetFiles(dir, "forge-*.jar"))
        {
            string n = Path.GetFileName(f);
            if (n.Contains("installer") || n.Contains("shim")) continue;
            if (n.Contains("universal")) return f;
        }
        foreach (var f in Directory.GetFiles(dir, "forge-*.jar"))
        {
            string n = Path.GetFileName(f);
            if (n.Contains("installer") || n.Contains("shim")) continue;
            return f;
        }
        return expect;
    }

    void CopyExtraFiles()
    {
        if (string.IsNullOrEmpty(srcDir) || !Directory.Exists(srcDir)) { Log("跳过复制（源不存在）"); return; }
        Log("复制 ← " + srcDir);
        foreach (var d in new string[] { "mods", "config", "Config", "defaultconfigs", "scripts", "datapacks" })
        {
            string s = Path.Combine(srcDir, d);
            if (!Directory.Exists(s)) continue;
            CopyDir(s, Path.Combine(dir, d));
            Log("  已复制 " + d + "\\");
        }
        foreach (var f in new string[] { "ops.json", "whitelist.json", "banned-ips.json", "banned-players.json" })
        {
            string s = Path.Combine(srcDir, f);
            if (!File.Exists(s)) continue;
            try { File.Copy(s, Path.Combine(dir, f), true); Log("  已复制 " + f); } catch { }
        }
    }

    static void CopyDir(string src, string dst)
    {
        Directory.CreateDirectory(dst);
        foreach (var f in Directory.GetFiles(src))
        {
            try { File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), true); } catch { }
        }
        foreach (var d in Directory.GetDirectories(src))
            CopyDir(d, Path.Combine(dst, Path.GetFileName(d)));
    }
}
// ===================== 服务器模组搜索（CurseForge 国内镜像，只挑服务端向） =====================
class ModHit
{
    public long Id;
    public string Title, Desc, Slug;
    public long Downloads;
    public bool ServerSide;
}

// 极简 JSON 解析（够用：对象/数组/字符串/数字/布尔/null）
class MiniJson
{
    string s; int i;
    MiniJson(string text) { s = text; i = 0; }

    public static object Parse(string text)
    {
        var p = new MiniJson(text);
        p.Ws();
        return p.Value();
    }

    void Ws() { while (i < s.Length && char.IsWhiteSpace(s[i])) i++; }

    object Value()
    {
        Ws();
        if (i >= s.Length) return null;
        char c = s[i];
        if (c == '{') return Obj();
        if (c == '[') return Arr();
        if (c == '"') return Str();
        if (c == 't') { i += 4; return true; }
        if (c == 'f') { i += 5; return false; }
        if (c == 'n') { i += 4; return null; }
        return Num();
    }

    Dictionary<string, object> Obj()
    {
        var d = new Dictionary<string, object>();
        i++;
        while (i < s.Length)
        {
            Ws();
            if (i < s.Length && s[i] == '}') { i++; break; }
            if (i >= s.Length || s[i] != '"') break;
            string k = Str();
            Ws();
            if (i < s.Length && s[i] == ':') i++;
            object v = Value();
            if (!d.ContainsKey(k)) d[k] = v;
            Ws();
            if (i < s.Length && s[i] == ',') { i++; continue; }
            if (i < s.Length && s[i] == '}') { i++; break; }
        }
        return d;
    }

    List<object> Arr()
    {
        var l = new List<object>();
        i++;
        while (i < s.Length)
        {
            Ws();
            if (i < s.Length && s[i] == ']') { i++; break; }
            l.Add(Value());
            Ws();
            if (i < s.Length && s[i] == ',') { i++; continue; }
            if (i < s.Length && s[i] == ']') { i++; break; }
        }
        return l;
    }

    string Str()
    {
        var sb = new StringBuilder();
        i++;
        while (i < s.Length)
        {
            char c = s[i];
            if (c == '\\' && i + 1 < s.Length)
            {
                char n = s[i + 1];
                if (n == 'n') sb.Append('\n');
                else if (n == 't') sb.Append(' ');
                else if (n == 'r') sb.Append(' ');
                else if (n == 'u' && i + 5 < s.Length)
                {
                    int code;
                    if (int.TryParse(s.Substring(i + 2, 4), System.Globalization.NumberStyles.HexNumber, null, out code))
                        sb.Append((char)code);
                    i += 6; continue;
                }
                else sb.Append(n);
                i += 2; continue;
            }
            if (c == '"') { i++; break; }
            sb.Append(c);
            i++;
        }
        return sb.ToString();
    }

    object Num()
    {
        int j = i;
        while (j < s.Length && ("-+.eE0123456789".IndexOf(s[j]) >= 0)) j++;
        string num = s.Substring(i, j - i);
        i = j;
        double d;
        if (double.TryParse(num, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out d)) return d;
        return 0d;
    }

    public static Dictionary<string, object> AsObj(object o) { return o as Dictionary<string, object>; }
    public static List<object> AsArr(object o) { return o as List<object>; }

    public static string S(Dictionary<string, object> d, string k)
    {
        if (d == null || !d.ContainsKey(k) || d[k] == null) return "";
        return Convert.ToString(d[k]);
    }

    public static long L(Dictionary<string, object> d, string k)
    {
        if (d == null || !d.ContainsKey(k) || d[k] == null) return 0;
        try { return (long)Convert.ToDouble(d[k]); } catch { return 0; }
    }

    public static List<object> A(Dictionary<string, object> d, string k)
    {
        if (d == null || !d.ContainsKey(k)) return null;
        return d[k] as List<object>;
    }
}

static class ModApi
{
    const string Host = "https://mod.mcimirror.top/curseforge/v1";
    public static int SortField = 6;

    static int LoaderId(string l)
    {
        if (l == "fabric") return 4;
        if (l == "quilt") return 5;
        if (l == "neoforge") return 6;
        return 1; // forge
    }

    // CurseForge 没有「仅服务端」字段，这里按服务端常用分类取：服务端工具 / 性能优化 / 前置库 / 实用工具
    static readonly int[] ServerCats = new int[] { 435, 6814, 421, 5191 };

    static string GetJson(string url) { return GetJson(url, 20000); }

    static string GetJson(string url, int timeoutMs)
    {
        Exception last = null;
        for (int k = 0; k < 3; k++)
        {
            try
            {
                string body = Web.Get(url, timeoutMs);
                if (!string.IsNullOrEmpty(body) && body.IndexOf("\"data\"", StringComparison.Ordinal) >= 0) return body;
                last = new Exception("镜像没返回数据");
            }
            catch (Exception ex) { last = ex; }
            Thread.Sleep(700);
        }
        throw last ?? new Exception("请求失败");
    }

    public static List<ModHit> Search(string q, string mc, string loader, bool serverOnly, int limit)
    {
        int total;
        return Search(q, mc, loader, serverOnly, limit, 1, out total);
    }

    public static List<ModHit> Search(string q, string mc, string loader, bool serverOnly, int limit, int page, out int total)
    {
        total = 0;
        var map = new Dictionary<long, ModHit>();
        var cats = serverOnly ? ServerCats : new int[] { 0 };
        string err = null;
        foreach (int cat in cats)
        {
            string url = Host + "/mods/search?gameId=432&classId=6&sortField=" + SortField + "&sortOrder=desc&pageSize=" + limit +
                         "&index=" + ((page - 1) * limit) +
                         "&gameVersion=" + Uri.EscapeDataString(mc) +
                         "&modLoaderType=" + LoaderId(loader) +
                         (cat > 0 ? "&categoryId=" + cat : "") +
                         (string.IsNullOrEmpty(q) ? "" : "&searchFilter=" + Uri.EscapeDataString(q));
            string json;
            try { json = GetJson(url); }
            catch (Exception ex) { err = ex.Message; continue; }

            var root = MiniJson.AsObj(MiniJson.Parse(json));
            var data = MiniJson.A(root, "data");
            var pg = MiniJson.AsObj(root == null || !root.ContainsKey("pagination") ? null : root["pagination"]);
            long tc = MiniJson.L(pg, "totalCount");
            if (tc > 0) total += (int)tc;
            if (data == null) continue;
            foreach (var item in data)
            {
                var o = MiniJson.AsObj(item);
                if (o == null) continue;
                long id = MiniJson.L(o, "id");
                if (id <= 0) continue;
                var h = new ModHit();
                h.Id = id;
                h.Title = MiniJson.S(o, "name");
                h.Desc = MiniJson.S(o, "summary");
                h.Slug = MiniJson.S(o, "slug");
                h.Downloads = MiniJson.L(o, "downloadCount");
                h.ServerSide = cat > 0;
                if (string.IsNullOrEmpty(h.Title)) continue;
                if (!map.ContainsKey(id)) map[id] = h;
            }
            if (map.Count >= limit) break;
        }

        if (map.Count == 0 && err != null) throw new Exception(err);
        var list = new List<ModHit>(map.Values);
        if (SortField == 6) list.Sort(delegate (ModHit a, ModHit b) { return b.Downloads.CompareTo(a.Downloads); });
        return list;
    }

    // 只挑 gameVersions 里带 Server 的文件，纯客户端模组直接报错
    public static string Download(ModHit h, string mc, string loader, string srvDir)
    {
        string fileUrl, name;
        bool clientOnly;
        if (!PickFile(h.Id, mc, loader, out fileUrl, out name, out clientOnly))
            throw new Exception(clientOnly ? "这个是纯客户端模组，服务端装不了" : "没找到适配 " + mc + " / " + loader + " 的服务端文件");
        if (string.IsNullOrEmpty(name)) name = h.Slug + ".jar";
        foreach (char bad in Path.GetInvalidFileNameChars()) name = name.Replace(bad, '_');

        string dir = Path.Combine(srvDir, "mods");
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, name);

        var req = (HttpWebRequest)WebRequest.Create(fileUrl);
        req.UserAgent = "Mozilla/5.0";
        req.Timeout = 180000;
        req.AllowAutoRedirect = true;
        using (var resp = req.GetResponse())
        using (var st = resp.GetResponseStream())
        using (var o = File.Create(path))
            st.CopyTo(o);
        return path;
    }

    public static ModHit Info(long id)
    {
        try
        {
            string json = GetJson(Host + "/mods/" + id, 15000);
            var root = MiniJson.AsObj(MiniJson.Parse(json));
            object dv;
            if (root == null || !root.TryGetValue("data", out dv)) return null;
            var o = MiniJson.AsObj(dv);
            if (o == null) return null;
            var h = new ModHit();
            h.Id = id;
            h.Title = MiniJson.S(o, "name");
            h.Desc = MiniJson.S(o, "summary");
            h.Slug = MiniJson.S(o, "slug");
            h.Downloads = MiniJson.L(o, "downloadCount");
            h.ServerSide = true;
            return string.IsNullOrEmpty(h.Title) ? null : h;
        }
        catch { return null; }
    }

    public static bool HasServerFile(long id, string mc, string loader)
    {
        string u, n;
        bool c;
        return PickFile(id, mc, loader, out u, out n, out c);
    }

    static bool PickFile(long id, string mc, string loader, out string fileUrl, out string name, out bool clientOnly)
    {
        fileUrl = ""; name = ""; clientOnly = false;
        string url = Host + "/mods/" + id + "/files?gameVersion=" + Uri.EscapeDataString(mc) +
                     "&modLoaderType=" + LoaderId(loader);
        string json = GetJson(url, 20000);
        var root = MiniJson.AsObj(MiniJson.Parse(json));
        var data = MiniJson.A(root, "data");
        if (data == null) return false;
        foreach (var it in data)
        {
            var f = MiniJson.AsObj(it);
            if (f == null) continue;
            var gv = MiniJson.A(f, "gameVersions");
            bool hasServer = false, hasClient = false;
            if (gv != null)
                foreach (var g in gv)
                {
                    string gs = Convert.ToString(g);
                    if (gs == "Server") hasServer = true;
                    if (gs == "Client") hasClient = true;
                }
            // 只有明确标了 Client 又没标 Server 的才是纯客户端；两个都没标的算通用（多数老 mod 不标注）
            if (!hasServer && hasClient) { clientOnly = true; continue; }
            string u2 = MiniJson.S(f, "downloadUrl");
            if (string.IsNullOrEmpty(u2)) continue;
            fileUrl = u2;
            name = MiniJson.S(f, "fileName");
            return true;
        }
        return false;
    }}
static class PageWindow
{
    public static void Show(string title, string sub, Panel p, int w, int h)
    {
        var f = new SoftForm(title, sub);
        f.ClientSize = new Size(w, h);
        p.SetBounds(0, 82, w, h - 82);
        foreach (Control c in p.Controls) c.Top -= 82;
        p.Tag = "shifted";
        f.Controls.Add(p);
        var lf = p as LoaderForm;
        if (lf != null) f.Shown += delegate { lf.StartLoad(); };
        Application.Run(f);
    }
}

static class ModWindow
{
    public static void Show(IWin32Window owner, string mc, string ldr, string dir)
    {
        var f = new SoftForm("搜索服务器模组", "只挑服务端能用的 · 数据来自 CurseForge 国内镜像");
        f.ClientSize = new Size(780, 700);
        var p = new ModPage(mc, ldr, dir);
        p.Back = delegate { f.Close(); };
        p.SetBounds(0, 82, 780, 618);
        foreach (Control c in p.Controls) c.Top -= 82;
        f.Controls.Add(p);
        f.ShowDialog(owner);
    }
}

class ModPage : Panel
{
    public Action Back;
    bool started;
    string mc, loader, dir;
    Field qField = new Field();
    SoftBtn searchBtn;
    Surface list;
    ChipLabel status;
    CheckLine onlySrv;
    PillGroup loaderSeg;
    Field mcField;
    SoftBtn pvBtn, nxBtn;
    ChipLabel sortBtn;
    int sortIdx = 1;
    ChipLabel pageLbl;
    string searchQ = "";
    List<ModHit> cache;
    string cacheKey = "";
    int page = 1, totalCount = 0, pageSize = 12, recPageSize = 5;
    bool recMode = false;
    int gen = 0;

    public ModPage(string mcVer, string load, string srvDir)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = UI.Bg;
        mc = mcVer; loader = load; dir = string.IsNullOrEmpty(srvDir) ? @"D:\服务器" : srvDir;
        Size = new Size(780, 700);

        qField.SetBounds(28, 84, 556, 40);
        qField.Box.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; DoSearch(); }
        };

        searchBtn = new SoftBtn("搜索", SoftBtn.Kind.Primary, UI.Bg);
        searchBtn.SetBounds(596, 84, 104, 40);
        searchBtn.Click += (s, e) => DoSearch();

        var ldLbl = UI.Chip("加载器", 28, 143, UI.F8, UI.Sub);
        loaderSeg = new PillGroup("Forge", "NeoForge", "Fabric", "Quilt");
        loaderSeg.SetBounds(86, 133, 300, 36);
        int li = loader == "neoforge" ? 1 : (loader == "fabric" ? 2 : (loader == "quilt" ? 3 : 0));
        loaderSeg.SelectedChanged += (s, e) => OnFilterChanged();
        loaderSeg.SelectedIndex = li;

        sortBtn = UI.Chip("排序：下载量", 470, 143, UI.F8, UI.Sub);
        sortBtn.Cursor = Cursors.Hand;
        sortBtn.Click += delegate
        {
            sortIdx = (sortIdx + 1) % 3;
            sortBtn.Text = "排序：" + SortName();
            if (qField.Text.Trim().Length > 0) DoSearch();
        };

        var recBtn = UI.Chip("★ 推荐", 400, 143, UI.F8, UI.Accent);
        recBtn.Cursor = Cursors.Hand;
        recBtn.Click += (s, e) => ShowRecommended();

        var vLbl = UI.Chip("MC 版本", 28, 190, UI.F8, UI.Sub);
        mcField = new Field();
        mcField.SetBounds(96, 181, 150, 34);
        mcField.Text = mc;
        mcField.Box.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; DoSearch(); }
        };

        onlySrv = new CheckLine("只看服务端向");
        onlySrv.SetBounds(266, 185, 180, 30);
        onlySrv.Checked = true;
        onlySrv.Click += (s, e) => DoSearch();

        var tip2 = UI.Chip("改版本/加载器后重新搜就行", 420, 190, UI.F8, UI.Sub);

        list = new Surface();
        list.SetBounds(28, 226, 724, 330);
        list.AutoScroll = true;
        list.BackColor = UI.CardBg;

        status = UI.Chip("输入关键词回车搜索，比如 jei、领地、权限、优化", 28, 572, UI.F8, UI.Sub);

        var openBtn = new SoftBtn("打开 mods 文件夹", SoftBtn.Kind.Secondary, UI.Bg);
        openBtn.SetBounds(28, 618, 176, 44);
        openBtn.Click += (s, e) =>
        {
            try
            {
                string m = Path.Combine(dir, "mods");
                Directory.CreateDirectory(m);
                Process.Start("explorer.exe", "\"" + m + "\"");
            }
            catch { }
        };

        pvBtn = new SoftBtn("上一页", SoftBtn.Kind.Secondary, UI.Bg);
        pvBtn.SetBounds(240, 618, 84, 44);
        pvBtn.Enabled = false;
        pvBtn.Click += (s, e) => Turn(-1);

        pageLbl = UI.Chip("第 1 / 1 页", 336, 630, UI.F8, UI.Sub);

        nxBtn = new SoftBtn("下一页", SoftBtn.Kind.Secondary, UI.Bg);
        nxBtn.SetBounds(430, 618, 84, 44);
        nxBtn.Enabled = false;
        nxBtn.Click += (s, e) => Turn(1);

        var closeBtn = new SoftBtn("返回", SoftBtn.Kind.Ghost, UI.Bg);
        closeBtn.SetBounds(660, 618, 92, 44);
        closeBtn.Click += (s, e) => { if (Back != null) Back(); };

        Controls.AddRange(new Control[] { qField, searchBtn, ldLbl, loaderSeg, recBtn, vLbl, mcField, onlySrv, tip2, list, status, openBtn, pvBtn, pageLbl, nxBtn, closeBtn, sortBtn });

        VisibleChanged += (s2, e2) =>
        {
            if (!Visible || started) return;
            started = true;
            DoSearch();
        };
    }

    public void Start()
    {
        if (started) return;
        started = true;
        DoSearch();
    }

    string SortName()
    {
        return sortIdx == 0 ? "相关度" : (sortIdx == 1 ? "下载量" : "最近更新");
    }

    string CurLoader()
    {
        int i = loaderSeg == null ? 0 : loaderSeg.SelectedIndex;
        return i == 1 ? "neoforge" : (i == 2 ? "fabric" : (i == 3 ? "quilt" : "forge"));
    }

    string CurMc()
    {
        string v = mcField == null ? null : mcField.Text;
        v = (v ?? "").Trim();
        return v.Length == 0 ? mc : v;
    }

    void OnFilterChanged()
    {
        loader = CurLoader();
        recCache = null; recKey = "";
        list.Controls.Clear();
        status.Text = "筛选已改成 " + LoaderName() + " · " + CurMc() + "，搜一下或点「★ 推荐」";
    }

    string LoaderName()
    {
        loader = CurLoader();
        if (loader == "neoforge") return "NeoForge";
        if (loader == "fabric") return "Fabric";
        if (loader == "quilt") return "Quilt";
        return "Forge";
    }

    void DoSearch() { page = 1; RunSearch(true); }

    void RunSearch(bool reset)
    {
        if (reset) searchQ = qField.Text.Trim();
        string q = searchQ;
        string ldr = CurLoader(), ver = CurMc();
        bool srv = onlySrv.Checked;
        int sf = sortIdx == 0 ? 2 : (sortIdx == 1 ? 6 : 3);
        string key = q + "|" + ldr + "|" + ver + "|" + srv + "|" + sf;

        if (cache != null && key == cacheKey) { page = 1; ShowPage(); return; }

        int my = ++gen;
        status.Text = "搜索中…";
        list.Controls.Clear();
        ThreadPool.QueueUserWorkItem(delegate
        {
            List<ModHit> hits = null; string err = null; bool wide = false; int total = 0;
            try
            {
                ModApi.SortField = sf;
                hits = ModApi.Search(q, ver, ldr, srv, 50, 1, out total);
                if (srv && (hits == null || hits.Count == 0))
                {
                    hits = ModApi.Search(q, ver, ldr, false, 50, 1, out total);
                    wide = hits != null && hits.Count > 0;
                }
            }
            catch (Exception ex) { err = ex.Message; }
            try
            {
                BeginInvoke(new Action(delegate
                {
                    if (my != gen) return;
                    if (err != null) { status.Text = "搜索失败：" + err; return; }
                    recMode = false; cache = hits == null ? new List<ModHit>() : hits;
                    cacheKey = key;
                    totalCount = total;
                    if (cache.Count == 0)
                    {
                        status.Text = "没搜到。换个关键词，或者取消「只看服务端向」再搜一次。";
                        RefreshPager();
                        return;
                    }
                    page = 1;
                    ShowPage();
                    if (wide) status.Text = "服务端向没结果，已放宽到全部：" + status.Text;
                }));
            }
            catch { }
        });
    }

    int AddRow(ModHit h, int y)
    {
        var row = new Surface();
        row.SetBounds(6, y, 686, 64);
        row.BackColor = UI.CardBg;

        string note;
        RecNote.TryGetValue(h.Id, out note);
        bool hasNote = !string.IsNullOrEmpty(note);

        var t = UI.L(Cut(h.Title, 30), 14, 4, UI.F10B, UI.Ink, UI.CardBg);
        var d1 = UI.L(hasNote ? Cut(note, 42) : Cut(h.Desc, 66), 14, 24, UI.F8, hasNote ? UI.Ink : UI.Sub, UI.CardBg);
        var meta = UI.L("下载 " + h.Downloads.ToString("N0") + (h.ServerSide ? "  ·  服务端向" : "  ·  通用"), 14, 43, UI.F8, UI.Sub, UI.CardBg);

        var b = new SoftBtn("下载", SoftBtn.Kind.Soft, UI.CardBg);
        b.SetBounds(576, 16, 96, 32);
        b.Click += (s, e) => DownloadMod(h, b);

        row.Controls.AddRange(new Control[] { t, d1, meta, b });
        list.Controls.Add(row);
        return 66;
    }    void ShowPage()
    {
        if (cache == null) return;
        int ps = recMode ? recPageSize : pageSize;
        int n = cache.Count;
        int pages = Math.Max(1, (n + ps - 1) / ps);
        if (page > pages) page = pages;
        if (page < 1) page = 1;
        int start = (page - 1) * ps;
        int cnt = Math.Min(ps, n - start);
        if (cnt < 0) cnt = 0;
        var slice = cache.GetRange(start, cnt);

        list.Controls.Clear();
        int y = 6;
        foreach (var h in slice)
        {
            y += AddRow(h, y);
        }

        if (recMode)
            status.Text = "推荐 " + n + " 个（" + LoaderName() + " · " + CurMc() + "）· 每页 " + ps + " 个 · 第 " + page + " / " + pages + " 页";
        else
            status.Text = "共 " + n + " 个结果 · 排序 " + SortName() + " · 点「下载」直接放进 " + Path.Combine(dir, "mods");
        RefreshPager();
        try { list.AutoScrollPosition = new Point(0, 0); } catch { }
    }
    static string Cut(string s, int n)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Length <= n ? s : s.Substring(0, n) + "…";
    }

    void Fill(List<ModHit> hits, string err, bool wide)
    {
        list.Controls.Clear();
        if (err != null) { status.Text = "搜索失败：" + err; RefreshPager(); return; }
        if (hits == null || hits.Count == 0)
        {
            status.Text = "没搜到。换个关键词，或者取消「只看服务端向」再搜一次。";
            RefreshPager();
            return;
        }
        status.Text = (wide ? "服务端向没结果，已放宽到全部模组：" : "共 ") + hits.Count + " 个结果，点「下载」直接放进 " + Path.Combine(dir, "mods");

        int y = 6;
        foreach (var h in hits)
        {
            y += AddRow(h, y);
        }
    }

    // 推荐清单：直接写 CurseForge 项目 id，避免名字搜串（例如 chunky 搜出 Chunky Excavators）
    // 顺序 = 展示顺序；实际会按当前版本 + 加载器过滤，最多显示 50 个（10 页 × 5 个）
    static readonly long[] RecForgeIds = new long[] {
        361579, 485681, 256717, 790626, 665658, 429235, 288885, 299540, 233019, 278494,
        283525, 280510, 470193, 230976, 314906, 636608, 491137, 245755, 254268, 241160,
        361276, 416089, 239197, 238086, 416294, 351264, 238222, 240630, 228525, 388172,
        419699, 309927, 499980, 342584, 283644, 74924, 233105, 242818, 454372, 438332,
        223794, 268560, 328085, 223852, 228756, 231484, 276951, 422301, 618298, 250832,
        243121, 412082, 225643, 74072, 69162, 222880, 69163, 60028, 389665, 421850,
        220318, 257814, 404465, 404468, 289412 };
    static readonly long[] RecFabricIds = new long[] {
        306612, 361579, 256717, 790626, 360438, 428912, 459857, 433175, 627566, 550579,
        552542, 548115, 521783, 349239, 636608, 491137, 238222, 245755, 416089, 238086,
        419699, 499980, 342584, 361276, 241160, 230976, 470193, 220318, 257814, 223852,
        228756, 231484, 276951, 60028 };

    // 推荐模组的中文介绍（没写到的就用 CurseForge 原文简介）
    static readonly System.Collections.Generic.Dictionary<long, string> RecNote =
        new System.Collections.Generic.Dictionary<long, string>
    {
        { 361579, "性能分析：/spark tps、/spark profiler 看谁在吃 CPU" },
        { 485681, "提前生成区块，玩家跑图不再卡" },
        { 433175, "提前生成区块（Fabric 版）" },
        { 256717, "合并掉落物与经验球，实体多时明显减卡" },
        { 790626, "综合优化：启动更快、区块更省、修一堆卡顿" },
        { 665658, "Lithium 的 Forge 移植，tick 与实体优化" },
        { 429235, "压缩内存占用，服开久了不容易爆内存" },
        { 459857, "压缩内存占用（Fabric 版）" },
        { 360438, "tick 与物理优化，服务端提速最明显的一个" },
        { 428912, "网络栈优化，多人联机延迟更稳" },
        { 627566, "修内存泄漏，长时间开服不再越跑越卡" },
        { 550579, "服务端综合优化：区块加载、实体 tick 都管" },
        { 552542, "高人数服务器优化，几十人在线也稳" },
        { 548115, "红石运算优化，红石机器多也不卡" },
        { 521783, "重写光照引擎，区块加载更快" },
        { 349239, "Carpet：服务端规则与调试命令一大堆" },
        { 306612, "Fabric 系模组的前置库，几乎必装" },
        { 288885, "优化工作台/合成查找，大整合包明显提速" },
        { 299540, "优化熔炉逻辑，炉子多的服不再拖 tick" },
        { 233019, "简化怪物 AI 计算，实体多时省性能" },
        { 278494, "1.12 及以下的内存优化，老整合包必备" },
        { 283525, "定位卡顿：可视化看清谁在拖 tick" },
        { 280510, "解除属性上限（生命、攻击），大型整合必备" },
        { 470193, "修联机丢包与登录超时，多人连接更稳" },
        { 230976, "树叶快速消失，砍树不再等" },
        { 314906, "区块认领与保护，防拆家防乱放" },
        { 636608, "圈地 + 队伍权限，防熊孩子拆家" },
        { 491137, "方块操作日志：查谁拆的、谁放的" },
        { 245755, "传送石碑，玩家互相传送不用跑图" },
        { 254268, "刷怪抑制：范围内不再刷怪，护住村庄" },
        { 241160, "修正下界传送门坐标，进出不再跑偏" },
        { 361276, "每人独立战利品箱，多人不再抢箱子" },
        { 416089, "近距离语音，开服就能用（UDP 24454）" },
        { 239197, "用脚本改配方与物品，做整合包必备" },
        { 238086, "JS 脚本改玩法，热重载不用重启" },
        { 416294, "KubeJS 的脚本引擎前置" },
        { 351264, "Kotlin 模组前置，缺它部分模组起不来" },
        { 238222, "物品与配方查询，服务端装了客户端才能查" },
        { 240630, "看掉落来源与生成，调试整合包用" },
        { 228525, "很多模组的前置库，缺它直接崩" },
        { 388172, "动画模组的前置库" },
        { 419699, "跨加载器模组的前置" },
        { 309927, "饰品栏前置，很多装备类模组依赖" },
        { 499980, "Moonlight 前置库，Supplementaries 等依赖" },
        { 342584, "Serilum 系模组的前置" },
        { 283644, "Placebo 前置库" },
        { 74924, "匠魂前置库" },
        { 233105, "McJty 系模组的前置" },
        { 242818, "CodeChicken 系前置" },
        { 454372, "SuperMartijn642 系模组前置" },
        { 438332, "SuperMartijn642 系配置库" },
        { 223794, "大型存储网络，整合包核心" },
        { 268560, "科技线核心：矿石处理与能量" },
        { 328085, "机械与自动化，最好玩也最吃性能" },
        { 223852, "抽屉存储，量大又省空间" },
        { 228756, "更多箱子，装得多还好看" },
        { 231484, "厨房方块，做饭与食物存储" },
        { 276951, "睡袋与吊床，跳过夜晚不设重生点" },
        { 422301, "升级背包，死亡不掉物品" },
        { 618298, "精致背包的前置库" },
        { 250832, "电梯方块，上下楼不用爬楼梯" },
        { 243121, "Quark 一整套小功能，体验提升明显" },
        { 412082, "装饰与实用方块合集" },
        { 225643, "植物魔法，花与法力系统" },
        { 74072, "匠魂：工具与熔炼玩法" },
        { 69162, "CoFH 系模组前置" },
        { 222880, "热力基础：矿石与材料" },
        { 69163, "热力膨胀：机器与能量" },
        { 60028, "钓鱼与水产扩展" },
        { 389665, "更好的废弃矿井结构" },
        { 421850, "YUNG 系结构模组前置" },
        { 220318, "生物群系扩展，世界更好看" },
        { 257814, "CreativeCore 前置库" },
        { 404465, "FTB 任务/队伍的前置库" },
        { 404468, "FTB 组队与权限" },
        { 289412, "FTB 任务系统，做整合包主线" },
    };
    List<ModHit> recCache = null;
    string recKey = "";

    public void ShowRecommended()
    {
        string key = loader + "|" + mc;
        cache = null; cacheKey = "";
        if (recCache != null && recKey == key)
        {
            recMode = true; cache = recCache; page = 1; ShowPage();
            return;
        }

        int my = ++gen;
        status.Text = "正在拉推荐模组…";
        list.Controls.Clear();
        string ldr = CurLoader(), ver = CurMc();
        long[] ids = (ldr == "fabric" || ldr == "quilt") ? RecFabricIds : RecForgeIds;

        ThreadPool.QueueUserWorkItem(delegate
        {
            var got = new List<ModHit>();
            string err = null;
            foreach (var id in ids)
            {
                try
                {
                    if (!ModApi.HasServerFile(id, ver, ldr)) continue;
                    var info = ModApi.Info(id);
                    if (info == null) continue;
                    string note;
                    if (RecNote.TryGetValue(id, out note) && !string.IsNullOrEmpty(note)) info.Desc = note;
                    got.Add(info);
                }
                catch (Exception ex) { err = ex.Message; }
            }
            try
            {
                BeginInvoke(new Action(delegate
                {
                    if (my != gen) return;
                    if (got.Count == 0) { status.Text = "这个版本没匹配到推荐：" + (err ?? "试试换版本或直接搜关键词"); return; }
                    if (got.Count > 50) got = got.GetRange(0, 50);
                    recCache = got; recKey = key;
                    recMode = true; cache = got; page = 1; ShowPage();
                }));
            }
            catch { }
        });
    }
    void RefreshPager()
    {
        if (pageLbl == null) return;
        int ps = recMode ? recPageSize : pageSize;
        int n = cache == null ? 0 : cache.Count;
        int pages = Math.Max(1, (n + ps - 1) / ps);
        pageLbl.Text = "第 " + page + " / " + pages + " 页";
        pvBtn.Enabled = page > 1;
        nxBtn.Enabled = page < pages;
    }

    void Turn(int d)
    {
        if (cache == null) return;
        int ps = recMode ? recPageSize : pageSize;
        int pages = Math.Max(1, (cache.Count + ps - 1) / ps);
        int np = page + d;
        if (np < 1 || np > pages) return;
        page = np;
        ShowPage();
    }

    void DownloadMod(ModHit h, SoftBtn btn)
    {
        btn.Enabled = false;
        status.Text = "正在下载 " + h.Title + " …";
        string ldr = loader, ver = mc, d = dir;
        ThreadPool.QueueUserWorkItem(delegate
        {
            string path = null, err = null;
            try { path = ModApi.Download(h, ver, ldr, d); }
            catch (Exception ex) { err = ex.Message; }
            try
            {
                BeginInvoke(new Action(delegate
                {
                    btn.Enabled = true;
                    if (err != null) { status.Text = "下载失败：" + err; return; }
                    btn.Text = "已下载";
                    status.Text = "已放进 mods：" + Path.GetFileName(path);
                }));
            }
            catch { }
        });
    }
}
class ThemePage : Panel
{
    public Action Back;
    PillGroup modeSeg;
    Stepper dimStep;
    ChipLabel imgLbl;
    List<Swatch> sws = new List<Swatch>();
    Swatch custom;

    public ThemePage()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = UI.Bg;
        Size = new Size(560, 620);

        var c1 = new Card();
        c1.SetBounds(24, 88, 512, 110);
        c1.Controls.Add(UI.L("主题模式", 24, 16, UI.F8, UI.Sub));
        modeSeg = new PillGroup("浅色", "深色");
        modeSeg.SetBounds(24, 42, 464, 36);
        modeSeg.SelectedIndex = UI.Dark ? 1 : 0;
        modeSeg.SelectedChanged += (s, e) =>
        {
            UI.SetColors(modeSeg.SelectedIndex == 1);
            UI.SetAccent(UI.AccentRaw);
            Apply();
        };
        c1.Controls.Add(modeSeg);

        var c2 = new Card();
        c2.SetBounds(24, 210, 512, 118);
        c2.Controls.Add(UI.L("主题色", 24, 16, UI.F8, UI.Sub));
        for (int i = 0; i < UI.Palette.Length; i++)
        {
            var sw = new Swatch(UI.Palette[i]);
            sw.Location = new Point(24 + i * 38, 48);
            sw.Click += (s, e) => PickAccent(((Swatch)s).Value);
            sws.Add(sw);
            c2.Controls.Add(sw);
        }
        custom = new Swatch(UI.AccentRaw);
        custom.Location = new Point(24 + UI.Palette.Length * 38, 48);
        custom.Click += (s, e) => CustomAccent();
        c2.Controls.Add(custom);
        var customBtn = new SoftBtn("自定义…", SoftBtn.Kind.Secondary, UI.CardBg);
        customBtn.SetBounds(24 + (UI.Palette.Length + 1) * 38, 44, 92, 34);
        customBtn.Click += (s, e) => CustomAccent();
        c2.Controls.Add(customBtn);
        c2.Controls.Add(UI.L("选中后立即生效，会记住下次打开", 24, 88, UI.F8, UI.Sub));

        var c3 = new Card();
        c3.SetBounds(24, 340, 512, 214);
        c3.Controls.Add(UI.L("背景图片", 24, 16, UI.F8, UI.Sub));
        imgLbl = UI.L("当前：无（纯色背景）", 24, 42, UI.F8, UI.Ink);
        c3.Controls.Add(imgLbl);

        var pick = new SoftBtn("选择图片", SoftBtn.Kind.Soft, UI.CardBg);
        pick.SetBounds(24, 70, 110, 36);
        pick.Click += (s, e) => PickImage();
        c3.Controls.Add(pick);

        var clr = new SoftBtn("清除", SoftBtn.Kind.Secondary, UI.CardBg);
        clr.SetBounds(144, 70, 84, 36);
        clr.Click += (s, e) =>
        {
            UI.LoadImage("");
            UI.SaveTheme();
            imgLbl.Text = "当前：无（纯色背景）";
            Apply();
        };
        c3.Controls.Add(clr);

        c3.Controls.Add(UI.L("背景暗化", 24, 126, UI.F8, UI.Sub));
        dimStep = new Stepper();
        dimStep.SetBounds(104, 120, 118, 36);
        dimStep.Minimum = 0;
        dimStep.Maximum = 90;
        dimStep.Value = UI.Dim;
        dimStep.ValueChanged2 = () =>
        {
            UI.Dim = dimStep.Value;
            UI.SaveTheme();
            Apply();
        };
        c3.Controls.Add(dimStep);
        c3.Controls.Add(UI.L("暗化越高，图片越淡、文字越清楚", 240, 128, UI.F8, UI.Sub));
        c3.Controls.Add(UI.L("支持 jpg / png / bmp，自动铺满窗口", 24, 168, UI.F8, UI.Sub));

        var reset = new SoftBtn("恢复默认", SoftBtn.Kind.Ghost, UI.Bg);
        reset.SetBounds(24, 566, 104, 40);
        reset.Click += (s, e) =>
        {
            UI.SetColors(false);
            UI.SetAccent(UI.Palette[0]);
            UI.LoadImage("");
            UI.Dim = 55;
            UI.SaveTheme();
            modeSeg.SelectedIndex = 0;
            dimStep.Value = 55;
            imgLbl.Text = "当前：无（纯色背景）";
            MarkAccent();
            Apply();
        };

        var done = new SoftBtn("完成", SoftBtn.Kind.Primary, UI.Bg);
        done.SetBounds(436, 566, 100, 40);
        done.Click += (s, e) => { if (Back != null) Back(); };

        Controls.AddRange(new Control[] { c1, c2, c3, reset, done });

        MarkAccent();
        UpdateImgLabel();
    }

    public void Apply()
    {
        UI.RepaintAll();
        var fm = FindForm();
        if (fm != null) { SyncDeep(fm); fm.Invalidate(true); }
    }

    static void SyncDeep(Control c)
    {
        if (c is Field) ((Field)c).SyncTheme();
        if (c is LogView) ((LogView)c).SyncTheme();
        foreach (Control ch in c.Controls) SyncDeep(ch);
    }

    void PickAccent(Color c)
    {
        UI.SetAccent(c);
        UI.SaveTheme();
        MarkAccent();
        Apply();
    }

    void CustomAccent()
    {
        using (var cd = new ColorDialog())
        {
            cd.Color = UI.AccentRaw;
            cd.FullOpen = true;
            if (cd.ShowDialog(FindForm()) != DialogResult.OK) return;
            custom.Value = cd.Color;
            PickAccent(cd.Color);
        }
    }

    void MarkAccent()
    {
        foreach (var s in sws) s.Selected = s.Value.ToArgb() == UI.AccentRaw.ToArgb();
        bool inPal = false;
        foreach (var p in UI.Palette) if (p.ToArgb() == UI.AccentRaw.ToArgb()) inPal = true;
        custom.Selected = !inPal;
        custom.Value = UI.AccentRaw;
        custom.Invalidate();
    }

    void PickImage()
    {
        using (var ofd = new OpenFileDialog())
        {
            ofd.Title = "选择背景图片";
            ofd.Filter = "图片|*.jpg;*.jpeg;*.png;*.bmp;*.gif|所有文件|*.*";
            try { if (File.Exists(UI.ImagePath)) ofd.InitialDirectory = Path.GetDirectoryName(UI.ImagePath); } catch { }
            if (ofd.ShowDialog(FindForm()) != DialogResult.OK) return;
            string use = ofd.FileName;
            try
            {
                Directory.CreateDirectory(UI.StoreDir);
                string ext = Path.GetExtension(ofd.FileName);
                if (string.IsNullOrEmpty(ext)) ext = ".jpg";
                string dst = Path.Combine(UI.StoreDir, "背景图" + ext);
                foreach (string old in Directory.GetFiles(UI.StoreDir, "背景图.*")) { try { File.Delete(old); } catch { } }
                File.Copy(ofd.FileName, dst, true);
                use = dst;
            }
            catch { }
            UI.LoadImage(use);
            if (UI.BgImage == null)
            {
                MessageBox.Show("这张图片打不开，换一张试试。");
                return;
            }
            UI.SaveTheme();
            UpdateImgLabel();
            Apply();
        }
    }

    void UpdateImgLabel()
    {
        if (string.IsNullOrEmpty(UI.ImagePath)) imgLbl.Text = "当前：无（纯色背景）";
        else
        {
            string p = UI.ImagePath;
            if (p.Length > 46) p = p.Substring(0, 22) + "…" + p.Substring(p.Length - 20);
            imgLbl.Text = "当前：" + p;
        }
    }
}

class FolderPickPage : Panel
{
    public Action<string> Picked;
    public Action Cancel;
    ListBox lb;
    ChipLabel pathLbl;
    ChipLabel hint;
    string cur = "";
    List<string> paths = new List<string>();
    SlimScroll bar;

    public FolderPickPage(string start)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        BackColor = UI.Bg;
        Size = new Size(660, 560);

        pathLbl = UI.Chip("", 30, 96, UI.F9, UI.Ink);
        Controls.Add(pathLbl);

        var up = new SoftBtn("上一级", SoftBtn.Kind.Secondary, UI.Bg);
        up.SetBounds(534, 88, 102, 36);
        up.Click += (s, e) => GoUp();
        Controls.Add(up);

        var host = new Card();
        host.SetBounds(24, 134, 612, 322);
        lb = new ListBox();
        lb.SetBounds(10, 10, 574, 302);
        lb.BorderStyle = BorderStyle.None;
        lb.BackColor = UI.CardBg;
        lb.ForeColor = UI.Ink;
        lb.Font = UI.F9;
        lb.DrawMode = DrawMode.OwnerDrawFixed;
        lb.ItemHeight = 34;
        lb.TabStop = false;
        lb.DrawItem += DrawRow;
        lb.DoubleClick += (s, e) => EnterSelected();
        lb.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { EnterSelected(); e.Handled = true; } };
        lb.HandleCreated += (s, e) => HideBar();
        lb.MouseEnter += (s, e) => { if (!lb.Focused) lb.Focus(); };
        host.Controls.Add(lb);
        bar = new SlimScroll();
        bar.SetBounds(592, 12, 6, 298);
        bar.ScrollTo = delegate(int i)
        {
            try { lb.TopIndex = Math.Max(0, Math.Min(i, Math.Max(0, lb.Items.Count - 1))); } catch { }
        };
        host.Controls.Add(bar);
        bar.BringToFront();
        var sync = new System.Windows.Forms.Timer { Interval = 120 };
        sync.Tick += (s, e) => SyncBar();
        sync.Start();
        Disposed += (s, e) => { sync.Stop(); sync.Dispose(); };
        Controls.Add(host);

        hint = UI.Chip("双击文件夹进下一层", 30, 470, UI.F8, UI.Sub);
        Controls.Add(hint);

        var mk = new SoftBtn("新建文件夹", SoftBtn.Kind.Secondary, UI.Bg);
        mk.SetBounds(24, 492, 132, 44);
        mk.Click += (s, e) => NewFolder();
        Controls.Add(mk);

        var cancel = new SoftBtn("取消", SoftBtn.Kind.Secondary, UI.Bg);
        cancel.SetBounds(356, 492, 96, 44);
        cancel.Click += (s, e) => { if (Cancel != null) Cancel(); };
        Controls.Add(cancel);

        var ok = new SoftBtn("选这个文件夹", SoftBtn.Kind.Primary, UI.Bg);
        ok.SetBounds(464, 492, 172, 44);
        ok.Click += (s, e) => Confirm();
        Controls.Add(ok);

        Load(string.IsNullOrEmpty(start) ? "" : start);
    }

    void HideBar()
    {
        try { SB.ShowScrollBar(lb.Handle, 1, false); } catch { }
    }

    void SyncBar()
    {
        if (bar == null || lb == null || !lb.IsHandleCreated) return;
        int visible = Math.Max(1, lb.ClientSize.Height / Math.Max(1, lb.ItemHeight));
        bar.SetRange(lb.Items.Count, visible, lb.TopIndex);
    }

    void DrawRow(object s, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var b = new SolidBrush(UI.CardBg)) g.FillRectangle(b, e.Bounds);
        var r = new Rectangle(e.Bounds.X + 6, e.Bounds.Y + 2, e.Bounds.Width - 12, e.Bounds.Height - 4);
        if ((e.State & DrawItemState.Selected) != 0)
        {
            using (var pth = UI.Round(r, 8))
            using (var b2 = new SolidBrush(UI.Mix(UI.CardBg, UI.Accent, 0.22)))
                g.FillPath(b2, pth);
        }
        string pre = cur == "" ? "[盘] " : "▸ ";
        using (var b3 = new SolidBrush(UI.Ink))
            g.DrawString(pre + lb.Items[e.Index].ToString(), UI.F9, b3, r.X + 10, r.Y + 7);
    }

    void Load(string path)
    {
        try
        {
            lb.BeginUpdate();
            lb.Items.Clear();
            paths.Clear();
            if (string.IsNullOrEmpty(path))
            {
                cur = "";
                pathLbl.Text = "当前位置：电脑";
                foreach (var dr in DriveInfo.GetDrives())
                {
                    bool ok = false;
                    try { ok = dr.IsReady; } catch { ok = false; }
                    if (!ok) continue;
                    string nm;
                    try { nm = dr.Name + "  " + (string.IsNullOrEmpty(dr.VolumeLabel) ? "" : dr.VolumeLabel); }
                    catch { nm = dr.Name; }
                    lb.Items.Add(nm.Trim());
                    paths.Add(dr.RootDirectory.FullName);
                }
            }
            else
            {
                cur = path;
                pathLbl.Text = "当前位置：" + path;
                var dirs = Directory.GetDirectories(path);
                Array.Sort(dirs, StringComparer.OrdinalIgnoreCase);
                foreach (var dd in dirs)
                {
                    try
                    {
                        var attr = File.GetAttributes(dd);
                        if ((attr & FileAttributes.Hidden) != 0 || (attr & FileAttributes.System) != 0) continue;
                    }
                    catch { continue; }
                    string name;
                    try { name = Path.GetFileName(dd); } catch { name = dd; }
                    if (string.IsNullOrEmpty(name)) continue;
                    lb.Items.Add(name);
                    paths.Add(dd);
                }
            }
            lb.EndUpdate();
            HideBar();
            SyncBar();
            if (string.IsNullOrEmpty(cur)) hint.Text = "先选磁盘，再进到具体文件夹，别直接放在盘符根目录";
            else if (lb.Items.Count == 0) hint.Text = "这里没有子文件夹，可以直接点右下角";
            else hint.Text = "双击文件夹进下一层，也可以点右下角直接选这个文件夹";
        }
        catch (Exception ex) { hint.Text = "打不开：" + ex.Message; }
    }

    void GoUp()
    {
        if (string.IsNullOrEmpty(cur)) return;
        try
        {
            var p = Directory.GetParent(cur);
            Load(p == null ? "" : p.FullName);
        }
        catch { Load(""); }
    }

    void EnterSelected()
    {
        if (lb.SelectedIndex < 0 || lb.SelectedIndex >= paths.Count) return;
        Load(paths[lb.SelectedIndex]);
    }

    void NewFolder()
    {
        if (string.IsNullOrEmpty(cur)) { hint.Text = "先选一个磁盘"; return; }
        try
        {
            string baseName = Path.Combine(cur, "新建文件夹");
            string use = baseName;
            int i = 2;
            while (Directory.Exists(use)) { use = baseName + i; i++; }
            Directory.CreateDirectory(use);
            Load(cur);
            if (lb.Items.Count > 0) { lb.SelectedIndex = lb.Items.Count - 1; lb.TopIndex = Math.Max(0, lb.Items.Count - (lb.ClientSize.Height / Math.Max(1, lb.ItemHeight))); }
        }
        catch (Exception ex) { hint.Text = "建不了：" + ex.Message; }
    }

    void Confirm()
    {
        if (string.IsNullOrEmpty(cur)) { hint.Text = "先选一个磁盘，再进到文件夹"; return; }
        if (Picked != null) Picked(cur);
    }
}

class SlimScroll : Control
{
    public Action<int> ScrollTo;
    int total, visible, top;
    bool dragging;
    int dragY, dragTop;

    public SlimScroll()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Visible = false;
    }

    public void SetRange(int totalItems, int visibleItems, int topIndex)
    {
        total = Math.Max(0, totalItems);
        visible = Math.Max(1, visibleItems);
        top = Math.Max(0, Math.Min(topIndex, MaxTop));
        bool need = total > visible;
        if (Visible != need) Visible = need;
        Invalidate();
    }

    int MaxTop { get { return Math.Max(0, total - visible); } }

    Rectangle Thumb()
    {
        if (MaxTop <= 0 || Height <= 20) return new Rectangle(0, 0, Width, Height);
        int h = Math.Max(30, (int)Math.Round(Height * (double)visible / total));
        int y = (int)Math.Round((Height - h) * (double)top / MaxTop);
        return new Rectangle(0, y, Width, h);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (MaxTop <= 0) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var r = Thumb();
        using (var path = UI.Round(r, Width / 2))
        using (var b = new SolidBrush(dragging ? UI.Accent : UI.Mix(UI.CardBg, UI.Sub, 0.55)))
            e.Graphics.FillPath(b, path);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left || MaxTop <= 0) return;
        var r = Thumb();
        if (r.Contains(e.Location)) { dragging = true; dragY = e.Y; dragTop = top; Capture = true; }
        else
        {
            int next = top + (e.Y < r.Y ? -visible : visible);
            if (ScrollTo != null) ScrollTo(next);
        }
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!dragging) return;
        int h = Thumb().Height;
        int range = Height - h;
        if (range <= 0) return;
        int next = dragTop + (int)Math.Round((e.Y - dragY) * (double)MaxTop / range);
        if (ScrollTo != null) ScrollTo(next);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        dragging = false;
        Capture = false;
        Invalidate();
    }
}
class HelpPage : Panel
{
    public Action Back;

    public HelpPage()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        BackColor = UI.Bg;
        Size = new Size(640, 580);

        var card = new Card();
        card.SetBounds(24, 90, 592, 420);
        Controls.Add(card);

        int y = 20;
        Add(card, "① 选一个文件夹当服务器目录", ref y, true);
        Add(card, "建议 D 盘，别放 C 盘。下载的 jar、配置、日志都在这里。", ref y, false);
        Add(card, "② 选加载器和版本", ref y, true);
        Add(card, "Forge / NeoForge / Fabric / Quilt 都能装，顺手定内存。", ref y, false);
        Add(card, "③ 自动安装", ref y, true);
        Add(card, "自动下安装器、装服务端、写 eula 和配置，生成「开始.bat」。", ref y, false);
        Add(card, "装完怎么开服", ref y, true);
        Add(card, "双击目录里的「开始.bat」就是开服，默认端口 25565。", ref y, false);
        Add(card, "朋友进服地址：你的IP:25565（同一个 WiFi 用内网 IP）", ref y, false);
        Add(card, "Java 版本要对上", ref y, true);
        Add(card, "1.16 及以下 → Java 8；1.17 ~ 1.20.4 → Java 17", ref y, false);
        Add(card, "1.20.5 以上 → Java 21。装错了开服会直接报错。", ref y, false);
        Add(card, "模组", ref y, true);
        Add(card, "首页「搜索服务器模组」，只列服务端能用的，直接进 mods。", ref y, false);
        Add(card, "主题和设置", ref y, true);
        Add(card, "右上角小圆点换主题；设置存在「应用存储」，可改位置。", ref y, false);

        var done = new SoftBtn("知道了", SoftBtn.Kind.Primary, UI.Bg);
        done.SetBounds(474, 524, 142, 44);
        done.Click += (s, e) => { if (Back != null) Back(); };
        Controls.Add(done);
    }

    void Add(Card card, string text, ref int y, bool head)
    {
        var l = UI.L(text, 26, y, head ? UI.F10B : UI.F9, head ? UI.Ink : UI.Sub);
        card.Controls.Add(l);
        y += head ? 26 : 23;
    }
}
static class SB
{
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    public static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
}
class LanPage : Panel
{
    public string CurDir { get { return dir; } }
    public Action Back;
    string dir;
    PillGroup toolSeg;
    Combo dirBox;
    ChipLabel stat, codeLbl, codeTitle, urlLbl, modeTip;
    Field codeField;
    LogView log;
    SoftBtn goBtn, copyBtn, urlBtn;
    int port = 25565;
    string invite = "";
    volatile bool working = false;
    volatile bool stopFlag = false;
    IntPtr campWnd = IntPtr.Zero;
    DateTime lastStart = DateTime.MinValue;
    string tool = "campfire";
    string dlUrl = "https://burningtnt.github.io/Terracotta/";

    public LanPage(string d)
    {
        dir = d;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        BackColor = UI.Bg;
        Size = new Size(780, 640);

        var c1 = new Card();
        c1.SetBounds(24, 88, 732, 146);
        c1.Controls.Add(UI.L("服务器", 22, 14, UI.F8, UI.Sub));
        dirBox = new Combo();
        dirBox.SetBounds(22, 38, 520, 36);
        FillDirs();
        c1.Controls.Add(dirBox);
        var pick = new SoftBtn("换服务器…", SoftBtn.Kind.Secondary, UI.CardBg);
        pick.SetBounds(552, 38, 156, 36);
        pick.Click += (s, e) => AskChange();
        c1.Controls.Add(pick);
        c1.Controls.Add(UI.L("联机软件", 22, 86, UI.F8, UI.Sub));
        toolSeg = new PillGroup("Campfire", "陶瓦联机", "红石联机");
        toolSeg.SetBounds(104, 80, 604, 36);
        toolSeg.SelectedChanged += (s, e) => ChangeTool();
        c1.Controls.Add(toolSeg);
        Controls.Add(c1);

        var c2 = new Card();
        c2.SetBounds(24, 244, 732, 88);
        codeTitle = UI.L("邀请码 / 连接地址", 22, 12, UI.F8, UI.Sub);
        c2.Controls.Add(codeTitle);
        codeField = new Field();
        codeField.SetBounds(22, 36, 430, 36);
        codeField.ReadOnly2 = true;
        codeField.Text = "（还没创建房间，点右下角开始）";
        c2.Controls.Add(codeField);
        copyBtn = new SoftBtn("复制", SoftBtn.Kind.Soft, UI.CardBg);
        copyBtn.SetBounds(462, 36, 84, 36);
        copyBtn.Click += (s, e) => { if (!string.IsNullOrEmpty(invite)) { SetClip(invite); codeTitle.Text = "已复制，发给朋友即可"; } };
        c2.Controls.Add(copyBtn);
        urlBtn = new SoftBtn("打开下载地址", SoftBtn.Kind.Secondary, UI.CardBg);
        urlBtn.SetBounds(556, 36, 152, 36);
        urlBtn.Click += (s, e) => { try { Process.Start(dlUrl); } catch { } };
        c2.Controls.Add(urlBtn);
        Controls.Add(c2);

        stat = UI.Chip("就绪", 30, 342, UI.F9, UI.Accent);
        Controls.Add(stat);
        modeTip = UI.Chip("", 30, 366, UI.F8, UI.Sub);
        Controls.Add(modeTip);

        log = new LogView();
        log.SetBounds(24, 392, 732, 170);
        Controls.Add(log);

        var openBat = new SoftBtn("只打开服务器", SoftBtn.Kind.Secondary, UI.Bg);
        openBat.SetBounds(24, 576, 148, 44);
        openBat.Click += (s, e) => { new Thread(new ThreadStart(delegate { StartServer(); })).Start(); };
        Controls.Add(openBat);

        var openTool = new SoftBtn("打开联机软件", SoftBtn.Kind.Secondary, UI.Bg);
        openTool.SetBounds(184, 576, 148, 44);
        openTool.Click += (s, e) => { new Thread(new ThreadStart(delegate { OpenToolOnly(); })).Start(); };
        Controls.Add(openTool);

        goBtn = new SoftBtn("开始：开服 + 建房", SoftBtn.Kind.Primary, UI.Bg);
        goBtn.SetBounds(524, 576, 232, 44);
        goBtn.Click += (s, e) => StartAll();
        Controls.Add(goBtn);

        ChangeTool();
    }

    void FillDirs()
    {
        var set = new List<string>();
        Action<string> add = delegate (string x)
        {
            if (string.IsNullOrEmpty(x)) return;
            try { if (Directory.Exists(x) && !set.Contains(x)) set.Add(x); } catch { }
        };
        add(dir);
        try
        {
            string lf = UI.StorePath("last.txt");
            if (File.Exists(lf)) add(File.ReadAllText(lf).Trim());
        }
        catch { }
        try
        {
            foreach (var drive in Directory.GetLogicalDrives())
            {
                if (drive.StartsWith("C", StringComparison.OrdinalIgnoreCase)) continue;
                foreach (var d2 in Directory.GetDirectories(drive))
                    try { if (File.Exists(Path.Combine(d2, "开始.bat"))) add(d2); } catch { }
            }
        }
        catch { }
        foreach (var x in set) dirBox.Items.Add(x);
        string best = null;
        foreach (var x in set) { try { if (File.Exists(Path.Combine(x, "开始.bat"))) { best = x; break; } } catch { } }
        bool dirOk = false;
        try { dirOk = !string.IsNullOrEmpty(dir) && Directory.Exists(dir) && File.Exists(Path.Combine(dir, "开始.bat")); } catch { }
        if (!dirOk && best != null) { dir = best; }
        int si = dirBox.Items.IndexOf(dir);
        if (dirBox.Items.Count > 0) dirBox.SelectedIndex = si >= 0 ? si : 0;
        dirBox.SelectedIndexChanged += (s, e) =>
        {
            string sel = dirBox.SelectedItem;
            if (string.IsNullOrEmpty(sel)) return;
            dir = sel;
            port = Lan.ReadPort(dir);
            var m0 = FindForm() as MainForm; if (m0 != null) m0.SetHeadSub(dir);
        };
    }

    void AskChange()
    {
        var mf = FindForm() as MainForm;
        if (mf == null) return;
        mf.ShowFolderForPublic(dir, "选服务器文件夹（里面有 开始.bat）", delegate (string d2)
        {
            if (File.Exists(Path.Combine(d2, "开始.bat")) || Directory.Exists(d2))
            {
                dir = d2;
                int idx2 = dirBox.Items.IndexOf(d2);
                if (idx2 < 0) { dirBox.Items.Add(d2); idx2 = dirBox.Items.Count - 1; }
                if (dirBox.SelectedIndex != idx2) dirBox.SelectedIndex = idx2; else { port = Lan.ReadPort(d2); }
                port = Lan.ReadPort(dir);
                Log("已切换服务器：" + d2);
                var m1 = FindForm() as MainForm; if (m1 != null) m1.SetHeadSub(d2);
            }
        });
    }

    void ChangeTool()
    {
        tool = toolSeg.SelectedIndex == 0 ? "campfire" : (toolSeg.SelectedIndex == 1 ? "taowa" : "redstone");
        if (tool == "campfire") { dlUrl = "https://campfire-org.github.io/"; modeTip.Text = "Campfire 是独立软件：自动开服、建房、复制邀请码"; }
        else if (tool == "taowa") { dlUrl = "https://burningtnt.github.io/Terracotta/"; modeTip.Text = "陶瓦联机（Terracotta）：自动下载到 服务器目录\\联机工具\\陶瓦联机，开服后打开它建房"; }
        else { dlUrl = "https://modrinth.com/mod/redstoneonline"; modeTip.Text = "红石联机是 Fabric 1.20.1 客户端 mod，服务端无需装。点「开始」会开服并把 mod 下到 mods"; }
        invite = "";
        codeTitle.Text = "邀请码 / 连接地址";
        codeField.Text = "（还没创建房间，点右下角开始）";
    }

    void Ui(Action a) { if (!IsHandleCreated || IsDisposed) return; try { BeginInvoke(a); } catch { } }
    void Stat(string s) { Ui(delegate { stat.Text = s; }); }

    void Log(string s) { Ui(delegate { log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + s + "\r\n"); }); }
    void SetClip(string s) { try { Invoke(new Action(delegate { for (int i = 0; i < 10; i++) { try { Clipboard.SetText(s); return; } catch { Thread.Sleep(150); } } })); } catch { } }

    void StartServer()
    {
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) { Stat("先选服务器文件夹（下拉框或换服务器…）"); Log("当前服务器目录无效：" + (dir == null ? "(空)" : dir)); return; }
        if (!File.Exists(Path.Combine(dir, "开始.bat"))) { Stat("这个目录里没有 开始.bat"); Log("目录 " + dir + " 里没有 开始.bat"); return; }
        port = Lan.ReadPort(dir);
        if (Lan.PortOpen(port, 800))
        {
            Stat("服务器已在运行（端口 " + port + "），直接用");
            Log("端口 " + port + " 已在监听，跳过启动");
            return;
        }
        Stat("正在启动服务器…控制台会最小化");
        IntPtr h;
        if (!Lan.RunBat(dir, out h)) { Stat("启动失败，请手动双击 开始.bat"); return; }
        Log("已执行 开始.bat，等待 world 加载（最多 8 分钟）");
        DateTime t0 = DateTime.Now;
        DateTime lastTip = DateTime.MinValue;
        DateTime lastMirror = DateTime.MinValue;
        while ((DateTime.Now - t0).TotalSeconds < 480 && !stopFlag)
        {
            int sec = (int)(DateTime.Now - t0).TotalSeconds;
            if (Lan.ServerReady(dir, port))
            {
                Stat("服务器已就绪，端口 " + port);
                Log("服务器 Done，用了 " + sec + " 秒");
                foreach (string extra in Lan.MirrorLines(dir, 2)) Log("  " + extra);
                return;
            }
            if ((DateTime.Now - lastTip).TotalSeconds >= 5)
            {
                lastTip = DateTime.Now;
                bool busy = Lan.PortOpen(port, 200);
                Stat("等待服务器… " + sec + " 秒（端口" + (busy ? "已监听" : "还没监听") + "）");
            }
            if ((DateTime.Now - lastMirror).TotalSeconds >= 15)
            {
                lastMirror = DateTime.Now;
                foreach (string extra in Lan.MirrorLines(dir, 1)) Log("  · " + extra);
            }
            Thread.Sleep(1500);
        }
        Stat("服务器启动超时，下面是最新日志，看最后几行报错");
        foreach (string extra in Lan.TailLog(dir, 12)) Log("  ! " + extra);
    }

    string FindTool()
    {
        try
        {
            if (tool == "campfire") return Lan.FindCampfire();
            if (tool == "taowa")
            {
                string baseDir = Path.Combine(dir, "联机工具", "陶瓦联机");
                string saved = UI.StorePath("net_taowa.txt");
                string root = baseDir;
                if (File.Exists(saved)) { string p = File.ReadAllText(saved).Trim(); if (Directory.Exists(p)) root = p; }
                string e = Lan.FindFirst(root, "*.exe");
                if (e != null) return e;
                string alt = @"D:\陶瓦联机";
                if (Directory.Exists(alt)) { string e2 = Lan.FindFirst(alt, "*.exe"); if (e2 != null) return e2; }
            }
        }
        catch { }
        return null;
    }

    void OpenToolOnly()
    {
        if (tool == "redstone") { Stat("红石联机没有独立程序，点右侧「打开下载地址」拿 mod"); try { Process.Start(dlUrl); } catch { } return; }
        string exe = FindTool();
        if (exe == null && tool == "taowa")
        {
            Stat("没装陶瓦联机，正在自动下载…");
            Log("下载陶瓦联机到 " + Path.Combine(dir, "联机工具", "陶瓦联机"));
            exe = Lan.DownloadTerracotta(dir, null);
            Log(exe != null ? "已下载：" + exe : "下载失败，点右侧打开下载地址手动装");
        }
        if (exe == null) { Stat("没找到联机软件，点右侧「打开下载地址」装一下"); return; }
        try { Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe) }); Stat("已打开 " + Path.GetFileName(exe)); }
        catch (Exception ex) { Stat("打开失败：" + ex.Message); }
    }

    void StartAll()
    {
        if (working || (DateTime.Now - lastStart).TotalSeconds < 2) { Stat("正在执行中，等一下…"); return; }
        lastStart = DateTime.Now;
        if (tool == "redstone")
        {
            working = true;
            Ui(delegate { goBtn.Enabled = false; });
            new Thread(new ThreadStart(delegate
            {
                try
                {
                    StartServer();
                    string mdir = Path.Combine(dir, "mods");
                    Directory.CreateDirectory(mdir);
                    try
                    {
                        string json = Web.Get("https://mod.mcimirror.top/modrinth/v2/project/redstoneonline/version", 20000);
                        var m = Regex.Match(json, "\"url\"\\s*:\\s*\"([^\"]+\\.jar)\"");
                        if (m.Success)
                        {
                            string fn = Path.Combine(mdir, Uri.UnescapeDataString(Path.GetFileName(m.Groups[1].Value)));
                            using (var wc = new System.Net.WebClient()) { wc.Headers.Add("User-Agent", "Mozilla/5.0"); wc.DownloadFile(m.Groups[1].Value, fn); }
                            Log("红石联机 mod 已下载：" + fn);
                            Stat("服务器已开，mod 已下到 mods。注意：它要装在客户端（1.20.1 Fabric），不是服务端");
                            Ui(delegate { codeTitle.Text = "红石联机 mod 下载地址"; codeField.Text = dlUrl; });
                        }
                        else { Stat("没找到红石联机 mod 下载，点右侧打开下载页"); }
                    }
                    catch (Exception ex) { Stat("红石联机 mod 下载失败：" + ex.Message + "，点右侧打开下载页"); }
                }
                finally { working = false; Ui(delegate { goBtn.Enabled = true; }); }
            })).Start();
            return;
        }
        working = true;
        invite = "";
        Ui(delegate { goBtn.Enabled = false; });
        new Thread(new ThreadStart(Run)).Start();
    }

    void Run()
    {
        try
        {
            StartServer();
            if (!Lan.PortOpen(port, 5000))
            {
                Stat("服务器没起来：端口 " + port + " 没有监听，先修好再建房");
                Log("端口 " + port + " 不通，日志最后几行：");
                foreach (string extra in Lan.TailLog(dir, 10)) Log("  ! " + extra);
                return;
            }
            if (tool == "campfire") RunCampfire();
            else RunTaowa();
        }
        catch (Exception ex) { Stat("出错：" + ex.Message); }
        finally { working = false; Ui(delegate { goBtn.Enabled = true; }); }
    }

    void RunCampfire()
    {
        string exe = Lan.FindCampfire();
        if (string.IsNullOrEmpty(exe)) { Stat("没找到 Campfire，点右侧「打开下载地址」"); Log("Campfire 官网 " + dlUrl); return; }
        Stat("正在打开 Campfire…");
        campWnd = Lan.EnsureCampfire(exe, 90);
        if (campWnd == IntPtr.Zero) { Stat("Campfire 没起来，手动打开看看"); return; }
        Lan.MinimizeWnd(campWnd);
        Thread.Sleep(1200);
        Stat("正在创建房间…");
        string code = Lan.CreateRoom(campWnd, port, delegate (string s) { Stat(s); });
        if (string.IsNullOrEmpty(code)) { Stat("没拿到邀请码，手动在 Campfire 里看看"); Lan.MinimizeWnd(campWnd); return; }
        invite = code;
        SetClip(code);
        Ui(delegate
        {
            codeTitle.Text = "已创建房间，邀请码已复制（发给朋友即可）";
            codeField.Text = code;
            codeField.Box.Font = UI.F10B;
        });
        Stat("完成：服务器在跑，房间已创建");
        Log("邀请码 " + code + " 已复制");
        Lan.MinimizeWnd(campWnd);
    }

    void RunTaowa()
    {
        OpenToolOnly();
        string exe = FindTool();
        if (exe == null) return;
        invite = "";
        Stat("陶瓦联机已打开，请在里面新建房间");
        Log("操作：新建房间 → 目标地址 127.0.0.1，端口 " + port + " → 创建");
        Log("陶瓦联机下载地址：" + dlUrl);
        Ui(delegate { codeField.Text = "（房间创建后，复制房间链接到这里自动粘贴）"; });
    }
}

static class Lan
{
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int cmd);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool EnumWindows(EnumProc cb, IntPtr l);
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
    delegate bool EnumProc(IntPtr h, IntPtr l);

    public static int ReadPort(string dir)
    {
        try
        {
            foreach (string line in File.ReadAllLines(Path.Combine(dir, "server.properties")))
            {
                string l = line.Trim();
                if (l.StartsWith("server-port="))
                {
                    int p;
                    if (int.TryParse(l.Substring(12).Trim(), out p) && p > 0 && p < 65536) return p;
                }
            }
        }
        catch { }
        return 25565;
    }

    public static bool PortOpen(int p, int ms)
    {
        try
        {
            using (var c = new System.Net.Sockets.TcpClient())
            {
                var ar = c.BeginConnect("127.0.0.1", p, null, null);
                if (!ar.AsyncWaitHandle.WaitOne(ms)) return false;
                c.EndConnect(ar);
                return true;
            }
        }
        catch { return false; }
    }

    public static string ReadShared(string path)
    {
        try
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            using (var sr = new StreamReader(fs, Encoding.UTF8))
                return sr.ReadToEnd();
        }
        catch { return ""; }
    }

    public static bool ServerReady(string dir, int port)
    {
        if (!PortOpen(port, 500)) return false;
        try
        {
            string p = Path.Combine(dir, "logs", "latest.log");
            var fi = new FileInfo(p);
            if (!fi.Exists) return false;
            if ((DateTime.Now - fi.LastWriteTime).TotalMinutes > 10) return false;
            return ReadShared(p).Contains("Done (");
        }
        catch { }
        return false;
    }

    public static string LogPath(string dir) { return Path.Combine(dir, "logs", "latest.log"); }

    public static List<string> TailLog(string dir, int n)
    {
        var list = new List<string>();
        try
        {
            string txt = ReadShared(LogPath(dir));
            if (string.IsNullOrEmpty(txt)) return list;
            var keep = new List<string>();
            foreach (var l in txt.Replace("\r", "").Split('\n'))
            {
                string s = l.Trim();
                if (s.Length == 0 || s.Contains("[DEBUG]")) continue;
                keep.Add(s);
            }
            for (int i = Math.Max(0, keep.Count - n); i < keep.Count; i++) list.Add(keep[i]);
        }
        catch { }
        return list;
    }

    static string lastMirrorKey = "";
    public static List<string> MirrorLines(string dir, int n)
    {
        var res = new List<string>();
        try
        {
            foreach (var l in TailLog(dir, 60))
            {
                if (!l.Contains("[INFO]")) continue;
                if (!(l.Contains("Done (") || l.Contains("Starting minecraft server") || l.Contains("Forge Mod Loader")
                      || l.Contains("Preparing") || l.Contains("Loading dimension"))) continue;
                string key = dir + "|" + l;
                if (key == lastMirrorKey) continue;
                lastMirrorKey = key;
                res.Add(l);
            }
            if (res.Count > n) res = res.GetRange(res.Count - n, n);
        }
        catch { }
        return res;
    }

    static Dictionary<long, string> SnapshotTerminals()
    {
        var list = new Dictionary<long, string>();
        try
        {
            EnumWindows(delegate (IntPtr h, IntPtr l)
            {
                if (!IsWindowVisible(h)) return true;
                var cb = new System.Text.StringBuilder(128);
                GetClassName(h, cb, 128);
                string cls = cb.ToString();
                if (cls == "CASCADIA_HOSTING_WINDOW_CLASS" || cls == "ConsoleWindowClass")
                {
                    var sb = new System.Text.StringBuilder(256);
                    GetWindowText(h, sb, 256);
                    list[h.ToInt64()] = sb.ToString();
                }
                return true;
            }, IntPtr.Zero);
        }
        catch { }
        return list;
    }

    public static void MinimizeWnd(IntPtr h)
    {
        if (h == IntPtr.Zero) return;
        try { if (!IsWindowVisible(h) && !IsIconic(h)) return; ShowWindow(h, 6); } catch { }
    }

    public static bool RunBat(string dir, out IntPtr consoleWnd)
    {
        consoleWnd = IntPtr.Zero;
        var before = SnapshotTerminals();
        Process p = null;
        try
        {
            var psi = new ProcessStartInfo(Path.Combine(dir, "开始.bat"));
            psi.WorkingDirectory = dir;
            psi.UseShellExecute = true;
            psi.WindowStyle = ProcessWindowStyle.Minimized;
            p = Process.Start(psi);
        }
        catch { return false; }
        for (int i = 0; i < 25 && consoleWnd == IntPtr.Zero; i++)
        {
            Thread.Sleep(400);
            try { if (p != null) { p.Refresh(); if (p.MainWindowHandle != IntPtr.Zero) { consoleWnd = p.MainWindowHandle; break; } } } catch { }
            var now = SnapshotTerminals();
            foreach (var kv in now)
            {
                string old;
                bool isNew = !before.TryGetValue(kv.Key, out old);
                bool changed = !isNew && old != kv.Value;
                string t = kv.Value ?? "";
                bool looks = t.IndexOf("cmd", StringComparison.OrdinalIgnoreCase) >= 0 || t.IndexOf("开始", StringComparison.Ordinal) >= 0;
                if (isNew || (changed && looks)) { consoleWnd = (IntPtr)kv.Key; break; }
            }
        }
        MinimizeWnd(consoleWnd);
        return true;
    }

    public static string FindCampfire()
    {
        string[] cand = new string[]
        {
            @"D:\Campfire\Campfire.exe",
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Campfire\Campfire.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), @"Campfire\Campfire.exe")
        };
        foreach (string c in cand) { try { if (File.Exists(c)) return c; } catch { } }
        try
        {
            string saved = UI.StorePath("net_campfire.txt");
            if (File.Exists(saved)) { string p = File.ReadAllText(saved).Trim(); if (File.Exists(p)) return p; }
        }
        catch { }
        try { foreach (string d in Directory.GetDirectories(@"D:\")) { string c = Path.Combine(d, "Campfire.exe"); if (File.Exists(c)) return c; } } catch { }
        return "";
    }

    static IntPtr FindCampWindow(int pid)
    {
        IntPtr found = IntPtr.Zero;
        try
        {
            EnumWindows(delegate (IntPtr h, IntPtr l)
            {
                uint p;
                GetWindowThreadProcessId(h, out p);
                if (p == (uint)pid)
                {
                    var sb = new System.Text.StringBuilder(64);
                    GetWindowText(h, sb, 64);
                    if (sb.ToString() == "Campfire") { found = h; return false; }
                }
                return true;
            }, IntPtr.Zero);
        }
        catch { }
        return found;
    }

    public static IntPtr EnsureCampfire(string exe, int timeoutSec)
    {
        foreach (Process p in Process.GetProcessesByName("Campfire"))
        {
            try
            {
                IntPtr h0 = FindCampWindow(p.Id);
                if (h0 == IntPtr.Zero) h0 = p.MainWindowHandle;
                if (h0 != IntPtr.Zero) { MinimizeWnd(h0); return h0; }
            }
            catch { }
        }
        try { Process.Start(new ProcessStartInfo(exe) { WorkingDirectory = Path.GetDirectoryName(exe) }); }
        catch { return IntPtr.Zero; }
        DateTime t0 = DateTime.Now;
        while ((DateTime.Now - t0).TotalSeconds < timeoutSec)
        {
            Thread.Sleep(700);
            foreach (Process p in Process.GetProcessesByName("Campfire"))
            {
                try { p.Refresh(); if (p.MainWindowHandle != IntPtr.Zero) return p.MainWindowHandle; } catch { }
            }
        }
        return IntPtr.Zero;
    }

    static System.Windows.Automation.AutomationElement Root(IntPtr h)
    {
        try { return System.Windows.Automation.AutomationElement.FromHandle(h); }
        catch { return null; }
    }

    static System.Windows.Automation.AutomationElement FindEl(System.Windows.Automation.AutomationElement root, string id)
    {
        if (root == null) return null;
        try
        {
            return root.FindFirst(System.Windows.Automation.TreeScope.Descendants,
                new System.Windows.Automation.PropertyCondition(System.Windows.Automation.AutomationElement.AutomationIdProperty, id));
        }
        catch { return null; }
    }

    static System.Windows.Automation.AutomationElement FindBtn(System.Windows.Automation.AutomationElement root, params string[] names)
    {
        if (root == null) return null;
        try
        {
            var all = root.FindAll(System.Windows.Automation.TreeScope.Descendants,
                new System.Windows.Automation.PropertyCondition(System.Windows.Automation.AutomationElement.ControlTypeProperty, System.Windows.Automation.ControlType.Button));
            foreach (System.Windows.Automation.AutomationElement a in all)
            {
                string n = a.Current.Name;
                foreach (string want in names) if (n == want) return a;
            }
        }
        catch { }
        return null;
    }

    static void InvokeEl(System.Windows.Automation.AutomationElement el)
    {
        if (el == null) throw new Exception("界面元素未找到");
        object pat;
        if (el.TryGetCurrentPattern(System.Windows.Automation.InvokePattern.Pattern, out pat)) { ((System.Windows.Automation.InvokePattern)pat).Invoke(); return; }
        if (el.TryGetCurrentPattern(System.Windows.Automation.SelectionItemPattern.Pattern, out pat)) { ((System.Windows.Automation.SelectionItemPattern)pat).Select(); return; }
        if (el.TryGetCurrentPattern(System.Windows.Automation.TogglePattern.Pattern, out pat)) { ((System.Windows.Automation.TogglePattern)pat).Toggle(); return; }
        throw new Exception("该控件不支持自动点击");
    }

    public static string CreateRoom(IntPtr hwnd, int port, Action<string> step)
    {
        var root = Root(hwnd);
        var running = FindEl(root, "LabCode");
        if (running != null)
        {
            string c0 = (running.Current.Name ?? "").Trim();
            if (c0.Length >= 8 && c0.Contains("-"))
            {
                step("房间已在运行，复用邀请码");
                var copy0 = FindEl(root, "BtnCopyCode");
                if (copy0 != null) { try { InvokeEl(copy0); } catch { } }
                return c0;
            }
        }
        var cancel = FindEl(root, "BtnCancelWork");
        if (cancel != null) { try { InvokeEl(cancel); } catch { } Thread.Sleep(1500); root = Root(hwnd); }
        var tab = FindEl(root, "TabHome");
        if (tab == null)
        {
            var back0 = FindEl(root, "BtnBack");
            if (back0 != null) { try { InvokeEl(back0); } catch { } Thread.Sleep(1500); root = Root(hwnd); tab = FindEl(root, "TabHome"); }
        }
        if (tab != null)
        {
            try
            {
                object pat;
                if (tab.TryGetCurrentPattern(System.Windows.Automation.SelectionItemPattern.Pattern, out pat))
                {
                    var sp = (System.Windows.Automation.SelectionItemPattern)pat;
                    if (!sp.Current.IsSelected) sp.Select();
                }
            }
            catch { }
        }
        Thread.Sleep(900);
        System.Windows.Automation.AutomationElement tile = null;
        DateTime t0 = DateTime.Now;
        while ((DateTime.Now - t0).TotalSeconds < 15)
        {
            root = Root(hwnd);
            tile = FindEl(root, "TileCreate");
            if (tile != null) break;
            Thread.Sleep(500);
        }
        if (tile == null)
        {
            var back = FindEl(root, "BtnBack");
            if (back != null) { try { InvokeEl(back); } catch { } Thread.Sleep(1500); tile = FindEl(Root(hwnd), "TileCreate"); }
        }
        if (tile == null) return null;
        step("已点击「创建房间」");
        InvokeEl(tile);
        t0 = DateTime.Now;
        bool manualTried = false;
        while ((DateTime.Now - t0).TotalSeconds < 150)
        {
            root = Root(hwnd);
            var codeEl = FindEl(root, "LabCode");
            if (codeEl != null)
            {
                string c = (codeEl.Current.Name ?? "").Trim();
                if (c.Length >= 8 && c.Contains("-"))
                {
                    var copyBtn = FindEl(root, "BtnCopyCode");
                    if (copyBtn != null) { try { InvokeEl(copyBtn); } catch { } }
                    return c;
                }
            }
            double el = (DateTime.Now - t0).TotalSeconds;
            if (!manualTried && el > 10)
            {
                var mp = FindEl(root, "BtnManualPort");
                if (mp != null)
                {
                    manualTried = true;
                    step("改为手动指定端口 " + port);
                    try { InvokeEl(mp); } catch { }
                    Thread.Sleep(1200);
                    root = Root(hwnd);
                    var edit = FindEl(root, "TxtPort");
                    if (edit != null)
                    {
                        try
                        {
                            object vp;
                            if (edit.TryGetCurrentPattern(System.Windows.Automation.ValuePattern.Pattern, out vp))
                                ((System.Windows.Automation.ValuePattern)vp).SetValue(port.ToString());
                        }
                        catch { }
                        Thread.Sleep(400);
                        var ok = FindBtn(root, "确定", "确认", "確認", "OK");
                        if (ok != null) { try { InvokeEl(ok); } catch { } }
                    }
                }
                else manualTried = true;
            }
            Thread.Sleep(800);
        }
        return null;
    }

    public static string FindFirst(string dir, string pattern)
    {
        try
        {
            foreach (string f in Directory.GetFiles(dir, pattern, SearchOption.AllDirectories)) return f;
        }
        catch { }
        return null;
    }

    public static string DownloadTerracotta(string srvDir, string customDir)
    {
        string exeDir = string.IsNullOrEmpty(customDir) ? Path.Combine(srvDir, "联机工具", "陶瓦联机") : customDir;
        Directory.CreateDirectory(exeDir);
        string exist = FindFirst(exeDir, "*.exe");
        if (exist != null) return exist;
        string url = null;
        try
        {
            string json = Web.Get("https://api.github.com/repos/burningtnt/Terracotta/releases/latest", 20000);
            var m = Regex.Match(json, "\"browser_download_url\"\\s*:\\s*\"([^\"]*windows-x86_64-pkg\\.tar\\.gz)\"");
            if (m.Success) url = m.Groups[1].Value;
        }
        catch { }
        if (url == null) url = "https://github.com/burningtnt/Terracotta/releases/download/v0.4.2/terracotta-0.4.2-windows-x86_64-pkg.tar.gz";
        string pkg = Path.Combine(exeDir, "terracotta.tar.gz");
        try
        {
            using (var wc = new System.Net.WebClient())
            {
                wc.Headers.Add("User-Agent", "Mozilla/5.0");
                wc.DownloadFile(url, pkg);
            }
        }
        catch { return null; }
        try
        {
            var psi = new ProcessStartInfo("tar", "-xzf \"" + pkg + "\" -C \"" + exeDir + "\"");
            psi.WorkingDirectory = exeDir;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            var pr = Process.Start(psi);
            pr.WaitForExit(60000);
        }
        catch { }
        try { if (File.Exists(pkg)) File.Delete(pkg); } catch { }
        return FindFirst(exeDir, "*.exe");
    }
}

// ===== 工具箱 =====
static class ToolData
{
    public static string StoreFile(string n) { return Path.Combine(UI.StoreDir, n); }

    public static void BumpRun()
    {
        try
        {
            string f = StoreFile("runs.txt");
            int total = 0, today = 0; string last = "";
            if (System.IO.File.Exists(f))
            {
                foreach (var raw in System.IO.File.ReadAllLines(f))
                {
                    int i = raw.IndexOf('=');
                    if (i <= 0) continue;
                    string k = raw.Substring(0, i).Trim(), v = raw.Substring(i + 1).Trim();
                    if (k == "total") int.TryParse(v, out total);
                    else if (k == "today") int.TryParse(v, out today);
                    else if (k == "date") last = v;
                }
            }
            string d = DateTime.Now.ToString("yyyy-MM-dd");
            if (last != d) { today = 0; last = d; }
            total++; today++;
            System.IO.File.WriteAllText(f, "total=" + total + "\r\ntoday=" + today + "\r\ndate=" + last + "\r\n", Encoding.UTF8);
        }
        catch { }
    }

    public static string RunInfo()
    {
        try
        {
            string f = StoreFile("runs.txt");
            if (!System.IO.File.Exists(f)) return "还没有启动记录";
            int total = 0, today = 0; string last = "";
            foreach (var raw in System.IO.File.ReadAllLines(f))
            {
                int i = raw.IndexOf('=');
                if (i <= 0) continue;
                string k = raw.Substring(0, i).Trim(), v = raw.Substring(i + 1).Trim();
                if (k == "total") int.TryParse(v, out total);
                else if (k == "today") int.TryParse(v, out today);
                else if (k == "date") last = v;
            }
            string d = DateTime.Now.ToString("yyyy-MM-dd");
            if (last != d) today = 0;
            return "累计启动 " + total + " 次 · 今天 " + today + " 次";
        }
        catch { return "读取失败"; }
    }

    public static string BatJava(string bat)
    {
        try
        {
            if (!System.IO.File.Exists(bat)) return "";
            foreach (var line in System.IO.File.ReadAllLines(bat))
            {
                Match m = Regex.Match(line, "([A-Za-z]:\\\\[^\"\\r\\n]*?java\\.exe)", RegexOptions.IgnoreCase);
                if (m.Success) return m.Groups[1].Value;
            }
        }
        catch { }
        return "";
    }

    public static string JavaRaw(string exe)
    {
        try
        {
            var psi = new ProcessStartInfo(exe, "-version");
            psi.RedirectStandardError = true;
            psi.RedirectStandardOutput = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            var p = Process.Start(psi);
            string s = p.StandardError.ReadToEnd() + p.StandardOutput.ReadToEnd();
            p.WaitForExit(4000);
            Match m = Regex.Match(s, "\"([^\"]+)\"");
            if (m.Success) return m.Groups[1].Value;
            Match m2 = Regex.Match(s, "version \"?([0-9][^\"\\s]*)");
            if (m2.Success) return m2.Groups[1].Value;
        }
        catch { }
        return "";
    }

    public static string JavaVer(string exe)
    {
        string v = JavaRaw(exe);
        return v == "" ? "Java（版本未识别）" : "Java " + v;
    }
}

class ToolboxPage : Panel
{
    public Action Back;
    string dir;
    LogView log;
    ChipLabel stat, dirLbl;
    Field urlBox, nameBox;
    SoftBtn dlBtn;
    volatile bool downloading = false;

    [StructLayout(LayoutKind.Sequential)]
    struct MEMSTATUS
    {
        public uint dwLength, dwMemoryLoad;
        public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile;
        public ulong ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
    }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMSTATUS s);
    [DllImport("kernel32.dll")] static extern bool SetProcessWorkingSetSize(IntPtr h, IntPtr min, IntPtr max);

    public ToolboxPage(string d)
    {
        uiHost = this;
        dir = d;
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
        {
            string[] cand = new string[] { @"D:\服务器", @"D:\测试" };
            foreach (var c in cand) { if (Directory.Exists(c)) { dir = c; break; } }
        }
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        BackColor = UI.Bg;
        Size = new Size(780, 700);

        // ---- 常用工具 3x3 ----
        var c1 = new Card();
        c1.SetBounds(24, 88, 732, 182);
        c1.Controls.Add(UI.L("常用工具", 22, 12, UI.F8, UI.Sub));
        AddTool(c1, 22, 38, "内存优化", MemOpt);
        AddTool(c1, 254, 38, "清理游戏垃圾", CleanJunk);
        AddTool(c1, 486, 38, "今日人品", Luck);
        AddTool(c1, 22, 84, "启动自检", SelfCheck);
        AddTool(c1, 254, 84, "创建快捷方式", Shortcut);
        AddTool(c1, 486, 84, "启动计数", RunCount);
        AddTool(c1, 22, 130, "Java 管理", JavaTool);
        AddTool(c1, 254, 130, "模组检查", ModCheck);
        AddTool(c1, 486, 130, "崩溃分析", CrashTool);
        Controls.Add(c1);

        // ---- 下载自定义文件 ----
        var c2 = new Card();
        c2.SetBounds(24, 278, 732, 164);
        c2.Controls.Add(UI.L("下载自定义文件", 22, 10, UI.F8, UI.Sub));
        c2.Controls.Add(UI.L("下载地址", 22, 40, UI.F8, UI.Sub));
        urlBox = new Field();
        urlBox.SetBounds(96, 34, 614, 34);
        c2.Controls.Add(urlBox);
        c2.Controls.Add(UI.L("文件名", 22, 84, UI.F8, UI.Sub));
        nameBox = new Field();
        nameBox.SetBounds(96, 78, 300, 34);
        c2.Controls.Add(nameBox);
        dirLbl = UI.Chip(dir == null ? "保存到：未选择目录" : "保存到：" + dir, 404, 84, UI.F8, UI.Sub);
        dirLbl.Cursor = Cursors.Hand;
        dirLbl.Click += delegate { OpenDir(); };
        c2.Controls.Add(dirLbl);
        dlBtn = new SoftBtn("开始下载", SoftBtn.Kind.Primary, UI.CardBg);
        dlBtn.SetBounds(548, 118, 162, 38);
        dlBtn.Click += delegate { Download(); };
        c2.Controls.Add(dlBtn);
        var openBtn = new SoftBtn("打开保存目录", SoftBtn.Kind.Secondary, UI.CardBg);
        openBtn.SetBounds(376, 118, 162, 38);
        openBtn.Click += delegate { OpenDir(); };
        c2.Controls.Add(openBtn);
        Controls.Add(c2);

        log = new LogView();
        log.SetBounds(24, 450, 732, 140);
        Controls.Add(log);

        stat = UI.Chip("就绪", 30, 596, UI.F9, UI.Accent);
        Controls.Add(stat);

        Log("工具箱已就绪。当前目录：" + (string.IsNullOrEmpty(dir) ? "（没有，部分工具需要先在首页装一个）" : dir));
    }

    void AddTool(Card c, int x, int y, string t, Action act)
    {
        var b = new SoftBtn(t, SoftBtn.Kind.Secondary, UI.CardBg);
        b.SetBounds(x, y, 224, 38);
        b.Click += delegate { try { act(); } catch (Exception ex) { Log("出错：" + ex.Message); } };
        c.Controls.Add(b);
    }

    void Log(string s)
    {
        log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + s + "\r\n");
    }
    void Stat(string s) { stat.Text = s; }
    static string MB(ulong b) { return (b / 1048576.0).ToString("0.0") + " MB"; }

    bool HasDir()
    {
        if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) return true;
        Log("还没有可用的服务器目录：先在首页装一个，或去「一键开服并联机」里选一个");
        Stat("缺少服务器目录");
        return false;
    }

    void OpenDir()
    {
        try
        {
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) Process.Start("explorer.exe", "\"" + dir + "\"");
            else Log("目录还不存在");
        }
        catch { }
    }

    // 1 内存优化
    void MemOpt()
    {
        MEMSTATUS m = new MEMSTATUS();
        m.dwLength = (uint)Marshal.SizeOf(typeof(MEMSTATUS));
        ulong before = 0, total = 0;
        if (GlobalMemoryStatusEx(ref m)) { before = m.ullAvailPhys; total = m.ullTotalPhys; }
        long wsBefore = Process.GetCurrentProcess().WorkingSet64;
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        try { SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, new IntPtr(-1), new IntPtr(-1)); } catch { }
        m = new MEMSTATUS();
        m.dwLength = (uint)Marshal.SizeOf(typeof(MEMSTATUS));
        ulong after = before;
        if (GlobalMemoryStatusEx(ref m)) after = m.ullAvailPhys;
        long wsAfter = Process.GetCurrentProcess().WorkingSet64;
        Log("系统物理内存 " + MB(total) + "，可用 " + MB(before) + " → " + MB(after));
        Log("本程序工作集 " + MB((ulong)Math.Max(0, wsBefore)) + " → " + MB((ulong)Math.Max(0, wsAfter)));
        Stat("内存优化完成");
    }

    // 2 清理游戏垃圾
    void CleanJunk()
    {
        if (!HasDir()) return;
        var targets = new List<string>();
        string lg = Path.Combine(dir, "logs");
        try { targets.AddRange(Directory.GetFiles(lg, "*.log.*")); } catch { }
        try { targets.AddRange(Directory.GetFiles(lg, "*.gz")); } catch { }
        try { targets.AddRange(Directory.GetFiles(Path.Combine(dir, "crash-reports"), "*")); } catch { }
        try { targets.AddRange(Directory.GetFiles(Path.Combine(lg, "debug"), "*")); } catch { }
        long freed = 0; int n = 0;
        foreach (var t in targets)
        {
            try { long len = new FileInfo(t).Length; File.Delete(t); freed += len; n++; } catch { }
        }
        try
        {
            string dbg = Path.Combine(lg, "debug");
            if (Directory.Exists(dbg) && Directory.GetFileSystemEntries(dbg).Length == 0) Directory.Delete(dbg);
        }
        catch { }
        Log("清理完成：删除 " + n + " 个文件，释放 " + MB((ulong)freed));
        Stat(n == 0 ? "没有可清理的垃圾" : "清理完成，释放 " + MB((ulong)freed));
    }

    // 3 今日人品
    void Luck()
    {
        DateTime t = DateTime.Now;
        long seed = t.Year * 10000L + t.Month * 100 + t.Day;
        int v = (int)((seed * 37 + 11) % 101);
        string msg;
        if (v >= 95) msg = "欧皇附体，今天适合开新档";
        else if (v >= 80) msg = "手气不错，先去挖点钻石";
        else if (v >= 60) msg = "中规中矩，按计划推进就好";
        else if (v >= 40) msg = "有点背，备份存档再动手";
        else if (v >= 20) msg = "今天别碰红石电路";
        else msg = "建议只挂机，别做重大决定";
        Log("今日人品 " + v + " / 100 —— " + msg);
        Stat("今日人品 " + v + " / 100");
    }

    // 4 启动自检
    void SelfCheck()
    {
        if (!HasDir()) return;
        Log("开始自检：" + dir);
        int bad = 0;
        bool hasBat = false;
        try { hasBat = File.Exists(Path.Combine(dir, "开始.bat")); } catch { }
        Check("启动脚本 开始.bat", hasBat, ref bad);

        bool eula = false;
        try
        {
            string f = Path.Combine(dir, "eula.txt");
            if (File.Exists(f)) foreach (var l in File.ReadAllLines(f)) if (l.Trim().ToLower().StartsWith("eula=true")) eula = true;
        }
        catch { }
        Check("eula.txt 已同意", eula, ref bad);

        bool prop = false; string port = "25565";
        try
        {
            string f = Path.Combine(dir, "server.properties");
            if (File.Exists(f))
            {
                prop = true;
                foreach (var l in File.ReadAllLines(f))
                {
                    string s = l.Trim();
                    if (s.StartsWith("server-port=")) { port = s.Substring(12).Trim(); break; }
                }
            }
        }
        catch { }
        Check("server.properties 存在（端口 " + port + "）", prop, ref bad);

        int mods = 0;
        try { if (Directory.Exists(Path.Combine(dir, "mods"))) mods = Directory.GetFiles(Path.Combine(dir, "mods"), "*.jar").Length; } catch { }
        Log("· mods 里 " + mods + " 个 jar");
        Log("· 加载器：" + (Directory.GetFiles(dir, "forge-*.jar").Length > 0 ? "Forge" : (Directory.GetFiles(dir, "fabric-server-launch.jar").Length > 0 ? "Fabric" : "见目录里的 jar")));

        string java = ToolData.BatJava(Path.Combine(dir, "开始.bat"));
        if (java == "") Log("· 开始.bat 没写死 java 路径，走系统 PATH");
        else Check("java 路径可用", File.Exists(java), ref bad);

        int pnum = 25565;
        int.TryParse(port, out pnum);
        if (Lan.PortOpen(pnum, 500)) Log("· 端口 " + pnum + " 已被占用（可能服务器正在运行）");
        else Log("· 端口 " + pnum + " 空闲，可以开服");

        Log(bad == 0 ? "自检通过，可以开服" : "自检结束：有 " + bad + " 项需要修");
        Stat(bad == 0 ? "自检通过" : "自检发现 " + bad + " 个问题");
    }

    void Check(string name, bool ok, ref int bad)
    {
        Log((ok ? "✓ " : "✗ ") + name);
        if (!ok) bad++;
    }

    // 5 创建快捷方式
    void Shortcut()
    {
        try
        {
            string bat = string.IsNullOrEmpty(dir) ? "" : Path.Combine(dir, "开始.bat");
            bool useBat = bat != "" && File.Exists(bat);
            string target = useBat ? bat : Application.ExecutablePath;
            string name = useBat ? "EBSW 开服" : "EBSW";
            string lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), name + ".lnk");
            Type t = Type.GetTypeFromProgID("WScript.Shell");
            if (t == null) { Log("系统不支持创建快捷方式"); return; }
            object sh = Activator.CreateInstance(t);
            object sc = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, sh, new object[] { lnk });
            Type st = sc.GetType();
            st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { target });
            st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, sc, new object[] { Path.GetDirectoryName(target) });
            st.InvokeMember("IconLocation", BindingFlags.SetProperty, null, sc, new object[] { Application.ExecutablePath + ",0" });
            st.InvokeMember("Description", BindingFlags.SetProperty, null, sc, new object[] { "EBSW · 一键开服" });
            st.InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
            try
            {
                string oldLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Minecraft 开服.lnk");
                if (File.Exists(oldLnk) && oldLnk != lnk) File.Delete(oldLnk);
            }
            catch { }
            Log("已在桌面创建快捷方式：" + name + ".lnk → " + target);
            Stat("快捷方式已创建");
        }
        catch (Exception ex) { Log("创建快捷方式失败：" + ex.Message); }
    }

    // 6 启动计数
    void RunCount()
    {
        Log(ToolData.RunInfo());
        Stat("已读取启动次数");
    }

// 7 Java 管理（检测 + 缺哪个就下载哪个）
    volatile bool javaBusy = false;

    List<string> JavaCandidates()
    {
        var found = new List<string>();
        Action<string> add = delegate (string j)
        {
            if (string.IsNullOrEmpty(j)) return;
            try { if (File.Exists(j) && !found.Contains(j)) found.Add(j); } catch { }
        };
        try
        {
            string root = @"D:\meixiyuan\meta\java_versions";
            if (Directory.Exists(root))
                foreach (var d2 in Directory.GetDirectories(root)) add(Path.Combine(d2, "bin", "java.exe"));
        }
        catch { }
        try
        {
            string root2 = Path.Combine(UI.StoreDir, "java");
            if (Directory.Exists(root2))
                foreach (var d2 in Directory.GetDirectories(root2)) add(Path.Combine(d2, "bin", "java.exe"));
        }
        catch { }
        try
        {
            string jh = Environment.GetEnvironmentVariable("JAVA_HOME");
            if (!string.IsNullOrEmpty(jh)) add(Path.Combine(jh, "bin", "java.exe"));
        }
        catch { }
        return found;
    }

    static int JavaMajor(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return 0;
        Match m = Regex.Match(raw, "(\\d+)\\.(\\d+)");
        if (!m.Success)
        {
            Match m1 = Regex.Match(raw, "(\\d+)");
            int only = 0;
            if (m1.Success && int.TryParse(m1.Groups[1].Value, out only)) return only;
            return 0;
        }
        int a = 0, b = 0;
        int.TryParse(m.Groups[1].Value, out a);
        int.TryParse(m.Groups[2].Value, out b);
        return a == 1 ? b : a;
    }

    void JavaTool()
    {
        if (javaBusy) { Log("Java 检测/下载还没结束，等一下"); return; }
        javaBusy = true;
        Stat("正在检测 Java…");
        Log("开始检测本机 Java…");
        var th = new Thread(new ThreadStart(JavaScan));
        th.IsBackground = true;
        th.Start();
    }

    void JavaScan()
    {
        try
        {
            var found = JavaCandidates();
            var majors = new List<int>();
            foreach (var j in found)
            {
                string raw = ToolData.JavaRaw(j);
                int mv = JavaMajor(raw);
                if (mv > 0 && !majors.Contains(mv)) majors.Add(mv);
                string j2 = j, r2 = raw;
                Ui(delegate { Log("· Java " + (r2 == "" ? "?" : r2) + "  " + j2); });
            }
            if (found.Count == 0) Ui(delegate { Log("一个 Java 都没找到"); });

            int[] need = new int[] { 8, 17, 21, 25 };
            var missing = new List<int>();
            foreach (var n in need) { if (!majors.Contains(n)) missing.Add(n); }

            if (missing.Count == 0)
            {
                Ui(delegate { Log("Java 8 / 17 / 21 / 25 都在，不需要下载"); });
            }
            else
            {
                string names = "";
                foreach (var n in missing) names += (names == "" ? "" : "、") + "Java " + n;
                string names2 = names;
                string dest = Path.Combine(UI.StoreDir, "java");
                Ui(delegate { Log("缺 " + names2 + "，自动下载到 " + dest); });
                foreach (var n in missing) DownloadJava(n);
            }

            if (!string.IsNullOrEmpty(dir))
            {
                string bat = Path.Combine(dir, "开始.bat");
                if (File.Exists(bat))
                {
                    string cur = ToolData.BatJava(bat);
                    if (cur == "")
                    {
                        Ui(delegate { Log("开始.bat 没写死 java 路径，走系统 PATH，不用改"); });
                    }
                    else if (File.Exists(cur))
                    {
                        string c2 = cur;
                        Ui(delegate { Log("开始.bat 里的 java 有效：" + c2); });
                    }
                    else
                    {
                        var all = JavaCandidates();
                        if (all.Count > 0)
                        {
                            string best = all[0];
                            try
                            {
                                File.Copy(bat, bat + ".bak", true);
                                string txt = File.ReadAllText(bat);
                                File.WriteAllText(bat, txt.Replace(cur, best), Encoding.Default);
                                string b2 = best;
                                Ui(delegate { Log("开始.bat 里路径失效，已改为：" + b2 + "（原文件备份为 开始.bat.bak）"); });
                            }
                            catch (Exception ex) { Ui(delegate { Log("改写 开始.bat 失败：" + ex.Message); }); }
                        }
                    }
                }
            }
            Ui(delegate { Stat("Java 检查完成"); });
        }
        catch (Exception ex)
        {
            Ui(delegate { Log("Java 检测出错：" + ex.Message); Stat("Java 检测失败"); });
        }
        finally { javaBusy = false; }
    }

    static class JLog
    {
        public static Action<string> Hook;
        public static void W(string s) { var h = Hook; if (h != null) { try { h(s); } catch { } } }
    }

    static string HttpText(string url)
    {
        var req = (HttpWebRequest)WebRequest.Create(url);
        req.UserAgent = "EBSW/1.0";
        req.Timeout = 30000;
        req.AllowAutoRedirect = true;
        using (var resp = req.GetResponse())
        using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
            return sr.ReadToEnd();
    }

    static bool JavaInstalled(string d)
    {
        try { return File.Exists(Path.Combine(d, "bin", "java.exe")); } catch { return false; }
    }

    // 从 Mojang 官方 java-runtime 拉一套完整 JRE（国内可直连，缺点是分文件下载）
    public static bool MojangJava(int feature, string dir2)
    {
        string comp = "";
        if (feature == 8) comp = "jre-legacy";
        else if (feature == 17) comp = "java-runtime-gamma";
        else if (feature == 21) comp = "java-runtime-delta";
        else if (feature == 25) comp = "java-runtime-epsilon";
        else return false;

        JLog.W("  查询 Mojang 运行时元数据（" + comp + "）…");
        string meta = HttpText("https://launchermeta.mojang.com/v1/products/java-runtime/2ec0cc96c44e5a76b9c8b7c39df7210883d12871/all.json");
        int wi = meta.IndexOf("\"windows-x64\"");
        if (wi < 0) throw new Exception("元数据里没有 windows-x64");
        int ci = meta.IndexOf("\"" + comp + "\"", wi);
        if (ci < 0) throw new Exception("元数据里没有 " + comp);
        Match m = Regex.Match(meta.Substring(ci), "\"manifest\"\\s*:\\s*\\{[^{}]*?\"url\"\\s*:\\s*\"([^\"]+)\"");
        if (!m.Success) throw new Exception("没拿到 " + comp + " 的 manifest 地址");
        string manUrl = m.Groups[1].Value.Replace("\\/", "/");

        var ser = new System.Web.Script.Serialization.JavaScriptSerializer();
        ser.MaxJsonLength = int.MaxValue;
        var man = (Dictionary<string, object>)ser.DeserializeObject(HttpText(manUrl));
        if (!man.ContainsKey("files")) throw new Exception("manifest 结构不对");
        var files = (Dictionary<string, object>)man["files"];

        var jobs = new List<KeyValuePair<string, string>>();
        foreach (var kv in files)
        {
            var info = kv.Value as Dictionary<string, object>;
            if (info == null) continue;
            object tv; info.TryGetValue("type", out tv);
            if ((tv as string) != "file") continue;
            object dv; info.TryGetValue("downloads", out dv);
            var dl = dv as Dictionary<string, object>;
            if (dl == null || !dl.ContainsKey("raw")) continue;
            var raw = dl["raw"] as Dictionary<string, object>;
            if (raw == null || !raw.ContainsKey("url")) continue;
            jobs.Add(new KeyValuePair<string, string>(kv.Key, (string)raw["url"]));
        }
        if (jobs.Count == 0) throw new Exception("manifest 里没有可下载文件");

        if (Directory.Exists(dir2)) Directory.Delete(dir2, true);
        Directory.CreateDirectory(dir2);

        int done = 0, fail = 0, lastPct = -20;
        string firstErr = "";
        using (var wc = new WebClient())
        {
            wc.Headers.Add("User-Agent", "EBSW/1.0");
            foreach (var job in jobs)
            {
                string dst = Path.Combine(dir2, job.Key.Replace('/', '\\'));
                try
                {
                    string pd = Path.GetDirectoryName(dst);
                    if (!string.IsNullOrEmpty(pd)) Directory.CreateDirectory(pd);
                    wc.DownloadFile(job.Value, dst);
                }
                catch (Exception ex) { fail++; if (firstErr == "") firstErr = ex.Message; }
                done++;
                int pct = done * 100 / jobs.Count;
                if (pct >= lastPct + 20)
                {
                    lastPct = pct;
                    JLog.W("  " + pct + "%  " + done + "/" + jobs.Count + " 个文件");
                }
            }
        }
        if (fail > 0) throw new Exception(fail + " 个文件下载失败：" + firstErr);
        if (!JavaInstalled(dir2)) throw new Exception("下载完没有 bin\\java.exe");
        JLog.W("  Mojang 源下载完成：" + jobs.Count + " 个文件");
        return true;
    }

    // 只走 Mojang 源（供调试入口复用）
    public static bool FetchJava(int feature, string dir2, Action<string> sink)
    {
        JLog.Hook = sink;
        try { return MojangJava(feature, dir2); }
        finally { JLog.Hook = null; }
    }

    bool DownloadJava(int feature)
    {
        string root = Path.Combine(UI.StoreDir, "java");
        string dirM = Path.Combine(root, "mojang-" + feature);
        string dirT = Path.Combine(root, "temurin-" + feature);
        try
        {
            Directory.CreateDirectory(root);
            if (JavaInstalled(dirM) || JavaInstalled(dirT))
            {
                Ui(delegate { Log("· Java " + feature + " 已存在，跳过"); });
                return true;
            }
            Ui(delegate { Log("↓ 开始获取 Java " + feature + " …"); });
            bool got = false;
            try
            {
                got = FetchJava(feature, dirM, delegate (string s) { ToolboxPage.JLogToUi(s); });
            }
            catch (Exception ex1)
            {
                string e1 = ex1.Message;
                Ui(delegate { Log("  Mojang 源不可用：" + e1); });
            }
            if (got)
            {
                string d4 = dirM;
                Ui(delegate { Log("✓ Java " + feature + " 已装到 " + d4); });
                return true;
            }
            try { if (Directory.Exists(dirM)) Directory.Delete(dirM, true); } catch { }
            Ui(delegate { Log("  改用 Adoptium 源…"); });
            return TemurinJava(feature, dirT);
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            Ui(delegate { Log("✗ Java " + feature + " 下载失败：" + msg); });
            return false;
        }
    }

    static ToolboxPage uiHost;
    static void JLogToUi(string s)
    {
        var h = uiHost;
        if (h == null) return;
        h.Ui(delegate { h.Log(s); });
    }

    bool TemurinJava(int feature, string dir2)
    {
        string root = Path.GetDirectoryName(dir2);
        string zip = Path.Combine(root, "_jre" + feature + ".zip");
        try
        {
            string api = "https://api.adoptium.net/v3/assets/latest/" + feature + "/hotspot?os=windows&architecture=x64&image_type=jre";
            string json = HttpText(api);
            Match mz = Regex.Match(json, "\"link\"\\s*:\\s*\"([^\"]+\\.zip)\"");
            if (!mz.Success) throw new Exception("没拿到 JRE 下载地址");
            string url = mz.Groups[1].Value.Replace("\\/", "/");
            Ui(delegate { Log("↓ 下载 Java " + feature + "（" + url + "）"); });
            var req = (HttpWebRequest)WebRequest.Create(url);
            req.UserAgent = "EBSW/1.0";
            req.Timeout = 30000;
            req.ReadWriteTimeout = 180000;
            req.AllowAutoRedirect = true;
            long got = 0, total = 0;
            using (var resp = req.GetResponse())
            using (var s = resp.GetResponseStream())
            using (var fs = new FileStream(zip, FileMode.Create, FileAccess.Write))
            {
                total = resp.ContentLength;
                byte[] buf = new byte[131072];
                int r, lastPct = -20;
                while ((r = s.Read(buf, 0, buf.Length)) > 0)
                {
                    fs.Write(buf, 0, r);
                    got += r;
                    if (total > 0)
                    {
                        int pct = (int)(got * 100 / total);
                        if (pct >= lastPct + 20)
                        {
                            lastPct = pct;
                            int p2 = pct;
                            long g2 = got, t2 = total;
                            Ui(delegate { Log("  " + p2 + "%  " + MB((ulong)g2) + " / " + MB((ulong)t2)); });
                        }
                    }
                }
            }
            Ui(delegate { Log("  下载完成 " + MB((ulong)got) + "，解压中…"); });

            if (Directory.Exists(dir2)) Directory.Delete(dir2, true);
            Directory.CreateDirectory(dir2);
            using (var za = ZipFile.OpenRead(zip))
            {
                string prefix = "";
                if (za.Entries.Count > 0)
                {
                    string first = za.Entries[0].FullName.Replace('\\', '/');
                    int sl = first.IndexOf('/');
                    if (sl > 0) prefix = first.Substring(0, sl + 1);
                }
                foreach (var e in za.Entries)
                {
                    if (e.FullName.EndsWith("/") || e.FullName.EndsWith("\\")) continue;
                    string rel = e.FullName.Replace('\\', '/');
                    if (prefix != "" && rel.StartsWith(prefix)) rel = rel.Substring(prefix.Length);
                    if (rel == "") continue;
                    string dst = Path.Combine(dir2, rel.Replace('/', '\\'));
                    string pd = Path.GetDirectoryName(dst);
                    if (!string.IsNullOrEmpty(pd)) Directory.CreateDirectory(pd);
                    e.ExtractToFile(dst, true);
                }
            }
            try { File.Delete(zip); } catch { }
            bool ok = JavaInstalled(dir2);
            string d3 = dir2;
            Ui(delegate { Log(ok ? "✓ Java " + feature + " 已装到 " + d3 : "✗ Java " + feature + " 解压后没找到 bin\\java.exe"); });
            return ok;
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            Ui(delegate { Log("✗ Java " + feature + " 下载失败：" + msg); });
            try { if (File.Exists(zip)) File.Delete(zip); } catch { }
            return false;
        }
    }
    // 8 模组检查
    void ModCheck()
    {
        if (!HasDir()) return;
        string md = Path.Combine(dir, "mods");
        if (!Directory.Exists(md)) { Log("这个目录里没有 mods 文件夹"); Stat("没有 mods 文件夹"); return; }
        string[] jars;
        try { jars = Directory.GetFiles(md, "*.jar"); } catch { jars = new string[0]; }
        Log("mods 里共 " + jars.Length + " 个 jar");

        var others = new List<string>();
        try
        {
            foreach (var f in Directory.GetFiles(md))
            {
                if (!f.ToLower().EndsWith(".jar")) others.Add(Path.GetFileName(f));
            }
        }
        catch { }
        if (others.Count > 0)
        {
            string list = "";
            for (int i = 0; i < others.Count && i < 5; i++) list += (i > 0 ? "、" : "") + others[i];
            Log("非 jar 文件 " + others.Count + " 个（建议删掉）：" + list);
        }

        var map = new Dictionary<string, List<string>>();
        foreach (var j in jars)
        {
            string fn = Path.GetFileName(j);
            string key = Regex.Replace(fn, "[-_][vV]?[0-9].*$", "").ToLower();
            if (!map.ContainsKey(key)) map[key] = new List<string>();
            map[key].Add(fn);
        }
        int dup = 0;
        foreach (var kv in map)
        {
            if (kv.Value.Count > 1)
            {
                dup++;
                Log("同名多版本：" + string.Join(" / ", kv.Value.ToArray()) + " —— 只留一个");
            }
        }
        if (dup == 0) Log("没有同名模组重复");
        Log("提示：兼容性还要看模组是否支持当前 MC 版本与加载器。");
        Stat(dup == 0 ? "模组检查完成" : "发现 " + dup + " 组重复模组");
    }

    // 9 崩溃分析
    void CrashTool()
    {
        if (!HasDir()) return;
        string file = "";
        try
        {
            string cr = Path.Combine(dir, "crash-reports");
            if (Directory.Exists(cr))
            {
                var fs = Directory.GetFiles(cr, "*.txt");
                DateTime best = DateTime.MinValue;
                foreach (var f in fs)
                {
                    DateTime w = File.GetLastWriteTime(f);
                    if (w > best) { best = w; file = f; }
                }
            }
        }
        catch { }

        string desc = "", ex1 = "", all = "";
        if (file != "")
        {
            Log("崩溃报告：" + Path.GetFileName(file));
            var lines = File.ReadAllLines(file);
            int n = Math.Min(lines.Length, 200);
            for (int i = 0; i < n; i++)
            {
                string l = lines[i];
                if (desc == "" && l.Trim().StartsWith("Description:")) desc = l.Trim();
                if (ex1 == "" && (l.Contains("Exception") || l.Contains("Error:"))) ex1 = l.Trim();
            }
            all = string.Join("\n", lines) + desc + ex1;
        }
        else
        {
            string lg = Path.Combine(dir, "logs", "latest.log");
            if (!File.Exists(lg)) { Log("没找到崩溃报告，也没有 latest.log"); Stat("没有可分析的日志"); return; }
            Log("没有 crash-reports，改看 latest.log 的最后一段");
            var lines = File.ReadAllLines(lg);
            int start = Math.Max(0, lines.Length - 300);
            for (int i = start; i < lines.Length; i++)
            {
                if (ex1 == "" && (lines[i].Contains("ERROR") || lines[i].Contains("Exception"))) ex1 = lines[i].Trim();
            }
            all = string.Join("\n", lines) + ex1;
            desc = ex1;
        }

        if (!string.IsNullOrEmpty(desc)) Log("结论： " + desc);
        if (!string.IsNullOrEmpty(ex1) && ex1 != desc) Log("异常： " + ex1);

        string advice = "没有匹配到常见错误，把日志里第一条 ERROR 发出来看看";
        if (all.Contains("OutOfMemoryError")) advice = "内存不够：把 -Xmx 调大（4G 起步），或减少模组";
        else if (all.Contains("UnsupportedClassVersionError")) advice = "Java 版本不对：1.16 以下用 Java 8，1.17~1.20.4 用 17，1.20.5+ 用 21";
        else if (all.Contains("NoSuchMethodError") || all.Contains("NoClassDefFoundError")) advice = "模组版本冲突：去掉刚加的模组，或换对应 MC 版本的版本";
        else if (all.Contains("Failed to bind") || all.Contains("Address already in use")) advice = "端口被占用：关掉另一个服务端，或改 server-port";
        else if (all.Contains("Missing") && all.Contains("mod")) advice = "缺前置模组：按提示把依赖装进 mods";
        else if (all.Contains("AccessDeniedException") || all.Contains("Access is denied")) advice = "权限问题：别把服务端放在 C 盘受保护目录";
        Log("建议：" + advice);
        Stat("分析完成");
    }

    // 10 下载自定义文件
    void Download()
    {
        if (downloading) { Log("还在下载，等一下"); return; }
        string url = urlBox.Text.Trim();
        if (url.Length == 0) { Log("先填下载地址"); return; }
        if (!url.StartsWith("http")) { Log("地址要以 http 或 https 开头"); return; }
        string saveRoot = (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) ? dir : Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string name = nameBox.Text.Trim();
        if (name.Length == 0)
        {
            try { name = Path.GetFileName(new Uri(url).AbsolutePath); } catch { name = ""; }
            if (string.IsNullOrEmpty(name)) name = "download.bin";
        }
        string save = Path.Combine(saveRoot, name);
        downloading = true;
        dlBtn.Enabled = false;
        Stat("正在下载…");
        Log("开始下载：" + url);
        Log("保存到：" + save);
        Thread th = new Thread(new ThreadStart(delegate
        {
            long got = 0;
            try
            {
                var req = (HttpWebRequest)WebRequest.Create(url);
                req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) EBSW/1.0";
                req.Timeout = 30000;
                req.ReadWriteTimeout = 60000;
                using (var resp = req.GetResponse())
                using (var s2 = resp.GetResponseStream())
                using (var fs = new FileStream(save, FileMode.Create, FileAccess.Write))
                {
                    long total = resp.ContentLength;
                    byte[] buf = new byte[81920];
                    int r, lastPct = -10;
                    while ((r = s2.Read(buf, 0, buf.Length)) > 0)
                    {
                        fs.Write(buf, 0, r);
                        got += r;
                        if (total > 0)
                        {
                            int pct = (int)(got * 100 / total);
                            if (pct >= lastPct + 10)
                            {
                                lastPct = pct;
                                int p2 = pct; long g2 = got;
                                Ui(delegate { Log("进度 " + p2 + "%（" + MB((ulong)g2) + "）"); });
                            }
                        }
                    }
                }
                Ui(delegate { Log("下载完成：" + save + "  共 " + MB((ulong)got)); Stat("下载完成"); });
            }
            catch (Exception ex)
            {
                Ui(delegate { Log("下载失败：" + ex.Message); Stat("下载失败"); });
            }
            finally
            {
                downloading = false;
                Ui(delegate { dlBtn.Enabled = true; });
            }
        }));
        th.IsBackground = true;
        th.Start();
    }

    void Ui(Action a)
    {
        try
        {
            if (IsHandleCreated && !IsDisposed) BeginInvoke(a);
        }
        catch { }
    }
}
