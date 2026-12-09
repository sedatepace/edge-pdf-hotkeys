namespace EdgePdfHotkeys;

internal static class Program
{
    /// <summary>트레이 앱이 업데이트를 설치한 뒤 true 로 둔다. 단일 실행 잠금을 푼 다음 새 버전을 실행한다.</summary>
    public static bool RestartAfterExit { get; set; }

    /// <summary>다시 시작할 때 새 프로세스에 넘길 인자(업데이트 뒤 / 사용자가 고른 다시 시작).</summary>
    public static string RestartArg { get; set; } = Updater.UpdatedArg;

    [STAThread]
    private static void Main(string[] args)
    {
        // 화면 언어: 설정 파일의 Language 를 따른다. 시험용으로 --lang <코드> 가 있으면 그것을 쓴다.
        var la = Array.IndexOf(args, "--lang");
        L.Init(la >= 0 && la + 1 < args.Length ? args[la + 1] : Settings.PeekLanguage());

        // 업데이트를 설치하고 바로 새 버전 실행(시험·명령줄용): EdgePdfHotkeys.exe --install-update <txt 경로>
        var iu = Array.IndexOf(args, "--install-update");
        if (iu >= 0 && iu + 1 < args.Length)
        {
            string result;
            try
            {
                var info = UpdateChecker.CheckAsync().GetAwaiter().GetResult();
                if (info == null) result = $"latest current={UpdateChecker.Current}";
                else
                {
                    Updater.InstallAsync(info).GetAwaiter().GetResult();
                    result = $"installed {UpdateChecker.Current} -> {info.Latest} flavor={UpdateChecker.Flavor}";
                }
            }
            catch (Exception ex)
            {
                result = $"error {ex.GetType().Name}: {ex.Message}";
            }
            File.WriteAllText(args[iu + 1], result);
            return;
        }

        // 업데이트 확인 결과를 파일로 쓰기(시험용): EdgePdfHotkeys.exe --check-update <txt 경로>
        var cu = Array.IndexOf(args, "--check-update");
        if (cu >= 0 && cu + 1 < args.Length)
        {
            string result;
            try
            {
                var info = UpdateChecker.CheckAsync().GetAwaiter().GetResult();
                result = info == null
                    ? $"latest current={UpdateChecker.Current}"
                    : $"update current={UpdateChecker.Current} latest={info.Latest} url={info.PageUrl}";
            }
            catch (Exception ex)
            {
                result = $"error current={UpdateChecker.Current} {ex.GetType().Name}: {ex.Message}";
            }
            File.WriteAllText(args[cu + 1], result);
            return;
        }

        // 열린 Edge 창마다 PDF 뷰어로 판단하는지 파일로 쓰기(시험용): EdgePdfHotkeys.exe --probe-pdf <txt 경로>
        var pp = Array.IndexOf(args, "--probe-pdf");
        if (pp >= 0 && pp + 1 < args.Length)
        {
            using var controller = new EdgePdfController();
            using var uia = new FlaUI.UIA3.UIA3Automation();
            var lines = uia.GetDesktop().FindAllChildren()
                .Where(w => w.ClassName == "Chrome_WidgetWin_1")
                .Select(w => (Hwnd: w.Properties.NativeWindowHandle.ValueOrDefault, Title: w.Name))
                .Where(w => EdgePdfController.IsEdgeWindow(w.Hwnd))
                .Select(w => $"pdf={controller.IsPdfViewer(w.Hwnd)} | {w.Title}");
            File.WriteAllLines(args[pp + 1], lines);
            return;
        }

        // 도구 메뉴를 열었을 때의 상태를 파일로 쓰기(시험용, 열린 PDF 창의 도구를 실제로 바꾼다): EdgePdfHotkeys.exe --probe-menu <txt 경로>
        var pm = Array.IndexOf(args, "--probe-menu");
        if (pm >= 0 && pm + 1 < args.Length)
        {
            using var controller = new EdgePdfController();
            using var uia = new FlaUI.UIA3.UIA3Automation();
            var hwnd = uia.GetDesktop().FindAllChildren()
                .Where(w => w.ClassName == "Chrome_WidgetWin_1")
                .Select(w => w.Properties.NativeWindowHandle.ValueOrDefault)
                .FirstOrDefault(h => EdgePdfController.IsEdgeWindow(h) && controller.IsPdfViewer(h));
            var menus = new[] { "highlight-button-split", "ink-button-split" };
            var log = new List<string>();
            void State(string step)
            {
                var fg = NativeMethods.GetForegroundWindow();
                log.Add($"{step} | open={controller.FindOpenMenu(hwnd, menus) ?? "none"} | fgIsPdfWindow={fg == hwnd} fgIsEdge={EdgePdfController.IsEdgeWindow(fg)} fgOwnerIsPdfWindow={NativeMethods.GetAncestor(fg, NativeMethods.GA_ROOTOWNER) == hwnd} | pdf={controller.IsPdfViewer(hwnd)} | focus={controller.DescribeFocus()}");
            }
            if (hwnd == IntPtr.Zero) log.Add("no pdf window");
            else
            {
                State("start");
                log.Add($"select highlight={controller.SelectTool(hwnd, "highlight", out _)}");
                log.Add($"open highlight menu={controller.OpenMenu(hwnd, "highlight-button-split", out _, out var e1)} {e1}");
                Thread.Sleep(600);
                State("highlight menu open");
                log.Add($"select ink={controller.SelectTool(hwnd, "ink", out var e2)} {e2}");
                Thread.Sleep(400);
                State("after ink");
                log.Add($"open ink menu={controller.OpenMenu(hwnd, "ink-button-split", out _, out var e3)} {e3}");
                Thread.Sleep(600);
                State("ink menu open");
                log.Add($"select erase={controller.SelectTool(hwnd, "erase", out var e4)} {e4}");
                Thread.Sleep(400);
                State("after erase");
            }
            File.WriteAllLines(args[pm + 1], log);
            return;
        }

        // 화면 확인용: 작업 영역 높이를 이 값으로 보고 창을 맞춘다(--about / --settings 와 함께): --fit <픽셀>
        var fit = Array.IndexOf(args, "--fit");
        if (fit >= 0 && fit + 1 < args.Length && int.TryParse(args[fit + 1], out var fitHeight)) FormFit.TestHeight = fitHeight;

        // 정보 창만 띄워 보기(화면 확인용): EdgePdfHotkeys.exe --about
        if (args.Contains("--about"))
        {
            ApplicationConfiguration.Initialize();
            if (args.Contains("--dark")) Palette.ForceDark = true;
            if (args.Contains("--light")) Palette.ForceDark = false;
            using var s = typeof(Program).Assembly.GetManifestResourceStream("EdgePdfHotkeys.app.ico");
            var form = new AboutForm(s == null ? SystemIcons.Application : new Icon(s), Settings.CreateDefault().Hotkeys);
            // --about <png 경로>: 창 모습을 이미지로 저장하고 끝낸다
            var i = Array.IndexOf(args, "--about");
            if (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
            {
                var path = args[i + 1];
                form.Shown += (_, _) =>
                {
                    using var bmp = new Bitmap(form.Width, form.Height);
                    form.DrawToBitmap(bmp, new Rectangle(Point.Empty, form.Size));
                    bmp.Save(path);
                    form.Close();
                };
            }
            Application.Run(form);
            return;
        }

        // 설정 창만 띄워 보기(화면 확인용): EdgePdfHotkeys.exe --settings [png 경로]. 저장하지 않고 닫으면 아무것도 바꾸지 않는다
        if (args.Contains("--settings"))
        {
            ApplicationConfiguration.Initialize();
            if (args.Contains("--dark")) Palette.ForceDark = true;
            if (args.Contains("--light")) Palette.ForceDark = false;
            using var s = typeof(Program).Assembly.GetManifestResourceStream("EdgePdfHotkeys.app.ico");
            var form = new SettingsForm(s == null ? SystemIcons.Application : new Icon(s), Settings.CreateDefault(), args.Contains("--first-run"));
            var i = Array.IndexOf(args, "--settings");
            if (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
            {
                var path = args[i + 1];
                form.Shown += (_, _) =>
                {
                    using var bmp = new Bitmap(form.Width, form.Height);
                    form.DrawToBitmap(bmp, new Rectangle(Point.Empty, form.Size));
                    bmp.Save(path);
                    form.Close();
                };
            }
            Application.Run(form);
            return;
        }

        // 실행 방식과 경로를 파일로 쓰기(시험용): EdgePdfHotkeys.exe --mode <txt 경로>
        var mo = Array.IndexOf(args, "--mode");
        if (mo >= 0 && mo + 1 < args.Length)
        {
            File.WriteAllLines(args[mo + 1], new[]
            {
                $"mode={AppInfo.ModeName}",
                $"portable={AppInfo.IsPortable}",
                $"installed={AppInfo.IsInstalled}",
                $"version={UpdateChecker.Current.ToString(3)}",
                $"flavor={UpdateChecker.Flavor}",
                $"exe={AppInfo.ExePath}",
                $"settings={Settings.FilePath}",
                $"startupEnabled={Startup.IsEnabled}",
                $"startupRegistered={Startup.RegisteredPath}",
            });
            return;
        }

        var justUpdated = args.Contains(Updater.UpdatedArg);
        var restarted = args.Contains(Updater.RestartedArg);
        var atStartup = args.Contains(Startup.StartupArg);
        using var mutex = new Mutex(true, @"Local\EdgePdfHotkeys.SingleInstance", out var isFirst);
        if (!isFirst)
        {
            // 업데이트·다시 시작 직후라면 이전 프로세스가 끝나기를 잠깐 기다린다
            var acquired = false;
            if (justUpdated || restarted)
            {
                try { acquired = mutex.WaitOne(TimeSpan.FromSeconds(15)); }
                catch (AbandonedMutexException) { acquired = true; }
            }
            if (!acquired)
            {
                // Windows 시작 때 겹쳐 실행된 경우에는 창을 띄우지 않고 조용히 끝낸다
                if (atStartup) return;
                MessageBox.Show(L.T("app.alreadyRunning"),
                    "Edge PDF Hotkeys", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        Updater.CleanupOld();
        if (justUpdated) AppInfo.RefreshInstalledVersion();
        Startup.RepairIfMoved();
        ApplicationConfiguration.Initialize();
        Application.Run(new TrayApp(justUpdated, quiet: atStartup));

        mutex.ReleaseMutex();
        if (RestartAfterExit) Updater.StartNewVersion(RestartArg);
    }
}
