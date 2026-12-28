#Requires -Version 5.1
<#
.SYNOPSIS
  从 Directory.Build.props 读取 Product / Version / TaktWinUiTfms / TaktPublishRids，以 KEY=VALUE 行输出（供 package.bat / publish.bat 使用）。
#>
$ErrorActionPreference = 'Stop'
$propsPath = Join-Path $PSScriptRoot '..\Directory.Build.props'
[xml]$xml = Get-Content -LiteralPath $propsPath -Encoding UTF8

$productNode = $xml.SelectSingleNode('//Product')
$versionNode = $xml.SelectSingleNode('//Version')
$tfmNode = $xml.SelectSingleNode('//TaktWinUiTfms')
$ridNode = $xml.SelectSingleNode('//TaktPublishRids')
$product = if ($null -ne $productNode) { $productNode.InnerText.Trim() } else { '' }
$version = if ($null -ne $versionNode) { $versionNode.InnerText.Trim() } else { '' }
$tfms = if ($null -ne $tfmNode) { $tfmNode.InnerText.Trim() } else { '' }
$rids = if ($null -ne $ridNode) { $ridNode.InnerText.Trim() } else { '' }

if ([string]::IsNullOrWhiteSpace($product)) {
    Write-Error 'Directory.Build.props 缺少 Product。'
    exit 1
}
if ([string]::IsNullOrWhiteSpace($version)) {
    Write-Error 'Directory.Build.props 缺少 Version。'
    exit 1
}
if ([string]::IsNullOrWhiteSpace($tfms)) {
    Write-Error 'Directory.Build.props 缺少 TaktWinUiTfms。'
    exit 1
}
if ([string]::IsNullOrWhiteSpace($rids)) {
    Write-Error 'Directory.Build.props 缺少 TaktPublishRids。'
    exit 1
}

Write-Output "PRODUCT=$product"
Write-Output "VERSION=$version"
Write-Output "TFMS=$tfms"
Write-Output "RIDS=$rids"
exit 0
