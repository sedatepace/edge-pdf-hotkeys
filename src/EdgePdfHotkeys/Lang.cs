using System.Globalization;

namespace EdgePdfHotkeys;

/// <summary>
/// 화면 문구를 언어별로 고른다. 설정의 Language 가 "auto"(기본)면 Windows 표시 언어를 따르고,
/// 지원하지 않는 언어면 영어를 쓴다. 문구는 아래 표 한 곳에 모아 둔다(순서: en, ko, ja, zh-CN, es).
/// 새 문구를 넣을 때는 다섯 언어를 모두 채운다.
/// </summary>
internal static class L
{
    public const string Auto = "auto";

    /// <summary>지원하는 언어. 표의 번역 순서와 같아야 한다.</summary>
    public static readonly (string Code, string NativeName)[] Languages =
    {
        ("en", "English"),
        ("ko", "한국어"),
        ("ja", "日本語"),
        ("zh-CN", "简体中文"),
        ("es", "Español"),
    };

    private static int _index;

    /// <summary>지금 쓰는 언어 코드.</summary>
    public static string Code => Languages[_index].Code;

    /// <param name="setting">설정 값("auto", "ko" …). 모르는 값이면 Windows 표시 언어를 따른다.</param>
    public static void Init(string? setting)
    {
        var i = IndexOf(setting);
        _index = i >= 0 ? i : Math.Max(0, IndexOf(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName));
    }

    /// <summary>설정 값을 저장할 때 쓰는 꼴로 고친다. 모르는 값은 "auto".</summary>
    public static string Normalize(string? setting)
    {
        var i = IndexOf(setting);
        return i >= 0 ? Languages[i].Code : Auto;
    }

