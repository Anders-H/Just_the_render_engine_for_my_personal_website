using System.Net;
using System.Xml;
using System.Xml.Linq;

namespace AhesselbomGenerator3;

internal static class RssDownloader
{
    internal static async Task DownloadAllAsync(string directory, IReadOnlyList<(string FileName, string Url)> sources)
    {
        Directory.CreateDirectory(directory);

        using var handler = new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.All
        };

        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("AhesselbomGenerator3/1.0");

        var downloads = Task.WhenAll(sources.Select(feed =>
            DownloadAsync(client, directory, feed.FileName, feed.Url)));

        try
        {
            await downloads;
        }
        catch when (downloads.Exception is { } failures)
        {
            throw new AggregateException("En eller flera RSS-filer kunde inte hämtas.", failures.InnerExceptions);
        }
    }

    private static async Task DownloadAsync(HttpClient client, string directory, string fileName, string url)
    {
        var destination = Path.Combine(directory, fileName);
        var temporaryFile = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            var content = await client.GetByteArrayAsync(url);
            ValidateFeed(content);

            await File.WriteAllBytesAsync(temporaryFile, content);
            File.Move(temporaryFile, destination, overwrite: true);
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException
            or XmlException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"Kunde inte spara {fileName} från {url}.", exception);
        }
        finally
        {
            if (File.Exists(temporaryFile))
            {
                File.Delete(temporaryFile);
            }
        }
    }

    private static void ValidateFeed(byte[] content)
    {
        using var stream = new MemoryStream(content);
        using var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit });
        var root = XDocument.Load(reader).Root;

        var isRss = root?.Name == "rss" && root.Element("channel") is not null;
        var isAtom = root?.Name == XName.Get("feed", "http://www.w3.org/2005/Atom");
        var isRss10 = root?.Name == XName.Get("RDF", "http://www.w3.org/1999/02/22-rdf-syntax-ns#") && root.Element(XName.Get("channel", "http://purl.org/rss/1.0/")) is not null;

        if (!isRss && !isAtom && !isRss10)
        {
            throw new XmlException("Svaret innehåller inget giltigt RSS- eller Atom-flöde.");
        }
    }
}
