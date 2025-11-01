using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

class Program
{
    static async Task Main()
    {
        var url = "https://malkabruk.co.il/";
        var loader = new HtmlLoader();
        var html = await loader.LoadAsync(url);

        var parser = new HtmlParser();
        var builder = new HtmlTreeBuilder();

        var tags = SplitHtmlToTagsAndText(html);

        var tree = builder.BuildTree(tags);
        PrintTree(tree);
        // דוגמה לחיפוש div עם class "container"
        var selector = Selector.FromString("h3");
        var matches = tree.QuerySelectorAll(selector);

        Console.WriteLine("Matched elements:");
        foreach (var element in matches)
        {
            var idAttr = string.IsNullOrEmpty(element.Id) ? "" : $" id='{element.Id}'";
            var classAttr = isEmpty(element.Classes) ? "" : $" class='{string.Join(" ", element.Classes)}'";
            Console.WriteLine($"<{element.Name}{idAttr}{classAttr}>");
            if (!string.IsNullOrWhiteSpace(element.InnerHtml))
                Console.WriteLine($"[text] {element.InnerHtml.Trim()}");
        }

    }
    static void PrintTree(HtmlElement element, string indent = "")
    {
        //Console.WriteLine($"{indent}{element.Name} id='{element.Id}' class='{string.Join(" ", element.Classes)}'");
        var idAttr = string.IsNullOrEmpty(element.Id) ? "" : $" id='{element.Id}'";
        var classAttr = isEmpty(element.Classes) ? "" : $" class='{string.Join(" ", element.Classes)}'";
        Console.WriteLine($"{indent}<{element.Name}{idAttr}{classAttr}>");

        if (!string.IsNullOrWhiteSpace(element.InnerHtml))
            Console.WriteLine($"{indent}  [text] {element.InnerHtml.Trim()}");

        foreach (var child in element.Children)
            PrintTree(child, indent + "  ");
    }
    static List<string> SplitHtmlToTagsAndText(string html)
    {
        var list = new List<string>();
        var regex = new Regex(@"(<[^>]+>|[^<]+)");
        foreach (Match match in regex.Matches(html))
        {
            string part = match.Value.Trim();
            if (!string.IsNullOrEmpty(part))
                list.Add(part);
        }
        list.Add("html/"); // מסמן סוף HTML
        return list;
    }

    static bool isEmpty(List<string> list)
    {
        return list.Count == 0;
    }

}
