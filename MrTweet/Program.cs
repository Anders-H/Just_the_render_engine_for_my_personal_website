using System.Diagnostics;
using Microsoft.Data.SqlClient;
using MrTweet;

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
cn.Close();

Console.WriteLine("Generating https://ahesselbom.se/...");
var renderProcess = Process.Start(@"D:\GitRepos\Just_the_render_engine_for_my_personal_website\AhesselbomGenerator\bin\Release\net10.0-windows7.0\AhesselbomGenerator.exe");
renderProcess.WaitForExit();
renderProcess.Dispose();

Console.WriteLine("Uploading...");
ISecrets s = new MySecrets();
var uploadProcessInfo = new ProcessStartInfo(@"D:\GitRepos\FtpMultiUpload\FtpMultiUpload\bin\Release\net10.0-windows7.0\FtpMultiUpload.exe")
{
    Arguments = $@"{s.Target} {s.Username} {s.Password} ""{s.OutputPath}"" ""{s.OutputLog}"""
};
var uploadProcess = Process.Start(uploadProcessInfo);
uploadProcess!.WaitForExit();
uploadProcess.Dispose();

Console.WriteLine("Happy computer, good computer! Bye!");