#Requires -Version 5.1
<#
.SYNOPSIS
  检测 Inno Setup 7；缺少则用 winget 安装 JRSoftware.InnoSetup.7。
  路径写入 artifacts\tools\iscc.path。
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

function Get-IsccPath {
    $candidates = @(
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 7\ISCC.exe')
        (Join-Path $env:ProgramFiles 'Inno Setup 7\ISCC.exe')
    )

    foreach ($p in $candidates) {
        if (Test-Path -LiteralPath $p) {
            return $p
        }
    }

    $cmd = Get-Command iscc -ErrorAction SilentlyContinue
    if ($cmd -and ($cmd.Source -match 'Inno Setup 7')) {
        return $cmd.Source
    }

    return $null
}

function Save-IsccPath([string]$Path) {
    $dir = Join-Path $PSScriptRoot '..\artifacts\tools'
    New-Item -ItemType Directory -Force -Path $dir | Out-Null
    $file = Join-Path $dir 'iscc.path'
    Set-Content -LiteralPath $file -Value $Path -Encoding ascii
}

$iscc = Get-IsccPath
if ($iscc) {
    Write-TaktInfo "组件已具备：Inno Setup 7 ($iscc)"
    Save-IsccPath $iscc
    exit 0
}

Write-TaktWarn '缺少组件：Inno Setup 7（用于生成 Setup.exe）'
Write-TaktWarn '正在安装：JRSoftware.InnoSetup.7'
Write-TaktWarn '下载页：https://jrsoftware.org/isinfo.php'

$winget = Get-Command winget -ErrorAction SilentlyContinue
if (-not $winget) {
    Write-TaktError '本机没有 winget。请手动安装 Inno Setup 7：https://jrsoftware.org/isdl.php'
    exit 1
}

& winget install --id JRSoftware.InnoSetup.7 -e --accept-package-agreements --accept-source-agreements
if ($LASTEXITCODE -ne 0) {
    Write-TaktError "安装失败（exit $LASTEXITCODE）。手动下载：https://jrsoftware.org/isdl.php"
    exit 1
}

$iscc = Get-IsccPath
if (-not $iscc) {
    Write-TaktError 'Inno Setup 7 已安装但未找到 ISCC.exe。请关闭终端后重新执行 .\package.bat'
    exit 1
}

Write-TaktInfo "已安装：Inno Setup 7 ($iscc)"
Save-IsccPath $iscc
exit 0
