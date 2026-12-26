#ifndef Payload
  #define Payload "..\artifacts\publish"
#endif
[Setup]
AppId={{D27C2F53-9096-4D47-993E-24D7A73B13DA}
AppName=Windows Test Program-WinTP
AppVersion=1.0.0
AppPublisher=UNSA-studio
AppPublisherURL=mailto:UNSA-studio@outlook.com
AppSupportURL=mailto:UNSA-studio@outlook.com
DisableWelcomePage=no
DefaultDirName={autopf}\UNSA-studio\WinTP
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
[Files]
Source: "{#Payload}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\Windows Test Program-WinTP"; Filename: "{app}\WinTP.exe"; IconFilename: "{app}\WinTP.exe"
Name: "{group}\Uninstall"; Filename: "{uninstallexe}"
[Messages]
WelcomeLabel2=This installer includes the .NET and Windows App SDK runtimes.%n%nDeveloper: UNSA-studio%nEmail: UNSA-studio@outlook.com%n%nRun WinTP as administrator.
