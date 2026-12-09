using Microsoft.Win32;

namespace EdgePdfHotkeys;

/// <summary>
/// 지금 프로그램이 어떤 방식으로 놓여 있는지 알려 준다.
/// - 포터블: EXE 옆에 portable.txt(또는 settings.json)가 있다. 설정을 EXE 폴더에 저장한다.
/// - 설치: 설치 프로그램(Setup)으로 깔았다. 설정은 %APPDATA%\EdgePdfHotkeys 에 저장한다.
/// - 그 밖: EXE 만 따로 실행했다. 설정은 %APPDATA%\EdgePdfHotkeys 에 저장한다.
/// </summary>
public static class AppInfo
{
    /// <summary>설치 프로그램(packaging/EdgePdfHotkeys.iss)의 AppId. 바꾸면 기존 설치를 못 찾는다.</summary>
    public const string InstallerAppId = "{7B0E2C6A-5D43-4E8B-9F1A-3C2D6E8A4B15}";
    private const string UninstallKey =
        @"Software\Microsoft\Windows\CurrentVersion\Uninstall\" + InstallerAppId + "_is1";

    public const string PortableMarker = "portable.txt";
    private const string SettingsFileName = "settings.json";

    public static string ExePath { get; } = Environment.ProcessPath ?? Application.ExecutablePath;
    public static string ExeDir { get; } = Path.GetDirectoryName(ExePath) ?? AppContext.BaseDirectory;

    public static bool IsPortable { get; } =
        File.Exists(Path.Combine(ExeDir, PortableMarker)) || File.Exists(Path.Combine(ExeDir, SettingsFileName));

    public static bool IsInstalled { get; } = !IsPortable && DetectInstalled();

    public static string ModeName => L.T(IsPortable ? "mode.portable" : IsInstalled ? "mode.installed" : "mode.standalone");

    public static string SettingsPath { get; } = IsPortable
        ? Path.Combine(ExeDir, SettingsFileName)
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EdgePdfHotkeys", SettingsFileName);

    private static bool DetectInstalled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(UninstallKey);
            return key?.GetValue("InstallLocation") is string dir && SameDir(dir, ExeDir);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 자동 업데이트는 EXE 만 바꾸므로 "설치된 앱" 목록의 버전이 옛 번호로 남는다. 지금 버전으로 고친다.
    /// </summary>
    public static void RefreshInstalledVersion()
    {
        if (!IsInstalled) return;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(UninstallKey, writable: true);
            key?.SetValue("DisplayVersion", UpdateChecker.Current.ToString(3));
        }
        catch
        {
            // 목록의 버전 표시만 다를 뿐이라 실패해도 넘어간다
        }
    }

    private static bool SameDir(string a, string b) =>
        string.Equals(a.TrimEnd('\\', '/'), b.TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
}
