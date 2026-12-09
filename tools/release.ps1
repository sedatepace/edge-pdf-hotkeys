<#
새 버전을 낸다: 버전 번호 올리기 → 커밋 → 태그 → 푸시.
태그가 올라가면 GitHub Actions 가 EXE 를 빌드해 Release 로 올린다.

사용:  powershell -ExecutionPolicy Bypass -File tools\release.ps1 0.2.0
먼저 CHANGELOG.md 의 "## [Unreleased]" 를 "## [0.2.0] - 날짜" 로 바꿔 두어야 한다.
#>
param([Parameter(Mandatory)][string]$Version)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)

function Fail($msg) { Write-Host "중단: $msg" -ForegroundColor Red; exit 1 }

if ($Version -notmatch '^\d+\.\d+\.\d+$') { Fail "버전은 0.2.0 처럼 숫자 세 자리로 쓰세요." }
if ((git branch --show-current) -ne 'main') { Fail "main 브랜치에서 실행하세요." }
if (git status --porcelain) { Fail "커밋하지 않은 변경이 있습니다. 먼저 커밋하세요." }
git fetch -q origin
if ((git rev-parse HEAD) -ne (git rev-parse origin/main)) { Fail "origin/main 과 다릅니다. pull 또는 push 를 먼저 하세요." }
if (git tag -l "v$Version") { Fail "v$Version 태그가 이미 있습니다." }

$changelog = Get-Content CHANGELOG.md -Raw -Encoding UTF8
if ($changelog -notmatch "(?m)^## \[$([regex]::Escape($Version))\]") {
    Fail "CHANGELOG.md 에 '## [$Version] - 날짜' 항목이 없습니다. 바뀐 내용을 먼저 적으세요."
}

$csproj = 'src/EdgePdfHotkeys/EdgePdfHotkeys.csproj'
$text = Get-Content $csproj -Raw -Encoding UTF8
$new = $text -replace '<Version>[^<]+</Version>', "<Version>$Version</Version>"
[IO.File]::WriteAllText((Resolve-Path $csproj), $new, (New-Object Text.UTF8Encoding $false))

git add $csproj
git commit -q -m "v$Version 릴리스"
git tag -a "v$Version" -m "v$Version"
git push -q origin main "v$Version"

Write-Host "v$Version 태그를 올렸습니다. 빌드 진행 상황:" -ForegroundColor Green
Write-Host "  https://github.com/sedatepace/edge-pdf-hotkeys/actions"
Write-Host "끝나면 Release: https://github.com/sedatepace/edge-pdf-hotkeys/releases/tag/v$Version"
