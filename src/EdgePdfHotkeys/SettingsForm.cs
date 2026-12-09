namespace EdgePdfHotkeys;

/// <summary>
/// 트레이 메뉴 "설정": 단축키, Windows 시작 시 실행, 새 버전 알림을 창에서 바꾼다.
/// 버튼 ID 같은 고급 항목은 설정 파일을 직접 고친다.
/// 모양은 Windows 11 설정 앱의 짜임(묶음 안에 줄, 왼쪽 이름·오른쪽 조작)을 따르고 색은 <see cref="Palette"/> 가 정한다.
/// </summary>
public sealed class SettingsForm : Form
{
    private const int ContentWidth = 500;

    private readonly Settings _settings;
    private readonly Palette _p;
    private readonly List<(HotkeyBinding Binding, HotkeyBox Box)> _rows = new();
    private readonly ToggleSwitch _startup;
    private readonly ToggleSwitch _updates;
    private readonly ThemedButton _language;
    private int _languageIndex;
    private readonly string _openedLanguage;
    private readonly Label _error;
    private readonly Font _bold;
    private readonly Font _title;
    private readonly Control _root;

    /// <summary>설정을 파일에 저장한 뒤 불린다.</summary>
    public event Action? Saved;

    /// <summary>"저장하고 다시 시작"을 눌렀을 때 저장한 뒤 불린다.</summary>
    public event Action? RestartRequested;

