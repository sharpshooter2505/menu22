#define MyAppName "Sharpies Menu"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Sharpies"
#define MyAppExeName "SharpiesMenu.exe"
[Setup]
AppId={{B67A7D7E-2E81-4D38-9C8D-8A8B45F3A120}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\Sharpies Menu
DefaultGroupName=Sharpies Menu
OutputDir=Output
OutputBaseFilename=SharpiesMenuSetup
SetupIconFile=Assets\SharpiesMenu.ico
WizardImageFile=Assets\WizardImage.bmp
ArchitecturesInstallIn64BitMode=x64
ArchitecturesAllowed=x64
PrivilegesRequired=admin
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExeName}
[Tasks]
Name: "desktopicon"; Description: "Create a Desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked
[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\Sharpies Menu"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\Sharpies Menu"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch Sharpies Menu"; Flags: nowait postinstall skipifsilent
