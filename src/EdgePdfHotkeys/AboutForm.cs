using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace EdgePdfHotkeys;

/// <summary>
/// 트레이 메뉴 "정보": 이름·버전, 지금 쓰는 단축키, 만든이·라이선스·링크, 업데이트 확인.
/// 모양은 설정 창과 같은 짜임(묶음 안에 줄, 왼쪽 이름·오른쪽 값)과 <see cref="Palette"/> 를 쓴다.
/// </summary>
public sealed class AboutForm : Form
{
    public const string Author = "말복이";
    private const string Copyright = "© 2026 sedatepace";
    private const int ContentWidth = 460;

    private readonly Palette _p;
    private readonly Font _bold;
    private readonly Font _title;
    private readonly Font _small;
    private readonly Control _root;
    private readonly ToolTip _tips = new();
    private readonly Image _logo;

    /// <summary>"업데이트 확인"을 눌렀을 때 불린다.</summary>
    public event Action? CheckUpdateRequested;

    public AboutForm(Icon appIcon, IEnumerable<HotkeyBinding> hotkeys)
    {
        _p = Palette.Current();

        Text = L.T("about.title");
        Icon = appIcon;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(24, 20, 24, 20);
        Font = new Font("Segoe UI", 9.75f);
        BackColor = _p.Window;
        ForeColor = _p.Text;
        _bold = new Font(Font, FontStyle.Bold);
        _title = new Font("Segoe UI", 14f, FontStyle.Bold);
        _small = new Font("Segoe UI", 8.5f);

        var repo = $"https://github.com/{UpdateChecker.Repo}";
        var version = UpdateChecker.Current.ToString(3);

        var root = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Dock = DockStyle.Fill, BackColor = _p.Window };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ContentWidth));

        // ---- 머리: 아이콘, 이름, 버전, 한 줄 소개 ----
        var header = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 16) };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        // 화면 배율이 100% 를 넘으면 큰 그림을 줄여 써서 흐려지지 않게 한다
        var logoSize = DeviceDpi > 96 ? 256 : 64;
        using (var big = new Icon(appIcon, logoSize, logoSize)) _logo = big.ToBitmap();
        var picture = new PictureBox
        {
            Image = _logo,
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(56, 56),
            Margin = new Padding(0, 2, 16, 0),
            AccessibleRole = AccessibleRole.Graphic,
            AccessibleName = L.T("app.iconAlt"),
        };
        header.Controls.Add(picture, 0, 0);
        header.SetRowSpan(picture, 3);
        header.Controls.Add(Lbl("Edge PDF Hotkeys", _title, _p.Text, new Padding(0, 0, 0, 0)), 1, 0);
        header.Controls.Add(Lbl(L.T("about.version", version, AppInfo.ModeName), Font, _p.TextMuted, new Padding(0, 0, 0, 6)), 1, 1);
        header.Controls.Add(Lbl(L.T("about.tagline"),
            Font, _p.Text, Padding.Empty, wrapAt: ContentWidth - 76), 1, 2);
        root.Controls.Add(header);

        // ---- 지금 쓰는 단축키 ----
        root.Controls.Add(Lbl(L.T("hotkeys"), _bold, _p.Text, new Padding(2, 0, 0, 8)));
        var keys = new CardPanel(_p);
        var keyRow = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, BackColor = Color.Transparent };
        foreach (var h in hotkeys)
        {
            var name = L.ToolName(h);
            keyRow.Controls.Add(new KeyCap(_p) { Text = h.Keys, Font = _bold, Margin = new Padding(0, 2, 8, 2), AccessibleName = L.T("about.keyAcc", name, h.Keys) });
            var label = Lbl(name, Font, _p.Text, new Padding(0, 2, 26, 2));
            label.Anchor = AnchorStyles.Left;
            keyRow.Controls.Add(label);
        }
        // 키 이름이 길어 한 줄에 다 들어가지 않을 때만 줄을 바꾼다
        if (keyRow.GetPreferredSize(Size.Empty).Width > (ContentWidth - 30) * DeviceDpi / 96)
        {
            keyRow.WrapContents = true;
            keyRow.MaximumSize = new Size(ContentWidth - 30, 0);
        }
        keys.AddWideRow(keyRow);
        root.Controls.Add(keys);
        root.Controls.Add(Lbl(L.T("about.hint1") + Environment.NewLine + L.T("about.hint2"),
            Font, _p.TextMuted, new Padding(2, 8, 0, 0), wrapAt: ContentWidth));

        // ---- 프로그램 정보 ----
        root.Controls.Add(Lbl(L.T("about.program"), _bold, _p.Text, new Padding(2, 18, 0, 8)));
        var info = new CardPanel(_p);
        info.AddRow(Lbl(L.T("about.author"), Font, _p.Text, Padding.Empty), Lbl(Author, Font, _p.TextMuted, Padding.Empty));
        info.AddRow(Lbl(L.T("about.license"), Font, _p.Text, Padding.Empty), Link("MIT", $"{repo}/blob/main/LICENSE", L.T("about.license")));
        info.AddRow(Lbl(L.T("about.oss"), Font, _p.Text, Padding.Empty), Link(L.T("about.ossLink"), $"{repo}/blob/main/THIRD-PARTY-NOTICES.md", L.T("about.oss")));
        var links = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = false, BackColor = Color.Transparent };
        foreach (var link in new[] { Link(L.T("about.source"), repo, "GitHub"), Link(L.T("about.notes"), $"{repo}/releases", "GitHub"), Link(L.T("about.report"), $"{repo}/issues/new/choose", "GitHub") })
        {
            link.Margin = new Padding(16, 0, 0, 0);
            links.Controls.Add(link);
        }
        // 언어에 따라 링크 이름이 길어 한 줄에 다 들어가지 않으면 세로로 쌓는다
        // 쓸 수 있는 너비 = 묶음 너비 - 왼쪽 이름 칸(가장 긴 이름) - 줄의 여백
        var labelWidth = new[] { L.T("about.author"), L.T("about.license"), L.T("about.oss"), "GitHub" }
            .Max(t => TextRenderer.MeasureText(t, Font).Width);
        var linksRoom = (ContentWidth - 48) * DeviceDpi / 96 - labelWidth;
        // 아직 창에 붙기 전이라 링크가 창의 글꼴을 물려받지 않았다. 창의 글꼴로 직접 잰다
        var linksWidth = links.Controls.Cast<Control>().Sum(c => TextRenderer.MeasureText(c.Text, Font).Width + 16 * DeviceDpi / 96);
        if (linksWidth > linksRoom)
        {
            // 줄바꿈(WrapContents)은 표 안에서 높이를 잘못 재므로 세로로 쌓는다
            links.FlowDirection = FlowDirection.TopDown;
        }
        info.AddRow(Lbl("GitHub", Font, _p.Text, Padding.Empty), links);
        root.Controls.Add(info);

        root.Controls.Add(Lbl(L.T("about.legal1", Copyright) + Environment.NewLine + L.T("about.legal2"),
            _small, _p.TextMuted, new Padding(2, 12, 0, 0), wrapAt: ContentWidth));

        // ---- 버튼 ----
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Right, Margin = new Padding(0, 18, 0, 0) };
        var update = new ThemedButton(_p, L.T("checkUpdates")) { Margin = Padding.Empty };
        update.Click += (_, _) => CheckUpdateRequested?.Invoke();
        var close = new ThemedButton(_p, L.T("close"), primary: true);
        close.Click += (_, _) => Close();
        buttons.Controls.AddRange(new Control[] { update, close });
        root.Controls.Add(buttons);

        AcceptButton = close;
        CancelButton = close;
        Controls.Add(root);
        ActiveControl = close;
        _root = root;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        FormFit.Apply(this, _root);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        _p.ApplyTitleBar(Handle);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _bold.Dispose();
            _title.Dispose();
            _small.Dispose();
            _tips.Dispose();
            _logo.Dispose();
        }
        base.Dispose(disposing);
    }

    private static Label Lbl(string text, Font font, Color color, Padding margin, int wrapAt = 0) => new()
    {
        Text = text,
        Font = font,
        ForeColor = color,
        BackColor = Color.Transparent,
        AutoSize = true,
        MaximumSize = new Size(wrapAt, 0),
        Margin = margin,
        UseMnemonic = false,
    };

    /// <param name="context">스크린 리더가 링크 앞에 읽을 줄 이름.</param>
    private LinkLabel Link(string text, string url, string context)
    {
        var link = new LinkLabel
        {
            Text = text,
            AutoSize = true,
            LinkColor = _p.Accent,
            ActiveLinkColor = _p.AccentHover,
            VisitedLinkColor = _p.Accent,
            // 고대비에서는 색만으로 링크를 알아보기 어려워 늘 밑줄을 긋는다
            LinkBehavior = SystemInformation.HighContrast ? LinkBehavior.AlwaysUnderline : LinkBehavior.HoverUnderline,
            BackColor = Color.Transparent,
            UseMnemonic = false,
            AccessibleName = $"{context}: {text}",
            AccessibleDescription = url,
        };
        _tips.SetToolTip(link, url);
        link.LinkClicked += (_, _) =>
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch { /* 브라우저를 열지 못하면 그냥 둔다 */ }
        };
        return link;
    }

    /// <summary>키 이름을 키보드 자판 모양으로 보여 주는 표시(누를 수 없음).</summary>
    private sealed class KeyCap : Control
    {
        private readonly Palette _p;

        public KeyCap(Palette palette)
        {
            _p = palette;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SetStyle(ControlStyles.Selectable, false);
            TabStop = false;
            AccessibleRole = AccessibleRole.StaticText;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            var scale = DeviceDpi / 96f;
            var text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            return new Size(Math.Max(text.Width + (int)(18 * scale), (int)(34 * scale)), (int)(30 * scale));
        }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Size = GetPreferredSize(Size.Empty); Invalidate(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); Size = GetPreferredSize(Size.Empty); }
        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Size = GetPreferredSize(Size.Empty); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            var scale = DeviceDpi / 96f;
            g.Clear(_p.Card);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var box = RectangleF.Inflate(ClientRectangle, -1 * scale, -1 * scale);
            Draw.Fill(g, box, 4 * scale, _p.Field);
            Draw.Stroke(g, box, 4 * scale, _p.FieldBorder, 1);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, _p.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }
}
