#define AppName "SK nexilis Ochrona"
#define AppExe "Ochrona.exe"
#ifndef AppVersion
  #define AppVersion "2.0.0"
#endif

[Setup]
AppId={{9F3A7E52-8C41-4D2B-A6E0-71B4C3D95E22}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=SK nexilis
ArchitecturesAllowed=x86 x64
DefaultDirName={autopf}\SKnexilis\Ochrona
DefaultGroupName=SK nexilis
OutputDir=..\dist
OutputBaseFilename=Ochrona-Setup-{#AppVersion}-x86
PrivilegesRequired=admin
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=Ochrona.ico
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExe}

[Languages]
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"

[Tasks]
Name: "desktopicon"; Description: "Utwórz skrót na pulpicie"; GroupDescription: "Skróty:"
Name: "autostart"; Description: "Uruchamiaj Ochronę razem z Windows"; GroupDescription: "Opcje:"

[Files]
Source: "..\publish\Ochrona\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{group}\Ochrona"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\Ochrona"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon
Name: "{userstartup}\Ochrona"; Filename: "{app}\{#AppExe}"; Tasks: autostart

[Run]
Filename: "{app}\{#AppExe}"; Description: "Uruchom Ochronę"; Flags: nowait postinstall skipifsilent
