#ifndef Payload
  #define Payload "..\artifacts\publish"
#endif
#define AppDirName "Windows Test Program"
[Setup]
AppId={{D27C2F53-9096-4D47-993E-24D7A73B13DA}
AppName=Windows Test Program
AppVersion=1.0.0
AppPublisher=UNSA-Studio
AppPublisherURL=mailto:UNSA-Studio@outlook.com
AppSupportURL=mailto:UNSA-Studio@outlook.com
DisableWelcomePage=no
DefaultDirName={autopf}\UNSA-Studio\{#AppDirName}
DefaultGroupName=Windows Test Program
DisableProgramGroupPage=yes
VersionInfoVersion=1.0.0.0
UninstallDisplayIcon={app}\WinTP.exe
OutputDir=..\artifacts\installer
OutputBaseFilename=WinTP-Setup-x64
SetupIconFile=..\assets\app.ico
Compression=lzma2/fast
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
CloseApplications=yes
ShowLanguageDialog=yes
AppendDefaultDirName=no
UsePreviousAppDir=no
[Languages]
Name: "chinesesimplified"; MessagesFile: "Languages\ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"
Name: "winarp"; Description: "{cm:WinArpTask}"; GroupDescription: "{cm:AdditionalComponents}"
[Files]
Source: "{#Payload}\*"; DestDir: "{app}"; Excludes: "{#Payload}\WinARP.exe"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "{#Payload}\WinARP.exe"; DestDir: "{app}"; Flags: ignoreversion; Tasks: winarp
[Icons]
Name: "{group}\WinTP"; Filename: "{app}\WinTP.exe"; IconFilename: "{app}\WinTP.exe"
Name: "{group}\Windows Automatic Repair Program-WinARP"; Filename: "{app}\WinARP.exe"; IconFilename: "{app}\WinARP.exe"; Tasks: winarp
Name: "{group}\Uninstall Windows Test Program"; Filename: "{uninstallexe}"
Name: "{autodesktop}\WinTP"; Filename: "{app}\WinTP.exe"; IconFilename: "{app}\WinTP.exe"; Tasks: desktopicon
Name: "{autodesktop}\Windows Automatic Repair Program-WinARP"; Filename: "{app}\WinARP.exe"; IconFilename: "{app}\WinARP.exe"; Tasks: desktopicon winarp
[Run]
Filename: "{sys}\schtasks.exe"; Parameters: "/Create /TN ""UNSA-Studio WinARP"" /TR ""\""{app}\WinARP.exe\"" --watch"" /SC ONLOGON /RL HIGHEST /F"; Flags: runhidden; Tasks: winarp
Filename: "{app}\WinARP.exe"; Parameters: "--check"; Flags: nowait postinstall skipifsilent; Tasks: winarp
[UninstallDelete]
Type: filesandordirs; Name: "{app}"
[Messages]
english.WelcomeLabel2=This installer includes the .NET and Windows App SDK runtimes.%n%nDeveloper: UNSA-Studio%n%nWinTP will start as administrator.
chinesesimplified.WelcomeLabel2=本安装程序包含 .NET 和 Windows App SDK 运行时。%n%n开发者：UNSA-Studio%n%nWinTP 会以管理员身份启动。

[CustomMessages]
english.SelectParent=Select a parent folder for UNSA-Studio / Windows Test Program. You may also type a complete destination.
chinesesimplified.SelectParent=请选择安装父目录，将自动补齐 UNSA-Studio / Windows Test Program；也可手动输入完整路径。
english.WinArpTask=Also install WinARP (Windows Automatic Repair Program)
chinesesimplified.WinArpTask=同时安装 WinARP（Windows 自检修复程序）
english.AdditionalComponents=Additional components
chinesesimplified.AdditionalComponents=附加组件
english.MigrateBody=An older installation was found at:%n%n%1%n%nIt will be moved to:%n%n%2
chinesesimplified.MigrateBody=检测到旧版本安装：%n%n%1%n%n将迁移到新目录：%n%n%2

[Code]
function InstallationDestination(Parent: String): String;
begin
  Parent := RemoveBackslashUnlessRoot(Parent);
  if (CompareText(ExtractFileName(Parent), '{#AppDirName}') = 0) and
     (CompareText(ExtractFileName(ExtractFileDir(Parent)), 'UNSA-Studio') = 0) then
    Result := Parent
  else if CompareText(ExtractFileName(Parent), 'UNSA-Studio') = 0 then
    Result := AddBackslash(Parent) + '{#AppDirName}'
  else if CompareText(ExtractFileName(Parent), 'WinTP') = 0 then
    Result := AddBackslash(Parent) + '{#AppDirName}'
  else
    Result := AddBackslash(Parent) + 'UNSA-Studio\{#AppDirName}';
end;

procedure SelectInstallationParent(Sender: TObject);
var
  Parent: String;
begin
  Parent := WizardDirValue;
  if (CompareText(ExtractFileName(RemoveBackslashUnlessRoot(Parent)), '{#AppDirName}') = 0) and
     (CompareText(ExtractFileName(ExtractFileDir(RemoveBackslashUnlessRoot(Parent))), 'UNSA-Studio') = 0) then
    Parent := ExtractFileDir(ExtractFileDir(RemoveBackslashUnlessRoot(Parent)));
  if BrowseForFolder(CustomMessage('SelectParent'), Parent, False) then
    WizardForm.DirEdit.Text := InstallationDestination(Parent);
end;

function CopyTree(const Src, Dst: String): Boolean;
var
  FindRec: TFindRec;
  SrcPath, DstPath: String;
begin
  Result := True;
  if not ForceDirectories(Dst) then begin Result := False; Exit; end;
  if FindFirst(AddBackslash(Src) + '*', FindRec) then
  begin
    try
      repeat
        if (FindRec.Name <> '.') and (FindRec.Name <> '..') then
        begin
          SrcPath := AddBackslash(Src) + FindRec.Name;
          DstPath := AddBackslash(Dst) + FindRec.Name;
          if FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY <> 0 then
          begin
            if not CopyTree(SrcPath, DstPath) then begin Result := False; Exit; end;
          end
          else
          begin
            if FileExists(DstPath) then DeleteFile(DstPath);
            if not CopyFile(SrcPath, DstPath, False) then begin Result := False; Exit; end;
          end;
        end;
      until not FindNext(FindRec);
    finally
      FindClose(FindRec);
    end;
  end;
end;

function ReadPreviousInstallDir: String;
var
  S: String;
begin
  Result := '';
  if RegQueryStringValue(HKLM, 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{D27C2F53-9096-4D47-993E-24D7A73B13DA}_is1',
     'InstallLocation', S) then
    Result := RemoveBackslashUnlessRoot(S);
end;

function FindOldInstallDir: String;
var
  S: String;
begin
  Result := '';
  S := ReadPreviousInstallDir;
  if (S <> '') and FileExists(AddBackslash(S) + 'WinTP.exe') then begin Result := S; Exit; end;
  S := ExpandConstant('{autopf}\UNSA-Studio\WinTP');
  if FileExists(AddBackslash(S) + 'WinTP.exe') then begin Result := S; Exit; end;
  S := ExpandConstant('{autopf}\WinTP');
  if FileExists(AddBackslash(S) + 'WinTP.exe') then begin Result := S; Exit; end;
  S := ExpandConstant('{autopf}\UNSA-Studio\Windows Test Program-WinTP');
  if FileExists(AddBackslash(S) + 'WinTP.exe') then begin Result := S; Exit; end;
  S := ExtractFileDir(ExpandConstant('{app}')) + '\WinTP';
  if FileExists(AddBackslash(S) + 'WinTP.exe') then begin Result := S; Exit; end;
end;

procedure MigrateOldInstall;
var
  OldDir, NewDir: String;
begin
  OldDir := FindOldInstallDir;
  NewDir := ExpandConstant('{app}');
  if OldDir = '' then Exit;
  if CompareText(OldDir, NewDir) = 0 then Exit;
  if not DirExists(OldDir) then Exit;
  if not CopyTree(OldDir, NewDir) then
  begin
    if not WizardSilent then MsgBox('旧版本迁移失败，旧目录保留。', mbError, MB_OK);
    Exit;
  end;
  DelTree(OldDir, True, True, True);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssInstall then MigrateOldInstall;
end;

procedure InitializeWizard;
begin
  if InstallationDestination('D:\') <> 'D:\UNSA-Studio\Windows Test Program' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\Tools') <> 'D:\Tools\UNSA-Studio\Windows Test Program' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\UNSA-Studio') <> 'D:\UNSA-Studio\Windows Test Program' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\UNSA-Studio\Windows Test Program') <> 'D:\UNSA-Studio\Windows Test Program' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\WinTP') <> 'D:\WinTP\Windows Test Program' then RaiseException('Installer path rule failed');
  Log('WinTP installer destination rules passed');
  WizardForm.DirBrowseButton.OnClick := @SelectInstallationParent;
end;