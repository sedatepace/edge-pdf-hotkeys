using System.Text.Encodings.Web;
using System.Text.Json;

namespace EdgePdfHotkeys;

/// <summary>단축키 한 개: 누를 키와 실행할 Edge PDF 도구 버튼의 AutomationId.</summary>
public sealed class HotkeyBinding
{
    public string Name { get; set; } = "";
    public string Keys { get; set; } = "";
    public string AutomationId { get; set; } = "";

    /// <summary>이미 켜진 도구의 단축키를 다시 누르면 여는 옆 화살표(색·속성) 메뉴. 비우면 아무것도 안 한다.</summary>
    public string? MenuAutomationId { get; set; }
}

public sealed class Settings
{
    public List<HotkeyBinding> Hotkeys { get; set; } = new();

    /// <summary>실행할 때와 하루에 한 번 GitHub 에서 새 버전이 있는지 확인한다.</summary>
    public bool CheckForUpdates { get; set; } = true;

    /// <summary>화면 언어. "auto"(Windows 표시 언어를 따름), "en", "ko", "ja", "zh-CN", "es".</summary>
    public string Language { get; set; } = L.Auto;

    /// <summary>포터블이면 EXE 폴더, 아니면 %APPDATA%\EdgePdfHotkeys.</summary>
    public static string FilePath => AppInfo.SettingsPath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    // AutomationId 는 2026-11-26 Edge PDF 뷰어에서 확인한 값 (docs/planning/04_dev_tasks.md)
    public static Settings CreateDefault() => new()
    {
        Hotkeys =
        {
            new() { Name = "Highlighter", Keys = "1", AutomationId = "highlight", MenuAutomationId = "highlight-button-split" },
            new() { Name = "Pen", Keys = "2", AutomationId = "ink", MenuAutomationId = "ink-button-split" },
            new() { Name = "Eraser", Keys = "3", AutomationId = "erase" },
        },
    };

    /// <summary>설정 파일에서 언어만 읽는다. 파일이 없거나 못 읽으면 null(파일을 만들지 않는다).</summary>
    public static string? PeekLanguage()
    {
        try
        {
            if (!File.Exists(FilePath)) return null;
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath), JsonOptions)?.Language;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>설정 파일을 읽는다. 없으면 기본값으로 만든다.</summary>
    public static Settings Load()
    {
        if (!File.Exists(FilePath))
        {
            var def = CreateDefault();
            def.Save();
            return def;
        }
        var json = File.ReadAllText(FilePath);
        var s = JsonSerializer.Deserialize<Settings>(json, JsonOptions) ?? CreateDefault();
        // 손으로 고친 파일에 "Hotkeys": null 이나 빈 칸(null)이 있어도 죽지 않게 한다
        s.Hotkeys = (s.Hotkeys ?? new()).Where(h => h != null).ToList();
        foreach (var h in s.Hotkeys) { h.Name ??= ""; h.Keys ??= ""; h.AutomationId ??= ""; }
        return s;
    }

    public void Save()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        File.WriteAllText(FilePath, JsonSerializer.Serialize(this, JsonOptions));
    }
}
