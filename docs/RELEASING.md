# 새 버전 내기

## 버전 번호

`주.부.수` (예: `0.2.0`)

| 자리 | 올리는 때 |
| ---- | --------- |
| 수 (`0.1.0` → `0.1.1`) | 버그 고침, Edge 버튼 ID 변경 대응 |
| 부 (`0.1.0` → `0.2.0`) | 기능 추가 |
| 주 (`0.x` → `1.0.0`) | 충분히 써 보고 안정됐다고 판단할 때 |

## 순서

1. 고칠 것을 커밋하고 `main` 에 푸시한다. Actions 빌드가 초록색인지 확인한다.
2. `CHANGELOG.md` 맨 위 `## [Unreleased]` 를 `## [0.2.0] - 2026-12-01` 처럼 바꾸고, 그 위에 빈 `## [Unreleased]` 를 다시 만든다. 커밋·푸시한다.
3. 스크립트를 실행한다.

   ```powershell
   powershell -ExecutionPolicy Bypass -File tools\release.ps1 0.2.0
   ```

   버전 번호를 csproj 에 쓰고, 커밋하고, `v0.2.0` 태그를 달아 푸시한다.
4. 약 2~3분 뒤 [Actions](https://github.com/sedatepace/edge-pdf-hotkeys/actions) 가 끝나면 [Releases](https://github.com/sedatepace/edge-pdf-hotkeys/releases) 에 아래 일곱 파일이 올라간다. Release 설명은 CHANGELOG 의 해당 버전 내용으로 채워진다.

   | 파일 | 내용 |
   | ---- | ---- |
   | `…-setup.exe` | 설치 프로그램(`packaging/EdgePdfHotkeys.iss`, Inno Setup) |
   | `…-portable-standalone.zip` | 포터블, 런타임 포함 |
   | `…-portable-lite.zip` | 포터블, .NET 8 Desktop Runtime 필요 |
   | `EdgePdfHotkeys-setup.exe` | 위 설치 프로그램과 같은 파일. 이름에 버전이 없다 |
   | `EdgePdfHotkeys-portable.zip` | 위 포터블(런타임 포함)과 같은 파일. 이름에 버전이 없다 |
   | `EdgePdfHotkeys.exe` | 받아서 바로 실행하는 EXE 하나(런타임 포함). 이름에 버전이 없다 |
   | `SHA256SUMS.txt` | 위 여섯 파일의 해시 |

   이름에 버전이 없는 세 파일은 README 의 바로 받기 링크(`releases/latest/download/<이름>`)가 쓴다. 이름을 바꾸면 README 링크가 끊긴다.

   파일은 `tools/package.ps1` 이 만든다. 로컬에서도 같은 스크립트로 `out/release` 에 만들어 볼 수 있다.
   Actions 는 Inno Setup 을 버전과 SHA256 을 고정해 받는다. Inno Setup 을 올릴 때는 `.github/actions/package/action.yml` 의 주소와 해시를 함께 바꾼다.

## 사용자에게 전달되는 방법

- 프로그램은 실행 30초 뒤, 그 뒤로 하루에 한 번 GitHub Releases 의 최신 버전을 확인한다.
- 새 버전이 있으면 설치할지 묻는 창이 뜨고, 트레이 메뉴에 **새 버전 vX.Y.Z 설치** 가 생긴다. 같은 버전으로는 실행 중 한 번만 묻는다.
- 사용자가 [확인] 을 누르면 같은 판(standalone/lite)의 zip 과 `SHA256SUMS.txt` 를 받아 해시를 확인하고,
  실행 중인 EXE 를 `.old` 로 바꾼 뒤 새 EXE 를 넣고 `--updated` 로 다시 시작한다. `.old` 는 새 프로세스가 지운다.
  실패하면 원래 EXE 로 되돌린다. EXE 폴더에 쓸 권한이 없으면 Release 페이지를 연다.
- **그래서 Release 에는 `…-standalone.zip`, `…-lite.zip` 으로 끝나는 zip 과 `SHA256SUMS.txt` 가 꼭 있어야 한다**(Actions 가 만든다). 프로그램은 zip 이름의 끝 글자로 파일을 고르므로 이 끝 글자를 바꾸면 이전 버전의 자동 업데이트가 끊긴다.
- 설치판도 같은 방식으로 EXE 만 바꾼다(설치 폴더가 사용자 폴더라 쓸 수 있다). 설치판은 standalone zip 을 받는다. 업데이트 뒤 설치된 앱 목록의 버전은 프로그램이 고친다.
- 포터블 표시 파일 `portable.txt` 는 업데이트가 건드리지 않는다.
- 저장소가 비공개인 동안에는 확인이 404 로 실패한다(로그인하지 않은 요청은 비공개 Release 를 볼 수 없음). 공개하면 동작한다.

## 업데이트 시험

로컬 서버로 가짜 Release 를 만들어 설치까지 시험할 수 있다.
`EDGEPDFHOTKEYS_UPDATE_API` 에 releases/latest 형식 JSON 주소를 넣고 `--install-update` 로 실행하면
확인 → 내려받기 → 검증 → 교체까지 하고 결과를 파일로 쓴다(다시 시작은 하지 않음).

```powershell
$env:EDGEPDFHOTKEYS_UPDATE_API = "http://127.0.0.1:8765/latest.json"
.\EdgePdfHotkeys.exe --install-update result.txt; Get-Content result.txt
```

확인만 시험하려면:

```powershell
# 다른 공개 저장소를 보게 해서 비교 로직을 시험한다
$env:EDGEPDFHOTKEYS_UPDATE_REPO = "FlaUI/FlaUI"
.\EdgePdfHotkeys.exe --check-update result.txt; Get-Content result.txt
```

## 잘못 올렸을 때

```powershell
gh release delete v0.2.0 --yes --cleanup-tag   # Release 와 원격 태그 삭제
git tag -d v0.2.0                              # 로컬 태그 삭제
```

이미 내려받은 사람이 있을 수 있으므로 같은 번호를 다시 쓰기보다 `0.2.1` 로 고쳐 내는 편이 안전하다.
