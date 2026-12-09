using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace EdgePdfHotkeys;

/// <summary>설정 창이 쓰는 색. Windows 의 앱 테마(밝게/어둡게)와 고대비 설정을 따른다.</summary>
internal sealed record Palette(
    bool Dark,
    Color Window,       // 창 바탕
    Color Card,         // 항목 묶음 바탕
    Color Border,       // 묶음 테두리·구분선
    Color Text,
    Color TextMuted,
    Color Accent,
    Color AccentHover,
    Color OnAccent,
    Color Field,        // 입력 칸·보조 버튼 바탕
    Color FieldHover,
    Color FieldBorder,  // 입력 칸·스위치 테두리(바탕과 3:1 이상)
    Color Danger)
{
    /// <summary>화면 확인용으로 테마를 강제한다(--settings --dark / --light). null 이면 Windows 설정을 따른다.</summary>
    public static bool? ForceDark { get; set; }

    public static Palette Current()
    {
        if (SystemInformation.HighContrast)
        {
            return new Palette(false, SystemColors.Window, SystemColors.Window, SystemColors.WindowText,
                SystemColors.WindowText, SystemColors.WindowText, SystemColors.Highlight, SystemColors.Highlight,
                SystemColors.HighlightText, SystemColors.Window, SystemColors.Window, SystemColors.WindowText,
                SystemColors.WindowText);
        }
        return ForceDark ?? SystemUsesDarkApps() ? DarkPalette : LightPalette;
    }

    private static readonly Palette LightPalette = new(false,
        Window: Rgb(0xF3F3F3), Card: Rgb(0xFBFBFB), Border: Rgb(0xE2E2E2),
        Text: Rgb(0x1B1B1B), TextMuted: Rgb(0x5C5C5C),
        Accent: Rgb(0x005FB8), AccentHover: Rgb(0x1A6FC0), OnAccent: Color.White,
        Field: Color.White, FieldHover: Rgb(0xF6F6F6), FieldBorder: Rgb(0x8A8A8A),
        Danger: Rgb(0xC42B1C));

    private static readonly Palette DarkPalette = new(true,
        Window: Rgb(0x202020), Card: Rgb(0x2B2B2B), Border: Rgb(0x3D3D3D),
        Text: Color.White, TextMuted: Rgb(0xC8C8C8),
        Accent: Rgb(0x60CDFF), AccentHover: Rgb(0x56B9E6), OnAccent: Rgb(0x0A0A0A),
        Field: Rgb(0x333333), FieldHover: Rgb(0x3C3C3C), FieldBorder: Rgb(0x9A9A9A),
        Danger: Rgb(0xFF99A4));

    private static Color Rgb(int v) => Color.FromArgb((v >> 16) & 0xFF, (v >> 8) & 0xFF, v & 0xFF);

    private static bool SystemUsesDarkApps()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int v && v == 0;
        }
        catch
        {
            return false;
        }
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    /// <summary>어두운 테마일 때 제목 표시줄도 어둡게 한다(Windows 10 2004 이상. 안 되면 그냥 둔다).</summary>
    public void ApplyTitleBar(IntPtr hwnd)
    {
        if (!Dark) return;
        try
        {
            var on = 1;
            DwmSetWindowAttribute(hwnd, 20 /* DWMWA_USE_IMMERSIVE_DARK_MODE */, ref on, sizeof(int));
        }
        catch
        {
            // 제목 표시줄 색만 밝게 남는다
        }
    }
}

/// <summary>창이 화면보다 길면 화면 높이에 맞추고 세로 스크롤을 붙인다(작은 화면, 높은 화면 배율).</summary>
internal static class FormFit
{
    /// <summary>화면 확인용: 작업 영역 높이를 이 값(픽셀)으로 본다(--fit). null 이면 실제 화면.</summary>
    public static int? TestHeight { get; set; }

    /// <param name="content">창 안의 내용 전체를 담은 컨트롤. 스크롤되도록 Dock 을 푼다.</param>
    public static void Apply(Form form, Control content)
    {
        var area = Screen.FromControl(form).WorkingArea;
        var limit = TestHeight ?? area.Height;
        if (form.Height <= limit) return;

        var chrome = form.Height - form.ClientSize.Height;
        var width = form.ClientSize.Width + SystemInformation.VerticalScrollBarWidth;
        var padding = form.Padding;
        form.AutoSize = false;
        content.Dock = DockStyle.None;
        content.Location = new Point(padding.Left, padding.Top);
        form.AutoScrollMargin = new Size(0, padding.Bottom);
        form.AutoScroll = true;
        form.ClientSize = new Size(width, limit - chrome);
        // 처음 포커스를 받는 버튼이 아래쪽에 있어도 맨 위부터 보이게 한다
        form.Shown += (_, _) => form.AutoScrollPosition = Point.Empty;
        form.Location = new Point(area.Left + Math.Max(0, (area.Width - form.Width) / 2), area.Top + Math.Max(0, (area.Height - form.Height) / 2));
    }
}

