# 编译并发布 Scutum HMI 客户端目录 + 更新服务器包
# 用法: .\scripts\publish-update.ps1 -Version "1.0.0.1"
param(
    [Parameter(Mandatory = $true)]
    [string]$Version,
    [string]$Configuration = "Release",
    [string]$ServerBaseUrl = "http://192.168.76.121:10086/",
    [string]$OutputRoot = ""
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
if ([string]::IsNullOrWhiteSpace($OutputRoot)) {
    $OutputRoot = Join-Path $repoRoot "publish"
}

$msbuild = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
if (-not $msbuild) { throw "未找到 MSBuild。" }

$solution = Join-Path $repoRoot "Scutum.Hmi.sln"
& $msbuild $solution /p:Configuration=$Configuration /v:minimal
if ($LASTEXITCODE -ne 0) { throw "编译失败。" }

$hmiOut = Join-Path $repoRoot "Scutum.Hmi\bin\$Configuration"
$loaderOut = Join-Path $repoRoot "Scutum.Hmi.Loader\bin\$Configuration"
$clientDir = Join-Path $OutputRoot "client"
$appDir = Join-Path $clientDir "app"
$serverDir = Join-Path $OutputRoot "server\hmi"

if (Test-Path $clientDir) { Remove-Item $clientDir -Recurse -Force }
New-Item -ItemType Directory -Path $appDir -Force | Out-Null
New-Item -ItemType Directory -Path $serverDir -Force | Out-Null

# 主程序 -> app\
Copy-Item (Join-Path $hmiOut "*") $appDir -Recurse -Exclude "*.pdb","*.xml"
# Loader 与配置 -> 客户端根目录
Copy-Item (Join-Path $loaderOut "Scutum.Hmi.Loader.exe") $clientDir
Copy-Item (Join-Path $loaderOut "Scutum.Hmi.Loader.exe.config") $clientDir

# 打 zip（文件名带版本号，与 latest.json 同放在 hmi\ 下）
$zipName = "Scutum.Hmi-$Version.zip"
$zipPath = Join-Path $serverDir $zipName
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($appDir, $zipPath)

$hash = (Get-FileHash -Path $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
$zipSize = (Get-Item $zipPath).Length
$packageUrl = ($ServerBaseUrl.TrimEnd('/') + "/hmi/$zipName")

$manifest = [ordered]@{
    Product             = "Scutum.Hmi"
    Version             = $Version
    MinSupportedVersion = "1.0.0.0"
    ReleaseDate         = (Get-Date -Format "yyyy-MM-dd")
    Mandatory           = $false
    ReleaseNotes        = ""
    PackageUrl          = $packageUrl
    PackageSize         = $zipSize
    Sha256              = $hash
    Channel             = "stable"
}

$manifestDir = Join-Path $OutputRoot "server\hmi"
New-Item -ItemType Directory -Path $manifestDir -Force | Out-Null
$manifestPath = Join-Path $manifestDir "latest.json"
$manifest | ConvertTo-Json | Set-Content -Path $manifestPath -Encoding UTF8

Write-Host ""
Write-Host "客户端目录: $clientDir"
Write-Host "  请将整个 client 文件夹复制到工控机（快捷方式指向 Scutum.Hmi.Loader.exe）"
Write-Host ""
Write-Host "更新服务器请部署:"
Write-Host "  $manifestPath  ->  $ServerBaseUrl/hmi/latest.json"
Write-Host "  $zipPath       ->  $packageUrl"
Write-Host "  SHA256: $hash"
