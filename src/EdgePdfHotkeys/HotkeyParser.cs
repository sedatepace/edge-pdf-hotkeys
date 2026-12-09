namespace EdgePdfHotkeys;

/// <summary>"Alt+1", "Ctrl+Shift+H" 같은 문자열을 RegisterHotKey 인자로 바꾼다.</summary>
public static class HotkeyParser
{
    public static bool TryParse(string text, out uint modifiers, out Keys key)
    {
        modifiers = 0;
        key = Keys.None;
        foreach (var raw in text.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            switch (raw.ToLowerInvariant())
            {
                case "alt": modifiers |= NativeMethods.MOD_ALT; continue;
                case "ctrl":
                case "control": modifiers |= NativeMethods.MOD_CONTROL; continue;
                case "shift": modifiers |= NativeMethods.MOD_SHIFT; continue;
                case "win": modifiers |= NativeMethods.MOD_WIN; continue;
            }
            if (key != Keys.None) return false; // 일반 키는 하나만
            if (raw.Length == 1 && char.IsDigit(raw[0])) key = Keys.D0 + (raw[0] - '0');
            else if (Enum.TryParse(raw, true, out Keys k)) key = k;
            else return false;
        }
        // 수식키 없는 단독 키("1")도 허용한다. 입력 칸에서는 TrayApp 이 키를 그대로 돌려준다
        return key != Keys.None;
    }
}
