using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

// ===== 简约 ins / PCL 风格 UI 组件（含主题、配色、背景图） =====
static class UI
{
    // ---- 当前主题色板（运行时可变） ----
    public static bool Dark = false;
    static bool ThemeLoaded = false;
    public static Color Bg, CardBg, Line, Ink, Sub, HoverBg, FieldBg, Accent, AccentSoft;
    public static Color AccentRaw = Color.FromArgb(62, 132, 246);

    public static string ImagePath = "";
    public static Image BgImage = null;
    public static int Dim = 55;

    public static readonly Font F8 = new Font("Microsoft YaHei UI", 8.5F);
    public static readonly Font F9 = new Font("Microsoft YaHei UI", 9F);
    public static readonly Font F9B = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
    public static readonly Font F10B = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
    public static readonly Font F14B = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold);
    public static readonly Font F18B = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
    public static readonly Font Mono = new Font("Consolas", 9F);

    public static readonly Color[] Palette = new Color[]
    {
        Color.FromArgb(62, 132, 246),
        Color.FromArgb(139, 92, 246),
        Color.FromArgb(236, 72, 153),
        Color.FromArgb(239, 68, 68),
        Color.FromArgb(245, 158, 11),
        Color.FromArgb(16, 185, 129),
        Color.FromArgb(6, 182, 212),
        Color.FromArgb(100, 116, 139)
    };

    static UI() { SetColors(false); SetAccent(AccentRaw); }

    public static Color Mix(Color a, Color b, double t)
    {
        t = Math.Max(0, Math.Min(1, t));
        return Color.FromArgb(
            (int)Math.Round(a.R + (b.R - a.R) * t),
            (int)Math.Round(a.G + (b.G - a.G) * t),
            (int)Math.Round(a.B + (b.B - a.B) * t));
    }

    public static void SetColors(bool dark)
    {
        Dark = dark;
        if (dark)
        {
            Bg = Color.FromArgb(23, 24, 28);
            CardBg = Color.FromArgb(32, 34, 39);
            Line = Color.FromArgb(52, 55, 63);
            Ink = Color.FromArgb(236, 237, 240);
            Sub = Color.FromArgb(138, 143, 152);
            HoverBg = Color.FromArgb(41, 44, 51);
            FieldBg = Color.FromArgb(27, 29, 34);
        }
        else
        {
            Bg = Color.FromArgb(246, 247, 249);
            CardBg = Color.White;
            Line = Color.FromArgb(233, 235, 239);
            Ink = Color.FromArgb(32, 34, 38);
            Sub = Color.FromArgb(152, 156, 162);
            HoverBg = Color.FromArgb(246, 247, 250);
            FieldBg = Color.FromArgb(250, 251, 252);
        }
    }

    public static void SetAccent(Color c)
    {
        AccentRaw = c;
        Accent = Dark ? Mix(c, Color.White, 0.22) : c;
        AccentSoft = Dark ? Mix(CardBg, Accent, 0.22) : Mix(CardBg, Accent, 0.11);
    }

    public static void SetAll(bool dark, Color accent, string imagePath, int dim)
    {
        SetColors(dark);
        SetAccent(accent);
        Dim = Math.Max(0, Math.Min(95, dim));
        LoadImage(imagePath);
    }

    public static void LoadImage(string path)
    {
        try { if (BgImage != null) { BgImage.Dispose(); } } catch { }
        BgImage = null;
        ImagePath = "";
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
        try
        {
            using (var fs = File.OpenRead(path))
            using (var ms = new MemoryStream())
            {
                fs.CopyTo(ms);
                ms.Position = 0;
                BgImage = Image.FromStream(ms);
            }
            ImagePath = path;
        }
        catch { BgImage = null; ImagePath = ""; }
    }

    // ---- 绘制 ----

    public static GraphicsPath Round(Rectangle r, int rad)
    {
        var p = new GraphicsPath();
        int d = Math.Max(1, Math.Min(rad * 2, Math.Min(r.Width, r.Height)));
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    public static void FillRound(Graphics g, Rectangle r, int rad, Color c)
    {
        if (r.Width <= 0 || r.Height <= 0) return;
        using (var p = Round(r, rad)) using (var b = new SolidBrush(c)) g.FillPath(b, p);
    }

    public static void StrokeRound(Graphics g, Rectangle r, int rad, Color c)
    {
        if (r.Width <= 2 || r.Height <= 2) return;
        var rr = new Rectangle(r.X, r.Y, r.Width - 1, r.Height - 1);
        using (var p = Round(rr, rad)) using (var pen = new Pen(c, 1f)) g.DrawPath(pen, p);
    }

    public static ChipLabel L(string t, int x, int y, Font f, Color c)
    {
        var l = new ChipLabel(t, f, c);
        l.Location = new Point(x, y);
        l.Tag = RoleOf(c);
        return l;
    }

    public static ChipLabel L(string t, int x, int y, Font f, Color c, Color bg) { return L(t, x, y, f, c); }

    // 贴在窗体上的说明文字：有背景图时自动垫一层半透明底
    public static ChipLabel Chip(string t, int x, int y, Font f, Color c)
    {
        var l = new ChipLabel(t, f, c);
        l.Padded = true;
        l.Location = new Point(Math.Max(0, x - 7), Math.Max(0, y - 3));
        l.Tag = RoleOf(c);
        return l;
    }

    static readonly Color DimTone = Color.FromArgb(150, 155, 162);

    public static string RoleOf(Color c)
    {
        if (c.ToArgb() == Ink.ToArgb()) return "ink";
        if (c.ToArgb() == Sub.ToArgb()) return "sub";
        if (c.ToArgb() == DimTone.ToArgb()) return "dim";
        if (c.ToArgb() == Accent.ToArgb()) return "accent";
        return "custom";
    }

    public static Color ToneOf(string role)
    {
        if (role == "ink") return Ink;
        if (role == "sub") return Sub;
        if (role == "dim") return Mix(Sub, Ink, 0.4);
        if (role == "accent") return Accent;
        return Ink;
    }

    public static void DrawBackdrop(Graphics g, Size s)
    {
        g.Clear(Bg);
        if (BgImage == null) return;
        float rx = (float)s.Width / BgImage.Width;
        float ry = (float)s.Height / BgImage.Height;
        float r = Math.Max(rx, ry);
        int w = (int)Math.Ceiling(BgImage.Width * r);
        int h = (int)Math.Ceiling(BgImage.Height * r);
        var ir = new Rectangle((s.Width - w) / 2, (s.Height - h) / 2, w, h);
        var old = g.InterpolationMode;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        try { g.DrawImage(BgImage, ir); } catch { }
        g.InterpolationMode = old;
        int a = (int)Math.Round(Math.Max(0, Math.Min(95, Dim)) * 2.55);
        if (a > 0)
            using (var b = new SolidBrush(Color.FromArgb(a, Bg))) g.FillRectangle(b, 0, 0, s.Width, s.Height);

        // 顶部 / 底部渐隐，保证标题和按钮文字看得清
        int band = Math.Min(140, s.Height / 3);
        using (var lg = new LinearGradientBrush(new Rectangle(0, 0, s.Width, band), Color.FromArgb(215, Bg), Color.FromArgb(0, Bg), 90f))
            g.FillRectangle(lg, 0, 0, s.Width, band);
        using (var lg = new LinearGradientBrush(new Rectangle(0, s.Height - band, s.Width, band), Color.FromArgb(0, Bg), Color.FromArgb(215, Bg), 90f))
            g.FillRectangle(lg, 0, s.Height - band, s.Width, band);
    }

    static bool UnderCard(Control c)
    {
        for (var p = c.Parent; p != null; p = p.Parent) if (p is Card || p is Surface) return true;
        return false;
    }

    // 给直接贴在窗体/标题栏上的控件铺底
    public static void PaintBackdrop(Graphics g, Control c)
    {
        if (UnderCard(c)) { g.Clear(CardBg); return; }
        var frm = c.FindForm();
        if (frm == null || BgImage == null) { g.Clear(Bg); return; }
        Point off = frm.PointToClient(c.PointToScreen(Point.Empty));
        var st = g.Save();
        g.TranslateTransform(-off.X, -off.Y);
        DrawBackdrop(g, frm.ClientSize);
        g.Restore(st);
    }

    public static void RepaintAll()
    {
        foreach (Form f in Application.OpenForms)
        {
            Restyle(f);
            f.Invalidate(true);
        }
    }

    static void Restyle(Control c)
    {
        if (c is ChipLabel)
        {
            c.BackColor = Color.Transparent;
            string role = c.Tag as string;
            if (role != null && role != "custom" && role != "")
            {
                var col = ToneOf(role);
                if (c.ForeColor.ToArgb() != col.ToArgb()) c.ForeColor = col;
            }
        }
        else if (c is Label || c is SoftBtn || c is XBtn || c is MinBtn || c is ThemeBtn) c.BackColor = Color.Transparent;
        else if (c is Surface) c.BackColor = CardBg;
        else if (c is HairLine) c.BackColor = Line;
        else if (c is SoftForm) c.BackColor = Bg;
        foreach (Control ch in c.Controls) Restyle(ch);
    }

    // ---- 配置存取 ----
    public static string CfgDir()
    {
        try
        {
            var d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MC服务器安装向导");
            Directory.CreateDirectory(d);
            return d;
        }
        catch { return Path.GetTempPath(); }
    }

    public static string Hex(Color c) { return "#" + c.R.ToString("X2") + c.G.ToString("X2") + c.B.ToString("X2"); }

    public static bool TryHex(string s, out Color c)
    {
        c = Color.Empty;
        if (string.IsNullOrEmpty(s)) return false;
        s = s.Trim().TrimStart('#');
        if (s.Length != 6) return false;
        try
        {
            c = Color.FromArgb(Convert.ToInt32(s.Substring(0, 2), 16),
                               Convert.ToInt32(s.Substring(2, 2), 16),
                               Convert.ToInt32(s.Substring(4, 2), 16));
            return true;
        }
        catch { return false; }
    }

    // ---- 应用存储：默认放在 %APPDATA%，选定服务器文件夹后整体搬到 <选定文件夹>\启动器数据 ----
    public static string StoreDir = CfgDir();

    static string StorePointer() { return Path.Combine(CfgDir(), "store.txt"); }

    public static string StorePath(string file) { return Path.Combine(StoreDir, file); }

    // 切换存储目录；copyOld=true 时把原目录里的主题/背景复制过来
    public static void SetStore(string dir, bool copyOld)
    {
        if (string.IsNullOrEmpty(dir)) return;
        try
        {
            Directory.CreateDirectory(dir);
            string oldTheme = Path.Combine(StoreDir, "theme.txt");
            string newTheme = Path.Combine(dir, "theme.txt");
            if (copyOld)
            {
                if (File.Exists(oldTheme) && !File.Exists(newTheme))
                {
                    try { File.Copy(oldTheme, newTheme, true); } catch { }
                }
                try
                {
                    foreach (string img in Directory.GetFiles(StoreDir, "背景图.*"))
                    {
                        string dst = Path.Combine(dir, Path.GetFileName(img));
                        if (!File.Exists(dst)) File.Copy(img, dst, true);
                    }
                }
                catch { }
            }
            StoreDir = dir;
            try { File.WriteAllText(StorePointer(), dir, System.Text.Encoding.UTF8); } catch { }
            SaveTheme();
        }
        catch { }
    }

    // 启动时按上次记录的存储目录恢复
    public static void SetStoreAuto()
    {
        try
        {
            string f = StorePointer();
            if (!File.Exists(f)) return;
            string d = File.ReadAllText(f).Trim();
            if (string.IsNullOrEmpty(d)) return;
            if (Directory.Exists(d)) StoreDir = d;
        }
        catch { }
    }

    public static void LoadTheme()
    {
        try
        {
            string f = Path.Combine(StoreDir, "theme.txt");
            if (!File.Exists(f))
            {
                string legacy = Path.Combine(CfgDir(), "theme.txt");
                if (File.Exists(legacy)) f = legacy; else { ThemeLoaded = true; return; }
            }
            bool dark = false; Color acc = Color.FromArgb(62, 132, 246); string img = ""; int dim = 55;
            foreach (var raw in File.ReadAllLines(f))
            {
                var line = raw.Trim();
                int i = line.IndexOf('=');
                if (i <= 0) continue;
                string k = line.Substring(0, i).Trim();
                string v = line.Substring(i + 1).Trim();
                if (k == "dark") dark = v == "1";
                else if (k == "accent") { Color t; if (TryHex(v, out t)) acc = t; }
                else if (k == "bg") img = v;
                else if (k == "dim") int.TryParse(v, out dim);
            }
            SetColors(dark);
            SetAccent(acc);
            Dim = Math.Max(0, Math.Min(95, dim));
            LoadImage(img);
            ThemeLoaded = true;
            SaveTheme();
        }
        catch { }
    }

    public static void SaveTheme()
    {
        if (!ThemeLoaded) return;
        try
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("dark=" + (Dark ? "1" : "0"));
            sb.AppendLine("accent=" + Hex(AccentRaw));
            sb.AppendLine("bg=" + ImagePath);
            sb.AppendLine("dim=" + Dim);
            Directory.CreateDirectory(StoreDir);
            File.WriteAllText(Path.Combine(StoreDir, "theme.txt"), sb.ToString(), System.Text.Encoding.UTF8);
        }
        catch { }
    }
}
class ChipLabel : Control
{
    int tw, th;
    public bool Padded = false;
    public ChipLabel(string t, Font f, Color c)
    {
        Font = f;
        ForeColor = c;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        base.Text = t;
        Measure();
        SetStyle(ControlStyles.UserPaint, true);
    }
    public override string Text
    {
        get { return base.Text; }
        set { base.Text = value; Measure(); Invalidate(); }
    }
    void Measure()
    {
        var sz = TextRenderer.MeasureText(base.Text == null ? "" : base.Text, Font,
            new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
        tw = Math.Max(1, sz.Width + 2);
        th = Math.Max(1, sz.Height);
        if (Padded)
        {
            Width = tw + 14;
            Height = th + 6;
        }
        else
        {
            Width = tw;
            Height = th;
        }
    }
    public Color TextColor
    {
        get { return ForeColor; }
        set { ForeColor = value; Invalidate(); }
    }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        int ox = Padded ? 7 : 0, oy = Padded ? 3 : 0;
        if (Padded && UI.BgImage != null)
        {
            UI.FillRound(g, new Rectangle(0, 0, Width, Height), 7, Color.FromArgb(172, UI.Bg));
            UI.StrokeRound(g, new Rectangle(0, 0, Width, Height), 7, Color.FromArgb(40, UI.Line));
        }
        var col = Enabled ? ForeColor : UI.Mix(UI.Sub, UI.CardBg, 0.45);
        TextRenderer.DrawText(g, base.Text == null ? "" : base.Text, Font,
            new Rectangle(ox, oy, tw, th), col,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

class Card : Panel
{
    public Card()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = UI.Bg;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, 12, UI.CardBg);
        UI.StrokeRound(g, r, 12, UI.Line);
        base.OnPaint(e);
    }
}

// 卡片内的普通容器（背景跟随卡片）
class Surface : Panel
{
    public Surface()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = UI.CardBg;
    }
}

