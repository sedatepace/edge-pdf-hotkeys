# 04. 기술 스파이크 및 작업 계획서 (개발자 모자)

> 처음 기획할 때(2026-11-26) 쓴 문서입니다. 그 뒤 단축키(`1` 형광펜, `2` 펜, `3` 지우개), 설정 창, 새 버전 확인 등이 바뀌었습니다. 지금 동작은 [README](../../README.ko.md)를 보세요.

- 작성일: 2026-11-26
- 프로젝트명: Edge PDF Hotkeys
- 기술 스택: C# / .NET / WinForms 트레이(NotifyIcon) / FlaUI.UIA3 / Win32 RegisterHotKey, 단일 EXE 배포

---

## 1. 기술 위험 제거 (Spike / PoC)

- **검증할 기술**: Edge PDF 뷰어의 형광펜·지우개·펜 버튼이 UI Automation에 노출되고, 코드로 실행(Invoke/Toggle 등)되는가
- **검증 방법**:
  1. Accessibility Insights for Windows의 Live Inspect로 각 버튼의 Name, AutomationId, ControlType, 지원 Pattern을 기록
  2. `ref/` 폴더의 단일 진단 스크립트(PowerShell 또는 C# 콘솔)로 Edge 창의 UIA 트리를 출력하고, 세 버튼을 찾아 실행해 본다
- **통과 기준**: 세 버튼 모두 이름·ID로 찾을 수 있고, 코드로 실행했을 때 실제로 도구가 바뀐다
- **실패 시 대안 (Fallback)**:
  - 버튼은 찾지만 실행이 안 되면: 찾은 요소의 BoundingRectangle 중심을 클릭(좌표를 하드코딩하지 않고 UIA로 위치를 얻음)
  - 버튼이 아예 안 잡히면: Edge에 해당 도구 단축키가 있는지 조사 → 없으면 프로젝트 보류

### 검증 결과 (2026-11-26, 통과)
스크립트: `tools/dump-edge-uia.ps1`(트리 출력), `tools/toggle-test.ps1`(실행 시험). 창 클래스 `Chrome_WidgetWin_1`.

| 도구 | AutomationId | ControlType | Pattern | 코드 실행 결과 |
| ---- | ------------ | ----------- | ------- | -------------- |
| 형광펜 | `highlight` | Button | Toggle | 통과: 다른 도구 On → 형광펜 On |
| 지우개 | `erase` | Button | Toggle | 통과 |
| 펜(그리기) | `ink` | Button | Toggle | 통과 |
| 형광펜 색 메뉴 | `highlight-button-split` | Button | ExpandCollapse | 미시험(2차 색 바꾸기 후보) |
| 펜 속성 메뉴 | `ink-button-split` | Button | ExpandCollapse | 미시험 |

- 한 도구를 켜면 나머지는 자동으로 꺼진다.
- 주의: 이미 On인 도구에 Toggle하면 꺼진다 → ToggleState가 Off일 때만 Toggle한다.
- 이름(Name)은 한국어 UI 기준이라 언어마다 다를 수 있으므로 AutomationId로 찾는다.
- 좌표 클릭 대안은 필요 없음.

---

## 2. 개발 단계별 태스크 체크리스트 (순서 준수)

### Step A. 기반 공사 (Day 1)
- [ ] 프로젝트 스캐폴딩(.NET), 깃 저장소 초기화, GitHub 공개 저장소 생성
- [ ] 설정 파일(JSON): 도구별 단축키와 버튼 식별 정보
- [ ] 트레이 아이콘·메뉴(켜짐/꺼짐, 설정 파일 열기, 종료)

### Step B. 감지와 단축키 (Day 2~3)
- [ ] 앞 창이 Edge이고 PDF 뷰어인지 감지
- [ ] `Alt+1/2/3` 등록. Edge PDF가 아닐 때는 키를 원래 프로그램에 넘긴다(R3)

### Step C. 킬러 기능 (Day 4~5)
- [ ] UIA로 도구 버튼 찾아 실행, 못 찾으면 트레이 알림
- [ ] 여러 Edge 창·탭에서 활성 창 기준으로 동작 확인

### Step D. 패키징 및 도그푸딩 (Day 6~)
- [ ] 단일 EXE 빌드(관리자 권한 없이 실행 확인)
- [ ] 1주 실사용 후 GitHub Releases 업로드, README에 GIF
- [ ] 블로그·커뮤니티 소개 글
