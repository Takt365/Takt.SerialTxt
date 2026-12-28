# 以文档截图模式启动程序，按语言截取登录窗、菜单主界面，以及每一项菜单页面。
# 截图保存到 src\Takt.Wpf\Docs\Images\{语言}，并同步到输出目录 Docs\Images。手册位于 src\Takt.Wpf\Docs\Guides\{语言}\index.html。
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("SerialTxt", "MesAccdb")]
    [string]$App
)

$ErrorActionPreference = "Stop"
$takt365 = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
if ($App -eq "SerialTxt") {
    $root = Join-Path $takt365 "Takt.SerialTxt"
} else {
    $root = Join-Path $takt365 "Takt.MesAccdb"
}
$capture = Join-Path $root "tools\Capture-Window.ps1"
if (-not (Test-Path $capture)) {
    $capture = Join-Path $PSScriptRoot "Capture-Window.ps1"
}
if (-not (Test-Path $capture)) {
    throw "Missing Capture-Window.ps1"
}

$exeCandidates = @(
    (Join-Path $root "src\Takt.Wpf\bin\Debug\net8.0-windows10.0.26100.0\win-x64\Takt.Wpf.exe"),
    (Join-Path $root "src\Takt.Wpf\bin\Debug\net10.0-windows10.0.26100.0\win-x64\Takt.Wpf.exe"),
    (Join-Path $root "src\Takt.Wpf\bin\x64\Debug\net10.0-windows10.0.26100.0\win-x64\Takt.Wpf.exe"),
    (Join-Path $root "src\Takt.Wpf\bin\x64\Debug\net8.0-windows10.0.26100.0\win-x64\Takt.Wpf.exe")
)
$exe = $exeCandidates | Where-Object { Test-Path $_ } | Sort-Object { (Get-Item $_).LastWriteTime } -Descending | Select-Object -First 1
if ([string]::IsNullOrWhiteSpace($exe)) {
    throw "Executable not found. Build Takt.Wpf Debug first."
}
$exeDir = Split-Path $exe -Parent
$dirsName = if ($App -eq "SerialTxt") { "SerialTxtDirs.xml" } else { "MesAccdbDirs.xml" }
$dirsTarget = Join-Path $exeDir $dirsName
if (-not (Test-Path $dirsTarget)) {
    $dirsSource = $exeCandidates |
        ForEach-Object { Join-Path (Split-Path $_ -Parent) $dirsName } |
        Where-Object { Test-Path $_ } |
        Select-Object -First 1
    if ([string]::IsNullOrWhiteSpace($dirsSource)) {
        throw "Missing $dirsName. Select the data root once so the app can open the main window."
    }
    Copy-Item -Force $dirsSource $dirsTarget
}
$docs = Join-Path $root "src\Takt.Wpf\Docs"
$images = Join-Path $docs "Images"
$guides = Join-Path $docs "Guides"
$outputDocs = Join-Path $exeDir "Docs"
$languages = @("zh-CN", "en-US", "ja-JP", "zh-HK")
$defaultMenuId = "nviSchedule"
$pageMenus = @(
    @{ Id = "nviSettings"; Tab = "tbiFtp"; File = "ftp.png" },
    @{ Id = "nviSettings"; Tab = "tbiDirs"; File = "dirs.png" },
    @{ Id = "nviSchedule"; File = "schedule.png" }
)
if ($App -eq "SerialTxt") {
    $pageMenus += @{ Id = "nviReport"; File = "report.png" }
}
$pageMenus += @(
    @{ Id = "nviPerm"; File = "perm.png" },
    @{ Id = "nviLanguage"; File = "language.png" }
)
$helpNames = @{
    "zh-CN" = @{ Help = "帮助"; Docs = "查看文档"; License = "查看许可"; About = "关于"; Close = "关闭"; Terms = "服务条款" }
    "en-US" = @{ Help = "Help"; Docs = "Docs"; License = "License"; About = "About"; Close = "Close"; Terms = "Terms of Service" }
    "ja-JP" = @{ Help = "ヘルプ"; Docs = "ドキュメント"; License = "ライセンス"; About = "About"; Close = "閉じる"; Terms = "利用規約" }
    "zh-HK" = @{ Help = "幫助"; Docs = "文檔"; License = "許可證"; About = "關於"; Close = "關閉"; Terms = "服務條款" }
}

New-Item -ItemType Directory -Force -Path $images | Out-Null

Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -AssemblyName System.Windows.Forms

