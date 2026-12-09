using System.Diagnostics;

namespace EdgePdfHotkeys;

/// <summary>
/// 트레이에 상주하며 Edge 창이 앞에 있을 때만 단축키를 등록한다.
/// Edge 이지만 PDF 뷰어가 아니면(버튼 없음) 누른 키를 그대로 Edge 에 돌려준다.
/// </summary>
public sealed class TrayApp : ApplicationContext
{
    private const ushort VK_MENU_MASK = 0xE8; // 할당되지 않은 키. Alt 만 눌렀다 뗀 것으로 보여 메뉴가 열리는 것을 막는다

    private readonly NotifyIcon _tray;
    private readonly HotkeyWindow _window;
    private readonly EdgePdfController _controller = new();
    private readonly NativeMethods.WinEventDelegate _foregroundProc; // GC 방지용 참조
    private readonly IntPtr _foregroundHook;
    private readonly ToolStripMenuItem _enabledItem;
    private readonly ToolStripMenuItem _keysItem;

    private Settings _settings = new();
    private readonly List<(int Id, uint Mods, Keys Key, HotkeyBinding Binding)> _bindings = new();
    private bool _registered;
    private bool _enabled = true;

    /// <param name="quiet">Windows 시작 때 자동으로 켜진 경우. "실행 중" 알림을 띄우지 않는다.</param>
    public TrayApp(bool justUpdated = false, bool quiet = false)
    {
        var firstRun = !File.Exists(Settings.FilePath);
        _window = new HotkeyWindow(OnHotkey);

        _enabledItem = new ToolStripMenuItem(L.T("tray.enabled"), null, (_, _) => SetEnabled(!_enabled)) { Checked = true };
        _keysItem = new ToolStripMenuItem(L.T("hotkeys")) { Enabled = false };
        var menu = new ContextMenuStrip();
        menu.Items.Add(_enabledItem);
        menu.Items.Add(_keysItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(L.T("tray.settings"), null, (_, _) => ShowSettings());
        menu.Items.Add(L.T("openSettingsFile"), null, (_, _) => OpenSettingsFile());
        menu.Items.Add(L.T("tray.reload"), null, (_, _) => { LoadSettings(); ShowTip(L.T("tray.reloaded"), ToolTipIcon.Info); });
        var startupItem = new ToolStripMenuItem(L.T("startup")) { Checked = Startup.IsEnabled };
        // 설정 창에서 바꿨을 수 있으므로 메뉴를 열 때마다 실제 등록 상태를 다시 읽는다
        menu.Opening += (_, _) => { try { startupItem.Checked = Startup.IsEnabled; } catch { /* 표시만 못 고침 */ } };
        startupItem.Click += (_, _) =>
        {
            try
            {
                Startup.SetEnabled(!startupItem.Checked);
                startupItem.Checked = Startup.IsEnabled;
            }
            catch (Exception ex)
            {
                ShowTip(L.T("tray.startupFail", ex.Message), ToolTipIcon.Warning);
            }
        };
        menu.Items.Add(startupItem);
        menu.Items.Add(new ToolStripSeparator());
        _updateItem = new ToolStripMenuItem(L.T("tray.install"), null, async (_, _) => await InstallUpdateAsync())
        {
            Visible = false,
            Font = new Font(menu.Font, FontStyle.Bold),
        };
        menu.Items.Add(_updateItem);
        menu.Items.Add(L.T("checkUpdates"), null, async (_, _) => await CheckUpdateAsync(manual: true));
        menu.Items.Add(L.T("about"), null, (_, _) => ShowAbout());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(L.T("tray.restart"), null, (_, _) => Restart());
        menu.Items.Add(L.T("tray.exit"), null, (_, _) => ExitThread());

        _tray = new NotifyIcon
        {
            Icon = LoadTrayIcon(),
            Text = "Edge PDF Hotkeys",
            ContextMenuStrip = menu,
            Visible = true,
        };
        _tray.DoubleClick += (_, _) => ShowSettings();

        LoadSettings();

        _foregroundProc = OnForegroundChanged;
        _foregroundHook = NativeMethods.SetWinEventHook(
            NativeMethods.EVENT_SYSTEM_FOREGROUND, NativeMethods.EVENT_SYSTEM_FOREGROUND,
            IntPtr.Zero, _foregroundProc, 0, 0, NativeMethods.WINEVENT_OUTOFCONTEXT);

        UpdateRegistration(NativeMethods.GetForegroundWindow());
        if (justUpdated)
            ShowTip(L.T("tray.updated", UpdateChecker.Current.ToString(3)), ToolTipIcon.Info, L.T("tray.updatedTitle"));
        else if (!quiet && !firstRun)
            ShowTip(_keysItem.Text ?? "", ToolTipIcon.None, L.T("tray.runningTitle"));

        // 처음 실행이면 설정 창을 한 번 보여 준다(단축키 안내, Windows 시작 시 실행 선택)
        if (firstRun && !quiet)
        {
            var first = new System.Windows.Forms.Timer { Interval = 300 };
            first.Tick += (_, _) => { first.Dispose(); ShowSettings(firstRun: true); };
            first.Start();
        }

        // 업데이트 알림 풍선을 누르면 설치를 묻는다
        _tray.BalloonTipClicked += async (_, _) => { if (_updateTipShown && _update != null) await InstallUpdateAsync(); };

        // 실행 30초 뒤 한 번, 그 뒤로 하루에 한 번 새 버전을 확인한다(설정에서 끌 수 있음)
        _updateTimer = new System.Windows.Forms.Timer { Interval = 30_000 };
        _updateTimer.Tick += async (_, _) =>
        {
            _updateTimer.Interval = (int)TimeSpan.FromHours(24).TotalMilliseconds;
            if (_settings.CheckForUpdates) await CheckUpdateAsync(manual: false);
        };
        _updateTimer.Start();
    }

    // ---- 업데이트 ----
    private readonly ToolStripMenuItem _updateItem;
    private readonly System.Windows.Forms.Timer _updateTimer;
    private UpdateInfo? _update;
    private bool _checking;
    private bool _updateTipShown; // 마지막 풍선이 업데이트 알림일 때만 눌러서 페이지를 연다

    private async Task CheckUpdateAsync(bool manual)
    {
        if (_checking) return;
        _checking = true;
        try
        {
            var info = await UpdateChecker.CheckAsync();
            if (info != null)
            {
                var isNew = _update?.Latest != info.Latest;
                _update = info;
                _updateItem.Text = L.T("tray.installTag", info.Tag);
                _updateItem.Visible = true;
                // 새 버전을 처음 알았을 때(버전마다 한 번)와 직접 확인했을 때 설치할지 묻는 창을 띄운다
                if (manual || isNew) _ = InstallUpdateAsync(askedByUser: manual);
            }
            else if (manual)
            {
                ShowTip(L.T("tray.latest", UpdateChecker.Current.ToString(3)), ToolTipIcon.Info);
            }
        }
        catch (Exception ex)
        {
            // 자동 확인 실패(오프라인 등)는 조용히 넘기고, 직접 확인할 때만 알린다
            if (manual) ShowTip(L.T("tray.checkFail", ex.Message), ToolTipIcon.Warning);
        }
        finally
        {
            _checking = false;
        }
    }

    private bool _installing;
    private bool _asking; // 확인 창이 떠 있는 동안 또 띄우지 않는다

    /// <summary>확인을 받고 새 버전을 내려받아 설치한 뒤 다시 시작한다. 안 되면 다운로드 페이지를 권한다.</summary>
    /// <param name="askedByUser">
    /// 사용자가 메뉴·알림을 눌러 연 경우 true. 자동 확인으로 뜬 창은 글을 치던 Enter 에 설치가 시작되지 않도록 [취소]를 기본 버튼으로 둔다.
    /// </param>
    private async Task InstallUpdateAsync(bool askedByUser = true)
    {
        if (_update == null || _installing || _asking) return;
        var info = _update;
        var title = L.T("update.title");
        var available = L.T("update.available", info.Tag, UpdateChecker.Current.ToString(3));

        _asking = true;
        try
        {
            // 트레이 프로그램의 창은 다른 창 뒤에 깔리기 쉬워 맨 위에 띄운다
            using var owner = new Form { TopMost = true, ShowInTaskbar = false };

            if (!Updater.CanWriteExeFolder())
            {
                var msg = $"{available}\n\n{L.T("update.noWrite")}\n"
                        + $"{Path.GetDirectoryName(Updater.ExePath)}\n\n{L.T("update.openPage")}";
                if (MessageBox.Show(owner, msg, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK)
                    OpenUrl(info.PageUrl);
                return;
            }

            var ask = $"{available}\n\n{L.T("update.askOk")}\n{L.T("update.askCancel")}";
            var answer = MessageBox.Show(owner, ask, title, MessageBoxButtons.OKCancel, MessageBoxIcon.Information,
                askedByUser ? MessageBoxDefaultButton.Button1 : MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.OK)
            {
                ShowTip(L.T("update.later", info.Tag),
                    ToolTipIcon.Info, title);
                _updateTipShown = true;
                return;
            }
        }
        finally
        {
            _asking = false;
        }

        _installing = true;
        var label = _updateItem.Text;
        _updateItem.Enabled = false;
        _updateItem.Text = L.T("update.downloading", info.Tag);
        try
        {
            await Updater.InstallAsync(info);
            Program.RestartAfterExit = true;
            ExitThread();
        }
        catch (Exception ex)
        {
            _updateItem.Enabled = true;
            _updateItem.Text = label;
            var msg = L.T("update.failed", ex.Message);
            if (MessageBox.Show(msg, title, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                OpenUrl(info.PageUrl);
        }
        finally
        {
            _installing = false;
        }
    }

    private static void OpenUrl(string url)
        => Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });

    /// <summary>프로그램을 끝내고 같은 EXE 를 다시 실행한다.</summary>
    private void Restart()
    {
        Program.RestartArg = Updater.RestartedArg;
        Program.RestartAfterExit = true;
        ExitThread();
    }

    private SettingsForm? _settingsForm;

    private void ShowSettings(bool firstRun = false)
    {
        if (_settingsForm is { IsDisposed: false })
        {
            _settingsForm.Activate();
            return;
        }

        Settings current;
        try
        {
            current = Settings.Load();
        }
        catch (Exception ex)
        {
            // 손으로 고치다 형식이 깨진 경우: 덮어쓰지 않고 파일을 열어 고치게 한다
            ShowTip(L.T("tray.badSettings", ex.Message), ToolTipIcon.Warning);
            OpenSettingsFile();
            return;
        }

        _settingsForm = new SettingsForm(LoadAppIcon(), current, firstRun);
        _settingsForm.Saved += LoadSettings;
        _settingsForm.RestartRequested += Restart;
        _settingsForm.FormClosed += (_, _) => _settingsForm = null;
        _settingsForm.Show();
        _settingsForm.Activate();
    }

    private static Icon LoadAppIcon()
    {
        using var stream = typeof(TrayApp).Assembly.GetManifestResourceStream("EdgePdfHotkeys.app.ico");
        return stream == null ? SystemIcons.Application : new Icon(stream);
    }

    private AboutForm? _about;

    private void ShowAbout()
    {
        if (_about is { IsDisposed: false })
        {
            _about.Activate();
            return;
        }
        var icon = LoadAppIcon();
        _about = new AboutForm(icon, _bindings.Select(b => b.Binding));
        _about.FormClosed += (_, _) => { _about = null; icon.Dispose(); };
        _about.CheckUpdateRequested += async () => await CheckUpdateAsync(manual: true);
        _about.Show();
        _about.Activate();
    }

    /// <summary>내장 app.ico 에서 트레이 크기(DPI 반영)에 맞는 이미지를 고른다.</summary>
    private static Icon LoadTrayIcon()
    {
        using var stream = typeof(TrayApp).Assembly.GetManifestResourceStream("EdgePdfHotkeys.app.ico");
        return stream == null ? SystemIcons.Application : new Icon(stream, SystemInformation.SmallIconSize);
    }

    private void LoadSettings()
    {
        UnregisterAll();
        _bindings.Clear();
        try
        {
            _settings = Settings.Load();
        }
        catch (Exception ex)
        {
            ShowTip(L.T("tray.loadFail", ex.Message), ToolTipIcon.Warning);
            _settings = Settings.CreateDefault();
        }

        var id = 1;
        var bad = new List<string>();
        foreach (var b in _settings.Hotkeys)
        {
            if (HotkeyParser.TryParse(b.Keys, out var mods, out var key) && !string.IsNullOrWhiteSpace(b.AutomationId))
                _bindings.Add((id++, mods, key, b));
            else
                bad.Add(b.Keys);
        }
        if (bad.Count > 0)
            ShowTip(L.T("tray.badKeys", string.Join(", ", bad)), ToolTipIcon.Warning);

        _keysItem.Text = string.Join("  ", _bindings.Select(x => $"{x.Binding.Keys} {L.ToolName(x.Binding)}"));
        UpdateRegistration(NativeMethods.GetForegroundWindow());
    }

    private void OnForegroundChanged(IntPtr hook, uint evt, IntPtr hwnd, int idObj, int idChild, uint thread, uint time)
        => UpdateRegistration(hwnd);

    private void UpdateRegistration(IntPtr foreground)
    {
        var want = _enabled && EdgePdfController.IsEdgeWindow(foreground);
        if (want == _registered) return;
        if (want) RegisterAll(); else UnregisterAll();
    }

    private void RegisterAll()
    {
        var failed = new List<string>();
        foreach (var b in _bindings)
        {
            if (!NativeMethods.RegisterHotKey(_window.Handle, b.Id, b.Mods | NativeMethods.MOD_NOREPEAT, (uint)b.Key))
                failed.Add(b.Binding.Keys);
        }
        _registered = true;
        if (failed.Count > 0)
            ShowTip(L.T("tray.inUse", string.Join(", ", failed)), ToolTipIcon.Warning);
    }

    private void UnregisterAll()
    {
        foreach (var b in _bindings) NativeMethods.UnregisterHotKey(_window.Handle, b.Id);
        _registered = false;
    }

    private void OnHotkey(int id)
    {
        var entry = _bindings.FirstOrDefault(x => x.Id == id);
        if (entry.Binding == null) return;

        var hwnd = NativeMethods.GetForegroundWindow();
        var isEdge = EdgePdfController.IsEdgeWindow(hwnd);
        if (isEdge)
        {
            // 도구 메뉴가 따로 뜬 창이라면 그 주인인 Edge 창에서 도구 막대를 찾는다
            var owner = NativeMethods.GetAncestor(hwnd, NativeMethods.GA_ROOTOWNER);
            if (owner != IntPtr.Zero && owner != hwnd && EdgePdfController.IsEdgeWindow(owner)) hwnd = owner;
        }

        // 포커스가 글자 입력 칸이면 키를 그대로 돌려준다.
        // 다만 도구 메뉴가 열리면 포커스가 메뉴 안의 색 버튼으로 가고, 이 버튼도 "값을 쓸 수 있는 요소"로 보인다.
        // 그래서 입력 칸이 분명하지 않을 때에만 도구 메뉴가 열려 있는지 찾아 보고, 열려 있으면 단축키로 처리한다.
        // (메뉴를 찾는 데는 창 전체를 훑는 시간이 들어서, 주소창·검색창처럼 분명한 입력 칸에서는 찾지 않는다)
        var menuIds = _bindings.Select(x => x.Binding.MenuAutomationId).Where(m => !string.IsNullOrWhiteSpace(m)).Select(m => m!).Distinct();
        var focus = !isEdge || entry.Mods != 0 ? FocusKind.None : _controller.GetFocusKind();
        string? openMenu = null;
        if (focus == FocusKind.OtherWritable)
        {
            openMenu = _controller.FindOpenMenu(hwnd, menuIds);
            if (openMenu != null) focus = FocusKind.None;
        }
        if (openMenu != null && openMenu == entry.Binding.MenuAutomationId)
        {
            // 열려 있는 메뉴의 키를 다시 누름: 닫는다
            CloseMenu();
            return;
        }

        string? error = null;
        var result = isEdge && focus == FocusKind.None
            ? _controller.SelectTool(hwnd, entry.Binding.AutomationId, out error)
            : ToolResult.NotFound;

        if (openMenu != null)
        {
            // 다른 도구의 메뉴가 열려 있었다: 누른 도구로 넘어간다.
            // 도구를 새로 켜면 Edge 가 열려 있던 메뉴를 스스로 닫는다(2026-12-01 확인). 여기서 Esc 를 더 보내면
            // 메뉴가 닫힌 뒤에 도착해 다른 동작을 할 수 있으므로 보내지 않는다.
            if (result == ToolResult.Selected)
            {
                SendInputs(NativeMethods.Key(VK_MENU_MASK, false), NativeMethods.Key(VK_MENU_MASK, true));
                return;
            }
            // 이미 켜져 있던 도구라 아무것도 누르지 않았다: 열린 메뉴만 닫는다
            if (result == ToolResult.AlreadyOn)
            {
                CloseMenu();
                return;
            }
            if (result == ToolResult.NotFound) return; // 메뉴에 숫자를 넣을 곳이 없으므로 키를 돌려주지 않는다
        }

        // 이미 켜진 도구를 다시 누르면 옆 화살표 메뉴를 연다(열려 있으면 닫는다)
        if (result == ToolResult.AlreadyOn && !string.IsNullOrWhiteSpace(entry.Binding.MenuAutomationId))
        {
            var menu = _controller.OpenMenu(hwnd, entry.Binding.MenuAutomationId, out var alreadyOpen, out error);
            if (menu == ToolResult.Failed)
            {
                ShowTip(L.T("tray.menuFail", L.ToolName(entry.Binding), error), ToolTipIcon.Warning);
                return;
            }
            if (alreadyOpen)
            {
                CloseMenu();
                return;
            }
        }

        switch (result)
        {
            case ToolResult.Selected:
            case ToolResult.AlreadyOn:
                SendInputs(NativeMethods.Key(VK_MENU_MASK, false), NativeMethods.Key(VK_MENU_MASK, true));
                break;
            case ToolResult.NotFound:
                // PDF 뷰어가 아닌 탭: 원래 키를 Edge 에 돌려준다
                PassThrough(entry.Id, entry.Mods, entry.Key);
                break;
            case ToolResult.Failed:
                ShowTip(L.T("tray.toolFail", L.ToolName(entry.Binding), error), ToolTipIcon.Warning);
                break;
        }
    }

    // Edge 는 Collapse 패턴으로 메뉴가 닫히지 않아 Esc 를 보낸다
    private static void CloseMenu()
        => SendInputs(NativeMethods.Key((ushort)Keys.Escape, false), NativeMethods.Key((ushort)Keys.Escape, true));

    private void PassThrough(int id, uint mods, Keys key)
    {
        NativeMethods.UnregisterHotKey(_window.Handle, id);
        var downs = new List<NativeMethods.INPUT>();
        var ups = new List<NativeMethods.INPUT>();
        void Mod(uint flag, Keys vk)
        {
            if ((mods & flag) == 0) return;
            downs.Add(NativeMethods.Key((ushort)vk, false));
            ups.Insert(0, NativeMethods.Key((ushort)vk, true));
        }
        Mod(NativeMethods.MOD_CONTROL, Keys.ControlKey);
        Mod(NativeMethods.MOD_ALT, Keys.Menu);
        Mod(NativeMethods.MOD_SHIFT, Keys.ShiftKey);
        Mod(NativeMethods.MOD_WIN, Keys.LWin);
        downs.Add(NativeMethods.Key((ushort)key, false));
        ups.Insert(0, NativeMethods.Key((ushort)key, true));
        SendInputs(downs.Concat(ups).ToArray());

        // 보낸 키가 처리된 뒤 다시 등록
        var timer = new System.Windows.Forms.Timer { Interval = 50 };
        timer.Tick += (_, _) =>
        {
            timer.Dispose();
            if (_registered)
                NativeMethods.RegisterHotKey(_window.Handle, id, mods | NativeMethods.MOD_NOREPEAT, (uint)key);
        };
        timer.Start();
    }

    private static void SendInputs(params NativeMethods.INPUT[] inputs)
        => NativeMethods.SendInput((uint)inputs.Length, inputs,
            System.Runtime.InteropServices.Marshal.SizeOf<NativeMethods.INPUT>());

    private void SetEnabled(bool enabled)
    {
        _enabled = enabled;
        _enabledItem.Checked = enabled;
        _tray.Text = enabled ? "Edge PDF Hotkeys" : L.T("tray.off");
        UpdateRegistration(NativeMethods.GetForegroundWindow());
    }

    internal static void OpenSettingsFile()
    {
        if (!File.Exists(Settings.FilePath)) Settings.CreateDefault().Save();
        Process.Start(new ProcessStartInfo("notepad.exe", $"\"{Settings.FilePath}\"") { UseShellExecute = true });
    }

    private void ShowTip(string text, ToolTipIcon icon, string title = "Edge PDF Hotkeys")
    {
        _updateTipShown = false;
        _tray.ShowBalloonTip(3000, title, string.IsNullOrEmpty(text) ? " " : text, icon);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            UnregisterAll();
            if (_foregroundHook != IntPtr.Zero) NativeMethods.UnhookWinEvent(_foregroundHook);
            _tray.Visible = false;
            _tray.Dispose();
            _updateTimer.Dispose();
            _controller.Dispose();
            _window.DestroyHandle();
        }
        base.Dispose(disposing);
    }

    /// <summary>WM_HOTKEY 를 받는 보이지 않는 창.</summary>
    private sealed class HotkeyWindow : NativeWindow
    {
        private readonly Action<int> _onHotkey;

        public HotkeyWindow(Action<int> onHotkey)
        {
            _onHotkey = onHotkey;
            CreateHandle(new CreateParams());
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY) _onHotkey(m.WParam.ToInt32());
            base.WndProc(ref m);
        }
    }
}