    public SettingsForm(Icon appIcon, Settings settings, bool firstRun = false)
    {
        _settings = settings;
        _p = Palette.Current();

        Text = L.T("settings.title");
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

        var root = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Dock = DockStyle.Fill, BackColor = _p.Window };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, ContentWidth));

        // ---- 머리: 아이콘, 이름, 한 줄 안내 ----
        var header = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 20) };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var picture = new PictureBox
        {
            Image = new Icon(appIcon, 48, 48).ToBitmap(),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(44, 44),
            Margin = new Padding(0, 2, 14, 0),
        };
        header.Controls.Add(picture, 0, 0);
        header.SetRowSpan(picture, 2);
        header.Controls.Add(Lbl(firstRun ? L.T("settings.ready") : "Edge PDF Hotkeys", _title, _p.Text, new Padding(0, 0, 0, 2)), 1, 0);
        header.Controls.Add(Lbl(
            firstRun
                ? L.T("settings.firstRun")
                : L.T("settings.tagline"),
            Font, _p.TextMuted, Padding.Empty, wrapAt: ContentWidth - 60), 1, 1);
        root.Controls.Add(header);

        // ---- 단축키 ----
        var keysHead = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 8) };
        keysHead.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        keysHead.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        keysHead.Controls.Add(Lbl(L.T("hotkeys"), _bold, _p.Text, new Padding(2, 0, 0, 0)), 0, 0);
        var reset = Link(L.T("settings.reset"), ResetToDefaults);
        reset.Margin = new Padding(0, 0, 2, 0);
        keysHead.Controls.Add(reset, 1, 0);
        root.Controls.Add(keysHead);
        var keys = new CardPanel(_p);
        foreach (var b in settings.Hotkeys)
        {
            var name = L.ToolName(b);
            var box = new HotkeyBox(_p) { Text = b.Keys, Font = _bold, AccessibleName = L.T("settings.keyAcc", name) };
            var label = Lbl(name, Font, _p.Text, Padding.Empty);
            label.Click += (_, _) => box.Focus();
            keys.AddRow(label, box);
            _rows.Add((b, box));
        }
        root.Controls.Add(keys);
        root.Controls.Add(Lbl(L.T("settings.keyHint"),
            Font, _p.TextMuted, new Padding(2, 8, 0, 0), wrapAt: ContentWidth));
        _error = Lbl("", Font, _p.Danger, new Padding(2, 6, 0, 0), wrapAt: ContentWidth);
        _error.Visible = false;
        _error.AccessibleRole = AccessibleRole.Alert;
        root.Controls.Add(_error);

        // ---- 실행 ----
        root.Controls.Add(Lbl(L.T("settings.general"), _bold, _p.Text, new Padding(2, 22, 0, 8)));
        var run = new CardPanel(_p);
        _startup = AddToggle(run, L.T("startup"), L.T("settings.startupDesc"), SafeStartupEnabled());
        _updates = AddToggle(run, L.T("settings.updates"), L.T("settings.updatesDesc"), settings.CheckForUpdates);

        // 언어: 첫 항목은 "Windows 와 같게", 그 뒤는 각 언어를 그 언어의 이름으로 적는다
        _openedLanguage = L.Normalize(settings.Language);
        // 누르면 언어 목록이 열리는 버튼. 기본 콤보 상자는 어두운 테마에서 색이 맞지 않아 쓰지 않는다
        var languageNames = new List<string> { L.T("settings.languageAuto") };
        languageNames.AddRange(L.Languages.Select(x => x.NativeName));
        _languageIndex = 1 + Array.FindIndex(L.Languages, x => x.Code == _openedLanguage);
        _language = new ThemedButton(_p, languageNames[_languageIndex] + "  ▾")
        {
            Margin = Padding.Empty,
            AccessibleName = L.T("settings.language"),
            AccessibleDescription = L.T("settings.languageDesc"),
        };
        var languageMenu = new ContextMenuStrip();
        for (var n = 0; n < languageNames.Count; n++)
        {
            var index = n;
            languageMenu.Items.Add(new ToolStripMenuItem(languageNames[n], null, (_, _) =>
            {
                _languageIndex = index;
                _language.Text = languageNames[index] + "  ▾";
            }));
        }
        languageMenu.Opening += (_, _) =>
        {
            for (var n = 0; n < languageMenu.Items.Count; n++) ((ToolStripMenuItem)languageMenu.Items[n]).Checked = n == _languageIndex;
        };
        _language.Click += (_, _) => languageMenu.Show(_language, new Point(0, _language.Height));
        var languageText = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, BackColor = Color.Transparent };
        languageText.Controls.Add(Lbl(L.T("settings.language"), Font, _p.Text, new Padding(0, 0, 0, 2)));
        languageText.Controls.Add(Lbl(L.T("settings.languageDesc"), Font, _p.TextMuted, Padding.Empty, wrapAt: ContentWidth - 260));
        // 언어 줄은 오른쪽 칸이 넓어 스위치 줄의 설명을 밀어내므로 묶음을 따로 둔다
        var languageCard = new CardPanel(_p) { Margin = new Padding(0, 8, 0, 0) };
        languageCard.AddRow(languageText, _language);
        root.Controls.Add(run);
        root.Controls.Add(languageCard);

        // ---- 설정 파일 위치 ----
        var info = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, Dock = DockStyle.Fill, Margin = new Padding(0, 14, 0, 0) };
        info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        info.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var folder = Path.GetDirectoryName(Settings.FilePath) ?? "";
        var where = new Label
        {
            Text = L.T("settings.where", AppInfo.ModeName, UpdateChecker.Current.ToString(3), folder),
            ForeColor = _p.TextMuted,
            AutoSize = false,
            AutoEllipsis = true,
            Height = Font.Height + 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(2, 2, 8, 0),
            UseMnemonic = false,
        };
        new ToolTip().SetToolTip(where, Settings.FilePath);
        info.Controls.Add(where, 0, 0);
        info.Controls.Add(Link(L.T("openSettingsFile"), TrayApp.OpenSettingsFile), 1, 0);
        root.Controls.Add(info);

        // ---- 버튼 ----
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Anchor = AnchorStyles.Right, Margin = new Padding(0, 24, 0, 0) };
        var restart = new ThemedButton(_p, L.T("settings.saveRestart")) { Margin = Padding.Empty };
        restart.Click += (_, _) => { if (Save()) { RestartRequested?.Invoke(); Close(); } };
        var save = new ThemedButton(_p, L.T("save"), primary: true);
        save.Click += (_, _) => { if (Save()) { if (L.Normalize(_settings.Language) != _openedLanguage) RestartRequested?.Invoke(); Close(); } };
        var cancel = new ThemedButton(_p, L.T("cancel"));
        cancel.Click += (_, _) => Close();
        buttons.Controls.AddRange(new Control[] { restart, save, cancel });
        root.Controls.Add(buttons);

        AcceptButton = save;
        CancelButton = cancel;
        Controls.Add(root);
        ActiveControl = save;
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
        }
        base.Dispose(disposing);
    }

    /// <param name="wrapAt">0 보다 크면 그 너비(96dpi 기준)에서 줄을 바꾼다.</param>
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

    private LinkLabel Link(string text, Action onClick)
    {
        var link = new LinkLabel
        {
            Text = text,
            AutoSize = true,
            LinkColor = _p.Accent,
            ActiveLinkColor = _p.AccentHover,
            VisitedLinkColor = _p.Accent,
            LinkBehavior = LinkBehavior.HoverUnderline,
            BackColor = Color.Transparent,
            Margin = new Padding(2, 2, 0, 0),
            UseMnemonic = false,
        };
        link.LinkClicked += (_, _) => onClick();
        return link;
    }

    /// <summary>이름과 설명을 왼쪽에, 스위치를 오른쪽에 둔 줄. 글자를 눌러도 스위치가 바뀐다.</summary>
    private ToggleSwitch AddToggle(CardPanel card, string title, string description, bool on)
    {
        var toggle = new ToggleSwitch(_p) { Checked = on, AccessibleName = title, AccessibleDescription = description };
        var text = new TableLayoutPanel { AutoSize = true, ColumnCount = 1, BackColor = Color.Transparent };
        var name = Lbl(title, Font, _p.Text, new Padding(0, 0, 0, 2));
        var desc = Lbl(description, Font, _p.TextMuted, Padding.Empty, wrapAt: ContentWidth - 96);
        text.Controls.Add(name);
        text.Controls.Add(desc);
        foreach (Control c in new Control[] { text, name, desc })
            c.Click += (_, _) => { toggle.Checked = !toggle.Checked; toggle.Focus(); };
        card.AddRow(text, toggle);
        return toggle;
    }

    private static bool SafeStartupEnabled()
    {
        try { return Startup.IsEnabled; }
        catch { return false; }
    }

    private void ResetToDefaults()
    {
        var def = Settings.CreateDefault();
        foreach (var (binding, box) in _rows)
        {
            var match = def.Hotkeys.FirstOrDefault(d => d.AutomationId == binding.AutomationId);
            if (match != null) box.Text = match.Keys;
        }
        ShowError(null);
    }

    /// <summary>단축키 묶음 아래에 문제와 고치는 방법을 적는다. null 이면 지운다.</summary>
    private void ShowError(string? message, HotkeyBox? at = null)
    {
        foreach (var (_, box) in _rows) box.Invalid = box == at;
        _error.Text = message ?? "";
        _error.Visible = message != null;
        at?.Focus();
    }

    /// <summary>입력을 확인하고 파일과 시작 프로그램 등록에 반영한다. 잘못된 값이 있으면 알리고 false.</summary>
    private bool Save()
    {
        var seen = new Dictionary<string, string>();
        foreach (var (binding, box) in _rows)
        {
            var text = box.Text.Trim();
            if (!HotkeyParser.TryParse(text, out var mods, out var key))
            {
                ShowError(L.T("settings.badKey", L.ToolName(binding)), box);
                return false;
            }
            if (!seen.TryAdd($"{mods}:{key}", L.ToolName(binding)))
            {
                ShowError(L.T("settings.dupKey", text, seen[$"{mods}:{key}"], L.ToolName(binding)), box);
                return false;
            }
        }
        ShowError(null);

        foreach (var (binding, box) in _rows) binding.Keys = box.Text.Trim();
        _settings.CheckForUpdates = _updates.Checked;
        _settings.Language = _languageIndex <= 0 ? L.Auto : L.Languages[_languageIndex - 1].Code;
        try
        {
            _settings.Save();
        }
        catch (Exception ex)
        {
            ShowError(L.T("settings.saveFail", ex.Message));
            return false;
        }

        try
        {
            if (Startup.IsEnabled != _startup.Checked) Startup.SetEnabled(_startup.Checked);
        }
        catch (Exception ex)
        {
            ShowError(L.T("settings.startupFail", ex.Message));
            Saved?.Invoke();
            return false;
        }

        Saved?.Invoke();
        return true;
    }
}
