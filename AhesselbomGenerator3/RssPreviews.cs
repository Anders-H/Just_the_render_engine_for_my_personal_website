using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AhesselbomGenerator3;

internal static class RssPreviews
{
    internal static Dictionary<string, string> Read(string rssDirectory, string outputDirectory)
    {
        var publishedFeeds = Path.Combine(outputDirectory, "rss");
        return new Dictionary<string, string>
        {
            ["latest_politics"] = RenderLatest(Path.Combine(rssDirectory, SiteSources.PoliticsBlogFile)),
            ["latest_politics_comments"] = RenderLatest(Path.Combine(rssDirectory, "rss_comments.xml")),
            ["latest_technology"] = RenderLatest(Path.Combine(rssDirectory, "winsoft.xml")),
            ["latest_technology_comments"] = RenderLatest(Path.Combine(rssDirectory, "winsoft-comments.xml")),
            ["latest_inteensingel"] = RenderLatest(Path.Combine(rssDirectory, "inte-en-singel.xml"), "ep"),
            ["latest_blevdetenklassiker"] = RenderLatest(Path.Combine(rssDirectory, SiteSources.BlevDetEnKlassikerFile), "ep"),
            ["latest_flimmerduo"] = RenderLatest(Path.Combine(rssDirectory, "flimmer-duo.xml")),
            ["latest_veckanshesselbom"] = RenderLatest(Path.Combine(publishedFeeds, "veckanshesselbom_rss.xml")),
            ["latest_twitter"] = RenderLatest(Path.Combine(publishedFeeds, SiteSources.TwitterFile)),
        };
    }

    private static string RenderLatest(string feedPath, string? episodeDirectory = null)
    {
        var channel = XDocument.Load(feedPath).Root?.Element("channel")
            ?? throw new InvalidDataException($"Flödet saknar RSS-kanal: {feedPath}");

        var latest = channel.Elements("item")
            .OrderByDescending(item => ReadDate(item, feedPath))
            .FirstOrDefault();

        if (latest is null)
        {
            return "Inga inlägg ännu.";
        }

        var title = Regex.Replace(WebUtility.HtmlDecode(latest.Element("title")?.Value ?? ""), @"\s+", " ").Trim();
        if (title.Length == 0)
        {
            throw new InvalidDataException($"Det senaste RSS-inlägget saknar rubrik: {feedPath}");
        }

        var url = RssItemLink.Read(latest, episodeDirectory);
        return $"<a href=\"{WebUtility.HtmlEncode(url.AbsoluteUri)}\">{WebUtility.HtmlEncode(title)}</a>";
    }

    private static DateTimeOffset ReadDate(XElement item, string feedPath)
    {
        if (!DateTimeOffset.TryParse(item.Element("pubDate")?.Value, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal, out var date))
        {
            throw new InvalidDataException($"RSS-inlägget saknar giltigt publiceringsdatum: {feedPath}, {item.Element("title")?.Value}");
        }

        return date;
    }
}
