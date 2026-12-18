; Takt.SerialTxt — Inno Setup 7 安装脚本（内含 win-x86 / win-x64 / win-arm64，安装时按本机架构选用）
; MyAppName / MyAppVersion 由 package.bat 从 Directory.Build.props 传入
#ifndef MyAppVersion
  #define MyAppVersion "0.1.0.0"
#endif
#ifndef MyAppName
  #define MyAppName "成品序号"
#endif

#define MyAppPublisher "节拍科技有限公司"
#define MyAppExeName "Takt.Wpf.exe"
#define MyAppId "{{A4E7C1B2-6D58-4F93-9C20-7B1E5A8D3F64}"

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppCopyright=Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。
DefaultDirName={autopf}\Takt\SerialTxt
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\artifacts\setup
OutputBaseFilename=Takt.SerialTxt-Setup-{#MyAppVersion}
SetupIconFile=..\src\Takt.Wpf\Assets\takt-serial.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x86compatible x64compatible arm64
ArchitecturesInstallIn64BitMode=x64compatible arm64
MinVersion=10.0.19041
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoCopyright=Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。
VersionInfoProductName={#MyAppName}

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\artifacts\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallX64
Source: "..\artifacts\publish\win-x86\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallX86
Source: "..\artifacts\publish\win-arm64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallArm64

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function TaktInstallArm64: Boolean;
begin
  Result := IsARM64;
end;

function TaktInstallX64: Boolean;
begin
  Result := IsX64Compatible and (not IsARM64);
end;

function TaktInstallX86: Boolean;
begin
  Result := (not IsX64Compatible) and (not IsARM64);
end;