// 1px 分隔线
class HairLine : Panel
{
    public HairLine()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = UI.Line;
    }
}

class Pill : Control
{
    bool sel, hov;
    public Pill(string t)
    {
        Text = t;
        Font = UI.F9;
        Height = 36;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    public bool Selected
    {
        get { return sel; }
        set { if (sel != value) { sel = value; Invalidate(); } }
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, Height / 2, sel ? UI.AccentSoft : (hov ? UI.HoverBg : UI.CardBg));
        UI.StrokeRound(g, r, Height / 2, sel ? UI.Accent : UI.Line);
        TextRenderer.DrawText(g, Text, Font, r, sel ? UI.Accent : UI.Ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

class PillGroup : Panel
{
    List<Pill> items = new List<Pill>();
    int sel = 0;
    public event EventHandler SelectedChanged;
    public PillGroup(params string[] names)
    {
        BackColor = UI.CardBg;
        Height = 36;
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        foreach (var n in names)
        {
            var p = new Pill(n);
            p.Click += (s, e) => { SelectedIndex = items.IndexOf((Pill)s); };
            items.Add(p);
            Controls.Add(p);
        }
        Apply(0, false);
    }
    public int SelectedIndex
    {
        get { return sel; }
        set { Apply(value, true); }
    }
    void Apply(int i, bool raise)
    {
        if (i < 0 || i >= items.Count) return;
        bool changed = i != sel;
        sel = i;
        for (int k = 0; k < items.Count; k++) items[k].Selected = k == i;
        if (raise && changed && SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
    }
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        int n = items.Count;
        if (n == 0) return;
        int gap = 8;
        int w = (Width - gap * (n - 1)) / n;
        for (int i = 0; i < n; i++) items[i].SetBounds(i * (w + gap), 0, w, Height);
    }
}

class Option : Control
{
    bool sel, hov;
    string desc;
    public Option(string title, string desc)
    {
        Text = title;
        this.desc = desc ?? "";
        Height = string.IsNullOrEmpty(desc) ? 44 : 50;
        Font = UI.F9;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    public bool Selected
    {
        get { return sel; }
        set { if (sel != value) { sel = value; Invalidate(); } }
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, 10, sel ? UI.AccentSoft : (hov ? UI.HoverBg : UI.CardBg));
        UI.StrokeRound(g, r, 10, sel ? UI.Accent : UI.Line);

        int cx = 22, cy = Height / 2;
        if (sel)
        {
            using (var b = new SolidBrush(UI.Accent)) g.FillEllipse(b, cx - 7, cy - 7, 14, 14);
            using (var b = new SolidBrush(Color.White)) g.FillEllipse(b, cx - 3, cy - 3, 6, 6);
        }
        else
        {
            using (var p = new Pen(UI.Line, 1.4f)) g.DrawEllipse(p, cx - 7, cy - 7, 14, 14);
        }

        var tr = new Rectangle(42, 0, Width - 54, Height);
        if (string.IsNullOrEmpty(desc))
        {
            TextRenderer.DrawText(g, Text, Font, tr, sel ? UI.Accent : UI.Ink,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
        else
        {
            TextRenderer.DrawText(g, Text, Font, new Rectangle(42, 8, Width - 54, 20), sel ? UI.Accent : UI.Ink,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(g, desc, UI.F8, new Rectangle(42, 28, Width - 54, 18), UI.Sub,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

class OptionGroup : Panel
{
    List<Option> items = new List<Option>();
    int sel = 0;
    public event EventHandler SelectedChanged;
    public OptionGroup(params Option[] opts)
    {
        BackColor = UI.CardBg;
        foreach (var o in opts)
        {
            var op = o;
            op.Click += (s, e) => { SelectedIndex = items.IndexOf(op); };
            items.Add(op);
            Controls.Add(op);
        }
        Layout();
        Apply(0, false);
    }
    public int SelectedIndex
    {
        get { return sel; }
        set { Apply(value, true); }
    }
    void Apply(int i, bool raise)
    {
        if (i < 0 || i >= items.Count) return;
        bool changed = i != sel;
        sel = i;
        for (int k = 0; k < items.Count; k++) items[k].Selected = k == i;
        if (raise && changed && SelectedChanged != null) SelectedChanged(this, EventArgs.Empty);
    }
    void Layout()
    {
        int y = 0;
        foreach (var o in items)
        {
            o.SetBounds(0, y, Width, o.Height);
            y += o.Height + 8;
        }
        Height = Math.Max(0, y - 8);
    }
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        int y = 0;
        foreach (var o in items)
        {
            o.SetBounds(0, y, Width, o.Height);
            y += o.Height + 8;
        }
    }
}

class SoftBtn : Control
{
    public enum Kind { Primary, Secondary, Soft, Ghost }
    Kind kind;
    bool hov, down;
    public SoftBtn(string t, Kind k, Color parentBg)
    {
        Text = t;
        kind = k;
        Font = UI.F9B;
        Height = 40;
        Width = 120;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        int rad = Math.Min(12, Height / 2);
        Color fill, border, text;

        if (!Enabled)
        {
            fill = UI.HoverBg; border = UI.Line; text = UI.Mix(UI.Sub, UI.CardBg, 0.45);
        }
        else if (kind == Kind.Primary)
        {
            fill = down ? UI.Mix(UI.Accent, Color.Black, 0.14) : (hov ? UI.Mix(UI.Accent, UI.Dark ? Color.White : Color.Black, 0.08) : UI.Accent);
            border = fill;
            text = UI.Dark ? Color.FromArgb(18, 19, 22) : Color.White;
        }
        else if (kind == Kind.Soft)
        {
            fill = hov ? UI.Mix(UI.AccentSoft, UI.Accent, 0.10) : UI.AccentSoft;
            border = fill; text = UI.Accent;
        }
        else if (kind == Kind.Secondary)
        {
            fill = hov ? UI.HoverBg : UI.CardBg; border = UI.Line; text = UI.Ink;
        }
        else
        {
            fill = hov ? UI.HoverBg : (UI.BgImage != null ? Color.Transparent : UI.Bg);
            border = fill; text = UI.Mix(UI.Ink, UI.Sub, 0.45);
        }

        if (fill.A > 0) UI.FillRound(g, r, rad, fill);
        if (border != fill && border.A > 0) UI.StrokeRound(g, r, rad, border);
        TextRenderer.DrawText(g, Text, Font, r, text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

class XBtn : Control
{
    bool hov;
    public XBtn()
    {
        Size = new Size(28, 28);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        if (hov) using (var b = new SolidBrush(UI.Mix(UI.HoverBg, UI.Ink, 0.06))) g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
        using (var p = new Pen(hov ? UI.Ink : UI.Sub, 1.3f))
        {
            int a = 9, b2 = Width - 9;
            g.DrawLine(p, a, a, b2, b2);
            g.DrawLine(p, b2, a, a, b2);
        }
    }
}

class MinBtn : Control
{
    bool hov;
    public MinBtn()
    {
        Size = new Size(28, 28);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        if (hov) using (var b = new SolidBrush(UI.Mix(UI.HoverBg, UI.Ink, 0.06))) g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
        using (var p = new Pen(hov ? UI.Ink : UI.Sub, 1.3f)) g.DrawLine(p, 9, Height / 2, Width - 9, Height / 2);
    }
}

// 标题栏上的「换肤」按钮：半明半暗的圆
class ThemeBtn : Control
{
    bool hov;
    public ThemeBtn()
    {
        Size = new Size(28, 28);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        if (hov) using (var b = new SolidBrush(UI.Mix(UI.HoverBg, UI.Ink, 0.06))) g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
        var r = new Rectangle(7, 7, 14, 14);
        using (var pen = new Pen(hov ? UI.Ink : UI.Sub, 1.3f)) g.DrawEllipse(pen, r);
        using (var b = new SolidBrush(hov ? UI.Ink : UI.Sub))
            g.FillPie(b, r, 90, 180);
    }
}

class SoftForm : Form
{
    protected Panel Head;
    protected ChipLabel HeadSub;
    bool dragging;
    Point dragOff;

    public SoftForm(string title, string sub)
    {
        FormBorderStyle = FormBorderStyle.None;
        BackColor = UI.Bg;
        Font = UI.F9;
        DoubleBuffered = true;
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        Head = new Panel();
        Head.Height = 82;
        Head.Dock = DockStyle.Top;
        Head.BackColor = Color.Transparent;

        var t = UI.L(title, 28, 20, UI.F14B, UI.Ink);
        HeadSub = UI.L(sub, 30, 52, UI.F8, UI.Sub);

        var x = new XBtn();
        x.Location = new Point(0, 18);
        x.Click += (a, b) => { try { DialogResult = DialogResult.Cancel; } catch { } Close(); };
        var mn = new MinBtn();
        mn.Location = new Point(0, 18);
        mn.Click += (a, b) => WindowState = FormWindowState.Minimized;
        var th = new ThemeBtn();
        th.Location = new Point(0, 18);
        th.Click += (a, b) => OpenTheme();

        Head.Controls.AddRange(new Control[] { t, HeadSub, th, mn, x });
        Head.Resize += (a, b) =>
        {
            x.Location = new Point(Head.Width - 46, 18);
            mn.Location = new Point(Head.Width - 78, 18);
            th.Location = new Point(Head.Width - 110, 18);
        };

        Controls.Add(Head);

        DragOn(Head); DragOn(t); DragOn(HeadSub);
    }

    protected virtual void OpenTheme()
    {
        var old = TopMost;
        using (var f = new ThemeForm())
            f.ShowDialog(this);
    }

    void DragOn(Control c)
    {
        c.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { dragging = true; dragOff = e.Location; } };
        c.MouseMove += (s, e) =>
        {
            if (!dragging) return;
            var p = Cursor.Position;
            Location = new Point(p.X - dragOff.X, p.Y - dragOff.Y);
        };
        c.MouseUp += (s, e) => dragging = false;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        try { using (var p = UI.Round(new Rectangle(0, 0, Width, Height), 16)) Region = new Region(p); } catch { }
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        // 自己画，避免闪烁
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.DrawBackdrop(g, ClientSize);
        UI.StrokeRound(g, new Rectangle(0, 0, Width, Height), 16, UI.Mix(UI.Line, UI.Ink, 0.06));
    }
}

class ComboPopup : Form
{
    public List<string> Items = new List<string>();
    public int SelectedIndex = -1;
    public event Action<int> Picked;
    int hover = -1, top = 0;
    const int ItemH = 30, Pad = 5;

    public ComboPopup(int w, int h)
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(w, h);
        BackColor = UI.CardBg;
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Deactivate += (s, e) => { try { Close(); } catch { } };
    }

    int VisibleCount { get { return Math.Max(1, (ClientSize.Height - Pad * 2) / ItemH); } }

    public void EnsureVisible()
    {
        int vis = VisibleCount;
        if (SelectedIndex >= 0)
        {
            if (SelectedIndex < top) top = SelectedIndex;
            if (SelectedIndex >= top + vis) top = SelectedIndex - vis + 1;
        }
        top = Math.Max(0, Math.Min(Math.Max(0, Items.Count - vis), top));
        Invalidate();
    }

    int IndexAt(int y)
    {
        if (y < Pad) return -1;
        int i = (y - Pad) / ItemH + top;
        return (i >= 0 && i < Items.Count) ? i : -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = IndexAt(e.Y);
        if (i != hover) { hover = i; Invalidate(); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e) { hover = -1; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        int i = IndexAt(e.Y);
        if (i >= 0 && Picked != null) { Picked(i); Close(); }
        base.OnMouseDown(e);
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        int maxTop = Math.Max(0, Items.Count - VisibleCount);
        top = Math.Max(0, Math.Min(maxTop, top - Math.Sign(e.Delta) * 3));
        Invalidate();
        base.OnMouseWheel(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(UI.CardBg);

        int vis = VisibleCount;
        for (int k = 0; k < vis; k++)
        {
            int i = top + k;
            if (i >= Items.Count) break;
            var r = new Rectangle(Pad, Pad + k * ItemH, ClientSize.Width - Pad * 2 - 6, ItemH - 2);
            bool hot = i == hover, sel = i == SelectedIndex;
            if (hot || sel) UI.FillRound(g, r, 7, sel ? UI.AccentSoft : UI.HoverBg);
            TextRenderer.DrawText(g, Items[i], UI.F9,
                new Rectangle(r.X + 9, r.Y, r.Width - 14, r.Height),
                (hot || sel) ? UI.Accent : UI.Ink,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        if (Items.Count > vis)
        {
            int trackH = ClientSize.Height - Pad * 2;
            int thumbH = Math.Max(26, trackH * vis / Math.Max(1, Items.Count));
            int y = Pad + (trackH - thumbH) * top / Math.Max(1, Items.Count - vis);
            UI.FillRound(g, new Rectangle(ClientSize.Width - 7, y, 3, thumbH), 2, UI.Mix(UI.Line, UI.Ink, 0.14));
        }

        UI.StrokeRound(g, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 9, UI.Line);
    }
}

class Combo : Control
{
    List<string> list = new List<string>();
    int idx = -1;
    bool hov;
    Form pop;
    int closedTick = -1000;
    public event EventHandler SelectedIndexChanged;

    public Combo()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Height = 36;
        Font = UI.F9;
        Cursor = Cursors.Hand;
        BackColor = Color.Transparent;
    }

    public List<string> Items { get { return list; } }

    public int SelectedIndex
    {
        get { return idx; }
        set
        {
            int v = (value < 0 || value >= list.Count) ? -1 : value;
            if (v == idx) return;
            idx = v;
            Invalidate();
            if (SelectedIndexChanged != null) SelectedIndexChanged(this, EventArgs.Empty);
        }
    }

    public string SelectedItem { get { return (idx >= 0 && idx < list.Count) ? list[idx] : null; } }
    public bool PopupVisible { get { return pop != null && !pop.IsDisposed; } }

    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, 8, Enabled ? (hov ? UI.CardBg : UI.FieldBg) : UI.HoverBg);
        UI.StrokeRound(g, r, 8, (hov && !PopupVisible) ? UI.Accent : UI.Line);

        string txt = idx >= 0 && idx < list.Count ? list[idx] : (list.Count == 0 ? "加载中…" : "请选择");
        TextRenderer.DrawText(g, txt, Font, new Rectangle(12, 0, Width - 34, Height),
            idx >= 0 ? UI.Ink : UI.Sub, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        using (var p = new Pen(UI.Sub, 1.4f))
        {
            int cx = Width - 18, cy = Height / 2;
            g.DrawLine(p, cx - 4, cy - 2, cx, cy + 2);
            g.DrawLine(p, cx + 4, cy - 2, cx, cy + 2);
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled) return;
        if (PopupVisible) { ClosePop(); return; }
        if (Environment.TickCount - closedTick < 250) return;
        OpenPop();
    }

    public void ShowPopup() { if (!PopupVisible) OpenPop(); }

    void OpenPop()
    {
        if (list.Count == 0) return;
        int h = Math.Min(330, list.Count * 30 + 10);
        var pt = PointToScreen(new Point(0, Height + 4));
        var wa = Screen.FromControl(this).WorkingArea;
        if (pt.Y + h > wa.Bottom) pt.Y = PointToScreen(new Point(0, 0)).Y - h - 4;

        var pp = new ComboPopup(Math.Max(120, Width), h);
        pp.Items = new List<string>(list);
        pp.SelectedIndex = idx;
        pp.Location = pt;
        pp.EnsureVisible();
        pp.Picked += (i) => { SelectedIndex = i; };
        pp.FormClosed += (s, e) => { pop = null; closedTick = Environment.TickCount; Invalidate(); };
        pop = pp;
        pp.Show();
        pp.Activate();
        Invalidate();
    }

    void ClosePop()
    {
        try
        {
            if (pop != null && !pop.IsDisposed)
            {
                var f = pop;
                pop = null;
                closedTick = Environment.TickCount;
                f.Close();
                f.Dispose();
            }
        }
        catch { }
        Invalidate();
    }
}
class Stepper : Control
{
    int val = 4, min = 1, max = 16;
    bool hovM, hovP;
    public Action ValueChanged2;
    public Stepper()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Height = 36;
        Width = 110;
        Font = UI.F9;
        BackColor = Color.Transparent;
    }
    public int Value
    {
        get { return val; }
        set
        {
            int v = Math.Max(min, Math.Min(max, value));
            if (v == val) return;
            val = v;
            Invalidate();
            if (ValueChanged2 != null) ValueChanged2();
        }
    }
    public int Minimum { get { return min; } set { min = value; Value = val; } }
    public int Maximum { get { return max; } set { max = value; Value = val; } }

    Rectangle ZoneMin { get { return new Rectangle(4, 4, 28, Height - 8); } }
    Rectangle ZonePlus { get { return new Rectangle(Width - 32, 4, 28, Height - 8); } }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        bool a = ZoneMin.Contains(e.Location), b = ZonePlus.Contains(e.Location);
        if (a != hovM || b != hovP) { hovM = a; hovP = b; Invalidate(); }
        Cursor = (a || b) ? Cursors.Hand : Cursors.Default;
        base.OnMouseMove(e);
    }
    protected override void OnMouseLeave(EventArgs e) { hovM = hovP = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (ZoneMin.Contains(e.Location)) Value = val - 1;
        else if (ZonePlus.Contains(e.Location)) Value = val + 1;
        base.OnMouseDown(e);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, 8, UI.FieldBg);
        UI.StrokeRound(g, r, 8, UI.Line);

        if (hovM) UI.FillRound(g, ZoneMin, 7, UI.HoverBg);
        if (hovP) UI.FillRound(g, ZonePlus, 7, UI.HoverBg);

        using (var p = new Pen(UI.Sub, 1.6f))
        {
            var a = ZoneMin; int cx = a.X + a.Width / 2, cy = a.Y + a.Height / 2;
            g.DrawLine(p, cx - 5, cy, cx + 5, cy);
            var b2 = ZonePlus; int c2 = b2.X + b2.Width / 2;
            g.DrawLine(p, c2 - 5, cy, c2 + 5, cy);
            g.DrawLine(p, c2, cy - 5, c2, cy + 5);
        }

        TextRenderer.DrawText(g, val.ToString(), Font, r, UI.Ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

class Field : Panel
{
    public TextBox Box = new TextBox();
    public Field()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        Height = 36;
        BackColor = UI.CardBg;
        Box.BorderStyle = BorderStyle.None;
        Box.Font = UI.F9;
        Box.BackColor = UI.FieldBg;
        Box.ForeColor = UI.Ink;
        Box.Location = new Point(12, 9);
        Controls.Add(Box);
        Resize += (s, e) =>
        {
            Box.Width = Math.Max(10, Width - 24);
            Box.Top = (Height - Box.PreferredHeight) / 2;
        };
    }
    public override string Text
    {
        get { return Box.Text; }
        set { Box.Text = value; }
    }
    public bool ReadOnly2
    {
        get { return Box.ReadOnly; }
        set { Box.ReadOnly = value; }
    }
    protected override void OnEnabledChanged(EventArgs e)
    {
        Box.Enabled = Enabled;
        Invalidate();
        base.OnEnabledChanged(e);
    }
    public void SyncTheme()
    {
        Box.BackColor = UI.FieldBg;
        Box.ForeColor = UI.Ink;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, 8, Enabled ? UI.FieldBg : UI.HoverBg);
        UI.StrokeRound(g, r, 8, UI.Line);
    }
}

class ThinBar : Control
{
    int val;
    public ThinBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Height = 8;
        BackColor = Color.Transparent;
    }
    public int Value
    {
        get { return val; }
        set { val = Math.Max(0, Math.Min(100, value)); Invalidate(); }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, Height / 2, UI.Mix(UI.Line, UI.Ink, 0.05));
        int w = Width * val / 100;
        if (w > 2) UI.FillRound(g, new Rectangle(0, 0, w, Height), Height / 2, UI.Accent);
    }
}

class LogView : Panel
{
    public TextBox Box = new TextBox();
    public LogView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        BackColor = UI.CardBg;
        Box.Multiline = true;
        Box.ReadOnly = true;
        Box.ScrollBars = ScrollBars.Vertical;
        Box.BorderStyle = BorderStyle.None;
        Box.Font = UI.Mono;
        Box.BackColor = UI.Mix(UI.FieldBg, UI.CardBg, 0.6);
        Box.ForeColor = UI.Mix(UI.Ink, UI.Sub, 0.35);
        Box.Location = new Point(12, 12);
        Controls.Add(Box);
        Resize += (s, e) =>
        {
            Box.SetBounds(14, 12, Math.Max(20, Width - 28), Math.Max(20, Height - 24));
        };
    }
    public void AppendText(string s) { Box.AppendText(s); }
    public void SetText(string s) { Box.Text = s; }
    public void SyncTheme()
    {
        Box.BackColor = UI.Mix(UI.FieldBg, UI.CardBg, 0.6);
        Box.ForeColor = UI.Mix(UI.Ink, UI.Sub, 0.35);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var r = new Rectangle(0, 0, Width, Height);
        UI.FillRound(g, r, 10, UI.Mix(UI.FieldBg, UI.CardBg, 0.6));
        UI.StrokeRound(g, r, 10, UI.Line);
    }
}

class CheckLine : Control
{
    bool chk, hov;
    public CheckLine(string t)
    {
        Text = t;
        Font = UI.F9;
        Height = 30;
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    public bool Checked
    {
        get { return chk; }
        set { chk = value; Invalidate(); }
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnClick(EventArgs e)
    {
        chk = !chk;
        Invalidate();
        base.OnClick(e);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var box = new Rectangle(1, (Height - 18) / 2, 18, 18);
        UI.FillRound(g, box, 5, chk ? UI.Accent : (hov ? UI.HoverBg : UI.CardBg));
        UI.StrokeRound(g, box, 5, chk ? UI.Accent : UI.Line);
        if (chk)
        {
            using (var p = new Pen(UI.Dark ? Color.FromArgb(20, 21, 24) : Color.White, 1.8f))
            {
                g.DrawLine(p, box.X + 4, box.Y + 9, box.X + 8, box.Y + 13);
                g.DrawLine(p, box.X + 8, box.Y + 13, box.X + 14, box.Y + 5);
            }
        }
        TextRenderer.DrawText(g, Text, Font, new Rectangle(28, 0, Width - 30, Height), UI.Ink,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

class NumDot : Control
{
    public NumDot(string n)
    {
        Text = n;
        Size = new Size(26, 26);
        Font = UI.F9B;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        using (var b = new SolidBrush(UI.AccentSoft)) g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height - 1), UI.Accent,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

// 主题色圆形色块
class Swatch : Control
{
    public Color Value;
    bool sel, hov;
    public Swatch(Color c)
    {
        Value = c;
        Size = new Size(30, 30);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }
    public bool Selected
    {
        get { return sel; }
        set { if (sel != value) { sel = value; Invalidate(); } }
    }
    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        UI.PaintBackdrop(g, this);
        var rr = new Rectangle(hov || sel ? 3 : 4, hov || sel ? 3 : 4, hov || sel ? 24 : 22, hov || sel ? 24 : 22);
        if (sel)
        {
            using (var p = new Pen(UI.Accent, 2f)) g.DrawEllipse(p, new Rectangle(1, 1, 27, 27));
        }
        using (var b = new SolidBrush(Value)) g.FillEllipse(b, rr);
        if (Value.R > 240 && Value.G > 240 && Value.B > 240)
            using (var p = new Pen(UI.Line)) g.DrawEllipse(p, rr);
    }
}

// ===== 外观设置窗口 =====
class ThemeForm : SoftForm
{
    PillGroup modeSeg;
    Stepper dimStep;
    ChipLabel imgLbl;
    List<Swatch> sws = new List<Swatch>();
    Swatch custom;

    public ThemeForm() : base("外观", "主题模式、主题色、背景图")
    {
        ClientSize = new Size(560, 620);

        // 主题模式
        var c1 = new Card();
        c1.SetBounds(28, 88, 504, 110);
        c1.Controls.Add(UI.L("主题模式", 24, 16, UI.F8, UI.Sub));
        modeSeg = new PillGroup("浅色", "深色");
        modeSeg.SetBounds(24, 42, 456, 36);
        modeSeg.SelectedIndex = UI.Dark ? 1 : 0;
        modeSeg.SelectedChanged += (s, e) =>
        {
            UI.SetColors(modeSeg.SelectedIndex == 1);
            UI.SetAccent(UI.AccentRaw);
            Apply();
        };
        c1.Controls.Add(modeSeg);

        // 主题色
        var c2 = new Card();
        c2.SetBounds(28, 210, 504, 118);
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

        // 背景
        var c3 = new Card();
        c3.SetBounds(28, 340, 504, 214);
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
        reset.SetBounds(28, 566, 104, 40);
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
        done.SetBounds(432, 566, 100, 40);
        done.Click += (s, e) => Close();

        Controls.AddRange(new Control[] { c1, c2, c3, reset, done });

        MarkAccent();
        UpdateImgLabel();
    }

    public void TestSwitch(int mode, int accentIndex)
    {
        modeSeg.SelectedIndex = mode;
        if (accentIndex >= 0 && accentIndex < sws.Count)
            PickAccent(sws[accentIndex].Value);
    }

    public void Apply()
    {
        UI.RepaintAll();
        foreach (Form f in Application.OpenForms)
        {
            SyncDeep(f);
            f.Invalidate(true);
        }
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
            if (cd.ShowDialog() != DialogResult.OK) return;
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
            if (ofd.ShowDialog() != DialogResult.OK) return;
            // 背景图复制进「应用存储」，原图删了也不影响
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