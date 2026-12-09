param([string]$Id)
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$A=[System.Windows.Automation.AutomationElement]
$root=$A::RootElement
$w=$root.FindAll([System.Windows.Automation.TreeScope]::Children,(New-Object System.Windows.Automation.PropertyCondition($A::ClassNameProperty,"Chrome_WidgetWin_1"))) | Where-Object { $_.Current.Name -match "Edge" } | Select-Object -First 1
function State($i){ $e=$w.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition($A::AutomationIdProperty,$i))); $e.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern).Current.ToggleState }
"before: highlight=$(State 'highlight') ink=$(State 'ink') erase=$(State 'erase')"
$t=$w.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition($A::AutomationIdProperty,$Id)))
$t.GetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern).Toggle()
Start-Sleep -Milliseconds 400
"after toggle $Id : highlight=$(State 'highlight') ink=$(State 'ink') erase=$(State 'erase')"
