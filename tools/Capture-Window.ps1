param(
    [Parameter(Mandatory = $true)]
    [string]$ProcessName,
    [Parameter(Mandatory = $true)]
    [string]$OutputPath,
    [string]$WindowTitleContains = "",
    [int]$ProcessId = 0,
    [switch]$PreferScreenCapture
)

Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public static class TaktCaptureNative {
  public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
  [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr hwnd, IntPtr hdcBlt, uint nFlags);
  [DllImport("user32.dll")] public static extern IntPtr GetWindowDC(IntPtr hWnd);
  [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
  [DllImport("gdi32.dll")] public static extern bool BitBlt(IntPtr hdcDest, int xDest, int yDest, int w, int h, IntPtr hdcSrc, int xSrc, int ySrc, int rop);
  public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
  public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
  public const uint SWP_NOMOVE = 0x0002;
  public const uint SWP_NOSIZE = 0x0001;
  public const uint SWP_SHOWWINDOW = 0x0040;
  public const int SRCCOPY = 0x00CC0020;
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int Left; public int Top; public int Right; public int Bottom; }

  public static List<IntPtr> FindWindows(uint pid, string titleContains) {
    var list = new List<IntPtr>();
    EnumWindows((hWnd, lParam) => {
      if (!IsWindowVisible(hWnd)) return true;
      uint wpid;
      GetWindowThreadProcessId(hWnd, out wpid);
      if (wpid != pid) return true;
      var sb = new StringBuilder(512);
      GetWindowText(hWnd, sb, sb.Capacity);
      var title = sb.ToString();
      if (string.IsNullOrWhiteSpace(titleContains) ||
          title.IndexOf(titleContains, StringComparison.OrdinalIgnoreCase) >= 0) {
        list.Add(hWnd);
      }
      return true;
    }, IntPtr.Zero);
    return list;
  }
}
"@

function Get-CaptureStats([System.Drawing.Bitmap]$bmp) {
    $counts = @{}
    $stepX = [Math]::Max(1, [int]($bmp.Width / 16))
    $stepY = [Math]::Max(1, [int]($bmp.Height / 16))
    $total = 0
    $bright = 0
    $hasUiBlue = $false
    $hasDarkText = $false
    for ($y = 8; $y -lt $bmp.Height; $y += $stepY) {
        for ($x = 8; $x -lt $bmp.Width; $x += $stepX) {
            $c = $bmp.GetPixel($x, $y)
            $total++
            if ($c.R -gt 245 -and $c.G -gt 245 -and $c.B -gt 245) { $bright++ }
            if ($c.B -gt 160 -and $c.R -lt 140 -and $c.G -lt 190) { $hasUiBlue = $true }
            if ($c.R -lt 70 -and $c.G -lt 70 -and $c.B -lt 70) { $hasDarkText = $true }
            $key = "{0},{1},{2}" -f $c.R, $c.G, $c.B
            if (-not $counts.ContainsKey($key)) { $counts[$key] = 0 }
            $counts[$key]++
        }
    }
    return [pscustomobject]@{
        Unique = $counts.Count
        BrightRatio = if ($total -gt 0) { $bright / [double]$total } else { 1 }
        HasUiBlue = $hasUiBlue
        HasDarkText = $hasDarkText
    }
}

function Test-BadCapture([System.Drawing.Bitmap]$bmp) {
    $s = Get-CaptureStats $bmp
    # 纯白/纯色空白；主界面控件少时采样色可能只有 6~9 种，不能按 10 色卡死
    if ($s.Unique -le 2) { return $true }
    if ($s.BrightRatio -ge 0.995 -and -not $s.HasUiBlue -and -not $s.HasDarkText) { return $true }
    if ($s.Unique -gt 90 -and -not $s.HasUiBlue -and -not $s.HasDarkText) { return $true }
    return $false
}

$proc = $null
if ($ProcessId -gt 0) {
    $proc = Get-Process -Id $ProcessId -ErrorAction Stop
} else {
    $proc = Get-Process -Name $ProcessName -ErrorAction Stop | Select-Object -First 1
}
if ($null -eq $proc) {
    throw "No process found for '$ProcessName'."
}

$hwnd = [IntPtr]::Zero
$title = ""
$deadline = (Get-Date).AddSeconds(25)
while ((Get-Date) -lt $deadline) {
    $windows = [TaktCaptureNative]::FindWindows([uint32]$proc.Id, $WindowTitleContains)
    if ($windows.Count -gt 0) {
        $bestArea = 0
        foreach ($candidate in $windows) {
            $tmp = New-Object System.Text.StringBuilder 512
            [void][TaktCaptureNative]::GetWindowText($candidate, $tmp, $tmp.Capacity)
            $candidateTitle = $tmp.ToString()
            if (-not [string]::IsNullOrWhiteSpace($WindowTitleContains) -and
                $candidateTitle.IndexOf($WindowTitleContains, [System.StringComparison]::OrdinalIgnoreCase) -lt 0) {
                continue
            }
            $rectCandidate = New-Object TaktCaptureNative+RECT
            [void][TaktCaptureNative]::GetWindowRect($candidate, [ref]$rectCandidate)
            $cw = $rectCandidate.Right - $rectCandidate.Left
            $ch = $rectCandidate.Bottom - $rectCandidate.Top
            if ($cw -lt 200 -or $ch -lt 200) { continue }
            $area = $cw * $ch
            if ($area -gt $bestArea) {
                $hwnd = $candidate
                $bestArea = $area
                $title = $candidateTitle
            }
        }
        if ($hwnd -ne [IntPtr]::Zero) {
            break
        }
    }
    Start-Sleep -Milliseconds 400
    $proc.Refresh()
}
if ($hwnd -eq [IntPtr]::Zero) {
    throw "No window found for process '$ProcessName' title*'$WindowTitleContains'."
}

