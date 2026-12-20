using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AhesselbomGenerator3;

internal static class BlogPosts
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");
    private static readonly TimeZoneInfo Stockholm = TimeZoneInfo.FindSystemTimeZoneById("Europe/Stockholm");

    internal static string RenderLatest(string feedPath, string template)
    {
        var channel = XDocument.Load(feedPath).Root?.Element("channel") ?? throw new InvalidDataException($"Bloggflödet saknar RSS-kanal: {feedPath}");

        return string.Join(Environment.NewLine, channel.Elements("item")
            .Select(ReadPost)
            .OrderByDescending(post => post.Published)
            .Take(6)
            .Select(post => RenderPost(template, post)));
    }

    private static Post ReadPost(XElement item)
    {
        var title = item.Element("title")?.Value.Trim() ?? "";
        var link = item.Element("link")?.Value.Trim();
        if (title.Length == 0 || !Uri.TryCreate(link, UriKind.Absolute, out var url) || (url.Scheme != Uri.UriSchemeHttps && url.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidDataException($"Blogginlägget saknar rubrik eller webbadress: {title}");
        }

        if (!DateTimeOffset.TryParse(item.Element("pubDate")?.Value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var published))
        {
            throw new InvalidDataException($"Blogginlägget saknar giltigt publiceringsdatum: {title}");
        }

        var description = item.Element("description")?.Value ?? "";
        var withoutTags = Regex.Replace(description, "<[^>]*>", " ");
        var excerpt = Regex.Replace(WebUtility.HtmlDecode(withoutTags), @"\s+", " ").Trim();

        if (excerpt.EndsWith("[…]", StringComparison.Ordinal))
        {
            excerpt = excerpt[..^3].TrimEnd() + " …";
        }

        return new Post(title, url.AbsoluteUri, published, excerpt);
    }

    private static string RenderPost(string template, Post post)
    {
        var localDate = TimeZoneInfo.ConvertTime(post.Published, Stockholm);

        return HtmlTemplate.Render(template, new Dictionary<string, string>
        {
            ["date"] = localDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["displayDate"] = localDate.ToString("d MMMM yyyy", Swedish),
            ["url"] = WebUtility.HtmlEncode(post.Url),
            ["title"] = WebUtility.HtmlEncode(WebUtility.HtmlDecode(post.Title)),
            ["excerpt"] = WebUtility.HtmlEncode(post.Excerpt),
        });
    }

    private sealed record Post(string Title, string Url, DateTimeOffset Published, string Excerpt);
}