function Sync-DocsOutput {
    if (-not (Test-Path $guides)) {
        throw "Missing guides: $guides"
    }
    $staleGuide = Join-Path $exeDir "Guide"
    if (Test-Path $staleGuide) {
        Remove-Item -LiteralPath $staleGuide -Recurse -Force
    }
    $outputGuides = Join-Path $outputDocs "Guides"
    $outputImages = Join-Path $outputDocs "Images"
    New-Item -ItemType Directory -Force -Path $outputGuides | Out-Null
    New-Item -ItemType Directory -Force -Path $outputImages | Out-Null
    Get-ChildItem -LiteralPath $outputGuides -File -Filter *.html -ErrorAction SilentlyContinue | Remove-Item -Force
    Copy-Item -Path (Join-Path $guides "*") -Destination $outputGuides -Recurse -Force
    Copy-Item -Path (Join-Path $images "*") -Destination $outputImages -Recurse -Force
    Write-Output "SYNCED docs -> $outputDocs"
}

function Write-LanguageFile([string]$Dir, [string]$Code) {
    $xml = @"
<?xml version="1.0" encoding="utf-8"?>
<Root>
  <Language Code="$Code" UserChosen="1" />
</Root>
"@
    Set-Content -Path (Join-Path $Dir "TaktLanguage.xml") -Value $xml -Encoding UTF8
    $theme = @"
<?xml version="1.0" encoding="utf-8"?>
<Root>
  <Theme Mode="Light" />
</Root>
"@
    Set-Content -Path (Join-Path $Dir "TaktTheme.xml") -Value $theme -Encoding UTF8
}

function Get-AppRoot([int]$ProcessId) {
    $proc = Get-Process -Id $ProcessId -ErrorAction Stop
    $deadline = (Get-Date).AddSeconds(25)
    while ((Get-Date) -lt $deadline) {
        $proc.Refresh()
        $root = [System.Windows.Automation.AutomationElement]::RootElement
        $cond = New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::ProcessIdProperty,
            [int]$ProcessId)
        $windows = $root.FindAll([System.Windows.Automation.TreeScope]::Children, $cond)
        foreach ($win in $windows) {
            if ($null -ne (Find-ById $win "txtUserName")) { return $win }
            if ($null -ne (Find-ById $win "nviHelp")) { return $win }
            if ($null -ne (Find-ById $win "nviScanIn")) { return $win }
            if ($null -ne (Find-ById $win "nviImport")) { return $win }
            if ($null -ne (Find-ById $win "nviSchedule")) { return $win }
            if ($null -ne (Find-ById $win "nviReport")) { return $win }
        }
        $handle = $proc.MainWindowHandle
        if ($null -ne $handle -and $handle -ne [IntPtr]::Zero) {
            return [System.Windows.Automation.AutomationElement]::FromHandle($handle)
        }
        Start-Sleep -Milliseconds 400
    }
    throw "Window handle not ready."
}

function Find-ById($Root, [string]$Id) {
    return $Root.FindFirst(
        [System.Windows.Automation.TreeScope]::Descendants,
        (New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::AutomationIdProperty,
            $Id)))
}

function Find-Named($Root, [string]$Name) {
    $exact = $Root.FindFirst(
        [System.Windows.Automation.TreeScope]::Descendants,
        (New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::NameProperty,
            $Name)))
    if ($null -ne $exact) { return $exact }
    $all = $Root.FindAll(
        [System.Windows.Automation.TreeScope]::Descendants,
        [System.Windows.Automation.Condition]::TrueCondition)
    foreach ($el in $all) {
        $n = [string]$el.Current.Name
        if ($n.StartsWith($Name)) { return $el }
    }
    return $null
}

function Wait-Id([int]$ProcessId, [string]$Id, [int]$Seconds = 30) {
    $deadline = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $deadline) {
        try {
            $rootEl = Get-AppRoot $ProcessId
            $hit = Find-ById $rootEl $Id
            if ($null -ne $hit) { return $hit }
        } catch {
        }
        Start-Sleep -Milliseconds 400
    }
    throw "UI id not ready: $Id"
}

