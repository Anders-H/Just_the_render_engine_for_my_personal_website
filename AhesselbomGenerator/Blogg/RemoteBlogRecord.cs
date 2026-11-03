namespace AhesselbomGenerator.Blogg;

public class RemoteBlogRecord
{
    public string Address { get; }
    public string Header { get; }
    public string ShortText { get; }
    public string Content { get; }

    public RemoteBlogRecord(string address, string header, string shortText, string content)
    {
        Address = address;
        Header = header;
        ShortText = shortText;
        Content = content;
    }
}
