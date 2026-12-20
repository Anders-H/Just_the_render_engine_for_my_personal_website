using System.Text.RegularExpressions;

namespace AhesselbomGenerator3;

internal static class HtmlTemplate
{
    internal static string Render(string template, IReadOnlyDictionary<string, string> values)
    {
        return Regex.Replace(template, @"\{\{(?<name>[A-Za-z][A-Za-z0-9_]*)\}\}", match =>
        {
            var name = match.Groups["name"].Value;
            return values.TryGetValue(name, out var value) ? value : throw new InvalidDataException($"Mallvärdet {match.Value} saknas.");
        });
    }
}