function Select-Tab([int]$ProcessId, [string]$Id, [int]$Seconds = 20) {
    $deadline = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $deadline) {
        try {
            $rootEl = Get-AppRoot $ProcessId
            $all = $rootEl.FindAll(
                [System.Windows.Automation.TreeScope]::Descendants,
                (New-Object System.Windows.Automation.PropertyCondition(
                    [System.Windows.Automation.AutomationElement]::AutomationIdProperty,
                    $Id)))
            $visible = @()
            foreach ($el in $all) {
                $r = $el.Current.BoundingRectangle
                if (-not [double]::IsInfinity($r.X) -and $r.Width -gt 8 -and $r.Height -gt 8) {
                    $visible += $el
                }
            }
            if ($visible.Count -gt 0) {
                $target = $visible | Sort-Object { $_.Current.BoundingRectangle.Height } | Select-Object -First 1
                Invoke-Ui $target
                return
            }
        } catch {
        }
        Start-Sleep -Milliseconds 400
    }
    throw "Tab not found: $Id"
}

function Open-HelpPage([int]$ProcessId) {
    $mainEl = Get-AppRoot $ProcessId
    $item = Find-ById $mainEl "nviHelp"
    if ($null -eq $item) {
        throw "Menu not found: nviHelp"
    }
    Invoke-Ui $item
    Start-Sleep -Seconds 2
}

function Wait-Named([int]$ProcessId, [string]$Name, [int]$Seconds = 20) {
    $deadline = (Get-Date).AddSeconds($Seconds)
    while ((Get-Date) -lt $deadline) {
        try {
            $rootEl = Get-AppRoot $ProcessId
            $hit = Find-Named $rootEl $Name
            if ($null -ne $hit) { return $hit }
        } catch {
        }
        Start-Sleep -Milliseconds 400
    }
    throw "UI name not ready: $Name"
}

function Get-Invokable($Element) {
    $walker = [System.Windows.Automation.TreeWalker]::ControlViewWalker
    $current = $Element
    while ($null -ne $current) {
        if ($current.Current.ControlType -eq [System.Windows.Automation.ControlType]::Button) {
            return $current
        }
        $current = $walker.GetParent($current)
    }
    return $Element
}

function Invoke-Ui($Element) {
    $target = Get-Invokable $Element
    try {
        $target.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
        return
    } catch {
    }
    try {
        $target.GetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern).Select()
        return
    } catch {
    }
    try {
        $pt = $target.GetClickablePoint()
    } catch {
        $r = $target.Current.BoundingRectangle
        $pt = New-Object System.Windows.Point (($r.X + $r.Width / 2), ($r.Y + $r.Height / 2))
    }
    [System.Windows.Forms.Cursor]::Position = New-Object System.Drawing.Point ([int]$pt.X), ([int]$pt.Y)
    Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class TaktCaptureMouse {
  [DllImport("user32.dll")] public static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, int dwExtraInfo);
}
"@ -ErrorAction SilentlyContinue
    [TaktCaptureMouse]::mouse_event(0x0002, 0, 0, 0, 0)
    [TaktCaptureMouse]::mouse_event(0x0004, 0, 0, 0, 0)
}

function Expand-HelpMenu([int]$ProcessId, [string]$HelpName) {
    $helpItem = $null
    $deadline = (Get-Date).AddSeconds(12)
    while ((Get-Date) -lt $deadline -and $null -eq $helpItem) {
        try {
            $rootEl = Get-AppRoot $ProcessId
            $helpItem = Find-ById $rootEl "nviHelp"
            if ($null -eq $helpItem) {
                $helpItem = Find-Named $rootEl $HelpName
            }
        } catch {
        }
        if ($null -eq $helpItem) {
            Start-Sleep -Milliseconds 400
        }
    }
    if ($null -eq $helpItem) {
        throw "Help menu not found."
    }
    $expand = $null
    try {
        $expand = $helpItem.GetCurrentPattern([System.Windows.Automation.ExpandCollapsePattern]::Pattern)
    } catch {
    }
    if ($null -ne $expand -and $expand.Current.ExpandCollapseState -ne [System.Windows.Automation.ExpandCollapseState]::Expanded) {
        $expand.Expand()
        Start-Sleep -Milliseconds 600
    }
}

