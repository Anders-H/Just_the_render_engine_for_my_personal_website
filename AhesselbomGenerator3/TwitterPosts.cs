using System.Globalization;
using System.Net;
using System.Xml.Linq;

namespace AhesselbomGenerator3;

internal static class TwitterPosts
{
    private static readonly CultureInfo Swedish = CultureInfo.GetCultureInfo("sv-SE");

    internal static string RenderLatest(string feedPath)
    {
        var channel = XDocument.Load(feedPath).Root?.Element("channel")
            ?? throw new InvalidDataException($"X-flödet saknar RSS-kanal: {feedPath}");

        var posts = channel.Elements("item")
            .Select(ReadPost)
            .OrderByDescending(post => post.Published)
            .Take(5)
            .Select(RenderPost);

        return "            <ul>" + Environment.NewLine
            + string.Join(Environment.NewLine, posts) + Environment.NewLine
            + "            </ul>";
    }

    private static Post ReadPost(XElement item)
    {
        var text = item.Element("description")?.Value.Trim();
        if (string.IsNullOrEmpty(text))
        {
            text = item.Element("title")?.Value.Trim();
        }

        var link = item.Element("link")?.Value.Trim();
        if (string.IsNullOrEmpty(text) || !Uri.TryCreate(link, UriKind.Absolute, out var url)
            || (url.Scheme != Uri.UriSchemeHttps && url.Scheme != Uri.UriSchemeHttp))
        {
            throw new InvalidDataException($"X-inlägget saknar text eller giltig webbadress: {link}");
        }

        if (!DateTimeOffset.TryParse(item.Element("pubDate")?.Value, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal, out var published))
        {
            throw new InvalidDataException($"X-inlägget saknar giltigt publiceringsdatum: {link}");
        }

        return new Post(text, url, published);
    }

    private static string RenderPost(Post post)
    {
        var date = post.Published.ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);
        var displayDate = post.Published.ToString("d MMMM yyyy 'kl.' HH:mm", Swedish);
        var url = WebUtility.HtmlEncode(post.Url.AbsoluteUri);
        var text = WebUtility.HtmlEncode(post.Text);

        return $"""
                  <li>
                    <a href="{url}"><time datetime="{date}">{displayDate}</time></a>
                    <p>{text}</p>
                  </li>
              """;
    }

    private sealed record Post(string Text, Uri Url, DateTimeOffset Published);
}
