using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace AhesselbomGenerator3;

internal static class RssItemLink
{
    internal static Uri Read(XElement item, string? episodeDirectory = null)
    {
        var url = ReadWebAddress(item.Element("link")?.Value)
            ?? throw new InvalidDataException($"RSS-inlägget saknar giltig webbadress: {item.Element("title")?.Value}");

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

        return url;
    }

    private static Uri? ReadWebAddress(string? value)
    {
        var address = Regex.Replace(value ?? "", @"\s+", "");
        return Uri.TryCreate(address, UriKind.Absolute, out var url)
            && (url.Scheme == Uri.UriSchemeHttps || url.Scheme == Uri.UriSchemeHttp)
            ? url
            : null;
    }
}
