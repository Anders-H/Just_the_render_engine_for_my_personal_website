using Microsoft.Data.SqlClient;
using MrTweet;
using System.Data.Common;
using System.Diagnostics;
using System.Text;

const string dSource = "Data Source=.";
const string dName = "Initial Catalog=WebSiteTweetDatabase";
const string iSecurity = "Integrated Security=True";
const string tCert = "Trust Server Certificate=True";
const string connectionString = $"{dSource};{dName};{iSecurity};{tCert}";
using var cn = new SqlConnection(connectionString);
cn.Open();
using var cmdGetNewestTweets = new SqlCommand("SELECT TOP 3 [Date], [Text] FROM dbo.Tweet ORDER BY [Date] DESC", cn);
var r = cmdGetNewestTweets.ExecuteReader();

while (r.Read())
{
    var d = r.GetDateTime(0);
    Console.WriteLine($"{d.ToShortDateString()} {d.ToShortTimeString()}");
    Console.WriteLine(r.GetString(1));
    Console.WriteLine();
}

r.Close();

Console.Write("Tweet: ");
var text = (Console.ReadLine() ?? "").Trim();

if (string.IsNullOrEmpty(text))
    return;

Console.Write("Date (YYYY-MM-DD, default is today, -1 is yesterday): ");
var date = (Console.ReadLine() ?? "").Trim();

if (date.Trim() == "-1")
    date = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

if (string.IsNullOrEmpty(date))
    date = DateTime.Now.ToString("yyyy-MM-dd");

var dateParts = date.Split('-');
var dateYear = int.Parse(dateParts[0]);
var dateMonth = int.Parse(dateParts[1]);
var dateDay = int.Parse(dateParts[2]);

Console.Write("Time (HH:MM, default is now): ");
var time = (Console.ReadLine() ?? "").Trim();

if (string.IsNullOrWhiteSpace(time))
    time = DateTime.Now.ToString("HH:mm");

Console.Write("Link to tweet: ");
var tweetLink = (Console.ReadLine() ?? "").Trim();

if (string.IsNullOrWhiteSpace(tweetLink))
    return;

var timeParts = time.Split(":");
var timeHour = int.Parse(timeParts[0]);
var timeMinute = int.Parse(timeParts[1]);

var tweetDate = new DateTime(dateYear, dateMonth, dateDay, timeHour, timeMinute, 0);

Console.WriteLine($"Tweet date/time: {tweetDate:yyyy-MM-dd hh:mm}");

Console.Write("Save (Y/N)? ");
var save = (Console.ReadLine() ?? "").ToLower();

if (save != "y")
    return;

using var cmdSave = new SqlCommand(@"
INSERT INTO dbo.Tweet (
    [Date], [Text], TweetLink
)
VALUES (
    @Date, @Text, @TweetLink
)", cn);

cmdSave.Parameters.AddWithValue("@Date", tweetDate);
cmdSave.Parameters.AddWithValue("@Text", text);
cmdSave.Parameters.AddWithValue("@TweetLink", tweetLink);
cmdSave.ExecuteNonQuery();

var twitterRss = GenerateRssFile(cn);
File.WriteAllText(@"D:\OneDrive\ahesselbom.se3\Output\rss\ahesselbom_x_rss.xml", twitterRss);
cn.Close();

Console.WriteLine("Happy computer, good computer! Bye!");

return;

static string GenerateRssFile(SqlConnection cn)
{
    var s = new StringBuilder();
    var cmd = new SqlCommand("SELECT TOP 100 [Date], [Text], TweetLink FROM dbo.Tweet ORDER BY [Date] DESC", cn);
    var r = cmd.ExecuteReader();

    s.AppendLine($@"<?xml version=""1.0"" encoding=""UTF-8"" ?>
<rss version=""2.0"" xmlns:atom=""http://www.w3.org/2005/Atom"">
<channel>
  <atom:link href=""https://ahesselbom.se/rss/ahesselbom_x_rss.xml"" rel=""self"" type=""application/rss+xml"" />
  <title>Anders Hesselbom på X (Twitter)</title>
  <link>https://x.com/ahesselbom</link>
  <lastBuildDate>{FormatDate(DateTime.Now)}</lastBuildDate>
  <description>Programmerare, skeptiker, sekulärhumanist, antirasist, podcastproducent och författare till bok om C64. Tweets in Swedish on politics and religion.</description>");

    while (r.Read())
    {
        var date = r.GetDateTime(0);
        var text = r.GetString(1).Replace("&", "&amp;");
        var link = r.GetString(2);
        s.AppendLine($@"  <item>
    <guid isPermaLink=""true"">{link}</guid>
    <pubDate>{FormatDate(date)}</pubDate>
    <title>{text}</title>
    <link>{link}</link>
    <description>{text}</description>
  </item>");
    }

    s.AppendLine(@"</channel>
</rss>");
    r.Close();
    return s.ToString();
}

static string FormatDate(DateTime dt)
{
    var y = dt.Year.ToString("0000");
    var h = dt.Hour.ToString("00");
    var m = dt.Minute.ToString("00");
    var d = dt.Day.ToString("00");
    var dayOfWeek = DayOfWeekAsString(dt.DayOfWeek);
    var month = MonthAsString(dt.Month);
    return $"{dayOfWeek}, {d} {month} {y} {h}:{m}:00 +0200";
}

static string MonthAsString(int month) =>
    month switch
    {
        1 => "Jan",
        2 => "Feb",
        3 => "Mar",
        4 => "Apr",
        5 => "May",
        6 => "Jun",
        7 => "Jul",
        8 => "Aug",
        9 => "Sep",
        10 => "Oct",
        11 => "Nov",
        12 => "Dec",
        _ => throw new ArgumentOutOfRangeException()
    };

static string DayOfWeekAsString(DayOfWeek dayOfWeek) =>
    dayOfWeek switch
    {
        DayOfWeek.Sunday => "Sun",
        DayOfWeek.Monday => "Mon",
        DayOfWeek.Tuesday => "Tue",
        DayOfWeek.Wednesday => "Wed",
        DayOfWeek.Thursday => "Thu",
        DayOfWeek.Friday => "Fri",
        DayOfWeek.Saturday => "Sat",
        _ => throw new ArgumentOutOfRangeException()
    };