internal static class Draw
{
    public static GraphicsPath Rounded(RectangleF r, float radius)
    {
        var d = radius * 2;
        var path = new GraphicsPath();
        if (d <= 0 || d > r.Width || d > r.Height)
        {
            path.AddRectangle(r);
            return path;
        }
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void Fill(Graphics g, RectangleF r, float radius, Color fill)
    {
        using var path = Rounded(r, radius);
        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);
    }

    public static void Stroke(Graphics g, RectangleF r, float radius, Color color, float width)
    {
        // 선이 픽셀 가운데에 놓이도록 반 픽셀 안쪽으로 그린다
        var inset = width / 2f;
        using var path = Rounded(RectangleF.Inflate(r, -inset, -inset), Math.Max(0, radius - inset));
        using var pen = new Pen(color, width);
        g.DrawPath(pen, path);
    }

    /// <summary>키보드로 옮겨 온 초점 표시: 컨트롤 바깥 가장자리에 두르는 2px 고리.</summary>
    public static void FocusRing(Graphics g, Rectangle bounds, float radius, Color color, float scale)
        => Stroke(g, bounds, radius, color, 2 * scale);
}

/// <summary>항목을 줄 단위로 담는 묶음. 둥근 테두리와 줄 사이 구분선을 그린다.</summary>
internal sealed class CardPanel : TableLayoutPanel
{
    private readonly Palette _p;

    public CardPanel(Palette palette)
    {
        _p = palette;
        BackColor = palette.Window;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Dock = DockStyle.Fill;
        ColumnCount = 2;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        Margin = new Padding(0, 0, 0, 0);
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
    }

    public void AddRow(Control left, Control right)
    {
        left.Anchor = AnchorStyles.Left;
        left.Margin = new Padding(16, 12, 12, 12);
        right.Anchor = AnchorStyles.Right;
        right.Margin = new Padding(0, 9, 13, 9);
        var row = RowCount;
        RowCount = row + 1;
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(left, 0, row);
        Controls.Add(right, 1, row);
    }

    /// <summary>두 칸을 합쳐 쓰는 줄.</summary>
    public void AddWideRow(Control content)
    {
        content.Anchor = AnchorStyles.Left;
        content.Margin = new Padding(16, 10, 13, 10);
        var row = RowCount;
        RowCount = row + 1;
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(content, 0, row);
        SetColumnSpan(content, 2);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var scale = DeviceDpi / 96f;
        var r = new RectangleF(0, 0, Width, Height);
        Draw.Fill(g, r, 6 * scale, _p.Card);
        Draw.Stroke(g, r, 6 * scale, _p.Border, 1);

        g.SmoothingMode = SmoothingMode.None;
        using var pen = new Pen(_p.Border, 1);
        var heights = GetRowHeights();
        var y = 0;
        for (var i = 0; i < heights.Length - 1; i++)
        {
            y += heights[i];
            g.DrawLine(pen, 1, y, Width - 2, y);
        }
    }
}

/// <summary>누른 키 조합을 "Ctrl+Shift+H" 같은 글자로 받아 적는 칸.</summary>
internal sealed class HotkeyBox : Control
{
    private readonly Palette _p;
    private bool _invalid;
    private bool _hover;

    public HotkeyBox(Palette palette)
    {
        _p = palette;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
               | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        TabStop = true;
        Size = new Size(164, 38);
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.HotkeyField;
    }

    /// <summary>값이 잘못됐음을 테두리 색으로 알린다. 키를 새로 누르면 풀린다.</summary>
    public bool Invalid
    {
        get => _invalid;
        set { _invalid = value; Invalidate(); }
    }

