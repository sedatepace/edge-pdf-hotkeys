<p align="center">
  <img src="design/icons/icon-4-final.png" width="96" alt="Edge PDF Hotkeys 아이콘">
</p>

<h1 align="center">Edge PDF Hotkeys</h1>

<p align="center">
  <a href="README.md">English</a> · <b>한국어</b> · <a href="README.ja.md">日本語</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.es.md">Español</a>
</p>

<p align="center">
  Microsoft Edge 로 PDF 를 읽다가 마우스로 도구를 고르지 말고, <b>숫자 키 하나</b>로 바꾸세요.
</p>

<p align="center">
  <a href="https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe"><b>⬇ 다운로드 (설치 프로그램)</b></a> ·
  <a href="#사용법">사용법</a> ·
  <a href="#문제-해결">문제 해결</a>
</p>

---

| 키 | 도구 | 같은 키를 한 번 더 |
| :-: | ---- | ------------------ |
| `1` | 형광펜 | 색 메뉴 열기 → 한 번 더 누르면 닫기 |
| `2` | 펜 | 색·속성 메뉴 열기 → 한 번 더 누르면 닫기 |
| `3` | 지우개 | — |

메뉴가 열려 있을 때 다른 도구의 키를 누르면 메뉴가 닫히고 그 도구로 넘어갑니다.

- **설치해도, 설치하지 않아도 됨** — 설치 프로그램으로 한 번에 깔거나, EXE 하나만 받아 바로 실행합니다. 어느 쪽이든 시스템 트레이에 상주합니다.
- **Edge PDF 뷰어에서만 동작** — Edge 가 아닌 프로그램에서는 키를 건드리지 않습니다. Edge 의 일반 웹페이지에서는 누른 숫자 키를 그대로 다시 전달합니다.
- **입력 칸은 건드리지 않음** — 주소창·검색창처럼 글자를 입력하는 곳에 커서가 있으면 숫자를 그대로 전달합니다.
- **키 입력을 기록하지 않음** — Edge 창이 맨 앞에 있을 때만 정해 둔 단축키를 Windows 에 등록하고, 다른 키는 보지 않습니다.
- **좌표 클릭이 아님** — Windows UI Automation 으로 도구 버튼을 ID 로 찾아 누르기 때문에 창 크기나 화면 배율에 맞춰 좌표를 잡을 필요가 없습니다.
- **관리자 권한 필요 없음** — 현재 사용자에게만 설치하고 실행합니다.
- **밖으로 보내지 않음** — PDF 내용, 설정, 사용 기록을 어디에도 보내지 않습니다. 인터넷은 GitHub 에서 새 버전을 확인하고 내려받을 때만 씁니다(끌 수 있음).

> 프로그램 화면은 한국어, 영어, 일본어, 중국어(간체), 스페인어로 나옵니다. Windows 표시 언어를 따르고, 설정 창에서 바꿀 수 있습니다.

## 요구 사항

- Windows 10 / 11 (x64)
- Microsoft Edge (내장 PDF 뷰어)

## 설치

아래 링크를 누르면 최신 버전을 바로 받습니다. 잘 모르겠으면 **설치 프로그램**을 받으세요.

| 받기 | 크기 | 설명 |
| ---- | ---- | ---- |
| **[⬇ 설치 프로그램 받기](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe)** | 약 65MB | **대부분 이것.** 실행하면 설치되고, 시작 메뉴 등록과 Windows 시작 시 실행까지 한 번에 켭니다. |
| [⬇ 바로 실행 EXE 받기](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys.exe) | 약 70MB | 설치도 압축 풀기도 없이, 받은 파일을 두 번 누르면 바로 실행됩니다. 설정은 `%APPDATA%\EdgePdfHotkeys` 에 둡니다. |
| [⬇ 포터블 받기](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-portable.zip) | 약 65MB | 설치하지 않고 씁니다. 압축을 푼 폴더에 설정까지 함께 둡니다. |