function Close-Dialog([int]$ProcessId) {
    $names = @("关闭", "Close", "閉じる", "關閉")
    $deadline = (Get-Date).AddSeconds(12)
    while ((Get-Date) -lt $deadline) {
        $rootEl = Get-AppRoot $ProcessId
        $btnCond = New-Object System.Windows.Automation.PropertyCondition(
            [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
            [System.Windows.Automation.ControlType]::Button)
        $buttons = $rootEl.FindAll([System.Windows.Automation.TreeScope]::Descendants, $btnCond)
        foreach ($b in $buttons) {
            $id = [string]$b.Current.AutomationId
            if ($id -in @("Close", "Minimize", "Maximize")) { continue }
            $name = [string]$b.Current.Name
            if ($names -contains $name) {
                Invoke-Ui $b
                Start-Sleep -Milliseconds 600
                return
            }
            $texts = $b.FindAll(
                [System.Windows.Automation.TreeScope]::Descendants,
                (New-Object System.Windows.Automation.PropertyCondition(
                    [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
                    [System.Windows.Automation.ControlType]::Text)))
            foreach ($t in $texts) {
                if ($names -contains [string]$t.Current.Name) {
                    Invoke-Ui $b
                    Start-Sleep -Milliseconds 600
                    return
                }
            }
        }
        Start-Sleep -Milliseconds 400
    }
    throw "Dialog close button not found."
}

function Close-HelpWindow([int]$ProcessId, [string]$TitleContains) {
    Add-Type -TypeDefinition @"
using System;
using System.Text;
using System.Runtime.InteropServices;
public static class TaktHelpCloseNative {
  public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
  [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
  public static IntPtr Find(uint pid, string titleContains) {
    IntPtr found = IntPtr.Zero;
    EnumWindows((hWnd, lParam) => {
      if (!IsWindowVisible(hWnd)) return true;
      uint wpid;
      GetWindowThreadProcessId(hWnd, out wpid);
      if (wpid != pid) return true;
      var sb = new StringBuilder(512);
      GetWindowText(hWnd, sb, sb.Capacity);
      if (sb.ToString().IndexOf(titleContains, StringComparison.OrdinalIgnoreCase) >= 0) { found = hWnd; return false; }
      return true;
    }, IntPtr.Zero);
    return found;
  }
}
"@ -ErrorAction SilentlyContinue
    $hwnd = [TaktHelpCloseNative]::Find([uint32]$ProcessId, $TitleContains)
    if ($hwnd -eq [IntPtr]::Zero) {
        throw "Help window not found: $TitleContains"
    }
    [void][TaktHelpCloseNative]::PostMessage($hwnd, 0x0010, [IntPtr]::Zero, [IntPtr]::Zero)
    $deadline = (Get-Date).AddSeconds(8)
    while ((Get-Date) -lt $deadline) {
        if ([TaktHelpCloseNative]::Find([uint32]$ProcessId, $TitleContains) -eq [IntPtr]::Zero) {
            Start-Sleep -Milliseconds 400
            return
        }
        Start-Sleep -Milliseconds 300
    }
    throw "Help window still open: $TitleContains"
}

function Invoke-Capture(
    [int]$ProcessId,
    [string]$CaptureScript,
    [string]$OutputPath,
    [string]$Title,
    [switch]$PreferScreenCapture) {
    $captureArgs = @(
        "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", $CaptureScript,
        "-ProcessName", "Takt.Wpf",
        "-ProcessId", "$ProcessId",
        "-OutputPath", $OutputPath
    )
    if (-not [string]::IsNullOrWhiteSpace($Title)) {
        $captureArgs += @("-WindowTitleContains", $Title)
    }
    if ($PreferScreenCapture) {
        $captureArgs += "-PreferScreenCapture"
    }
    $attempt = 0
    do {
        $attempt++
        & powershell @captureArgs
        if ($LASTEXITCODE -eq 0) {
            return
        }
        Start-Sleep -Seconds 1
    } while ($attempt -lt 3)
    throw "Capture failed: $OutputPath"
}

function Login-Admin([int]$ProcessId) {
    $rootEl = Get-AppRoot $ProcessId
    $userBox = Find-ById $rootEl "txtUserName"
    if ($null -eq $userBox) {
        throw "Username box not found."
    }
    $valuePattern = $userBox.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
    $valuePattern.SetValue("admin")

    $btnCond = New-Object System.Windows.Automation.PropertyCondition(
        [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
        [System.Windows.Automation.ControlType]::Button)
    $buttons = $rootEl.FindAll([System.Windows.Automation.TreeScope]::Descendants, $btnCond)
    $content = @()
    foreach ($b in $buttons) {
        $id = [string]$b.Current.AutomationId
        if ($id -in @("Minimize", "Maximize", "Close", "btnLanguage", "btnTheme")) { continue }
        if ($b.Current.ClassName -eq "Button") {
            $r = $b.Current.BoundingRectangle
            if (-not [double]::IsInfinity($r.X) -and $r.Width -gt 50) { $content += $b }
        }
    }
    if ($content.Count -eq 0) {
        throw "Login button not found."
    }
    $loginButton = ($content | Sort-Object { $_.Current.BoundingRectangle.X } | Select-Object -Last 1)
    Invoke-Ui $loginButton
}

$originalLanguage = $null
$languagePath = Join-Path $exeDir "TaktLanguage.xml"
if (Test-Path $languagePath) {
    $originalLanguage = Get-Content $languagePath -Raw
}

try {
    foreach ($lang in $languages) {
        Get-Process -Name "Takt.Wpf" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
        Start-Sleep -Seconds 1
        Write-LanguageFile $exeDir $lang
        $langDir = Join-Path $images $lang
        New-Item -ItemType Directory -Force -Path $langDir | Out-Null
        Sync-DocsOutput
        $names = $helpNames[$lang]

        $env:TAKT_DOCS_SCREENSHOT = "1"
        $p = Start-Process -FilePath $exe -WorkingDirectory $exeDir -PassThru -ArgumentList "--docs-screenshot"
        [void](Wait-Id $p.Id "txtUserName" 30)
        Start-Sleep -Seconds 1
        Invoke-Capture -ProcessId $p.Id -CaptureScript $capture -OutputPath (Join-Path $langDir "login.png") -Title ""
        Write-Output "CAPTURED $lang login -> $(Join-Path $langDir 'login.png')"

        Login-Admin $p.Id
        [void](Wait-Id $p.Id $defaultMenuId 40)
        Start-Sleep -Seconds 2

        foreach ($menu in $pageMenus) {
            $mainEl = Get-AppRoot $p.Id
            $item = Find-ById $mainEl $menu.Id
            if ($null -eq $item) {
                throw "Menu not found: $($menu.Id)"
            }
            Invoke-Ui $item
            Start-Sleep -Seconds 2
            if ($menu.ContainsKey("Tab")) {
                Select-Tab $p.Id $menu.Tab
                Start-Sleep -Seconds 1
            }
            $out = Join-Path $langDir $menu.File
            Invoke-Capture -ProcessId $p.Id -CaptureScript $capture -OutputPath $out -Title ""
            Write-Output "CAPTURED $lang $($menu.Id) -> $out"
            if ($menu.Id -eq $defaultMenuId) {
                Copy-Item -Force $out (Join-Path $langDir "main.png")
                Write-Output "CAPTURED $lang main -> $(Join-Path $langDir 'main.png')"
            }
        }

        Sync-DocsOutput
        Open-HelpPage $p.Id
        Select-Tab $p.Id "tbiView"
        Start-Sleep -Seconds 5
        $helpOut = Join-Path $langDir "help.png"
        Invoke-Capture -ProcessId $p.Id -CaptureScript $capture -OutputPath $helpOut -Title ""
        Write-Output "CAPTURED $lang docs -> $helpOut"

        Select-Tab $p.Id "tbiLicense"
        Start-Sleep -Seconds 1
        $licenseOut = Join-Path $langDir "license.png"
        Invoke-Capture -ProcessId $p.Id -CaptureScript $capture -OutputPath $licenseOut -Title ""
        Write-Output "CAPTURED $lang license -> $licenseOut"

        Select-Tab $p.Id "tbiAbout"
        Start-Sleep -Seconds 1
        $aboutOut = Join-Path $langDir "about.png"
        Invoke-Capture -ProcessId $p.Id -CaptureScript $capture -OutputPath $aboutOut -Title ""
        Write-Output "CAPTURED $lang about -> $aboutOut"

        Select-Tab $p.Id "tbiSystem"
        Start-Sleep -Seconds 2
        $systemOut = Join-Path $langDir "system.png"
        Invoke-Capture -ProcessId $p.Id -CaptureScript $capture -OutputPath $systemOut -Title ""
        Write-Output "CAPTURED $lang system -> $systemOut"

        Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue
        Sync-DocsOutput
        Start-Sleep -Seconds 1
    }
}
finally {
    Get-Process -Name "Takt.Wpf" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    Remove-Item Env:TAKT_DOCS_SCREENSHOT -ErrorAction SilentlyContinue
    if ($null -ne $originalLanguage) {
        Set-Content -Path $languagePath -Value $originalLanguage -Encoding UTF8
    }
}

Write-Output "Done: $images"