    protected override void OnTextChanged(EventArgs e)
    {
        _invalid = false;
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    protected override void OnMouseEnter(EventArgs e) { _hover = true; base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; base.OnMouseLeave(e); Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { Focus(); base.OnMouseDown(e); }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        var key = keyData & Keys.KeyCode;
        var mods = keyData & Keys.Modifiers;

        // 수식키만 누른 상태: 다음 키를 기다린다
        if (key is Keys.ControlKey or Keys.ShiftKey or Keys.Menu or Keys.LWin or Keys.RWin or Keys.None) return true;
        // 칸 이동·저장·취소는 창에 맡긴다
        if (mods == Keys.None && key is Keys.Tab or Keys.Enter or Keys.Escape) return base.ProcessCmdKey(ref msg, keyData);
        if (mods == Keys.Shift && key == Keys.Tab) return base.ProcessCmdKey(ref msg, keyData);

        var parts = new List<string>();
        if ((mods & Keys.Control) != 0) parts.Add("Ctrl");
        if ((mods & Keys.Alt) != 0) parts.Add("Alt");
        if ((mods & Keys.Shift) != 0) parts.Add("Shift");
        parts.Add(key is >= Keys.D0 and <= Keys.D9 ? ((char)('0' + (key - Keys.D0))).ToString() : key.ToString());
        Text = string.Join("+", parts);
        return true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var scale = DeviceDpi / 96f;
        g.Clear(_p.Card);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var box = RectangleF.Inflate(ClientRectangle, -3 * scale, -3 * scale);
        Draw.Fill(g, box, 4 * scale, _hover && !Focused ? _p.FieldHover : _p.Field);
        if (Focused) Draw.Stroke(g, box, 4 * scale, _invalid ? _p.Danger : _p.Accent, 2 * scale);
        else Draw.Stroke(g, box, 4 * scale, _invalid ? _p.Danger : _p.FieldBorder, _invalid ? 2 * scale : 1);

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, _p.Text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

/// <summary>켜고 끄는 스위치. CheckBox 를 그대로 물려받아 키보드(Space)와 접근성 동작은 Windows 기본과 같다.</summary>
internal sealed class ToggleSwitch : CheckBox
{
    private readonly Palette _p;
    private bool _hover;

    public ToggleSwitch(Palette palette)
    {
        _p = palette;
        AutoSize = false;
        Size = new Size(46, 26);
        Cursor = Cursors.Hand;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; base.OnMouseLeave(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var scale = DeviceDpi / 96f;
        g.Clear(_p.Card);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var track = RectangleF.Inflate(ClientRectangle, -3 * scale, -3 * scale);
        var radius = track.Height / 2f;
        if (Checked)
        {
            Draw.Fill(g, track, radius, _hover ? _p.AccentHover : _p.Accent);
        }
        else
        {
            Draw.Fill(g, track, radius, _hover ? _p.FieldHover : _p.Field);
            Draw.Stroke(g, track, radius, _p.FieldBorder, 1);
        }

        var knob = track.Height - 8 * scale;
        var x = Checked ? track.Right - knob - 4 * scale : track.X + 4 * scale;
        using var brush = new SolidBrush(Checked ? _p.OnAccent : _p.TextMuted);
        g.FillEllipse(brush, x, track.Y + 4 * scale, knob, knob);

        if (Focused && ShowFocusCues) Draw.FocusRing(g, ClientRectangle, Height / 2f, _p.Text, scale);
    }
}

/// <summary>설정 창의 버튼. Primary 는 강조색으로 채우고 나머지는 테두리만 둔다.</summary>
internal sealed class ThemedButton : Button
{
    private readonly Palette _p;
    private readonly bool _primary;
    private bool _hover;
    private bool _down;

    public ThemedButton(Palette palette, string text, bool primary = false)
    {
        _p = palette;
        _primary = primary;
        Text = text;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Margin = new Padding(8, 0, 0, 0);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var scale = DeviceDpi / 96f;
        var text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        return new Size(Math.Max(text.Width + (int)(28 * scale), (int)(84 * scale)), (int)(36 * scale));
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; base.OnMouseEnter(e); Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; base.OnMouseLeave(e); Invalidate(); }
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; base.OnMouseDown(e); Invalidate(); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; base.OnMouseUp(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        var scale = DeviceDpi / 96f;
        g.Clear(Parent?.BackColor ?? _p.Window);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var box = RectangleF.Inflate(ClientRectangle, -3 * scale, -3 * scale);
        Color fill, text;
        if (_primary)
        {
            fill = _down ? ControlPaint.Dark(_p.Accent, 0.05f) : _hover ? _p.AccentHover : _p.Accent;
            text = _p.OnAccent;
        }
        else
        {
            fill = _down ? _p.Border : _hover ? _p.FieldHover : _p.Field;
            text = _p.Text;
        }
        Draw.Fill(g, box, 4 * scale, fill);
        if (!_primary) Draw.Stroke(g, box, 4 * scale, _p.Dark ? _p.Border : Color.FromArgb(0xCC, 0xCC, 0xCC), 1);
        if (Focused && ShowFocusCues) Draw.FocusRing(g, ClientRectangle, 6 * scale, _p.Text, scale);

        TextRenderer.DrawText(g, Text, Font, ClientRectangle, text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }
}
