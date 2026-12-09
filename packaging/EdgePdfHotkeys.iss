; Edge PDF Hotkeys 설치 프로그램 (Inno Setup 6 이상, 릴리스는 7.1.1 로 만든다)
;
; 빌드:  ISCC /DAppVersion=0.2.0 /DSourceDir=..\out\standalone /DOutputDir=..\out\release packaging\EdgePdfHotkeys.iss
; 보통은 tools\package.ps1 이 대신 부른다.
;
; - 관리자 권한 없이 현재 사용자에게만 설치한다(%LOCALAPPDATA%\Programs\EdgePdfHotkeys).
;   쓸 수 있는 폴더라서 프로그램의 자동 업데이트(EXE 교체)가 그대로 동작한다.
; - AppId 는 src/EdgePdfHotkeys/AppInfo.cs 의 InstallerAppId 와 같아야 한다. 바꾸지 않는다.

#define AppName "Edge PDF Hotkeys"
#define AppExe "EdgePdfHotkeys.exe"
#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif
#ifndef SourceDir
  #define SourceDir "..\out\standalone"
#endif
#ifndef OutputDir
  #define OutputDir "..\out\release"
#endif

[Setup]
AppId={{7B0E2C6A-5D43-4E8B-9F1A-3C2D6E8A4B15}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=sedatepace
AppPublisherURL=https://github.com/sedatepace/edge-pdf-hotkeys
AppSupportURL=https://github.com/sedatepace/edge-pdf-hotkeys/issues
AppUpdatesURL=https://github.com/sedatepace/edge-pdf-hotkeys/releases
DefaultDirName={localappdata}\Programs\EdgePdfHotkeys
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableReadyPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#OutputDir}
OutputBaseFilename=EdgePdfHotkeys-{#AppVersion}-win-x64-setup
SetupIconFile=..\src\EdgePdfHotkeys\app.ico
UninstallDisplayIcon={app}\{#AppExe}
UninstallDisplayName={#AppName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=no
ShowLanguageDialog=auto

[Languages]
; 설치 언어는 Windows 표시 언어를 따르고, 목록에 없으면 맨 위(영어)를 쓴다
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[CustomMessages]
korean.RunAtStartup=Windows 시작 시 자동으로 실행
english.RunAtStartup=Start automatically with Windows
korean.DeleteSettings=설정 파일도 지울까요?%n%n[아니요]를 누르면 단축키 설정이 남아 다음에 설치할 때 그대로 쓸 수 있습니다.
english.DeleteSettings=Delete your settings too?%n%nChoose No to keep your hotkey settings for a later install.
japanese.RunAtStartup=Windows の起動時に自動的に実行する
japanese.DeleteSettings=設定ファイルも削除しますか?%n%n[いいえ] を選ぶと、ホットキーの設定が残り、次にインストールしたときにそのまま使えます。
chinesesimplified.RunAtStartup=随 Windows 自动启动
chinesesimplified.DeleteSettings=要同时删除设置文件吗？%n%n选择“否”会保留快捷键设置，下次安装时可以继续使用。
spanish.RunAtStartup=Iniciar automáticamente con Windows
spanish.DeleteSettings=¿Quieres eliminar también tu configuración?%n%nElige No para conservar tus atajos para una instalación posterior.

[Tasks]
Name: "startup"; Description: "{cm:RunAtStartup}"
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "{#SourceDir}\{#AppExe}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion
Source: "..\THIRD-PARTY-NOTICES.md"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Registry]
; 프로그램의 "Windows 시작 시 실행"과 같은 값(Startup.cs)을 쓴다
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "EdgePdfHotkeys"; ValueData: """{app}\{#AppExe}"" --startup"; Tasks: startup

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; 자동 업데이트가 남길 수 있는 파일
Type: files; Name: "{app}\{#AppExe}.old"
Type: files; Name: "{app}\{#AppExe}.new"

[Code]
const
  RunKey = 'Software\Microsoft\Windows\CurrentVersion\Run';
  RunValue = 'EdgePdfHotkeys';

// 실행 중이면 EXE 를 바꾸거나 지울 수 없으므로 먼저 끝낸다
procedure StopApp();
var
  rc: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM {#AppExe}', '', SW_HIDE, ewWaitUntilTerminated, rc);
  Sleep(500);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  StopApp();
  Result := '';
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  cmd: String;
  dir: String;
begin
  if CurUninstallStep = usUninstall then
  begin
    StopApp();
    // 설치 폴더를 가리키는 시작 프로그램 등록만 지운다(다른 폴더의 포터블 등록은 남긴다)
    if RegQueryStringValue(HKCU, RunKey, RunValue, cmd) then
      if Pos(Lowercase(ExpandConstant('{app}\')), Lowercase(cmd)) > 0 then
        RegDeleteValue(HKCU, RunKey, RunValue);
  end;

  if CurUninstallStep = usPostUninstall then
  begin
    dir := ExpandConstant('{userappdata}\EdgePdfHotkeys');
    if DirExists(dir) and not UninstallSilent() then
      if MsgBox(CustomMessage('DeleteSettings'), mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
        DelTree(dir, True, True, True);
  end;
end;
