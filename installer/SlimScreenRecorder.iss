; Inno Setup script for Slim Screen Recorder
; Build: run Inno Setup Compiler (ISCC.exe) from the repository root after
;        `dotnet publish src/SlimScreenRecorder.csproj -c Release -r win-x64 --self-contained true -o publish`
;        and after FFmpeg, the NVDA client DLL and the Licenses folder are in publish\.

#define MyAppName "Slim Screen Recorder"
#ifndef MyAppVersion
#define MyAppVersion "1.0.1"
#endif
#define MyAppPublisher "Clubgeek"
#define MyAppURL "https://github.com/GeorgyAliabyev/SlimScreenRecorder"
#define MyAppExeName "SlimScreenRecorder.exe"

[Setup]
AppId={{96d180b4-8a19-406f-83c6-56eb09b2b5d5}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=https://t.me/clubgeekru
AppSupportURL={#MyAppURL}/issues
AppUpdatesURL={#MyAppURL}/releases
VersionInfoVersion={#MyAppVersion}.0
VersionInfoCompany={#MyAppPublisher}
VersionInfoProductName={#MyAppName}
VersionInfoDescription={#MyAppName} Setup
DefaultDirName={autopf}\Slim Screen Recorder
DefaultGroupName=Slim Screen Recorder
DisableProgramGroupPage=yes
LicenseFile=..\LICENSE
OutputDir=..\dist
OutputBaseFilename=SlimScreenRecorder-{#MyAppVersion}-setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog commandline
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\Slim Screen Recorder"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,Slim Screen Recorder}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Slim Screen Recorder"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,Slim Screen Recorder}"; Flags: nowait postinstall skipifsilent
