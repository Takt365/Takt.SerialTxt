; Takt.SerialTxt — Inno Setup 7 安装脚本（.NET 8 及以上；win-x86_64，ARM=win-arm64）
; MyAppName / MyAppVersion / MyPublishTfm / MyPublishRid / MySetupTag 由 package.bat 从 Directory.Build.props 传入
#ifndef MyAppVersion
  #define MyAppVersion "0.1.0.0"
#endif
#ifndef MyAppName
  #define MyAppName "序号数据"
#endif
#ifndef MyPublishTfm
  #define MyPublishTfm "net8.0-windows10.0.26100.0"
#endif
#ifndef MyPublishRid
  #define MyPublishRid "win-x86_64"
#endif
#ifndef MySetupTag
  #define MySetupTag "-win-x86_64"
#endif

#define MyAppPublisher "节拍科技有限公司"
#define MyAppExeName "Takt.Serial.exe"
#define MyAppId "{{A4E7C1B2-6D58-4F93-9C20-7B1E5A8D3F64}"
#define MyUninstallIcon "takt-uninstall.ico"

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
OutputBaseFilename=Takt.SerialTxt-{#MyAppVersion}{#MySetupTag}
SetupIconFile=..\src\Takt.Serial\Assets\takt-serial.ico
UninstallDisplayIcon={app}\{#MyUninstallIcon}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
CloseApplications=yes
CloseApplicationsFilter=*.exe,*.dll
; 允许安装程序启动后由脚本核对本机架构，不匹配时提示改用对应安装包
#if MyPublishRid == "win-arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#else
ArchitecturesAllowed=x86compatible x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoCopyright=Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。
VersionInfoProductName={#MyAppName}

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Dirs]
; 安装目录在 Program Files，普通用户必须能写 Logs 与运行期配置
Name: "{app}"; Permissions: users-modify
Name: "{app}\Logs"; Permissions: users-modify

[Files]
; 已安装时先卸载，再写入安装包内容
Source: "{#MyUninstallIcon}"; DestDir: "{app}"; Flags: ignoreversion
#if MyPublishRid == "win-arm64"
Source: "..\artifacts\publish\{#MyPublishTfm}\win-arm64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
#else
Source: "..\artifacts\publish\{#MyPublishTfm}\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallX64
Source: "..\artifacts\publish\{#MyPublishTfm}\win-x86\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Check: TaktInstallX86
#endif

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"; IconFilename: "{app}\{#MyUninstallIcon}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function TaktInstallX64: Boolean;
begin
  Result := IsX64Compatible and (not IsARM64);
end;

function TaktInstallX86: Boolean;
begin
  Result := (not IsX64Compatible) and (not IsARM64);
end;

function TaktCurrentOsVersion: String;
var
  Version: TWindowsVersion;
  Ubr: Cardinal;
  ProductName: String;
  DisplayVersion: String;
begin
  GetWindowsVersionEx(Version);
  Ubr := 0;
  RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\Windows NT\CurrentVersion', 'UBR', Ubr);
  ProductName := '';
  DisplayVersion := '';
  RegQueryStringValue(HKLM, 'SOFTWARE\Microsoft\Windows NT\CurrentVersion', 'ProductName', ProductName);
  if not RegQueryStringValue(HKLM, 'SOFTWARE\Microsoft\Windows NT\CurrentVersion', 'DisplayVersion', DisplayVersion) then
    RegQueryStringValue(HKLM, 'SOFTWARE\Microsoft\Windows NT\CurrentVersion', 'ReleaseId', DisplayVersion);
  Result := IntToStr(Version.Major) + '.' + IntToStr(Version.Minor) + '.' + IntToStr(Version.Build) + '.' + IntToStr(Ubr);
  if ProductName <> '' then
    Result := Result + ' ' + ProductName;
  if DisplayVersion <> '' then
    Result := Result + ' ' + DisplayVersion;
end;

function TaktIsOsSupported: Boolean;
var
  Version: TWindowsVersion;
begin
  GetWindowsVersionEx(Version);
  Result := (Version.Major > 10) or ((Version.Major = 10) and (Version.Build >= 17763));
end;

procedure TaktAppendDotNet(const RootKey: Integer; const Arch: String; const Framework: String; var Text: String);
var
  Names: TArrayOfString;
  I: Integer;
  Item: String;
begin
  if not RegGetValueNames(RootKey, 'SOFTWARE\dotnet\Setup\InstalledVersions\' + Arch + '\sharedfx\' + Framework, Names) then
    Exit;
  for I := 0 to GetArrayLength(Names) - 1 do
  begin
    Item := Framework + ' ' + Names[I] + ' (' + Arch + ')';
    if Pos(Item, Text) = 0 then
    begin
      if Text <> '' then
        Text := Text + '；';
      Text := Text + Item;
    end;
  end;
end;

procedure TaktAppendAllDotNet(const RootKey: Integer; const Arch: String; var Text: String);
var
  Frameworks: TArrayOfString;
  I: Integer;
begin
  if not RegGetSubkeyNames(RootKey, 'SOFTWARE\dotnet\Setup\InstalledVersions\' + Arch + '\sharedfx', Frameworks) then
  begin
    TaktAppendDotNet(RootKey, Arch, 'Microsoft.WindowsDesktop.App', Text);
    TaktAppendDotNet(RootKey, Arch, 'Microsoft.NETCore.App', Text);
    Exit;
  end;
  for I := 0 to GetArrayLength(Frameworks) - 1 do
    TaktAppendDotNet(RootKey, Arch, Frameworks[I], Text);
end;

function TaktCurrentDotNetVersion: String;
begin
  Result := '';
  TaktAppendAllDotNet(HKLM64, 'x64', Result);
  TaktAppendAllDotNet(HKLM64, 'arm64', Result);
  TaktAppendAllDotNet(HKLM32, 'x86', Result);
  TaktAppendAllDotNet(HKLM, 'x64', Result);
  TaktAppendAllDotNet(HKLM, 'x86', Result);
  TaktAppendAllDotNet(HKLM, 'arm64', Result);
  if Result = '' then
    Result := '未检测到';
end;

function TaktRequiredDotNetVersion: String;
begin
  Result := '.NET Desktop Runtime 8.0 或更高';
end;

function TaktDotNetDownloadUrl: String;
begin
  Result := 'https://dotnet.microsoft.com/zh-cn/download/dotnet/8.0';
end;

function TaktDotNetMajor(const Version: String): Integer;
var
  Dot: Integer;
  Head: String;
begin
  Head := Version;
  Dot := Pos('.', Head);
  if Dot > 0 then
    Head := Copy(Head, 1, Dot - 1);
  Result := StrToIntDef(Head, 0);
end;

function TaktHasDotNetMajor(const RootKey: Integer; const Arch: String; MinMajor: Integer): Boolean;
var
  Names: TArrayOfString;
  I: Integer;
begin
  Result := False;
  if not RegGetValueNames(RootKey, 'SOFTWARE\dotnet\Setup\InstalledVersions\' + Arch + '\sharedfx\Microsoft.WindowsDesktop.App', Names) then
    Exit;
  for I := 0 to GetArrayLength(Names) - 1 do
  begin
    if TaktDotNetMajor(Names[I]) >= MinMajor then
    begin
      Result := True;
      Exit;
    end;
  end;
end;

function TaktMachineDotNetArch: String;
begin
  if IsARM64 then
    Result := 'arm64'
  else if IsX64Compatible then
    Result := 'x64'
  else
    Result := 'x86';
end;

function TaktIsDotNetSupported: Boolean;
var
  Arch: String;
begin
  Arch := TaktMachineDotNetArch;
  Result := TaktHasDotNetMajor(HKLM64, Arch, 8) or TaktHasDotNetMajor(HKLM32, Arch, 8) or TaktHasDotNetMajor(HKLM, Arch, 8);
end;

function TaktVcInstalled(const RootKey: Integer; const Arch: String): Boolean;
var
  Installed: Cardinal;
begin
  Installed := 0;
  Result := RegQueryDWordValue(RootKey, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\' + Arch, 'Installed', Installed) and (Installed = 1);
end;

function TaktVcText(const RootKey: Integer; const Arch: String): String;
var
  Version: String;
begin
  Result := '';
  if not TaktVcInstalled(RootKey, Arch) then
    Exit;
  Version := '';
  RegQueryStringValue(RootKey, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\' + Arch, 'Version', Version);
  if Version = '' then
    Result := Arch + ' 已安装'
  else
    Result := Arch + ' ' + Version;
end;

function TaktCurrentVcRedist: String;
var
  Item: String;
begin
  Result := '';
  Item := TaktVcText(HKLM64, 'x64');
  if Item <> '' then
    Result := Item;
  Item := TaktVcText(HKLM32, 'x86');
  if Item = '' then
    Item := TaktVcText(HKLM, 'x86');
  if Item <> '' then
  begin
    if Result <> '' then
      Result := Result + '；';
    Result := Result + Item;
  end;
  Item := TaktVcText(HKLM64, 'arm64');
  if Item <> '' then
  begin
    if Result <> '' then
      Result := Result + '；';
    Result := Result + Item;
  end;
  if Result = '' then
    Result := '未检测到';
end;

function TaktCurrentArchitecture: String;
begin
  if IsARM64 then
    Result := 'arm64'
  else if IsX64Compatible then
    Result := 'x86_64'
  else
    Result := 'x86';
end;

function TaktRequiredArchitecture: String;
begin
#if MyPublishRid == "win-arm64"
  Result := 'arm64';
#else
  Result := 'x86 或 x86_64';
#endif
end;

function TaktIsArchitectureSupported: Boolean;
begin
#if MyPublishRid == "win-arm64"
  Result := IsARM64;
#else
  Result := not IsARM64;
#endif
end;

function TaktArchitectureFixHint: String;
begin
#if MyPublishRid == "win-arm64"
  Result := '请改用本程序的 win-x86_64 安装包。当前安装包仅支持 arm64。';
#else
  Result := '请改用本程序的 win-arm64 安装包。当前安装包支持 x86 与 x86_64。';
#endif
end;

function TaktRequiredVcRedist: String;
begin
#if MyPublishRid == "win-arm64"
  Result := 'Visual C++ 可再发行组件 arm64';
#else
  if IsARM64 then
    Result := 'Visual C++ 可再发行组件 arm64'
  else if IsX64Compatible then
    Result := 'Visual C++ 可再发行组件 x86_64'
  else
    Result := 'Visual C++ 可再发行组件 x86';
#endif
end;

function TaktIsVcSupported: Boolean;
begin
#if MyPublishRid == "win-arm64"
  Result := TaktVcInstalled(HKLM64, 'arm64') or TaktVcInstalled(HKLM, 'arm64');
#else
  if IsARM64 then
    Result := TaktVcInstalled(HKLM64, 'arm64') or TaktVcInstalled(HKLM, 'arm64')
  else if IsX64Compatible then
    Result := TaktVcInstalled(HKLM64, 'x64') or TaktVcInstalled(HKLM, 'x64')
  else
    Result := TaktVcInstalled(HKLM32, 'x86') or TaktVcInstalled(HKLM, 'x86');
#endif
end;

function TaktVcDownloadUrl: String;
begin
#if MyPublishRid == "win-arm64"
  Result := 'https://aka.ms/vs/17/release/vc_redist.arm64.exe';
#else
  if IsARM64 then
    Result := 'https://aka.ms/vs/17/release/vc_redist.arm64.exe'
  else if IsX64Compatible then
    Result := 'https://aka.ms/vs/17/release/vc_redist.x64.exe'
  else
    Result := 'https://aka.ms/vs/17/release/vc_redist.x86.exe';
#endif
end;

function TaktPrerequisitesOk: Boolean;
begin
  Result := TaktIsOsSupported and TaktIsArchitectureSupported and TaktIsDotNetSupported and TaktIsVcSupported;
end;

function TaktUnsupportedMessage: String;
begin
  Result :=
    '目标安装机器不满足安装条件。已先核对该机器当前安装的必备组件版本。请按下面不匹配项处理。' + #13#10 + #13#10 +
    '当前机器已安装版本：' + #13#10 +
    '当前 OS 版本：' + TaktCurrentOsVersion + #13#10 +
    '当前架构：' + TaktCurrentArchitecture + #13#10 +
    '当前 .NET 版本：' + TaktCurrentDotNetVersion + #13#10 +
    '当前 VC++ 版本：' + TaktCurrentVcRedist;
  if not TaktIsOsSupported then
    Result := Result + #13#10 + #13#10 +
      '当前 OS 版本：' + TaktCurrentOsVersion + #13#10 +
      '需要 OS 版本：10.0.17763 或更高' + #13#10 +
      '在目标安装机器上升级 OS：打开“设置 > Windows 更新”并安装更新；Windows 10 升级到 1809 或更高，Windows Server 升级到 2019 或更高。' + #13#10 +
      'Windows 10 下载：https://www.microsoft.com/zh-cn/software-download/windows10' + #13#10 +
      'Windows 11 下载：https://www.microsoft.com/zh-cn/software-download/windows11';
  if not TaktIsArchitectureSupported then
    Result := Result + #13#10 + #13#10 +
      '当前架构：' + TaktCurrentArchitecture + #13#10 +
      '需要架构：' + TaktRequiredArchitecture + #13#10 +
      TaktArchitectureFixHint;
  if not TaktIsDotNetSupported then
    Result := Result + #13#10 + #13#10 +
      '当前 .NET 版本：' + TaktCurrentDotNetVersion + #13#10 +
      '需要 .NET 版本：' + TaktRequiredDotNetVersion + #13#10 +
      '在目标安装机器上安装 .NET：打开下面地址，下载并安装与该机器架构一致的 .NET 8 Desktop Runtime 或更高版本。' + #13#10 +
      TaktDotNetDownloadUrl;
  if not TaktIsVcSupported then
    Result := Result + #13#10 + #13#10 +
      '当前 VC++ 版本：' + TaktCurrentVcRedist + #13#10 +
      '需要 VC++ 版本：' + TaktRequiredVcRedist + #13#10 +
      '在目标安装机器上安装 VC++：打开下面地址，下载并安装与该机器架构一致的 Visual C++ 可再发行组件。' + #13#10 +
      TaktVcDownloadUrl + #13#10 +
      'https://learn.microsoft.com/zh-cn/cpp/windows/latest-supported-vc-redist';
end;

function TaktUninstallRegistryKey: String;
begin
  Result := 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{#MyAppId}_is1';
end;

function TaktReadUninstallString: String;
var
  Key: String;
  Value: String;
begin
  Key := TaktUninstallRegistryKey;
  Value := '';
  if not RegQueryStringValue(HKLM, Key, 'UninstallString', Value) then
    RegQueryStringValue(HKLM32, Key, 'UninstallString', Value);
  Result := Trim(Value);
end;

function TaktReadInstallLocation: String;
var
  Key: String;
  Value: String;
begin
  Key := TaktUninstallRegistryKey;
  Value := '';
  if not RegQueryStringValue(HKLM, Key, 'InstallLocation', Value) then
    RegQueryStringValue(HKLM32, Key, 'InstallLocation', Value);
  Result := Trim(Value);
end;

function TaktUninstallExePath(const UninstallString: String): String;
var
  S: String;
  P: Integer;
begin
  S := Trim(UninstallString);
  if (Length(S) >= 2) and (S[1] = '"') then
  begin
    Delete(S, 1, 1);
    P := Pos('"', S);
    if P > 0 then
      S := Copy(S, 1, P - 1);
  end
  else
  begin
    P := Pos('.exe', Lowercase(S));
    if P > 0 then
      S := Copy(S, 1, P + 3);
  end;
  Result := S;
end;

function TaktWaitUntilUninstalled(const UninstallExe: String): Boolean;
var
  I: Integer;
begin
  Result := False;
  for I := 1 to 120 do
  begin
    if (TaktReadUninstallString = '') and ((UninstallExe = '') or (not FileExists(UninstallExe))) then
    begin
      Result := True;
      Exit;
    end;
    Sleep(500);
  end;
end;

procedure TaktStopExe(const ExePath: String);
var
  ResultCode: Integer;
begin
  if FileExists(ExePath) then
    Exec('powershell.exe', '-NoProfile -Command "Get-Process | Where-Object { $_.Path -eq ''' + ExePath + ''' } | Stop-Process -Force"', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
end;

procedure TaktStopRunningApp;
var
  PrevDir: String;
begin
  TaktStopExe(ExpandConstant('{app}\{#MyAppExeName}'));
  PrevDir := TaktReadInstallLocation;
  if PrevDir <> '' then
    TaktStopExe(AddBackslash(PrevDir) + '{#MyAppExeName}');
end;

function TaktUninstallExisting: String;
var
  UninstallString: String;
  UninstallExe: String;
  ResultCode: Integer;
begin
  Result := '';
  UninstallString := TaktReadUninstallString;
  if UninstallString = '' then
    Exit;
  UninstallExe := TaktUninstallExePath(UninstallString);
  if (UninstallExe = '') or (not FileExists(UninstallExe)) then
  begin
    Result := '已安装版本的卸载程序不存在，无法先卸载再全新安装。';
    Exit;
  end;
  if not Exec(UninstallExe, '/VERYSILENT /NORESTART /SUPPRESSMSGBOXES', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
  begin
    Result := '无法启动已安装版本的卸载程序，安装已中止。';
    Exit;
  end;
  if ResultCode <> 0 then
  begin
    Result := '卸载已安装版本失败，安装已中止。';
    Exit;
  end;
  if not TaktWaitUntilUninstalled(UninstallExe) then
    Result := '卸载已安装版本超时，安装已中止。';
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  TaktStopRunningApp;
  Result := TaktUninstallExisting;
end;

function InitializeSetup: Boolean;
begin
  Result := True;
  if TaktPrerequisitesOk then
    Exit;
  SuppressibleMsgBox(TaktUnsupportedMessage, mbCriticalError, MB_OK, IDOK);
  Result := False;
end;
