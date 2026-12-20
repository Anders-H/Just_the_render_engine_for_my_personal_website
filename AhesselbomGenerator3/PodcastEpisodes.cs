using System.Globalization;
using System.Net;
using System.Xml.Linq;

namespace AhesselbomGenerator3;

internal static class PodcastEpisodes
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    internal static string RenderLatest(string feedPath, string? episodeDirectory = null)
    {
        var channel = XDocument.Load(feedPath).Root?.Element("channel")
            ?? throw new InvalidDataException($"Poddflödet saknar RSS-kanal: {feedPath}");

        var episodes = channel.Elements("item")
            .Select(item => ReadEpisode(item, episodeDirectory))
            .OrderByDescending(episode => episode.Published)
            .Take(5)
            .Select(RenderEpisode);

        return "<ul>" + Environment.NewLine
            + string.Join(Environment.NewLine, episodes) + Environment.NewLine
            + "        </ul>";
    }

    private static Episode ReadEpisode(XElement item, string? episodeDirectory)
    {
        var title = item.Element("title")?.Value.Trim();
        if (string.IsNullOrEmpty(title))
        {
            throw new InvalidDataException("Ett poddavsnitt i RSS-flödet saknar titel.");
        }

        if (!DateTimeOffset.TryParse(item.Element("pubDate")?.Value, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal, out var published))
        {
            throw new InvalidDataException($"Poddavsnittet saknar giltigt publiceringsdatum: {title}");
        }

        var url = ReadWebAddress(item.Element("link")?.Value)
            ?? throw new InvalidDataException($"Poddavsnittet saknar giltig webbadress: {title}");

        if (episodeDirectory is not null)
        {
            var guid = ReadWebAddress(item.Element("guid")?.Value);
            if (guid is not null && guid.GetLeftPart(UriPartial.Query) == url.AbsoluteUri
                && int.TryParse(guid.Fragment.AsSpan().TrimStart('#'), NumberStyles.None,
                    CultureInfo.InvariantCulture, out var episodeNumber))
            {
                url = new Uri(url, $"{episodeDirectory}/{episodeNumber.ToString(CultureInfo.InvariantCulture)}.html");
            }
        }

        return new Episode(title, url, published);
    }

    private static Uri? ReadWebAddress(string? value)
    {
        return Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var url)
            && (url.Scheme == Uri.UriSchemeHttps || url.Scheme == Uri.UriSchemeHttp)
            ? url
            : null;
    }

    private static string RenderEpisode(Episode episode)
    {
        var title = WebUtility.HtmlEncode(episode.Title);
        var url = WebUtility.HtmlEncode(episode.Url.AbsoluteUri);
        var date = episode.Published.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var displayDate = episode.Published.ToString("d MMMM yyyy", Swedish);
        return $"          <li><a href=\"{url}\" target=\"_blank\" rel=\"noopener\">{title}</a> <time datetime=\"{date}\">{displayDate}</time></li>";
    }

    private sealed record Episode(string Title, Uri Url, DateTimeOffset Published);
}
