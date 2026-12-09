using System.Diagnostics;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.UIA3;

namespace EdgePdfHotkeys;

public enum FocusKind
{
    None,           // 입력하는 곳이 아니다
    TextField,      // 글자 입력 칸(Edit, ComboBox)
    OtherWritable,  // 입력 칸은 아니지만 값을 쓸 수 있는 요소(편집 가능한 문서, 도구 메뉴의 색 버튼 등)
}

public enum ToolResult
{
    Selected,       // 도구를 켰다
    AlreadyOn,      // 이미 켜져 있어서 그대로 뒀다
    NotFound,       // Edge PDF 뷰어가 아니거나 버튼을 찾지 못했다
    Failed,         // 버튼은 찾았지만 실행 중 오류
}

/// <summary>UI Automation 으로 Edge PDF 뷰어의 도구 버튼을 찾아 켠다. 좌표 클릭은 쓰지 않는다.</summary>
public sealed class EdgePdfController : IDisposable
{
    private readonly UIA3Automation _automation = new();

    public static bool IsEdgeWindow(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero) return false;
        NativeMethods.GetWindowThreadProcessId(hwnd, out var pid);
        try
        {
            using var p = Process.GetProcessById((int)pid);
            return p.ProcessName.Equals("msedge", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>키보드 포커스가 글자 입력 칸(주소창, 검색창, PDF 메모 등)에 있는가.</summary>
    public bool IsTyping() => GetFocusKind() != FocusKind.None;

    /// <summary>
    /// 키보드 포커스가 있는 곳의 종류. Edge 도구 메뉴의 색 버튼(RadioButton)도 값을 쓸 수 있는 요소로 보이므로
    /// 입력 칸이 분명한 경우(<see cref="FocusKind.TextField"/>)와 나눠서 알려 준다.
    /// </summary>
    public FocusKind GetFocusKind()
    {
        try
        {
            var f = _automation.FocusedElement();
            if (f == null) return FocusKind.None;
            if (f.ControlType is ControlType.Edit or ControlType.ComboBox) return FocusKind.TextField;
            var value = f.Patterns.Value.PatternOrDefault;
            return value != null && !value.IsReadOnly.Value ? FocusKind.OtherWritable : FocusKind.None;
        }
        catch
        {
            return FocusKind.None;
        }
    }

    // Edge PDF 뷰어 도구 막대의 버튼들 (2026-11-27 확인). 도구 버튼은 Toggle, 화살표는 ExpandCollapse 를 지원한다.
    private static readonly string[] ToolIds = { "highlight", "ink", "erase" };
    private static readonly string[] MenuIds = { "highlight-button-split", "ink-button-split" };

    /// <summary>
    /// 앞 창이 PDF 뷰어인가. 일반 웹페이지의 HTML id 도 AutomationId 로 보이므로
    /// (예: &lt;button id="erase"&gt;) 버튼 하나만 보고 판단하지 않고,
    /// 도구 막대의 다섯 버튼이 모두 화면에 있고 각각 Toggle/ExpandCollapse 를 지원할 때만 PDF 뷰어로 본다.
    /// </summary>
    public bool IsPdfViewer(IntPtr edgeHwnd)
    {
        try
        {
            return IsPdfViewer(_automation.FromHandle(edgeHwnd));
        }
        catch
        {
            return false;
        }
    }

    private static bool IsPdfViewer(AutomationElement window)
    {
        foreach (var id in ToolIds)
        {
            var b = FindButton(window, id);
            if (b == null || b.IsOffscreen || !b.Patterns.Toggle.IsSupported) return false;
        }
        foreach (var id in MenuIds)
        {
            var b = FindButton(window, id);
            if (b == null || b.IsOffscreen || !b.Patterns.ExpandCollapse.IsSupported) return false;
        }
        return true;
    }

    private static AutomationElement? FindButton(AutomationElement window, string automationId)
        => window.FindFirstDescendant(cf => cf.ByAutomationId(automationId).And(cf.ByControlType(ControlType.Button)));

    public ToolResult SelectTool(IntPtr edgeHwnd, string automationId, out string? error)
    {
        error = null;
        try
        {
            var window = _automation.FromHandle(edgeHwnd);
            if (!IsPdfViewer(window)) return ToolResult.NotFound;

            var button = FindButton(window, automationId);
            if (button == null || button.IsOffscreen) return ToolResult.NotFound;

            var toggle = button.Patterns.Toggle.PatternOrDefault;
            if (toggle != null)
            {
                // 이미 켜진 도구에 Toggle 하면 꺼지므로 꺼져 있을 때만 누른다
                if (toggle.ToggleState.Value == ToggleState.On) return ToolResult.AlreadyOn;
                toggle.Toggle();
                return ToolResult.Selected;
            }

            var invoke = button.Patterns.Invoke.PatternOrDefault;
            if (invoke != null)
            {
                invoke.Invoke();
                return ToolResult.Selected;
            }

            error = L.T("edge.noToggle", automationId);
            return ToolResult.Failed;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return ToolResult.Failed;
        }
    }

    /// <summary>
    /// 도구 옆 화살표 메뉴를 연다. 이미 열려 있으면 true 를 돌려주며 호출한 쪽이 Esc 로 닫는다
    /// (Edge 는 Collapse 패턴 호출로 닫히지 않는 것을 2026-11-26 확인).
    /// </summary>
    public ToolResult OpenMenu(IntPtr edgeHwnd, string automationId, out bool alreadyOpen, out string? error)
    {
        alreadyOpen = false;
        error = null;
        try
        {
            var window = _automation.FromHandle(edgeHwnd);
            if (!IsPdfViewer(window)) return ToolResult.NotFound;

            var button = FindButton(window, automationId);
            if (button == null || button.IsOffscreen) return ToolResult.NotFound;

            var ec = button.Patterns.ExpandCollapse.PatternOrDefault;
            if (ec == null)
            {
                error = L.T("edge.noExpand", automationId);
                return ToolResult.Failed;
            }
            if (ec.ExpandCollapseState.Value == ExpandCollapseState.Expanded)
            {
                alreadyOpen = true;
                return ToolResult.AlreadyOn;
            }
            ec.Expand();
            return ToolResult.Selected;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return ToolResult.Failed;
        }
    }

    /// <summary>지금 펼쳐져 있는 도구 메뉴의 버튼 ID 를 돌려준다. 열린 메뉴가 없으면 null.</summary>
    public string? FindOpenMenu(IntPtr edgeHwnd, IEnumerable<string> menuIds)
    {
        try
        {
            var window = _automation.FromHandle(edgeHwnd);
            // 설정의 메뉴 ID 가 잘못돼 있어도 찾도록 기본 ID 도 함께 본다
            foreach (var id in menuIds.Concat(MenuIds).Distinct())
            {
                var button = FindButton(window, id);
                if (button == null || button.IsOffscreen) continue;
                var ec = button.Patterns.ExpandCollapse.PatternOrDefault;
                if (ec == null || ec.ExpandCollapseState.Value != ExpandCollapseState.Expanded) continue;
                // 일반 웹페이지에 같은 ID 의 펼쳐진 버튼이 있을 수 있으므로 PDF 뷰어일 때만 인정한다
                return IsPdfViewer(window) ? id : null;
            }
        }
        catch
        {
            // 찾지 못하면 열린 메뉴가 없는 것으로 본다
        }
        return null;
    }

    /// <summary>키보드 포커스가 있는 요소를 한 줄로 적는다(시험용).</summary>
    public string DescribeFocus()
    {
        try
        {
            var f = _automation.FocusedElement();
            return f == null ? "none" : $"{f.ControlType} id={f.Properties.AutomationId.ValueOrDefault} typing={IsTyping()}";
        }
        catch (Exception ex)
        {
            return $"error {ex.Message}";
        }
    }

    public void Dispose() => _automation.Dispose();
}
