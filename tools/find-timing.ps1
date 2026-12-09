Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$A=[System.Windows.Automation.AutomationElement]
$w=$A::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children,(New-Object System.Windows.Automation.PropertyCondition($A::ClassNameProperty,"Chrome_WidgetWin_1"))) | Where-Object { $_.Current.Name -match "Edge" } | Select-Object -First 1
foreach ($id in "highlight","erase","ink") {
  $sw=[Diagnostics.Stopwatch]::StartNew()
  $e=$w.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition($A::AutomationIdProperty,$id)))
  "$id offscreen=$($e.Current.IsOffscreen) ms=$($sw.ElapsedMilliseconds)"
}
