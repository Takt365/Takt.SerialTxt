param(
    [Parameter(Mandatory = $true)]
    [string]$ProcessName,
    [Parameter(Mandatory = $true)]
    [string]$OutputPath,
    [string]$WindowTitleContains = "",
    [int]$ProcessId = 0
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

function Test-MostlyUniform([System.Drawing.Bitmap]$bmp) {
    $counts = @{}
    $stepX = [Math]::Max(1, [int]($bmp.Width / 12))
    $stepY = [Math]::Max(1, [int]($bmp.Height / 12))
    for ($y = 8; $y -lt $bmp.Height; $y += $stepY) {
        for ($x = 8; $x -lt $bmp.Width; $x += $stepX) {
            $c = $bmp.GetPixel($x, $y)
            $key = "{0},{1},{2}" -f $c.R, $c.G, $c.B
            if (-not $counts.ContainsKey($key)) { $counts[$key] = 0 }
            $counts[$key]++
        }
    }
    return ($counts.Count -lt 8)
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
$deadline = (Get-Date).AddSeconds(20)
while ((Get-Date) -lt $deadline) {
    $windows = [TaktCaptureNative]::FindWindows([uint32]$proc.Id, $WindowTitleContains)
    if ($windows.Count -gt 0) {
        $hwnd = $windows[0]
        $sb = New-Object System.Text.StringBuilder 512
        [void][TaktCaptureNative]::GetWindowText($hwnd, $sb, $sb.Capacity)
        $title = $sb.ToString()
        break
    }
    Start-Sleep -Milliseconds 400
    $proc.Refresh()
}
if ($hwnd -eq [IntPtr]::Zero) {
    throw "No window found for process '$ProcessName' title*'$WindowTitleContains'."
}

[void][TaktCaptureNative]::ShowWindow($hwnd, 9) # SW_RESTORE
[void][TaktCaptureNative]::SetWindowPos(
    $hwnd, [TaktCaptureNative]::HWND_TOPMOST, 0, 0, 0, 0,
    [TaktCaptureNative]::SWP_NOMOVE -bor [TaktCaptureNative]::SWP_NOSIZE -bor [TaktCaptureNative]::SWP_SHOWWINDOW)
[void][TaktCaptureNative]::SetForegroundWindow($hwnd)
Start-Sleep -Milliseconds 600

$rect = New-Object TaktCaptureNative+RECT
[void][TaktCaptureNative]::GetWindowRect($hwnd, [ref]$rect)
$w = $rect.Right - $rect.Left
$h = $rect.Bottom - $rect.Top
if ($w -le 1 -or $h -le 1) {
    throw "Invalid window size ${w}x${h}."
}

$bmp = New-Object System.Drawing.Bitmap $w, $h
$g = [System.Drawing.Graphics]::FromImage($bmp)
$hdc = $g.GetHdc()
$ok = [TaktCaptureNative]::PrintWindow($hwnd, $hdc, 2)
$g.ReleaseHdc($hdc)
$g.Dispose()

if ((-not $ok) -or (Test-MostlyUniform $bmp)) {
    $bmp.Dispose()
    $bmp = New-Object System.Drawing.Bitmap $w, $h
    $g2 = [System.Drawing.Graphics]::FromImage($bmp)
    $hdcDest = $g2.GetHdc()
    $hdcSrc = [TaktCaptureNative]::GetWindowDC($hwnd)
    $blt = $false
    if ($hdcSrc -ne [IntPtr]::Zero) {
        $blt = [TaktCaptureNative]::BitBlt($hdcDest, 0, 0, $w, $h, $hdcSrc, 0, 0, [TaktCaptureNative]::SRCCOPY)
        [void][TaktCaptureNative]::ReleaseDC($hwnd, $hdcSrc)
    }
    $g2.ReleaseHdc($hdcDest)
    if ((-not $blt) -or (Test-MostlyUniform $bmp)) {
        $g2.CopyFromScreen($rect.Left, $rect.Top, 0, 0, (New-Object System.Drawing.Size $w, $h))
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
