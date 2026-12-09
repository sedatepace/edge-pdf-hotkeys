using Microsoft.Win32;

namespace EdgePdfHotkeys;

/// <summary>Windows 시작(로그인) 시 자동 실행. 현재 사용자 Run 레지스트리를 쓰므로 관리자 권한이 필요 없다.</summary>
public static class Startup
{
    /// <summary>자동 실행으로 켜졌을 때 붙는 인자. 시작할 때마다 알림이 뜨지 않게 한다.</summary>
    public const string StartupArg = "--startup";

    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "EdgePdfHotkeys";

    private static string ExePath => AppInfo.ExePath;

    /// <summary>등록된 EXE 경로. 등록이 없으면 null.</summary>
    public static string? RegisteredPath
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) is string v ? ParsePath(v) : null;
        }
    }

    public static bool IsEnabled =>
        RegisteredPath is { } p && p.Equals(ExePath, StringComparison.OrdinalIgnoreCase);

    public static void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled) key.SetValue(ValueName, $"\"{ExePath}\" {StartupArg}");
        else key.DeleteValue(ValueName, throwOnMissingValue: false);
    }

    /// <summary>
    /// 등록은 돼 있는데 그 경로에 파일이 없으면(EXE 를 다른 폴더로 옮긴 경우) 지금 위치로 고친다.
    /// 다른 폴더의 복사본이 등록돼 있고 그 파일이 남아 있으면 건드리지 않는다.
    /// </summary>
    public static bool RepairIfMoved()
    {
        try
        {
            var registered = RegisteredPath;
            if (registered == null || registered.Equals(ExePath, StringComparison.OrdinalIgnoreCase)) return false;
            if (File.Exists(registered)) return false;
            SetEnabled(true);
            return true;
        }
        catch
        {
            return false;
        }
    }

    // "C:\폴더\EdgePdfHotkeys.exe" --startup → C:\폴더\EdgePdfHotkeys.exe
    private static string ParsePath(string command)
    {
        var s = command.Trim();
        if (s.StartsWith('"'))
        {
            var end = s.IndexOf('"', 1);
            return end > 0 ? s[1..end] : s.Trim('"');
        }
        var arg = s.IndexOf(" --", StringComparison.Ordinal);
        return arg > 0 ? s[..arg] : s;
    }
}
