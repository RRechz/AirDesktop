[Setup]
AppId={{5E1A3735-8592-4F1E-8432-15F5C21F9241}
AppName=AirDesktop
AppVersion=0.1.0
AppPublisher=BabelSoftware
DefaultDirName={autopf}\AirDesktop
DefaultGroupName=AirDesktop
AllowNoIcons=yes
; Kurulum dosyasının nereye çıkacağı ve adı
OutputDir=.
OutputBaseFilename=AirDesktop_Setup_v0.1.0
; SetupIconFile=Assets\StoreLogo.png
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Publish klasöründeki her şeyi tek seferde alıyoruz
Source: "bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "VC_redist.x64.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall

[Icons]
Name: "{group}\AirDesktop"; Filename: "{app}\AirDesktop.exe"
Name: "{autodesktop}\AirDesktop"; Filename: "{app}\AirDesktop.exe"; Tasks: desktopicon

[Run]
Filename: "{tmp}\VC_redist.x64.exe"; Parameters: "/install /quiet /norestart"; Check: VCRedistNeedsInstall; StatusMsg: "Gerekli sistem bileşenleri (Visual C++) yükleniyor..."
Filename: "{app}\AirDesktop.exe"; Description: "{cm:LaunchProgram,AirDesktop}"; Flags: nowait postinstall skipifsilent

[Code]
function VCRedistNeedsInstall: Boolean;
var
  Version: String;
begin
  // Kayıt defterinde (Registry) VC++ 2015-2022'nin olup olmadığını kontrol eder
  if RegQueryStringValue(HKEY_LOCAL_MACHINE, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Version', Version) then
    Result := False // Zaten yüklü
  else
    Result := True; // Yüklü değil, kurmalısın
end;