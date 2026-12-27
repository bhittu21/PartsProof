; Makes PartsProof-Setup.exe with Inno Setup 6. Build source\PartsProof.exe first.
[Setup]
AppId={{B1D2C0B4-6B0E-4B52-9C0C-2D7A5F0E9A11}
AppName=PartsProof
AppVersion=0.9.1
AppVerName=PartsProof 0.9.1 beta
AppPublisher=PartsProof
AppPublisherURL=https://github.com/bhittu21/PartsProof
AppMutex=PartsProofIsOpen
VersionInfoVersion=0.9.1.0
; For this user only, so no administrator password is needed.
PrivilegesRequired=lowest
DefaultDirName={autopf}\PartsProof
DisableWelcomePage=yes
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableReadyPage=no
WizardStyle=modern
SetupIconFile=..\source\app.ico
UninstallDisplayIcon={app}\PartsProof.exe
UninstallDisplayName=PartsProof
MinVersion=6.1sp1
OutputDir=..\out
OutputBaseFilename=PartsProof-Setup

[Files]
Source: "..\source\PartsProof.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "License.txt"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\PartsProof"; Filename: "{app}\PartsProof.exe"
Name: "{autodesktop}\PartsProof"; Filename: "{app}\PartsProof.exe"

[Run]
; shellexec lets Windows ask for permission when the program starts.
Filename: "{app}\PartsProof.exe"; Description: "Open PartsProof now"; Flags: postinstall nowait skipifsilent shellexec

[Code]
function InitializeSetup: Boolean;
var Error: Integer;
begin
  Result := IsDotNetInstalled(net4Client, 0);
  if not Result then
    if SuppressibleMsgBox('PartsProof needs a free Microsoft add-on called .NET Framework 4.' + #13#10 + 'Open the Microsoft download page now? Install it, then run this setup again.', mbConfirmation, MB_YESNO, IDNO) = IDYES then
      ShellExec('open', 'https://dotnet.microsoft.com/download/dotnet-framework', '', '', SW_SHOWNORMAL, ewNoWait, Error);
end;

{ Saved lists are kept unless the user says otherwise: without them, a later check has nothing to compare with. }
procedure CurUninstallStepChanged(Step: TUninstallStep);
var Folder: String;
begin
  Folder := ExpandConstant('{userdocs}\PartsProof Records');
  if (Step = usPostUninstall) and DirExists(Folder) then
    if SuppressibleMsgBox('PartsProof is removed.' + #13#10#13#10 + 'Do you also want to delete your saved parts lists? Choose No if a computer is still at the repair shop.', mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) = IDYES then
    begin
      DelTree(Folder + '\Before_*', False, True, False);
      DelTree(Folder + '\After_*', False, True, False);
      RemoveDir(Folder);
    end;
end;
