using AhesselbomGenerator3;

var siteDirectory = args.Length == 0 ? @"D:\OneDrive\ahesselbom.se3" : args[0];
var rssDirectory = Path.Combine(siteDirectory, "Rss");
var outputDirectory = Path.Combine(siteDirectory, "Output");

await RssDownloader.DownloadAllAsync(rssDirectory, SiteSources.RssCaches);
var publicRssDirectory = Path.Combine(outputDirectory, "rss");
Directory.CreateDirectory(publicRssDirectory);
var publicRssFiles = SiteSources.RssCaches.Select(cache => cache.FileName)
    .Append(SiteSources.TwitterFile)
    .Append(SiteSources.VeckansHesselbomFile);

foreach (var fileName in publicRssFiles)
{
    var destination = Path.Combine(publicRssDirectory, fileName);
    var temporaryPath = destination + "." + Guid.NewGuid().ToString("N") + ".tmp";
    try
    {
        File.Copy(Path.Combine(rssDirectory, fileName), temporaryPath);
        File.Move(temporaryPath, destination, overwrite: true);
    }
    finally
    {
        if (File.Exists(temporaryPath))
        {
            File.Delete(temporaryPath);
        }
    }
}

await RssDownloader.DownloadAllAsync(rssDirectory, SiteSources.RssDownloads);
await SiteGenerator.GenerateAsync(Path.Combine(siteDirectory, "Source"), rssDirectory, outputDirectory);
Console.WriteLine($"Fem sidor har genererats i {Path.GetFullPath(outputDirectory)}.");
