using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AhesselbomGenerator;

public class FileReader
{
    private static string? _menu;

    private FileReader()
    {
    }

    public static string GetTextFileContent(string filename)
    {
        if (filename.EndsWith(@"\menu.txt") && !string.IsNullOrWhiteSpace(_menu))
            return _menu;

        using var sr = new StreamReader(filename, Encoding.UTF8);
        var ret = sr.ReadToEnd();
        sr.Close();

        if (filename.EndsWith(@"\menu.txt"))
            _menu = ret;

        return ret;
    }

    public static async Task DownloadTextFile(string source, string target)
    {
        using var client = new HttpClient();
        var fileContent = await client.GetStringAsync(source);
        await File.WriteAllTextAsync(target, fileContent, Encoding.UTF8);
    }
}
