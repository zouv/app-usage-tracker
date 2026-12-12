; AppUsageTracker per-user installer (Inno Setup 6).
; Build with: ISCC.exe /DMyVersion=<x.y.z> /DSourceDir=<unpack dir> /DOutputDir=<release dir> installer\AppUsageTracker.iss

#ifndef MyVersion
  #define MyVersion "0.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\dist\release\unpack"
#endif
#ifndef OutputDir
  #define OutputDir "..\dist\release"
#endif

[Setup]
AppId={{E3F3D6D2-561A-4C1D-A4B2-67E7B7B224DC}
AppName=AppUsageTracker
AppVersion={#MyVersion}
AppVerName=AppUsageTracker {#MyVersion}
AppPublisher=AppUsageTracker
DefaultDirName={localappdata}\Programs\AppUsageTracker
DefaultGroupName=AppUsageTracker
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir={#OutputDir}
OutputBaseFilename=AppUsageTracker_{#MyVersion}_x64-setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\AppUsageTracker.exe
SetupIconFile=..\src\AppUsageTracker\Assets\app.ico
VersionInfoVersion={#MyVersion}.0

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务："; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\AppUsageTracker"; Filename: "{app}\AppUsageTracker.exe"
Name: "{group}\卸载 AppUsageTracker"; Filename: "{uninstallexe}"
Name: "{userdesktop}\AppUsageTracker"; Filename: "{app}\AppUsageTracker.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\AppUsageTracker.exe"; Description: "启动 AppUsageTracker"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; User data lives in %AppData%\AppUsageTracker and is intentionally kept.
