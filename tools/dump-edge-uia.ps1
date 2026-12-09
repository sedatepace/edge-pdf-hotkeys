# Edge 창의 버튼류 UIA 정보 출력 (확인용)
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$root = [System.Windows.Automation.AutomationElement]::RootElement
$cond = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ClassNameProperty, "Chrome_WidgetWin_1")
$wins = $root.FindAll([System.Windows.Automation.TreeScope]::Children, $cond)
foreach ($w in $wins) {
  if ($w.Current.Name -notmatch "Edge") { continue }
  "=== WINDOW: $($w.Current.Name)"
  $all = $w.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
  foreach ($e in $all) {
    $c = $e.Current
    $t = $c.ControlType.ProgrammaticName -replace "ControlType\.",""
    if ($t -notin @("Button","RadioButton","CheckBox","SplitButton","MenuItem","ListItem")) { continue }
    $pats = ($e.GetSupportedPatterns() | ForEach-Object { $_.ProgrammaticName -replace "PatternIdentifiers\.Pattern","" }) -join ","
    "{0} | name={1} | id={2} | cls={3} | {4}" -f $t, $c.Name, $c.AutomationId, $c.ClassName, $pats
  }
}
