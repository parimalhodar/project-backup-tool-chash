; ProjectBackupTool InnoSetup Script
; Compile with InnoSetup 6.0+

#define MyAppName "Project Backup Tool"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Your Company Name"
#define MyAppExeName "ProjectBackupTool.exe"
#define MyAppIcon "icons\icon.ico"

[Setup]
; Basic Setup Information
AppId={{8B4A2C3D-9E5F-4A7B-8C6D-1F2E3A4B5C6D}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=https://github.com/yourusername/ProjectBackupTool
AppSupportURL=https://github.com/yourusername/ProjectBackupTool/issues
AppUpdatesURL=https://github.com/yourusername/ProjectBackupTool/releases
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
Compression=lzma2/ultra64
SolidCompression=yes
OutputDir=.\installer
OutputBaseFilename={#MyAppName}_Setup_{#MyAppVersion}
SetupIconFile={#MyAppIcon}
WizardStyle=modern
WizardSizePercent=100
WizardResizable=no
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
; Main Application - SINGLE FILE EXECUTABLE
Source: "publish\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

; Icon files
Source: "{#MyAppIcon}"; DestDir: "{app}\icons"; Flags: ignoreversion

[Icons]
; Start Menu Shortcut
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; IconFilename: "{app}\icons\icon.ico"

; Desktop Shortcut (optional)
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; IconFilename: "{app}\icons\icon.ico"; Tasks: desktopicon

; Uninstall Shortcut
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"; IconFilename: "{app}\icons\icon.ico"

[Run]
; Run application after installation
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: postinstall nowait skipifsilent unchecked

[UninstallDelete]
; Clean up additional files
Type: filesandordirs; Name: "{app}"

[Code]
procedure InitializeWizard();
begin
  WizardForm.WelcomeLabel1.Caption := 'Welcome to ' + '{#MyAppName} Setup';
  WizardForm.WelcomeLabel2.Caption := 'This wizard will guide you through installing ' + '{#MyAppName} on your computer.' + #13#10 + #13#10 +
                                      'Click Next to continue, or Cancel to exit Setup.';
end;