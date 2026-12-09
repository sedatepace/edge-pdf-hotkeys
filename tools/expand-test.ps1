param([string]$Id)
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$A=[System.Windows.Automation.AutomationElement]
$w=$A::RootElement.FindAll([System.Windows.Automation.TreeScope]::Children,(New-Object System.Windows.Automation.PropertyCondition($A::ClassNameProperty,"Chrome_WidgetWin_1"))) | Where-Object { $_.Current.Name -match "Edge" } | Select-Object -First 1
$e=$w.FindFirst([System.Windows.Automation.TreeScope]::Descendants,(New-Object System.Windows.Automation.PropertyCondition($A::AutomationIdProperty,$Id)))
$p=$e.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern)
"before=$($p.Current.ExpandCollapseState)"; $p.Expand(); Start-Sleep -Milliseconds 500
"after expand=$($p.Current.ExpandCollapseState)"; $p.Collapse(); Start-Sleep -Milliseconds 300
"after collapse=$($p.Current.ExpandCollapseState)"