[.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) 이 이미 있어 약 1MB 짜리 경량 포터블(`…-portable-lite.zip`)을 쓰고 싶거나 이전 버전이 필요하면 [Releases](https://github.com/sedatepace/edge-pdf-hotkeys/releases) 에서 받습니다. 파일이 65MB 가 넘는 것은 .NET 실행 환경을 함께 담아 따로 설치할 것이 없게 했기 때문입니다.

처음이라면: **설치 프로그램**을 받아 실행 → 설치가 끝나면 열리는 설정 창을 닫기 → Edge 에서 PDF 를 열고 키보드 위쪽 숫자 줄의 `1` `2` `3` 을 눌러 보세요.

코드 서명이 없는 개인 프로젝트라서 받을 때 브라우저가, 처음 실행할 때 Windows 가 경고를 띄울 수 있습니다. [아래 안내](#경고가-뜰-때)를 보세요.

### 설치판

1. 받은 `EdgePdfHotkeys-setup.exe` 를 실행합니다. 관리자 권한을 묻지 않습니다.
2. **Windows 시작 시 자동으로 실행**은 기본으로 체크돼 있습니다. 원하지 않으면 풀고 **설치**를 누릅니다.
3. 설치가 끝나면 프로그램이 켜집니다. 처음 설치했다면 설정 창이 한 번 열립니다.

설치 위치는 `%LOCALAPPDATA%\Programs\EdgePdfHotkeys`, 설정은 `%APPDATA%\EdgePdfHotkeys` 입니다.

### 바로 실행 EXE

받은 `EdgePdfHotkeys.exe` 를 두 번 누르면 실행됩니다. 처음 실행하면 설정 창이 한 번 열립니다.

계속 쓸 생각이면 지우지 않을 폴더(예: `문서`)로 옮긴 뒤 실행하세요. **Windows 시작 시 실행**을 켜 두고 **다운로드** 폴더의 파일을 지우면 자동 실행도 함께 멈춥니다.

### 포터블

1. zip 을 원하는 폴더(예: `문서\EdgePdfHotkeys`, USB)에 풉니다.
2. `EdgePdfHotkeys.exe` 를 실행합니다. 처음 실행하면 설정 창이 한 번 열립니다.

같은 폴더의 `portable.txt` 가 포터블 표시입니다. 이 파일이 있으면 설정(`settings.json`)을 EXE 옆에 저장하므로 폴더째 옮겨도 설정이 따라갑니다.

어느 쪽이든 실행하면 작업 표시줄 오른쪽 아래 트레이에 아이콘(노랑·회색 막대 3개)이 나타납니다. 보이지 않으면 시계 왼쪽의 `^` 를 눌러 숨겨진 아이콘을 확인하세요.

### 경고가 뜰 때

코드 서명 인증서가 없는 개인 프로젝트라서 경고가 두 번 뜰 수 있습니다. 이 저장소의 링크에서 받은 파일이 맞을 때만 계속하고, 다른 곳에서 받은 파일이라면 실행하지 마세요.

- **받을 때** — 브라우저가 "일반적으로 다운로드되지 않는 파일"이라며 막으면 다운로드 목록에서 그 파일의 `…` → **유지**를 고릅니다. 문구와 버튼 이름은 브라우저와 버전에 따라 다릅니다.
- **처음 실행할 때** — 파란 "Windows의 PC 보호" 창이 뜨면 **추가 정보 → 실행**을 누릅니다.

받은 파일이 Release 에 올라간 것과 같은지 확인하려면, 아래 명령으로 나온 값이 [SHA256SUMS.txt](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/SHA256SUMS.txt) 에서 같은 파일 이름 줄의 값과 같은지 봅니다(대소문자는 달라도 됩니다).

```powershell
Get-FileHash .\EdgePdfHotkeys-setup.exe -Algorithm SHA256
```

Release 파일은 개인 PC 가 아니라 [GitHub Actions](https://github.com/sedatepace/edge-pdf-hotkeys/actions) 가 이 저장소의 코드로 직접 빌드해서 올립니다.

## 사용법

<p align="center">
  <img src="design/promo/toolbar-guide.png" width="640" alt="Edge PDF 도구 막대에서 숫자 키마다 눌리는 버튼 표시">
</p>

1. Edge 에서 PDF 파일을 엽니다.
2. 그리기 도구 막대가 보이는 상태에서 `1` `2` `3` 을 누릅니다.

트레이 아이콘을 **오른쪽 클릭**하면 다음 메뉴가 있습니다.

| 메뉴 | 설명 |
| ---- | ---- |
| 사용 중 | 체크를 풀면 잠시 꺼 둡니다 |
| 설정… | 설정 창을 엽니다. 트레이 아이콘을 두 번 눌러도 열립니다 |
| 설정 파일 열기 | 설정 파일을 메모장으로 엽니다(버튼 ID 같은 고급 항목) |
| 설정 다시 읽기 | 설정 파일을 직접 고친 뒤 누르면 바로 적용됩니다 |
| Windows 시작 시 실행 | 체크하면 컴퓨터를 켜고 로그인할 때 자동으로 실행됩니다 |
| 업데이트 확인 | 새 버전이 있는지 바로 확인합니다 |
| 정보 | 버전, 지금 쓰는 단축키, 라이선스, 소스 코드·릴리스 노트 링크를 보여 줍니다 |
| 다시 시작 / 종료 | 프로그램을 껐다 켜거나 끝냅니다 |

### 설정 창

- **단축키** — 칸을 누른 뒤 쓸 키를 누르면 바뀝니다. **기본값으로 되돌리기**로 `1` `2` `3` 으로 돌아갑니다.
- **Windows 시작 시 실행**, **새 버전 알림** — 스위치로 켜고 끕니다.
- **언어** — 프로그램 화면의 언어를 고릅니다. 기본은 Windows 를 따릅니다. 바꾸고 저장하면 프로그램을 다시 시작합니다.
- **저장**을 누르면 바로 적용됩니다. **저장하고 다시 시작**은 저장한 뒤 프로그램을 껐다 켭니다.

EXE 를 다른 폴더로 옮기면, 다음에 실행할 때 Windows 시작 시 실행 등록을 새 위치로 고칩니다.

### 설정 파일 직접 고치기

보통은 설정 창으로 충분합니다. 설정 파일 위치는 설치판과 바로 실행 EXE 가 `%APPDATA%\EdgePdfHotkeys\settings.json`, 포터블이 EXE 와 같은 폴더의 `settings.json` 입니다.

```json
{
  "CheckForUpdates": true,
  "Language": "auto",
  "Hotkeys": [
    { "Name": "Highlighter", "Keys": "1", "AutomationId": "highlight", "MenuAutomationId": "highlight-button-split" },
    { "Name": "Pen",         "Keys": "2", "AutomationId": "ink",       "MenuAutomationId": "ink-button-split" },
    { "Name": "Eraser",      "Keys": "3", "AutomationId": "erase",     "MenuAutomationId": null }
  ]
}
```

- `Name` — 단축키에 직접 붙이는 이름입니다. 기본 이름 그대로 두면 프로그램이 화면 언어에 맞는 이름으로 보여 줍니다.
- `Keys` — `1`, `F2`, `Alt+1`, `Ctrl+Shift+H` 처럼 씁니다. `1` 은 키보드 위쪽 숫자 줄의 키이고, 오른쪽 숫자 패드는 `NumPad1` 로 씁니다.
- `AutomationId` — 누를 Edge 도구 버튼의 ID 입니다. 보통은 고칠 필요가 없습니다.
- `MenuAutomationId` — 같은 키를 다시 눌렀을 때 열 메뉴 버튼의 ID 입니다. `null` 이면 아무것도 하지 않습니다.
- `CheckForUpdates` — `false` 로 하면 새 버전 확인을 하지 않습니다.
- `Language` — 화면 언어입니다. `auto`(Windows 를 따름), `en`, `ko`, `ja`, `zh-CN`, `es` 중 하나를 씁니다.

고친 뒤 트레이 메뉴에서 **설정 다시 읽기**를 누르세요. 파일을 지우면 다음 실행 때 기본값으로 다시 만들어집니다.

## 업데이트

새 버전이 나오면 설치할지 묻는 창이 뜹니다. 설치판, 바로 실행 EXE, 포터블 모두 같은 방식입니다.

1. **확인**을 누릅니다. **취소**를 눌렀다면 나중에 트레이 메뉴의 **새 버전 vX.Y.Z 설치**에서 할 수 있습니다.
2. 새 버전을 내려받아 `SHA256SUMS.txt` 와 대조한 뒤 실행 파일을 바꾸고 다시 시작합니다. 설정은 그대로 남습니다.
3. 해시가 맞지 않거나 도중에 실패하면 설치하지 않고 원래 파일을 그대로 둡니다.

`Program Files` 처럼 쓸 권한이 없는 폴더에 EXE 를 두었다면 자동 설치 대신 다운로드 페이지가 열립니다.
그때는 새 파일을 받아 트레이 메뉴에서 **종료**한 뒤 `EdgePdfHotkeys.exe` 를 덮어쓰세요.
설치판은 새 `EdgePdfHotkeys-setup.exe` 를 받아 다시 설치해도 됩니다. 설정은 그대로 남습니다.

새 버전 확인은 GitHub 에 최신 버전 정보를 요청하는 것이 전부입니다. 요청에는 프로그램 이름과 버전만 담기고, PDF 내용이나 설정은 보내지 않습니다.
끄려면 설정 창에서 **새 버전 알림**을 끄거나 설정 파일의 `CheckForUpdates` 를 `false` 로 바꾸세요. 바뀐 내용은 [CHANGELOG](CHANGELOG.md) 에 있습니다.

## 문제 해결

**키를 눌러도 도구가 안 바뀝니다**
- Edge 창이 맨 앞에 있고, PDF 탭이 열려 있고, 그리기 도구 막대가 보이는지 확인하세요.
- 트레이 메뉴의 **사용 중**에 체크가 되어 있는지 확인하세요.
- 키보드 위쪽 숫자 줄의 키를 눌렀는지 확인하세요. 기본 설정에서는 오른쪽 숫자 패드가 동작하지 않습니다.
- 그래도 안 되면 Edge 업데이트로 도구 막대가 바뀌었을 수 있습니다. 트레이 메뉴의 **업데이트 확인**으로 새 버전이 있는지 보고, 없으면 Edge 버전(주소창에 `edge://version`)을 적어 [이슈](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose)로 알려 주세요.

**숫자가 입력되지 않습니다**
- 숫자가 들어가야 하는 곳에서 안 들어가면 [이슈](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose)로 알려 주세요. 잠시 쓰지 않을 때는 트레이 메뉴에서 **사용 중**을 끄면 됩니다.

**"다른 프로그램이 쓰고 있는 단축키" 알림이 뜹니다**
- 다른 프로그램이 같은 키를 먼저 등록한 것입니다. 설정 창에서 다른 키로 바꾸세요.

## 지우기

**설치판** — Windows 설정 → 앱 → 설치된 앱에서 **Edge PDF Hotkeys** 를 제거합니다. 시작 프로그램 등록도 함께 지워지고, 설정 파일을 지울지는 제거할 때 묻습니다.

**포터블 · 바로 실행 EXE**

1. 트레이 메뉴에서 **Windows 시작 시 실행** 체크를 풉니다.
2. **종료** 후 압축을 푼 폴더(바로 실행 EXE 는 그 파일)를 지웁니다.
3. 바로 실행 EXE 를 썼다면 설정 폴더 `%APPDATA%\EdgePdfHotkeys` 도 지웁니다.

레지스트리에 쓰는 것은 시작 프로그램 등록(`HKCU\Software\Microsoft\Windows\CurrentVersion\Run\EdgePdfHotkeys`) 하나뿐입니다. 업데이트가 도중에 실패했다면 임시 폴더 `%TEMP%\EdgePdfHotkeys-update` 가 남을 수 있으며 지워도 됩니다.

## 직접 빌드하기

[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) 가 필요합니다.

```powershell
dotnet publish src/EdgePdfHotkeys -c Release -o dist
```

Release 와 같은 파일(설치 프로그램, 바로 실행 EXE, 포터블 zip, `SHA256SUMS.txt`)을 만들려면 [Inno Setup](https://jrsoftware.org/isdl.php) 을 설치하고 다음을 실행합니다. 결과는 `out/release` 에 생깁니다.

```powershell
powershell -ExecutionPolicy Bypass -File tools\package.ps1 -Version 0.1.0
```

| 폴더 | 내용 |
| ---- | ---- |
| `src/EdgePdfHotkeys/` | 프로그램 코드 (C# / WinForms / [FlaUI](https://github.com/FlaUI/FlaUI)) |
| `tools/` | Edge 도구 막대의 버튼 ID 를 확인하는 진단 스크립트 `dump-edge-uia.ps1`, 배포 파일을 만드는 `package.ps1` |
| `packaging/` | 설치 프로그램 스크립트(Inno Setup), 포터블 표시 파일 |
| `design/icons/` | 아이콘 원본과 생성 스크립트 |
| `design/promo/` | README 와 소개용 이미지 |
| `docs/planning/` | 처음 기획할 때 쓴 문서 |
| `docs/RELEASING.md` | 새 버전을 내는 순서 |

## 라이선스

[MIT](LICENSE) © 2026 sedatepace

함께 배포하는 오픈소스(FlaUI 등)의 라이선스는 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) 에 있습니다.

이 프로젝트는 Microsoft 와 관계없는 비공식 개인 프로젝트입니다. Microsoft, Windows, Microsoft Edge 는 Microsoft Corporation 의 상표입니다.
