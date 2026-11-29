#define AppName "SK nexilis Awizacje"
#define AppExe "Awizacje.exe"
#ifndef AppVersion
  #define AppVersion "2.0.0"
#endif

[Setup]
AppId={{6B1D2C4A-3E5F-4A70-9C1B-5A2E8F0D1A11}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=SK nexilis
ArchitecturesAllowed=x86 x64
DefaultDirName={autopf}\SKnexilis\Awizacje
DefaultGroupName=SK nexilis
OutputDir=..\dist
OutputBaseFilename=Awizacje-Setup-{#AppVersion}-x86
PrivilegesRequired=admin
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=Awizacje.ico
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExe}

[Languages]
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"

[Tasks]
Name: "desktopicon"; Description: "Utwórz skrót na pulpicie"; GroupDescription: "Skróty:"

[Files]
Source: "..\publish\Awizacje\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{group}\Awizacje"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\Awizacje"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "Uruchom Awizacje"; Flags: nowait postinstall skipifsilent
