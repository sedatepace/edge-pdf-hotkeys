<#
Release 에 올릴 파일을 만든다. GitHub Actions 와 로컬에서 같은 스크립트를 쓴다.

  out/release/EdgePdfHotkeys-<v>-win-x64-setup.exe                설치 프로그램
  out/release/EdgePdfHotkeys-<v>-win-x64-portable-standalone.zip  포터블(런타임 포함)
  out/release/EdgePdfHotkeys-<v>-win-x64-portable-lite.zip        포터블(.NET 8 Desktop Runtime 필요)
  out/release/EdgePdfHotkeys-setup.exe                            위 설치 프로그램과 같은 파일(README 바로 받기 링크용, 이름 고정)
  out/release/EdgePdfHotkeys-portable.zip                         위 포터블(런타임 포함)과 같은 파일(이름 고정)
  out/release/EdgePdfHotkeys.exe                                  받아서 바로 실행하는 EXE 하나(런타임 포함, 이름 고정)
  out/release/SHA256SUMS.txt

zip 이름은 "-standalone.zip" / "-lite.zip" 으로 끝나야 한다. 프로그램의 자동 업데이트가 이 끝 글자로 파일을 고른다.

usage:  powershell -ExecutionPolicy Bypass -File tools\package.ps1 -Version 0.2.0 [-Iscc <ISCC.exe>] [-SkipInstaller]
#>
param(
    [string]$Version = '0.0.0-dev',
    [string]$Iscc = '',
    [switch]$SkipInstaller
)
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)

function Invoke-Checked([string]$what, [scriptblock]$cmd) {
    & $cmd
    if ($LASTEXITCODE -ne 0) { throw "$what failed (exit $LASTEXITCODE)" }
}

$out = Join-Path $PWD 'out'
$rel = Join-Path $out 'release'
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Force $rel | Out-Null

$proj = 'src/EdgePdfHotkeys'
Invoke-Checked 'publish standalone' { dotnet publish $proj -c Release -o "$out/standalone" "-p:Version=$Version" --nologo -v q }
Invoke-Checked 'publish lite' { dotnet publish $proj -c Release -o "$out/lite" "-p:Version=$Version" -p:SelfContained=false -p:EnableCompressionInSingleFile=false -p:Flavor=lite --nologo -v q }

# 포터블 zip: EXE + portable.txt(이 파일이 있으면 설정을 EXE 폴더에 둔다) + README + LICENSE
foreach ($kind in 'standalone', 'lite') {
    $stage = Join-Path $out "portable-$kind"
    New-Item -ItemType Directory -Force $stage | Out-Null
    Copy-Item "$out/$kind/EdgePdfHotkeys.exe", 'packaging/portable.txt', 'README.md', 'README.ko.md', 'README.ja.md', 'README.zh-CN.md', 'README.es.md', 'LICENSE', 'THIRD-PARTY-NOTICES.md' $stage
    Compress-Archive -Path "$stage/*" -DestinationPath (Join-Path $rel "EdgePdfHotkeys-$Version-win-x64-portable-$kind.zip")
}

# 설치 프로그램(Inno Setup)
if (-not $SkipInstaller) {
    if (-not $Iscc) {
        $found = Get-Command ISCC.exe -ErrorAction SilentlyContinue
        if ($found) { $Iscc = $found.Source }
        else {
            foreach ($ver in '7', '6') {
                foreach ($root in $env:ProgramFiles, ${env:ProgramFiles(x86)}, "$env:LOCALAPPDATA\Programs") {
                    $p = Join-Path $root "Inno Setup $ver\ISCC.exe"
                    if (-not $Iscc -and (Test-Path $p)) { $Iscc = $p }
                }
            }
        }
    }
    if (-not $Iscc -or -not (Test-Path $Iscc)) {
        throw 'Inno Setup (ISCC.exe) not found. Install it from https://jrsoftware.org/isdl.php, pass -Iscc <path>, or use -SkipInstaller.'
    }
    Invoke-Checked 'installer' { & $Iscc /Qp "/DAppVersion=$Version" "/DSourceDir=$out\standalone" "/DOutputDir=$rel" 'packaging\EdgePdfHotkeys.iss' }
}

# README 의 바로 받기 링크(releases/latest/download/<이름>)가 버전이 바뀌어도 끊기지 않도록
# 버전이 없는 이름으로도 한 벌 둔다. 이름이 "-standalone.zip" / "-lite.zip" 으로 끝나면 안 된다(자동 업데이트가 고르는 파일과 섞인다).
Copy-Item (Join-Path $rel "EdgePdfHotkeys-$Version-win-x64-portable-standalone.zip") (Join-Path $rel 'EdgePdfHotkeys-portable.zip')
$setup = Join-Path $rel "EdgePdfHotkeys-$Version-win-x64-setup.exe"
if (Test-Path $setup) { Copy-Item $setup (Join-Path $rel 'EdgePdfHotkeys-setup.exe') }
# 압축도 설치도 없이 받아서 바로 실행하는 EXE 하나(런타임 포함). 설정은 %APPDATA% 에 둔다.
Copy-Item "$out/standalone/EdgePdfHotkeys.exe" (Join-Path $rel 'EdgePdfHotkeys.exe')

# sha256sum -c 로 바로 검증되도록 LF 줄바꿈으로 쓴다
$sums = Get-ChildItem $rel -File | Where-Object { $_.Name -ne 'SHA256SUMS.txt' } | Sort-Object Name | ForEach-Object {
    "$((Get-FileHash $_.FullName -Algorithm SHA256).Hash.ToLower())  $($_.Name)`n"
}
[IO.File]::WriteAllText((Join-Path $rel 'SHA256SUMS.txt'), (-join $sums))

Get-ChildItem $rel | Select-Object Name, Length | Format-Table -AutoSize
