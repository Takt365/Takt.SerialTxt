#Requires -Version 5.1
<#
.SYNOPSIS
  安装流程：检测 .NET SDK；缺少则用 winget 安装 .NET 10 SDK。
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

function Test-DotNetSdkReady {
    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    if (-not $dotnet) {
        return $false
    }

    foreach ($line in (& dotnet --list-sdks 2>$null)) {
        if ($line -match '^\d+\.') {
            return $true
        }
    }

    return $false
}

if (Test-DotNetSdkReady) {
    Write-TaktInfo '组件已具备：.NET SDK'
    & dotnet --list-sdks
    exit 0
}

Write-TaktWarn '缺少组件：.NET 10 SDK'
Write-TaktWarn '正在安装：Microsoft.DotNet.SDK.10'
Write-TaktWarn '下载页：https://dotnet.microsoft.com/download/dotnet/10.0'

$winget = Get-Command winget -ErrorAction SilentlyContinue
if (-not $winget) {
    Write-TaktError '本机没有 winget，无法自动安装。请手动下载：https://aka.ms/dotnet/10.0/sdk/win-x64'
    exit 1
}

& winget install --id Microsoft.DotNet.SDK.10 -e --accept-package-agreements --accept-source-agreements
if ($LASTEXITCODE -ne 0) {
    Write-TaktError "安装失败（exit $LASTEXITCODE）。手动下载：https://aka.ms/dotnet/10.0/sdk/win-x64"
    exit 1
}

$dotnetRoot = Join-Path $env:ProgramFiles 'dotnet'
if (Test-Path -LiteralPath $dotnetRoot) {
    $env:PATH = "$dotnetRoot;$env:PATH"
}

if (-not (Test-DotNetSdkReady)) {
    Write-TaktError 'SDK 已安装但当前终端尚未刷新 PATH。请关闭窗口后重新执行 .\build.bat'
    exit 1
}

Write-TaktInfo '已安装：.NET SDK'
& dotnet --list-sdks
exit 0
