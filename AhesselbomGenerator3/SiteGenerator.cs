using System.Net;

namespace AhesselbomGenerator3;

internal static class SiteGenerator
{
    private static readonly Page[] Pages =
    [
        new("Hem", SiteSources.Templates.Home, "index.html", "/", "Anders Hesselboms blogg om politik och filosofi."),
        new("Om", SiteSources.Templates.About, "om/index.html", "/om/", "Om Anders Hesselbom och kontaktuppgifter."),
        new("RSS", SiteSources.Templates.Rss, "rss/index.html", "/rss/", "RSS-flöden för bloggar, poddar och andra publiceringar."),
        new("Podcasts", SiteSources.Templates.Podcasts, "podcast/index.html", "/podcast/", "Podcasts med Anders Hesselbom."),
        new("Hall of fame", SiteSources.Templates.HallOfFame, "hall-of-fame/index.html", "/hall-of-fame/", "Citat om yttrandefrihet, skepticism och demokrati."),
        // ---- Not in menu ---- //
        new("Program", "program.html", "program/index.html", "/program/", "Mina program och deras hemsidor.", ShowInMenu: false),
        new("Public Service", "public-service.html", "publicservice/index.html", "/publicservice/", "Folkbildning om Public Service.", false),
        new("Commodore", "commodore.html", "commodore/index.html", "/commodore/", "Commodore", false),
    ];

    internal static async Task GenerateAsync(string sourceDirectory, string rssDirectory, string outputDirectory)
    {
        var layout = await File.ReadAllTextAsync(Path.Combine(sourceDirectory, SiteSources.Templates.Layout));
        var postTemplate = await File.ReadAllTextAsync(Path.Combine(sourceDirectory, SiteSources.Templates.BlogPost));
        var posts = BlogPosts.RenderLatest(Path.Combine(rssDirectory, SiteSources.PoliticsBlogFile), postTemplate.TrimEnd());

        var renderedPages = new List<(string Path, string Html)>();
        foreach (var page in Pages)
        {
            var main = await File.ReadAllTextAsync(Path.Combine(sourceDirectory, page.Template));

            if (page.IsHome)
            {
                main = HtmlTemplate.Render(main, new Dictionary<string, string> { ["posts"] = posts });
            }
            else if (page.Template == SiteSources.Templates.About && main.Contains("{{tweets}}", StringComparison.Ordinal))
            {
                var tweets = TwitterPosts.RenderLatest(Path.Combine(outputDirectory, "rss", SiteSources.TwitterFile));
                main = HtmlTemplate.Render(main, new Dictionary<string, string> { ["tweets"] = tweets });
            }
            else if (page.Template == SiteSources.Templates.Podcasts)
            {
                main = HtmlTemplate.Render(main, new Dictionary<string, string>
                {
                    ["podcast_inteensingel"] = PodcastEpisodes.RenderLatest(Path.Combine(rssDirectory, SiteSources.InteEnSingelFile), episodeDirectory: "ep"),
                    ["podcast_blevdetenklassiker"] = PodcastEpisodes.RenderLatest(Path.Combine(rssDirectory, SiteSources.BlevDetEnKlassikerFile), episodeDirectory: "ep"),
                    ["podcast_stuletgods"] = PodcastEpisodes.RenderLatest(Path.Combine(rssDirectory, SiteSources.StuletGodsFile)),
                });
            }

            else if (page.Template == SiteSources.Templates.Rss)
            {
                main = HtmlTemplate.Render(main, RssPreviews.Read(rssDirectory, outputDirectory));
            }
            var root = page.IsHome ? "" : "../";
            var title = page.IsHome ? "Anders Hesselbom" : $"{page.Label} – Anders Hesselbom";

            var html = HtmlTemplate.Render(layout, new Dictionary<string, string>
            {
                ["title"] = WebUtility.HtmlEncode(title),
                ["description"] = WebUtility.HtmlEncode(page.Description),
                ["menu"] = RenderMenu(page),
                ["root"] = root,
                ["main"] = main.TrimEnd(),
            });

            renderedPages.Add((Path.Combine(outputDirectory, page.OutputPath), html));
        }

        CopyAssets(sourceDirectory, outputDirectory);
        foreach (var (path, html) in renderedPages)
        {
            await WritePageAsync(path, html);
        }
    }

    private static string RenderMenu(Page current)
    {
        return string.Join(Environment.NewLine, Pages.Where(page => page.ShowInMenu).Select(page =>
        {
            var active = page == current ? " aria-current=\"page\"" : "";
            var href = WebUtility.HtmlEncode("https://ahesselbom.se" + page.PublicPath);
            return $"          <li><a href=\"{href}\"{active}>{WebUtility.HtmlEncode(page.Label)}</a></li>";
        }));
    }

    private static void CopyAssets(string sourceDirectory, string outputDirectory)
    {
        var imageDirectory = Path.Combine(sourceDirectory, SiteSources.Assets.ImageDirectory);
        var imagePaths = Directory.GetFiles(imageDirectory, "*", SearchOption.AllDirectories);
        Directory.CreateDirectory(outputDirectory);
        File.Copy(Path.Combine(sourceDirectory, SiteSources.Assets.StyleSheet), Path.Combine(outputDirectory, SiteSources.Assets.StyleSheet), overwrite: true);
        File.Copy(Path.Combine(sourceDirectory, SiteSources.Assets.Favicon), Path.Combine(outputDirectory, SiteSources.Assets.Favicon), overwrite: true);

        foreach (var sourcePath in imagePaths)
        {
            var destination = Path.Combine(outputDirectory, Path.GetRelativePath(sourceDirectory, sourcePath));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(sourcePath, destination, overwrite: true);
        }
    }

    private static async Task WritePageAsync(string path, string html)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";

        try
        {
            await File.WriteAllTextAsync(temporaryPath, html);
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }

    private sealed record Page(string Label, string Template, string OutputPath, string PublicPath, string Description, bool ShowInMenu = true)
    {
        internal bool IsHome => Template == SiteSources.Templates.Home;
    }
}
