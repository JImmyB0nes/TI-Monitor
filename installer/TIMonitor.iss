#define MyAppName "TI-Monitor"
#ifndef MyAppVersion
  #define MyAppVersion "0.0.0"
#endif
#ifndef MyAppNumericVersion
  #define MyAppNumericVersion "0.0.0"
#endif
#define MyAppPublisher "Randy Carter"
#define MyAppExeName "TIMonitor.exe"

[Setup]
AppId={{54D7D670-B279-49A9-A695-D7597FE9FC92}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
VersionInfoVersion={#MyAppNumericVersion}.0
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\TIMonitor
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\installer-out
OutputBaseFilename=TIMonitor-{#MyAppVersion}-Setup
SetupIconFile=..\TIMonitor.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
WizardStyle=modern
; Align with app single-instance mutex (App.xaml.cs prefers Global\TIMonitor_SingleInstance).
; Inno can declare only one AppMutex — Global\ matches the common case. If the app falls back
; to Local\ (UnauthorizedAccessException), CloseApplications still closes that instance.
AppMutex=Global\TIMonitor_SingleInstance
CloseApplications=yes

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Desktop-Verknüpfung erstellen"; GroupDescription: "Zusätzliche Optionen:"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} starten"; Flags: nowait postinstall skipifsilent
Filename: "{app}\{#MyAppExeName}"; Parameters: "--updated"; Flags: nowait skipifnotsilent
