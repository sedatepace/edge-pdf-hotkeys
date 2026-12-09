using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;

namespace EdgePdfHotkeys;

/// <param name="Assets">Release 에 올라간 파일 이름 → 내려받기 주소</param>
public sealed record UpdateInfo(Version Latest, string Tag, string PageUrl, IReadOnlyDictionary<string, string> Assets);

/// <summary>
/// GitHub Releases 의 최신 버전을 확인한다. 버전 정보만 받아 오고 아무 데이터도 보내지 않는다.
/// 설치는 <see cref="Updater"/> 가 한다.
/// </summary>
public static class UpdateChecker
{
    // 시험용 환경 변수
    //   EDGEPDFHOTKEYS_UPDATE_REPO: 다른 공개 저장소를 보게 함
    //   EDGEPDFHOTKEYS_UPDATE_API : releases/latest JSON 주소를 통째로 바꿈(로컬 서버 시험)
    public static string Repo { get; } =
        Environment.GetEnvironmentVariable("EDGEPDFHOTKEYS_UPDATE_REPO") is { Length: > 0 } r ? r : "sedatepace/edge-pdf-hotkeys";
    public static string ReleasesPage => $"https://github.com/{Repo}/releases/latest";
    private static string ApiUrl =>
        Environment.GetEnvironmentVariable("EDGEPDFHOTKEYS_UPDATE_API") is { Length: > 0 } a ? a
            : $"https://api.github.com/repos/{Repo}/releases/latest";

    public static Version Current { get; } = Normalize(typeof(UpdateChecker).Assembly.GetName().Version ?? new Version(0, 0, 0));

    /// <summary>"standalone"(런타임 포함) 또는 "lite"(.NET 설치 필요). 빌드할 때 Flavor 속성으로 정해진다.</summary>
    public static string Flavor { get; } =
        typeof(UpdateChecker).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "Flavor")?.Value is { Length: > 0 } f ? f : "standalone";

    internal static readonly HttpClient Http = CreateClient();

    private static HttpClient CreateClient()
    {
        var c = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
        c.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("EdgePdfHotkeys", Current.ToString(3)));
        return c;
    }

    /// <summary>새 버전이 있으면 그 정보를, 최신이면 null 을 돌려준다. 네트워크 오류는 예외로 올린다.</summary>
    public static async Task<UpdateInfo?> CheckAsync(CancellationToken ct = default)
    {
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(15));
        using var req = new HttpRequestMessage(HttpMethod.Get, ApiUrl);
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        using var resp = await Http.SendAsync(req, cts.Token);
        resp.EnsureSuccessStatusCode();
        await using var stream = await resp.Content.ReadAsStreamAsync(cts.Token);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cts.Token);
        var root = doc.RootElement;

        var tag = root.GetProperty("tag_name").GetString() ?? "";
        var url = root.TryGetProperty("html_url", out var u) ? u.GetString() ?? ReleasesPage : ReleasesPage;
        if (!Version.TryParse(tag.TrimStart('v', 'V'), out var latest)) return null;

        var assets = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (root.TryGetProperty("assets", out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            foreach (var a in arr.EnumerateArray())
            {
                if (a.TryGetProperty("name", out var n) && a.TryGetProperty("browser_download_url", out var d)
                    && n.GetString() is { } name && d.GetString() is { } dl)
                    assets[name] = dl;
            }
        }

        latest = Normalize(latest);
        return latest > Current ? new UpdateInfo(latest, tag, url, assets) : null;
    }

    // 0.1.0 과 0.1.0.0 을 같게 비교하도록 빠진 자리를 0 으로 채운다
    private static Version Normalize(Version v) =>
        new(v.Major, v.Minor, Math.Max(v.Build, 0), Math.Max(v.Revision, 0));
}
