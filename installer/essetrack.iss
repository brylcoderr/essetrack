; Inno Setup script for EsseTrack installer
; Edit AppVersion, AppPublisher, and SetupIconFile as needed
[Setup]
AppId={{E7290BA1-CDA2-4FCC-9356-36CF8C8E0FFC}}
AppName=EsseTrack
AppVersion=1.0.0
AppPublisher=EsseTrack Team
DefaultDirName={pf}\EsseTrack
DefaultGroupName=EsseTrack
DisableProgramGroupPage=no
Compression=lzma2/ultra64
SolidCompression=yes
OutputDir=output
OutputBaseFilename=EsseTrackInstaller
SetupIconFile=..\Assets\EsseTrack.ico
DisableDirPage=no
PrivilegesRequired=admin

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop icon"; GroupDescription: "Additional icons:"; Flags: unchecked

[Dirs]
; Ensure installed app folder is writable by standard users so the app can create logs/DBs
Name: "{app}"; Permissions: users-modify

[Files]
; Copy entire publish folder contents into the Program Files install folder
Source: "..\publish_output\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\EsseTrack"; Filename: "{app}\Front_essetrack.exe"
Name: "{userdesktop}\EsseTrack"; Filename: "{app}\Front_essetrack.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\Front_essetrack.exe"; Description: "Launch EsseTrack"; Flags: nowait postinstall skipifsilent

; Optional: uninstall won't remove user settings saved in user profile
[UninstallDelete]
Type: filesandordirs; Name: "{app}\Assets"