$w = 0
$h = 0
for ($attempt = 1; $attempt -le 6; $attempt++) {
    [void][TaktCaptureNative]::ShowWindow($hwnd, 9)
    [void][TaktCaptureNative]::SetWindowPos(
        $hwnd, [TaktCaptureNative]::HWND_TOPMOST, 0, 0, 0, 0,
        [TaktCaptureNative]::SWP_NOMOVE -bor [TaktCaptureNative]::SWP_NOSIZE -bor [TaktCaptureNative]::SWP_SHOWWINDOW)
    [void][TaktCaptureNative]::SetForegroundWindow($hwnd)
    Start-Sleep -Milliseconds 800
    $rect = New-Object TaktCaptureNative+RECT
    [void][TaktCaptureNative]::GetWindowRect($hwnd, [ref]$rect)
    $w = $rect.Right - $rect.Left
    $h = $rect.Bottom - $rect.Top
    if ($w -gt 1 -and $h -gt 1) {
        break
    }
    $windows = [TaktCaptureNative]::FindWindows([uint32]$proc.Id, $WindowTitleContains)
    $bestArea = 0
    foreach ($candidate in $windows) {
        $rectCandidate = New-Object TaktCaptureNative+RECT
        [void][TaktCaptureNative]::GetWindowRect($candidate, [ref]$rectCandidate)
        $cw = $rectCandidate.Right - $rectCandidate.Left
        $ch = $rectCandidate.Bottom - $rectCandidate.Top
        if ($cw -lt 200 -or $ch -lt 200) { continue }
        $area = $cw * $ch
        if ($area -gt $bestArea) {
            $hwnd = $candidate
            $bestArea = $area
        }
    }
}
if ($w -le 1 -or $h -le 1) {
    throw "Invalid window size ${w}x${h}."
}

$bmp = New-Object System.Drawing.Bitmap $w, $h
$ok = $false
if (-not $PreferScreenCapture) {
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $hdc = $g.GetHdc()
    $ok = [TaktCaptureNative]::PrintWindow($hwnd, $hdc, 2)
    $g.ReleaseHdc($hdc)
    $g.Dispose()
}

if ($PreferScreenCapture -or (-not $ok) -or (Test-BadCapture $bmp)) {
    $bmp.Dispose()
    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g2 = [System.Drawing.Graphics]::FromImage($bmp)
    $blt = $false
    if (-not $PreferScreenCapture) {
        $hdcDest = $g2.GetHdc()
        $hdcSrc = [TaktCaptureNative]::GetWindowDC($hwnd)
        if ($hdcSrc -ne [IntPtr]::Zero) {
            $blt = [TaktCaptureNative]::BitBlt($hdcDest, 0, 0, $w, $h, $hdcSrc, 0, 0, [TaktCaptureNative]::SRCCOPY)
            [void][TaktCaptureNative]::ReleaseDC($hwnd, $hdcSrc)
        }
        $g2.ReleaseHdc($hdcDest)
    }
    if ($PreferScreenCapture -or (-not $blt) -or (Test-BadCapture $bmp)) {
        Start-Sleep -Milliseconds 400
        [void][TaktCaptureNative]::SetForegroundWindow($hwnd)
        Start-Sleep -Milliseconds 300
        [void][TaktCaptureNative]::GetWindowRect($hwnd, [ref]$rect)
        $g2.CopyFromScreen($rect.Left, $rect.Top, 0, 0, (New-Object System.Drawing.Size $w, $h))
        if (Test-BadCapture $bmp) {
            $g2.Dispose()
            $bmp.Dispose()
            throw "Capture looks empty or like desktop wallpaper (WinUI). Retry after opaque backdrop."
        }
    }
    $g2.Dispose()
}

[void][TaktCaptureNative]::SetWindowPos(
    $hwnd, [TaktCaptureNative]::HWND_NOTOPMOST, 0, 0, 0, 0,
    [TaktCaptureNative]::SWP_NOMOVE -bor [TaktCaptureNative]::SWP_NOSIZE -bor [TaktCaptureNative]::SWP_SHOWWINDOW)

$dir = Split-Path -Parent $OutputPath
if (-not (Test-Path $dir)) {
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
}

$bmp.Save($OutputPath, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Output "OK ${w}x${h} title='$title' -> $OutputPath"
