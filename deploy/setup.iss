; Scutum.Hmi 安装包（Inno Setup 6）
; 由 PublishPackage.ps1 调用，传入：
;   /DMyAppVersion=x.x.x.x
;   /DSourceDir=...\publish\client
;   /DOutputDir=...\publish\installer
;
; 手动编译示例：
;   ISCC.exe /DMyAppVersion=1.0.0.1 /DSourceDir=D:\...\publish\client /DOutputDir=D:\...\publish\installer setup.iss

#ifndef MyAppVersion
  #define MyAppVersion "0.0.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\publish\client"
#endif
#ifndef OutputDir
  #define OutputDir "..\publish\installer"
#endif

#define MyAppName "Scutum HMI"
#define MyAppPublisher "Scutum"
#define MyAppExeName "Scutum.Hmi.Loader.exe"

[Setup]
AppId={{A8F3C2E1-7B4D-4F9A-9E2C-1D6B5A0C8F31}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName=C:\ScutumHmi
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
; 安装目录需可写：Loader 会更新 app\、backup\、update\
PrivilegesRequired=admin
OutputDir={#OutputDir}
OutputBaseFilename=Scutum.Hmi-Setup-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName={#MyAppName}
ArchitecturesAllowed=x86 x64
ArchitecturesInstallIn64BitMode=x64
; 关闭中若进程仍在运行则提示
CloseApplications=yes
RestartApplications=no
VersionInfoVersion={#MyAppVersion}
VersionInfoProductName={#MyAppName}
VersionInfoCompany={#MyAppPublisher}

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Dirs]
; 普通用户可写，便于 Loader 热更新 app\ / backup\ / update\
Name: "{app}"; Permissions: users-modify
Name: "{app}\backup"; Permissions: users-modify
Name: "{app}\update"; Permissions: users-modify

[Files]
; 整包 publish\client（含 Loader + app\）
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
begin
  Result := True;
  // IsDotNetInstalled 需要 Inno Setup 6.0.5+
  if not IsDotNetInstalled(net48, 0) then
  begin
    MsgBox('本程序需要 .NET Framework 4.8。' #13#10
      + '请先安装后再运行本安装程序。' #13#10#13#10
      + '下载：https://dotnet.microsoft.com/download/dotnet-framework/net48',
      mbError, MB_OK);
    Result := False;
  end;
end;
