#ifndef Payload
  #define Payload "..\artifacts\publish"
#endif
[Setup]
AppId={{D27C2F53-9096-4D47-993E-24D7A73B13DA}
AppName=Windows Test Program-WinTP
AppVersion=1.0.0
AppPublisher=UNSA-Studio
AppPublisherURL=mailto:UNSA-Studio@outlook.com
AppSupportURL=mailto:UNSA-Studio@outlook.com
DisableWelcomePage=no
DefaultDirName={autopf}\UNSA-Studio\WinTP
DefaultGroupName=Windows Test Program-WinTP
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
[Languages]
Name: "chinesesimplified"; MessagesFile: "Languages/ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"
[Files]
Source: "{#Payload}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\Windows Test Program-WinTP"; Filename: "{app}\WinTP.exe"; IconFilename: "{app}\WinTP.exe"
Name: "{group}\Uninstall"; Filename: "{uninstallexe}"
[Messages]
english.WelcomeLabel2=This installer includes the .NET and Windows App SDK runtimes.%n%nDeveloper: UNSA-Studio%nEmail: UNSA-Studio@outlook.com%n%nRun WinTP as administrator.

chinesesimplified.WelcomeLabel2=本安装程序包含 .NET 和 Windows App SDK 运行时。%n%n开发者：UNSA-Studio%n%n请以管理员身份运行 WinTP。

[CustomMessages]
english.SelectParent=Select a parent folder for UNSA-Studio / WinTP. You may also type a complete destination.
chinesesimplified.SelectParent=请选择安装父目录，将自动补齐 UNSA-Studio / WinTP；也可手动输入完整路径。

[Code]
function InstallationDestination(Parent: String): String;
begin
  Parent := RemoveBackslashUnlessRoot(Parent);
  if (CompareText(ExtractFileName(Parent), 'WinTP') = 0) and
     (CompareText(ExtractFileName(ExtractFileDir(Parent)), 'UNSA-Studio') = 0) then
    Result := Parent
  else if CompareText(ExtractFileName(Parent), 'UNSA-Studio') = 0 then
    Result := AddBackslash(Parent) + 'WinTP'
  else
    Result := AddBackslash(Parent) + 'UNSA-Studio\WinTP';
end;

procedure SelectInstallationParent(Sender: TObject);
var
  Parent: String;
begin
  Parent := WizardDirValue;
  if (CompareText(ExtractFileName(RemoveBackslashUnlessRoot(Parent)), 'WinTP') = 0) and
     (CompareText(ExtractFileName(ExtractFileDir(RemoveBackslashUnlessRoot(Parent))), 'UNSA-Studio') = 0) then
    Parent := ExtractFileDir(ExtractFileDir(RemoveBackslashUnlessRoot(Parent)));
  if BrowseForFolder(CustomMessage('SelectParent'), Parent, False) then
    WizardForm.DirEdit.Text := InstallationDestination(Parent);
end;

procedure InitializeWizard;
begin
  if InstallationDestination('D:\') <> 'D:\UNSA-Studio\WinTP' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\Tools') <> 'D:\Tools\UNSA-Studio\WinTP' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\UNSA-Studio') <> 'D:\UNSA-Studio\WinTP' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\UNSA-Studio\WinTP') <> 'D:\UNSA-Studio\WinTP' then RaiseException('Installer path rule failed');
  if InstallationDestination('D:\应用 程序') <> 'D:\应用 程序\UNSA-Studio\WinTP' then RaiseException('Installer path rule failed');
  Log('WinTP installer destination rules passed');
  WizardForm.DirBrowseButton.OnClick := @SelectInstallationParent;
end;
