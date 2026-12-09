using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;

namespace EdgePdfHotkeys;

/// <summary>
/// 새 버전을 내려받아 실행 파일을 바꾼다.
/// 1) 지금 판(standalone/lite)에 맞는 zip 과 SHA256SUMS.txt 를 받는다
/// 2) 해시가 맞지 않으면 설치하지 않는다
/// 3) 실행 중인 EXE 를 .old 로 이름을 바꾸고 새 EXE 를 그 자리에 둔다(실패하면 되돌린다)
/// 4) 새 EXE 를 --updated 로 실행하고 지금 프로세스는 끝낸다. .old 는 새 프로세스가 지운다.
/// </summary>
public static class Updater
{
    public const string UpdatedArg = "--updated";
    /// <summary>메뉴·설정 창에서 "다시 시작"을 눌러 새로 뜬 프로세스에 붙는 인자.</summary>
    public const string RestartedArg = "--restarted";
    private const string ExeName = "EdgePdfHotkeys.exe";

    public static string ExePath => Environment.ProcessPath ?? Application.ExecutablePath;
    private static string OldPath => ExePath + ".old";

    /// <summary>지난 업데이트에서 남은 .old 파일을 지운다. 이전 프로세스가 아직 닫히는 중일 수 있어 몇 번 시도한다.</summary>
    public static void CleanupOld()
    {
        for (var i = 0; i < 10 && File.Exists(OldPath); i++)
        {
            try { File.Delete(OldPath); }
            catch { Thread.Sleep(300); }
        }
    }

    /// <summary>EXE 가 있는 폴더에 쓸 수 있는가(Program Files 등이면 false).</summary>
    public static bool CanWriteExeFolder()
    {
        try
        {
            var probe = Path.Combine(Path.GetDirectoryName(ExePath)!, $".write-test-{Guid.NewGuid():N}");
            File.WriteAllText(probe, "");
            File.Delete(probe);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static async Task InstallAsync(UpdateInfo info, CancellationToken ct = default)
    {
        var suffix = $"-{UpdateChecker.Flavor}.zip";
        var zipName = info.Assets.Keys.FirstOrDefault(n => n.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException(L.T("update.noFlavor", UpdateChecker.Flavor));
        if (!info.Assets.TryGetValue("SHA256SUMS.txt", out var sumsUrl))
            throw new InvalidOperationException(L.T("update.noSums"));

        var work = Path.Combine(Path.GetTempPath(), "EdgePdfHotkeys-update", info.Latest.ToString(3));
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        Directory.CreateDirectory(work);

        // 1) 내려받기
        var zipPath = Path.Combine(work, zipName);
        await using (var src = await UpdateChecker.Http.GetStreamAsync(info.Assets[zipName], ct))
        await using (var dst = File.Create(zipPath))
            await src.CopyToAsync(dst, ct);
        var sums = await UpdateChecker.Http.GetStringAsync(sumsUrl, ct);

        // 2) 해시 검증
        var expected = sums.Split('\n')
            .Select(l => l.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries))
            .FirstOrDefault(p => p.Length == 2 && p[1].Trim().TrimStart('*') == zipName)?[0];
        if (expected == null) throw new InvalidOperationException(L.T("update.noEntry", zipName));
        string actual;
        await using (var fs = File.OpenRead(zipPath))
            actual = Convert.ToHexString(await SHA256.HashDataAsync(fs, ct)).ToLowerInvariant();
        if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException(L.T("update.hash"));

        // 3) 압축 풀기
        var extracted = Path.Combine(work, "x");
        ZipFile.ExtractToDirectory(zipPath, extracted);
        var newExe = Path.Combine(extracted, ExeName);
        if (!File.Exists(newExe)) throw new InvalidOperationException(L.T("update.noExe", ExeName));

        // 4) 교체. 실행 중인 EXE 는 지울 수 없지만 이름은 바꿀 수 있다
        var staged = ExePath + ".new";
        File.Copy(newExe, staged, overwrite: true); // 같은 폴더에 먼저 복사해 두면 마지막 이동이 거의 실패하지 않는다
        if (File.Exists(OldPath)) File.Delete(OldPath);
        File.Move(ExePath, OldPath);
        try
        {
            File.Move(staged, ExePath);
        }
        catch
        {
            File.Move(OldPath, ExePath); // 되돌리기
            throw;
        }

        try { Directory.Delete(work, recursive: true); } catch { /* 임시 폴더는 남아도 된다 */ }
    }

    /// <summary>바뀐 EXE 를 실행한다. 호출한 쪽은 바로 끝내야 한다(새 프로세스는 이전 프로세스가 끝날 때까지 기다린다).</summary>
    public static void StartNewVersion(string arg = UpdatedArg)
        => Process.Start(new ProcessStartInfo(ExePath, arg) { UseShellExecute = false });
}
