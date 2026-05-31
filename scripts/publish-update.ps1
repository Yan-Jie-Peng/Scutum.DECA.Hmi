# 兼容入口：触发 HMI Release 编译（编译后会自动生成 publish 目录与 latest.json）
param(
    [string]$Configuration = "Release",
    [string]$ServerBaseUrl = "http://192.168.76.121:10086/"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)

$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
if (-not $msbuild) { throw "未找到 MSBuild。" }

$hmiProject = Join-Path $repoRoot "Scutum.Hmi\Scutum.Hmi.csproj"
& $msbuild $hmiProject /p:Configuration=$Configuration /p:UpdateServerBaseUrl=$ServerBaseUrl /v:minimal
if ($LASTEXITCODE -ne 0) { throw "编译失败。" }

Write-Host ""
Write-Host "输出目录: $(Join-Path $repoRoot 'publish')"
