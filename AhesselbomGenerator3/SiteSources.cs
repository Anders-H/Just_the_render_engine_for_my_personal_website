namespace AhesselbomGenerator3;

internal static class SiteSources
{
    internal static class Templates
    {
        internal const string Layout = "layout.html";
        internal const string Home = "hem.html";
        internal const string BlogPost = "blog-post.html";
        internal const string About = "om.html";
        internal const string Rss = "rss.html";
        internal const string Podcasts = "podcasts.html";
        internal const string HallOfFame = "hall-of-fame.html";
    }

    internal static class Assets
    {
        internal const string StyleSheet = "style.css";
        internal const string Favicon = "favicon.ico";
        internal const string ImageDirectory = "img";
    }

    internal static class UpstreamFeeds
    {
        internal const string PoliticsBlog = "https://politik-och-filosofi.ahesselbom.se/feed/";
        internal const string PoliticsBlogComments = "https://politik-och-filosofi.ahesselbom.se/comments/feed/";
        internal const string TechnologyBlogComments = "https://www.winsoft.se/comments/feed/";
        internal const string TechnologyBlog = "https://www.winsoft.se/feed/";
        internal const string InteEnSingel = "https://inte_en_singel.80tal.se/rss.xml";
        internal const string BlevDetEnKlassiker = "https://80tal.se/blevdetenklassiker/rss.xml";
        internal const string StuletGods = "https://stuletgods.80tal.se/rss.xml";
    }

    internal static class PublicFeeds
    {
        internal const string PoliticsBlog = "https://ahesselbom.se/rss/rss.xml";
        internal const string PoliticsBlogComments = "https://ahesselbom.se/rss/rss_comments.xml";
        internal const string TechnologyBlog = "https://ahesselbom.se/rss/winsoft.xml";
        internal const string TechnologyBlogComments = "https://ahesselbom.se/rss/winsoft-comments.xml";
        internal const string InteEnSingel = "https://80tal.se/inte_en_singel/rss.xml";
        internal const string BlevDetEnKlassiker = UpstreamFeeds.BlevDetEnKlassiker;
        internal const string StuletGods = UpstreamFeeds.StuletGods;
        internal const string FlimmerDuo = "https://80tal.se/feed/tag/flimmer-duo.xml";
        internal const string VeckansHesselbom = "https://ahesselbom.se/rss/veckanshesselbom_rss.xml";
        internal const string Twitter = "https://ahesselbom.se/rss/ahesselbom_x_rss.xml";
    }

    internal const string PoliticsBlogFile = "rss.xml";
    internal const string TwitterFile = "ahesselbom_x_rss.xml";
    internal const string VeckansHesselbomFile = "veckanshesselbom_rss.xml";

    internal const string InteEnSingelFile = "inte-en-singel-original.xml";
    internal const string BlevDetEnKlassikerFile = "blev-det-en-klassiker.xml";
    internal const string StuletGodsFile = "stulet-gods.xml";

    internal static IReadOnlyList<(string FileName, string Url)> RssCaches { get; } =
    [
        (PoliticsBlogFile, UpstreamFeeds.PoliticsBlog),
        ("rss_comments.xml", UpstreamFeeds.PoliticsBlogComments),
        ("winsoft.xml", UpstreamFeeds.TechnologyBlog),
        ("winsoft-comments.xml", UpstreamFeeds.TechnologyBlogComments),
    ];

    internal static IReadOnlyList<(string FileName, string Url)> RssDownloads { get; } =
    [
        (InteEnSingelFile, UpstreamFeeds.InteEnSingel),
        (BlevDetEnKlassikerFile, UpstreamFeeds.BlevDetEnKlassiker),
        (StuletGodsFile, UpstreamFeeds.StuletGods),
        ("inte-en-singel.xml", PublicFeeds.InteEnSingel),
        ("flimmer-duo.xml", PublicFeeds.FlimmerDuo)
    ];
}
