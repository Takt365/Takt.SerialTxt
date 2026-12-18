#Requires -Version 5.1
<#
.SYNOPSIS
  安装流程：检测 MSVC 生成工具；缺少则用 winget 安装 Visual Studio Build Tools（含 C++ 工作负载）。
  不要求已安装完整 Visual Studio IDE。
#>
$ErrorActionPreference = 'Stop'

function Write-TaktInfo([string]$Message) {
    Write-Host "[Takt] $Message" -ForegroundColor Cyan
}

function Write-TaktWarn([string]$Message) {
    Write-Host "[Takt] $Message" -ForegroundColor Yellow
}

function Write-TaktError([string]$Message) {
    Write-Host "[Takt] $Message" -ForegroundColor Red
}

function Get-MsvcRoots {
    $roots = New-Object System.Collections.Generic.List[string]

    $vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
    if (Test-Path -LiteralPath $vswhere) {
        foreach ($p in @(& $vswhere -products * -version '[17.0,)' -property installationPath 2>$null)) {
            if ([string]::IsNullOrWhiteSpace($p)) { continue }
            $msvc = Join-Path $p.Trim() 'VC\Tools\MSVC'
            if (Test-Path -LiteralPath $msvc) {
                $roots.Add($msvc)
            }
        }
    }

    foreach ($edition in @('BuildTools', 'Community', 'Professional', 'Enterprise')) {
        foreach ($ver in @('18', '2022')) {
            $candidate = Join-Path ${env:ProgramFiles} "Microsoft Visual Studio\$ver\$edition\VC\Tools\MSVC"
            if ((Test-Path -LiteralPath $candidate) -and -not $roots.Contains($candidate)) {
                $roots.Add($candidate)
            }
        }
    }

    return $roots
}

function Test-MsvcToolsPresent {
    foreach ($msvcRoot in (Get-MsvcRoots)) {
        $versions = @(Get-ChildItem -LiteralPath $msvcRoot -Directory -ErrorAction SilentlyContinue)
        if ($versions.Count -gt 0) {
            return $true, (Join-Path $msvcRoot $versions[-1].Name)
        }
    }

    return $false, $null
}

$ok, $path = Test-MsvcToolsPresent
if ($ok) {
    Write-TaktInfo "组件已具备：MSVC 生成工具 ($path)"
    exit 0
}

Write-TaktWarn '缺少组件：MSVC 生成工具（VC\Tools\MSVC）'
Write-TaktWarn 'WinUI / Windows App SDK 编译需要该组件；仅 VC++ 运行库不够。'
Write-TaktWarn '正在安装：Visual Studio Build Tools 2026 + 工作负载「使用 C++ 的桌面开发」'
Write-TaktWarn '说明：这是生成工具，不是完整 Visual Studio IDE。'
Write-TaktWarn '下载页：https://visualstudio.microsoft.com/downloads/#build-tools-for-visual-studio-2022'
Write-TaktWarn '直达：https://aka.ms/vs/17/release/vs_BuildTools.exe'

$winget = Get-Command winget -ErrorAction SilentlyContinue
if (-not $winget) {
    Write-TaktError '本机没有 winget，无法自动安装。请手动下载 Build Tools 并勾选「使用 C++ 的桌面开发」。'
    exit 1
}

$override = '--wait --passive --add Microsoft.VisualStudio.Workload.VCTools --includeRecommended'
& winget install --id Microsoft.VisualStudio.BuildTools -e --accept-package-agreements --accept-source-agreements --override $override
if ($LASTEXITCODE -ne 0) {
    Write-TaktError "安装失败（exit $LASTEXITCODE）。请手动安装：https://aka.ms/vs/17/release/vs_BuildTools.exe"
    Write-TaktError '安装时勾选工作负载：使用 C++ 的桌面开发（MSVC + Windows SDK）。'
    exit 1
}

$ok, $path = Test-MsvcToolsPresent
if (-not $ok) {
    Write-TaktError 'Build Tools 安装完成，但尚未检测到 VC\Tools\MSVC。'
    Write-TaktError '请确认勾选了「使用 C++ 的桌面开发」，然后重新执行 .\build.bat'
    exit 1
}

Write-TaktInfo "已安装：MSVC 生成工具 ($path)"
exit 0