    private static int IndexOf(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return -1;
        code = code.Trim();
        for (var i = 0; i < Languages.Length; i++)
        {
            var c = Languages[i].Code;
            // "zh" 와 "zh-Hans" 는 "zh-CN" 으로 본다
            if (c.Equals(code, StringComparison.OrdinalIgnoreCase)
                || c.Split('-')[0].Equals(code.Split('-')[0], StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return -1;
    }

    public static string T(string key) => Table.TryGetValue(key, out var texts) ? texts[_index] : key;

    public static string T(string key, params object?[] args) => string.Format(T(key), args);

    /// <summary>
    /// 단축키 이름. 설정 파일의 Name 이 비었거나 기본 이름(어느 언어든)이면 지금 언어의 이름을 쓰고,
    /// 사용자가 직접 지은 이름이면 그대로 쓴다.
    /// </summary>
    public static string ToolName(HotkeyBinding binding)
    {
        var key = "tool." + binding.AutomationId;
        if (Table.TryGetValue(key, out var names)
            && (string.IsNullOrWhiteSpace(binding.Name) || names.Contains(binding.Name.Trim(), StringComparer.OrdinalIgnoreCase)))
            return names[_index];
        return string.IsNullOrWhiteSpace(binding.Name) ? binding.AutomationId : binding.Name;
    }

    private static readonly Dictionary<string, string[]> Table = new()
    {
        // ---- 도구 이름(키는 "tool." + AutomationId) ----
        ["tool.highlight"] = new[] { "Highlighter", "형광펜", "蛍光ペン", "荧光笔", "Resaltador" },
        ["tool.ink"] = new[] { "Pen", "펜", "ペン", "笔", "Lápiz" },
        ["tool.erase"] = new[] { "Eraser", "지우개", "消しゴム", "橡皮擦", "Borrador" },

        // ---- 여러 곳에서 쓰는 말 ----
        ["hotkeys"] = new[] { "Hotkeys", "단축키", "ホットキー", "快捷键", "Atajos" },
        ["startup"] = new[] { "Run when Windows starts", "Windows 시작 시 실행", "Windows の起動時に実行", "随 Windows 启动", "Ejecutar al iniciar Windows" },
        ["checkUpdates"] = new[] { "Check for updates", "업데이트 확인", "更新を確認", "检查更新", "Buscar actualizaciones" },
        ["openSettingsFile"] = new[] { "Open settings file", "설정 파일 열기", "設定ファイルを開く", "打开设置文件", "Abrir el archivo de configuración" },
        ["about"] = new[] { "About", "정보", "バージョン情報", "关于", "Acerca de" },
        ["save"] = new[] { "Save", "저장", "保存", "保存", "Guardar" },
        ["cancel"] = new[] { "Cancel", "취소", "キャンセル", "取消", "Cancelar" },
        ["close"] = new[] { "Close", "닫기", "閉じる", "关闭", "Cerrar" },
        ["app.iconAlt"] = new[] { "Edge PDF Hotkeys icon", "Edge PDF Hotkeys 아이콘", "Edge PDF Hotkeys のアイコン", "Edge PDF Hotkeys 图标", "Icono de Edge PDF Hotkeys" },
        ["app.alreadyRunning"] = new[]
        {
            "Edge PDF Hotkeys is already running. Check the system tray on the taskbar.",
            "Edge PDF Hotkeys가 이미 실행 중입니다. 작업 표시줄 트레이를 확인하세요.",
            "Edge PDF Hotkeys はすでに実行中です。タスク バーのトレイを確認してください。",
            "Edge PDF Hotkeys 已在运行。请查看任务栏的系统托盘。",
            "Edge PDF Hotkeys ya se está ejecutando. Mira en la bandeja del sistema de la barra de tareas.",
        },

        // ---- 놓인 방식 ----
        ["mode.portable"] = new[] { "Portable", "포터블", "ポータブル", "便携版", "Portátil" },
        ["mode.installed"] = new[] { "Installed", "설치", "インストール版", "安装版", "Instalada" },
        ["mode.standalone"] = new[] { "Standalone", "단독 실행", "単体実行", "单文件运行", "Independiente" },

        // ---- 트레이 메뉴와 알림 ----
        ["tray.enabled"] = new[] { "Enabled", "사용 중", "有効", "已启用", "Activado" },
        ["tray.settings"] = new[] { "Settings…", "설정…", "設定…", "设置…", "Configuración…" },
        ["tray.reload"] = new[] { "Reload settings", "설정 다시 읽기", "設定を再読み込み", "重新加载设置", "Volver a cargar la configuración" },
        ["tray.reloaded"] = new[] { "Settings reloaded.", "설정을 다시 읽었습니다.", "設定を再読み込みしました。", "已重新加载设置。", "Configuración cargada de nuevo." },
        ["tray.startupFail"] = new[]
        {
            "Couldn't change the startup setting: {0}",
            "시작 프로그램 설정을 바꾸지 못했습니다: {0}",
            "スタートアップの設定を変更できませんでした: {0}",
            "无法更改启动设置：{0}",
            "No se pudo cambiar la configuración de inicio: {0}",
        },
        ["tray.install"] = new[] { "Install new version", "새 버전 설치", "新しいバージョンをインストール", "安装新版本", "Instalar la nueva versión" },
        ["tray.installTag"] = new[] { "Install new version {0}", "새 버전 {0} 설치", "新しいバージョン {0} をインストール", "安装新版本 {0}", "Instalar la nueva versión {0}" },
        ["tray.restart"] = new[] { "Restart", "다시 시작", "再起動", "重新启动", "Reiniciar" },
        ["tray.exit"] = new[] { "Exit", "종료", "終了", "退出", "Salir" },
        ["tray.off"] = new[] { "Edge PDF Hotkeys (off)", "Edge PDF Hotkeys (꺼짐)", "Edge PDF Hotkeys (オフ)", "Edge PDF Hotkeys（已关闭）", "Edge PDF Hotkeys (desactivado)" },
        ["tray.updated"] = new[] { "Updated to v{0}.", "v{0} 으로 업데이트했습니다.", "v{0} に更新しました。", "已更新到 v{0}。", "Actualizado a la v{0}." },
        ["tray.updatedTitle"] = new[] { "Edge PDF Hotkeys updated", "Edge PDF Hotkeys 업데이트 완료", "Edge PDF Hotkeys を更新しました", "Edge PDF Hotkeys 已更新", "Edge PDF Hotkeys actualizado" },
        ["tray.runningTitle"] = new[] { "Edge PDF Hotkeys is running", "Edge PDF Hotkeys 실행 중", "Edge PDF Hotkeys を実行中", "Edge PDF Hotkeys 正在运行", "Edge PDF Hotkeys en ejecución" },
        ["tray.latest"] = new[] { "You have the latest version ({0}).", "최신 버전입니다 ({0}).", "最新バージョンです ({0})。", "已是最新版本 ({0})。", "Ya tienes la última versión ({0})." },
        ["tray.checkFail"] = new[]
        {
            "Couldn't check for updates: {0}",
            "업데이트를 확인하지 못했습니다: {0}",
            "更新を確認できませんでした: {0}",
            "无法检查更新：{0}",
            "No se pudieron buscar actualizaciones: {0}",
        },
        ["tray.badSettings"] = new[]
        {
            "The settings file is not valid, so the window can't open. Please fix the file: {0}",
            "설정 파일 형식이 잘못돼 창을 열 수 없습니다. 파일을 고쳐 주세요: {0}",
            "設定ファイルの形式が正しくないため、ウィンドウを開けません。ファイルを修正してください: {0}",
            "设置文件格式有误，无法打开窗口。请修正文件：{0}",
            "El archivo de configuración no es válido y la ventana no se puede abrir. Corrige el archivo: {0}",
        },
        ["tray.loadFail"] = new[]
        {
            "Couldn't read the settings file, so the defaults are used: {0}",
            "설정 파일을 읽지 못해 기본값을 씁니다: {0}",
            "設定ファイルを読み込めなかったため、既定値を使います: {0}",
            "无法读取设置文件，将使用默认值：{0}",
            "No se pudo leer el archivo de configuración; se usan los valores predeterminados: {0}",
        },
        ["tray.badKeys"] = new[]
        {
            "Skipped invalid hotkeys: {0}",
            "잘못된 단축키를 건너뜀: {0}",
            "無効なホットキーをスキップしました: {0}",
            "已跳过无效的快捷键：{0}",
            "Atajos no válidos omitidos: {0}",
        },
        ["tray.inUse"] = new[]
        {
            "Hotkeys in use by another program: {0}",
            "다른 프로그램이 쓰고 있는 단축키: {0}",
            "ほかのプログラムが使用中のホットキー: {0}",
            "被其他程序占用的快捷键：{0}",
            "Atajos en uso por otro programa: {0}",
        },
        ["tray.menuFail"] = new[]
        {
            "Couldn't open the {0} menu: {1}",
            "{0} 메뉴를 열지 못했습니다: {1}",
            "{0} のメニューを開けませんでした: {1}",
            "无法打开{0}菜单：{1}",
            "No se pudo abrir el menú de {0}: {1}",
        },
        ["tray.toolFail"] = new[]
        {
            "Couldn't turn on {0}: {1}",
            "{0} 도구를 켜지 못했습니다: {1}",
            "{0} をオンにできませんでした: {1}",
            "无法启用{0}：{1}",
            "No se pudo activar {0}: {1}",
        },

        // ---- 업데이트 ----
        ["update.title"] = new[] { "Edge PDF Hotkeys Update", "Edge PDF Hotkeys 업데이트", "Edge PDF Hotkeys の更新", "Edge PDF Hotkeys 更新", "Actualización de Edge PDF Hotkeys" },
        ["update.available"] = new[]
        {
            "Version {0} is available. (You have {1})",
            "새 버전 {0} 이 나왔습니다. (지금 {1})",
            "新しいバージョン {0} が公開されました。(現在 {1})",
            "新版本 {0} 已发布。（当前 {1}）",
            "Ya está disponible la versión {0}. (Tienes la {1})",
        },
        ["update.noWrite"] = new[]
        {
            "It can't be installed automatically because the app's folder is not writable.",
            "프로그램이 있는 폴더에 쓸 권한이 없어 자동으로 설치할 수 없습니다.",
            "アプリのフォルダーに書き込めないため、自動でインストールできません。",
            "应用所在的文件夹不可写入，无法自动安装。",
            "No se puede instalar automáticamente porque no se puede escribir en la carpeta de la aplicación.",
        },
        ["update.openPage"] = new[]
        {
            "Click OK to open the download page.",
            "[확인]을 누르면 다운로드 페이지를 엽니다.",
            "[OK] を押すとダウンロード ページを開きます。",
            "点击“确定”打开下载页面。",
            "Pulsa Aceptar para abrir la página de descarga.",
        },
        ["update.askOk"] = new[]
        {
            "Click OK to download and install it, then restart the app. Your settings are kept.",
            "[확인]을 누르면 내려받아 설치하고 프로그램을 다시 시작합니다. 설정은 그대로 남습니다.",
            "[OK] を押すと、ダウンロードしてインストールし、アプリを再起動します。設定はそのまま残ります。",
            "点击“确定”将下载并安装，然后重新启动应用。你的设置会保留。",
            "Pulsa Aceptar para descargarla, instalarla y reiniciar la aplicación. Tu configuración se conserva.",
        },
        ["update.askCancel"] = new[]
        {
            "Click Cancel to do it later from \"Install new version\" in the tray menu.",
            "[취소]를 누르면 나중에 트레이 메뉴의 \"새 버전 설치\"에서 할 수 있습니다.",
            "[キャンセル] を押した場合は、あとでトレイ メニューの「新しいバージョンをインストール」から実行できます。",
            "点击“取消”的话，之后可以从托盘菜单的“安装新版本”进行安装。",
            "Si pulsas Cancelar, puedes hacerlo más tarde desde «Instalar la nueva versión» en el menú de la bandeja.",
        },
        ["update.later"] = new[]
        {
            "You can install version {0} any time from \"Install new version\" in the tray menu. You can also click here.",
            "새 버전 {0} 은 트레이 메뉴의 \"새 버전 설치\"에서 언제든 설치할 수 있습니다. 여기를 눌러도 됩니다.",
            "新しいバージョン {0} は、トレイ メニューの「新しいバージョンをインストール」からいつでもインストールできます。ここをクリックしても構いません。",
            "新版本 {0} 可以随时从托盘菜单的“安装新版本”安装。也可以点击这里。",
            "Puedes instalar la versión {0} cuando quieras desde «Instalar la nueva versión» en el menú de la bandeja. También puedes hacer clic aquí.",
        },
        ["update.downloading"] = new[] { "Downloading {0}…", "{0} 내려받는 중…", "{0} をダウンロード中…", "正在下载 {0}…", "Descargando {0}…" },
        ["update.failed"] = new[]
        {
            "The update couldn't be installed.\n\n{0}\n\nGet it from the download page instead?",
            "업데이트를 설치하지 못했습니다.\n\n{0}\n\n다운로드 페이지에서 직접 받을까요?",
            "更新をインストールできませんでした。\n\n{0}\n\nダウンロード ページから直接入手しますか?",
            "无法安装更新。\n\n{0}\n\n要改为从下载页面获取吗？",
            "No se pudo instalar la actualización.\n\n{0}\n\n¿Quieres descargarla desde la página de descargas?",
        },
        ["update.noFlavor"] = new[]
        {
            "The release has no {0} file.",
            "Release 에 {0} 판 파일이 없습니다.",
            "リリースに {0} 版のファイルがありません。",
            "发行版中没有 {0} 版文件。",
            "La versión publicada no tiene el archivo {0}.",
        },
        ["update.noSums"] = new[]
        {
            "The release has no SHA256SUMS.txt, so the file can't be verified.",
            "Release 에 SHA256SUMS.txt 가 없어 파일을 검증할 수 없습니다.",
            "リリースに SHA256SUMS.txt がないため、ファイルを検証できません。",
            "发行版中没有 SHA256SUMS.txt，无法校验文件。",
            "La versión publicada no tiene SHA256SUMS.txt, así que el archivo no se puede verificar.",
        },
        ["update.noEntry"] = new[]
        {
            "SHA256SUMS.txt has no entry for {0}.",
            "SHA256SUMS.txt 에 {0} 항목이 없습니다.",
            "SHA256SUMS.txt に {0} の項目がありません。",
            "SHA256SUMS.txt 中没有 {0} 的条目。",
            "SHA256SUMS.txt no tiene una entrada para {0}.",
        },
        ["update.hash"] = new[]
        {
            "The downloaded file's hash doesn't match the release, so it was not installed.",
            "내려받은 파일의 해시가 Release 와 달라 설치하지 않았습니다.",
            "ダウンロードしたファイルのハッシュがリリースと一致しないため、インストールしませんでした。",
            "下载文件的哈希与发行版不一致，因此没有安装。",
            "El hash del archivo descargado no coincide con el de la versión publicada, así que no se instaló.",
        },
        ["update.noExe"] = new[]
        {
            "{0} is missing from the zip.",
            "zip 안에 {0} 이 없습니다.",
            "zip の中に {0} がありません。",
            "zip 中没有 {0}。",
            "Falta {0} dentro del zip.",
        },

        // ---- Edge 도구 버튼 ----
        ["edge.noToggle"] = new[]
        {
            "The '{0}' button does not support Toggle/Invoke.",
            "'{0}' 버튼이 Toggle/Invoke 를 지원하지 않습니다.",
            "'{0}' ボタンは Toggle/Invoke に対応していません。",
            "“{0}”按钮不支持 Toggle/Invoke。",
            "El botón '{0}' no admite Toggle/Invoke.",
        },
        ["edge.noExpand"] = new[]
        {
            "The '{0}' button does not support ExpandCollapse.",
            "'{0}' 버튼이 ExpandCollapse 를 지원하지 않습니다.",
            "'{0}' ボタンは ExpandCollapse に対応していません。",
            "“{0}”按钮不支持 ExpandCollapse。",
            "El botón '{0}' no admite ExpandCollapse.",
        },

        // ---- 설정 창 ----
        ["settings.title"] = new[] { "Edge PDF Hotkeys Settings", "Edge PDF Hotkeys 설정", "Edge PDF Hotkeys の設定", "Edge PDF Hotkeys 设置", "Configuración de Edge PDF Hotkeys" },
        ["settings.ready"] = new[] { "You're all set", "준비됐습니다", "準備ができました", "已准备就绪", "Todo listo" },
        ["settings.firstRun"] = new[]
        {
            "Open a PDF in Edge and try the keys below. Double-click the tray icon to open this window again.",
            "Edge 에서 PDF 를 열고 아래 키를 눌러 보세요. 이 창은 트레이 아이콘을 두 번 누르면 다시 열립니다.",
            "Edge で PDF を開いて、下のキーを押してみてください。このウィンドウは、トレイ アイコンをダブルクリックするともう一度開きます。",
            "在 Edge 中打开 PDF，试试下面的按键。双击托盘图标可以再次打开此窗口。",
            "Abre un PDF en Edge y prueba las teclas de abajo. Haz doble clic en el icono de la bandeja para volver a abrir esta ventana.",
        },
        ["settings.tagline"] = new[]
        {
            "Switch tools with a single key while reading a PDF in Edge.",
            "Edge 에서 PDF 를 볼 때 키 하나로 도구를 바꿉니다.",
            "Edge で PDF を読みながら、キー 1 つでツールを切り替えます。",
            "在 Edge 中看 PDF 时，按一个键就能切换工具。",
            "Cambia de herramienta con una sola tecla al leer un PDF en Edge.",
        },
        ["settings.reset"] = new[] { "Reset to defaults", "기본값으로 되돌리기", "既定値に戻す", "恢复默认值", "Restablecer valores predeterminados" },
        ["settings.keyAcc"] = new[] { "{0} hotkey", "{0} 단축키", "{0} のホットキー", "{0} 快捷键", "Atajo de {0}" },
        ["settings.keyHint"] = new[]
        {
            "Click a box, then press the key you want. Examples: 1, F2, Alt+1, Ctrl+Shift+H",
            "칸을 누른 뒤 쓸 키를 누르세요. 예: 1, F2, Alt+1, Ctrl+Shift+H",
            "欄をクリックしてから、使いたいキーを押してください。例: 1, F2, Alt+1, Ctrl+Shift+H",
            "点击输入框，然后按下想用的键。例如：1, F2, Alt+1, Ctrl+Shift+H",
            "Haz clic en una casilla y pulsa la tecla que quieras. Ejemplos: 1, F2, Alt+1, Ctrl+Shift+H",
        },
        ["settings.general"] = new[] { "General", "일반", "全般", "常规", "General" },
        ["settings.startupDesc"] = new[]
        {
            "Starts automatically when you sign in.",
            "컴퓨터를 켜고 로그인하면 자동으로 켜집니다.",
            "サインインすると自動的に起動します。",
            "登录后自动启动。",
            "Se inicia automáticamente al iniciar sesión.",
        },
        ["settings.updates"] = new[] { "New version alerts", "새 버전 알림", "新バージョンの通知", "新版本提醒", "Avisos de nueva versión" },
        ["settings.updatesDesc"] = new[]
        {
            "Checks once a day and tells you when a new version is out.",
            "하루에 한 번 확인해 새 버전이 나오면 알려 줍니다.",
            "1 日 1 回確認し、新しいバージョンが出たらお知らせします。",
            "每天检查一次，有新版本时提醒你。",
            "Comprueba una vez al día y te avisa cuando hay una versión nueva.",
        },
        ["settings.language"] = new[] { "Language", "언어", "言語", "语言", "Idioma" },
        ["settings.languageDesc"] = new[]
        {
            "The app restarts when you save a change.",
            "바꾸고 저장하면 프로그램을 다시 시작합니다.",
            "変更して保存すると、アプリが再起動します。",
            "更改并保存后，应用会重新启动。",
            "La aplicación se reinicia al guardar el cambio.",
        },
        ["settings.languageAuto"] = new[] { "Same as Windows", "Windows 와 같게", "Windows に合わせる", "跟随 Windows", "Igual que Windows" },
        ["settings.where"] = new[]
        {
            "{0} · Version {1} · Settings folder {2}",
            "{0} · 버전 {1} · 설정 폴더 {2}",
            "{0} · バージョン {1} · 設定フォルダー {2}",
            "{0} · 版本 {1} · 设置文件夹 {2}",
            "{0} · Versión {1} · Carpeta de configuración {2}",
        },
        ["settings.saveRestart"] = new[] { "Save and restart", "저장하고 다시 시작", "保存して再起動", "保存并重新启动", "Guardar y reiniciar" },
        ["settings.badKey"] = new[]
        {
            "{0}: this key can't be used. Click the box and press a different key.",
            "{0} 에 쓸 수 없는 키입니다. 칸을 누르고 다른 키를 눌러 주세요.",
            "{0}: このキーは使えません。欄をクリックして別のキーを押してください。",
            "{0}：这个键不能用。请点击输入框，按其他键。",
            "{0}: esta tecla no se puede usar. Haz clic en la casilla y pulsa otra tecla.",
        },
        ["settings.dupKey"] = new[]
        {
            "{0} is used for both {1} and {2}. Change one of them to a different key.",
            "{0} 키가 {1}, {2} 두 곳에 들어 있습니다. 한쪽을 다른 키로 바꿔 주세요.",
            "{0} が {1} と {2} の両方に使われています。どちらかを別のキーに変えてください。",
            "{0} 同时用在了 {1} 和 {2} 上。请把其中一个改成其他键。",
            "{0} se usa tanto en {1} como en {2}. Cambia uno de los dos por otra tecla.",
        },
        ["settings.saveFail"] = new[]
        {
            "Couldn't save the settings file. Check that the folder is writable. ({0})",
            "설정 파일을 저장하지 못했습니다. 폴더에 쓸 수 있는지 확인해 주세요. ({0})",
            "設定ファイルを保存できませんでした。フォルダーに書き込めるか確認してください。({0})",
            "无法保存设置文件。请确认该文件夹可以写入。({0})",
            "No se pudo guardar el archivo de configuración. Comprueba que se puede escribir en la carpeta. ({0})",
        },
        ["settings.startupFail"] = new[]
        {
            "Hotkeys were saved, but Run when Windows starts couldn't be changed. ({0})",
            "단축키는 저장했지만 Windows 시작 시 실행은 바꾸지 못했습니다. ({0})",
            "ホットキーは保存しましたが、Windows の起動時に実行は変更できませんでした。({0})",
            "快捷键已保存，但无法更改随 Windows 启动。({0})",
            "Los atajos se guardaron, pero no se pudo cambiar Ejecutar al iniciar Windows. ({0})",
        },

        // ---- 정보 창 ----
        ["about.title"] = new[] { "About Edge PDF Hotkeys", "Edge PDF Hotkeys 정보", "Edge PDF Hotkeys のバージョン情報", "关于 Edge PDF Hotkeys", "Acerca de Edge PDF Hotkeys" },
        ["about.version"] = new[] { "Version {0} · {1}", "버전 {0} · {1}", "バージョン {0} · {1}", "版本 {0} · {1}", "Versión {0} · {1}" },
        ["about.tagline"] = new[]
        {
            "Switch PDF tools with a single key.",
            "PDF 를 볼 때 키 하나로 도구를 바꿉니다.",
            "PDF を読みながら、キー 1 つでツールを切り替えます。",
            "看 PDF 时，按一个键就能切换工具。",
            "Cambia de herramienta en un PDF con una sola tecla.",
        },
        ["about.keyAcc"] = new[] { "{0} hotkey {1}", "{0} 단축키 {1}", "{0} のホットキー {1}", "{0} 快捷键 {1}", "Atajo de {0}: {1}" },
        ["about.hint1"] = new[]
        {
            "Press the same key again to open and close the color menu.",
            "같은 키를 한 번 더 누르면 색·속성 메뉴가 열리고 닫힙니다.",
            "同じキーをもう一度押すと、色のメニューが開閉します。",
            "再按一次同一个键，可以打开或关闭颜色菜单。",
            "Pulsa la misma tecla otra vez para abrir y cerrar el menú de colores.",
        },
        ["about.hint2"] = new[]
        {
            "In text fields, numbers are typed as usual.",
            "글자 입력 칸에서는 숫자가 그대로 입력됩니다.",
            "文字入力欄では、数字はそのまま入力されます。",
            "在文本输入框中，数字会照常输入。",
            "En los campos de texto, los números se escriben como siempre.",
        },
        ["about.program"] = new[] { "App", "프로그램", "アプリ", "应用", "Aplicación" },
        ["about.author"] = new[] { "Author", "만든이", "作者", "作者", "Autor" },
        ["about.license"] = new[] { "License", "라이선스", "ライセンス", "许可证", "Licencia" },
        ["about.oss"] = new[] { "Open source", "오픈소스", "オープンソース", "开源", "Código abierto" },
        ["about.ossLink"] = new[] { "View notices (FlaUI and others)", "FlaUI 등 고지 보기", "FlaUI などの通知を表示", "查看 FlaUI 等的声明", "Ver avisos (FlaUI y otros)" },
        ["about.source"] = new[] { "Source code", "소스 코드", "ソースコード", "源代码", "Código fuente" },
        ["about.notes"] = new[] { "Release notes", "릴리스 노트", "リリースノート", "发行说明", "Notas de la versión" },
        ["about.report"] = new[] { "Report a problem", "문제 알리기", "問題を報告", "报告问题", "Informar de un problema" },
        ["about.legal1"] = new[]
        {
            "{0} · A personal project, not affiliated with Microsoft.",
            "{0} · Microsoft 와 관계없는 개인 프로젝트입니다.",
            "{0} · Microsoft とは関係のない個人プロジェクトです。",
            "{0} · 与 Microsoft 无关的个人项目。",
            "{0} · Proyecto personal sin relación con Microsoft.",
        },
        ["about.legal2"] = new[]
        {
            "Microsoft Edge is a trademark of Microsoft Corporation.",
            "Microsoft Edge 는 Microsoft Corporation 의 상표입니다.",
            "Microsoft Edge は Microsoft Corporation の商標です。",
            "Microsoft Edge 是 Microsoft Corporation 的商标。",
            "Microsoft Edge es una marca comercial de Microsoft Corporation.",
        },
    };
}
