using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using RadioPlaysTracker.Core.Interfaces;

namespace RadioPlaysTracker.Api.Controllers;

/// <summary>
/// Title, description and share-preview tags for one page of the site, as an HTML
/// fragment that nginx inserts into index.html. WhatsApp, Facebook and many
/// crawlers never run the React app, so without this every link looks the same.
///
/// The wording mirrors the PageMeta calls in frontend/radio-plays/src/pages.
/// React replaces these tags once it has loaded, so change both together.
/// </summary>
[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
public class SeoController : ControllerBase
{
    public const string Origin = "https://mahushma.com";
    private const string SiteName = "מה הושמע ברדיו";

    // Same as `inLabel` in frontend/radio-plays/src/constants/stations.js: Hebrew
    // station names exist only there, the database holds English ones.
    private static readonly Dictionary<string, string> StationLabels = new()
    {
        ["galatz"] = "בגל\"צ",
        ["kan88"] = "בכאן 88",
        ["100fm"] = "ב-100FM",
        ["eco99"] = "ב-Eco 99FM",
        ["glglz"] = "בגלגלצ",
        ["kan_gimel"] = "בכאן גימל",
        ["102fm"] = "ברדיו תל אביב",
        ["103fm"] = "ב-103FM"
    };

    private readonly ISongRepository _songRepository;
    private readonly IArtistRepository _artistRepository;

    public SeoController(ISongRepository songRepository, IArtistRepository artistRepository)
    {
        _songRepository = songRepository;
        _artistRepository = artistRepository;
    }

    /// <summary>An empty response makes nginx use the default tags in index.html.</summary>
    [HttpGet("seo/head")]
    [OutputCache(PolicyName = "Aggregates")]
    public async Task<IActionResult> GetHead([FromQuery] string path = "/")
    {
        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        var html = segments switch
        {
            [] => Tags(null, "איזה שיר הושמע עכשיו ברדיו? כל השירים לפי תחנה ושעה: גלגלצ, אקו 99, 100FM, כאן 88, גל\"צ ועוד.", "/"),
            ["top-hits"] => Tags("להיטים: השירים הכי מושמעים ברדיו", "השירים והאמנים הכי מושמעים ברדיו הישראלי בשבוע ובחודש האחרון, לפי תחנה.", "/top-hits"),
            ["contact"] => Tags("צרו קשר", "רעיון, תקלה או שאלה? כתבו לנו.", "/contact"),
            ["privacy"] => Tags("מדיניות פרטיות", "מדיניות הפרטיות של האתר מה הושמע ברדיו.", "/privacy"),
            ["station", var name] => StationTags(name),
            ["song", var id] => await SongTagsAsync(id),
            ["artist", var id] => await ArtistTagsAsync(id),
            _ => ""
        };

        return Content(html, "text/html", Encoding.UTF8);
    }

    private static string StationTags(string name)
    {
        if (!StationLabels.TryGetValue(name, out var label))
        {
            return "";
        }

        var heading = $"מה הושמע {label}";
        return Tags(
            $"{heading} היום - רשימת השירים והשעות",
            $"{heading}? כל השירים שהושמעו לפי שעה, מתעדכן לאורך היום, והשירים והאמנים המושמעים ביותר.",
            $"/station/{name}");
    }

    private async Task<string> SongTagsAsync(string id)
    {
        var song = await _songRepository.GetSongDetailsAsync(id);
        if (song is null)
        {
            return NotFoundTags("השיר לא נמצא");
        }

        var artists = string.Join(", ", song.Artists.Select(a => a.Name));
        var title = artists.Length > 0 ? $"{song.Name} - {artists}" : song.Name;
        return Tags(
            $"{title}: השמעות ברדיו",
            $"מתי ואיפה הושמע {title} ברדיו? כל ההשמעות לפי תחנה, תאריך ושעה.",
            $"/song/{Uri.EscapeDataString(id)}",
            song.ImageUrl);
    }

    private async Task<string> ArtistTagsAsync(string id)
    {
        var artist = await _artistRepository.GetByIdAsync(id);
        if (artist is null)
        {
            return NotFoundTags("האמן לא נמצא");
        }

        return Tags(
            $"{artist.Name}: השמעות ברדיו",
            $"מתי הושמעו השירים של {artist.Name} ברדיו? השמעות אחרונות והשירים המושמעים ביותר.",
            $"/artist/{Uri.EscapeDataString(id)}",
            artist.ImageUrl);
    }

    private static string NotFoundTags(string title) =>
        $"<title>{Encode($"{title} | {SiteName}")}</title><meta data-rh=\"true\" name=\"robots\" content=\"noindex\">";

    private static string Tags(string? title, string description, string path, string? image = null)
    {
        var fullTitle = Encode(title is null ? SiteName : $"{title} | {SiteName}");
        var url = Encode(Origin + path);
        description = Encode(description);

        var html = new StringBuilder()
            .Append($"<title>{fullTitle}</title>")
            .Append($"<link data-rh=\"true\" rel=\"canonical\" href=\"{url}\">")
            .Append($"<meta data-rh=\"true\" name=\"description\" content=\"{description}\">")
            .Append($"<meta data-rh=\"true\" property=\"og:site_name\" content=\"{SiteName}\">")
            .Append("<meta data-rh=\"true\" property=\"og:type\" content=\"website\">")
            .Append($"<meta data-rh=\"true\" property=\"og:title\" content=\"{fullTitle}\">")
            .Append($"<meta data-rh=\"true\" property=\"og:description\" content=\"{description}\">")
            .Append($"<meta data-rh=\"true\" property=\"og:url\" content=\"{url}\">")
            .Append($"<meta data-rh=\"true\" property=\"og:image\" content=\"{Encode(string.IsNullOrEmpty(image) ? $"{Origin}/favicon.png" : image)}\">")
            .Append($"<meta data-rh=\"true\" name=\"twitter:card\" content=\"{(string.IsNullOrEmpty(image) ? "summary" : "summary_large_image")}\">");
        return html.ToString();
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
