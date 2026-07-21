# Release 编译后自动打包：client 目录 + hmi/latest.json + hmi/Scutum.Hmi-{版本}.zip
# 若本机已安装 Inno Setup 6，额外生成 publish\installer\Scutum.Hmi-Setup-{版本}.exe
param(
    [string]$Configuration = "Release",
    [string]$ServerBaseUrl = "http://192.168.76.113:10086/",
    [string]$OutputRoot = "",
    [string]$ProjectDir = $PSScriptRoot,
    [switch]$SkipInstaller
)

$ErrorActionPreference = "Stop"

if ([string]::IsNullOrWhiteSpace($OutputRoot)) {
    $OutputRoot = Join-Path (Split-Path -Parent $ProjectDir) "publish"
}

$hmiOut = Join-Path $ProjectDir "bin\$Configuration"
$loaderOut = Join-Path (Split-Path -Parent $ProjectDir) "Scutum.Hmi.Loader\bin\$Configuration"
$hmiExe = Join-Path $hmiOut "Scutum.Hmi.exe"

if (-not (Test-Path $hmiExe)) {
    throw "找不到 $hmiExe，请先完成 Release 编译。"
}

$Version = (Get-Item $hmiExe).VersionInfo.FileVersion
if ([string]::IsNullOrWhiteSpace($Version)) {
    throw "无法从 Scutum.Hmi.exe 读取 FileVersion，请检查 AssemblyInfo.cs。"
}

$clientDir = Join-Path $OutputRoot "client"
$appDir = Join-Path $clientDir "app"
$serverDir = Join-Path $OutputRoot "server\hmi"

if (Test-Path $clientDir) { Remove-Item $clientDir -Recurse -Force }
New-Item -ItemType Directory -Path $appDir -Force | Out-Null
New-Item -ItemType Directory -Path $serverDir -Force | Out-Null

Copy-Item (Join-Path $hmiOut "*") $appDir -Recurse -Exclude "*.pdb","*.xml"

$loaderExe = Join-Path $loaderOut "Scutum.Hmi.Loader.exe"
$loaderConfig = Join-Path $loaderOut "Scutum.Hmi.Loader.exe.config"
if (-not (Test-Path $loaderExe)) {
    throw "找不到 Loader：$loaderExe"
}
Copy-Item $loaderExe $clientDir
Copy-Item $loaderConfig $clientDir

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

$manifestPath = Join-Path $serverDir "latest.json"
$manifest | ConvertTo-Json | Set-Content -Path $manifestPath -Encoding UTF8

Write-Host ""
Write-Host "[PublishPackage] 版本: $Version"
Write-Host "[PublishPackage] 客户端: $clientDir"
Write-Host "[PublishPackage] 更新服务器部署:"
Write-Host "  $manifestPath  ->  $($ServerBaseUrl.TrimEnd('/'))/hmi/latest.json"
Write-Host "  $zipPath       ->  $packageUrl"
Write-Host "  SHA256: $hash"

# --- Inno Setup 安装包 ---
function Find-ISCC {
    $candidates = @(
        "${env:LocalAppData}\Programs\Inno Setup 6\ISCC.exe",
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
        "${env:ProgramFiles}\Inno Setup 6\ISCC.exe"
    )
    foreach ($p in $candidates) {
        if ($p -and (Test-Path $p)) { return $p }
    }
    $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    return $null
}

if ($SkipInstaller) {
    Write-Host "[PublishPackage] 已跳过安装包（-SkipInstaller）"
} else {
    $iscc = Find-ISCC
    $issPath = Join-Path (Split-Path -Parent $ProjectDir) "deploy\setup.iss"
    $installerDir = Join-Path $OutputRoot "installer"

    if (-not $iscc) {
        Write-Warning "[PublishPackage] 未找到 Inno Setup 6（ISCC.exe），跳过安装包。安装后重跑本脚本即可：https://jrsoftware.org/isdl.php"
    } elseif (-not (Test-Path $issPath)) {
        Write-Warning "[PublishPackage] 找不到 $issPath，跳过安装包。"
    } else {
        if (-not (Test-Path $installerDir)) {
            New-Item -ItemType Directory -Path $installerDir -Force | Out-Null
        }
        Write-Host "[PublishPackage] 正在生成安装包..."
        & $iscc `
            "/DMyAppVersion=$Version" `
            "/DSourceDir=$clientDir" `
            "/DOutputDir=$installerDir" `
            $issPath
        if ($LASTEXITCODE -ne 0) {
            throw "Inno Setup 编译失败（退出码 $LASTEXITCODE）。"
        }
        $setupExe = Join-Path $installerDir "Scutum.Hmi-Setup-$Version.exe"
        Write-Host "[PublishPackage] 安装包: $setupExe"
    }
}
