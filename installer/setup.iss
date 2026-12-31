#ifndef MyAppVersion
  #define MyAppVersion "0.1.0"
#endif

[Setup]
AppId={{7F4B1C3D-9E2A-4D88-B5C1-8A3F4E2B9101}
AppName=IranFreeNet
AppVersion={#MyAppVersion}
AppPublisher=IranFreeNet Project
DefaultDirName={autopf}\IranFreeNet
DefaultGroupName=IranFreeNet
LicenseFile=..\LICENSE
OutputDir=..\dist
OutputBaseFilename=IranFreeNet-win-x64-setup
Compression=lzma2/ultra64
SolidCompression=yes
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\IranFreeNet"; Filename: "{app}\IranFreeNet.exe"
Name: "{autodesktop}\IranFreeNet"; Filename: "{app}\IranFreeNet.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\IranFreeNet.exe"; Description: "{cm:LaunchProgram,IranFreeNet}"; Flags: nowait postinstall skipifsilent
