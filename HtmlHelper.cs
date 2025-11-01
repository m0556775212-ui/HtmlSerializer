using System.IO;
using System.Text.Json;

public class HtmlHelper
{
    public static readonly HtmlHelper _instance = new HtmlHelper();
    public static HtmlHelper Instance => _instance;
    public string[] AllTags { get; private set; }
    public string[] SelfClosingTags { get; private set; }

    private HtmlHelper()
    {
        AllTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlTags.json")) ?? new string[0];
        SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlVoidTags.json")) ?? new string[0];
    }
}
