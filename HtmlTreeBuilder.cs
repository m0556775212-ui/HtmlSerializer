using System.Text.RegularExpressions;

public class HtmlTreeBuilder
{
 
    public HtmlElement BuildTree(List<string> tokens)
    {
        var helper = HtmlHelper.Instance; // לגישה לנתוני HTML
        HtmlElement root = null;          // שורש העץ
        HtmlElement current = null;       // האלמנט הנוכחי

        foreach (var token in tokens)
        {
            var part = token.Trim();

            // סיום HTML
            if (part == "html/")
                break;

            // פרק את השורה לחלקים: תגיות וטקסט
            var matches = Regex.Matches(part, @"<[^>]+>|[^<]+");
            foreach (Match match in matches)
            {
                var piece = match.Value.Trim();
                if (string.IsNullOrWhiteSpace(piece))
                    continue;
                if (piece.StartsWith("<!--")) // תגיות הערה
                    continue;
                // תגית סוגרת
                if (piece.StartsWith("</"))
                {
                    if (current?.Parent != null)
                        current = current.Parent;
                    continue;
                }
                if (piece.StartsWith("!--"))
                    continue; // לדלג על תגיות הערה

                // תגית פתיחה
                if (piece.StartsWith("<"))
                {
                    var element = ParseTag(piece); // כאן נשתמש ב-ParseTag שלך
                    if (root == null)
                    {
                        root = element;
                        current = root;
                        continue;
                    }

                    element.Parent = current;
                    current.Children.Add(element);

                    if (!IsSelfClosing(piece, helper))
                        current = element;

                    continue;
                }

                // טקסט פנימי
                string cleanText = Regex.Replace(piece, @"\s+", " ").Trim();
                if (!string.IsNullOrWhiteSpace(cleanText))
                    current.InnerHtml += cleanText + " ";
            }
        }

        return root;
    }

    private bool IsTag(string token, HtmlHelper helper)
    {
        var name = GetTagName(token);
        return helper.AllTags.Contains(name);
    }

    private bool IsSelfClosing(string token, HtmlHelper helper)
    {
        var name = GetTagName(token);
        return token.EndsWith("/") || helper.SelfClosingTags.Contains(name);
    }

    private string GetTagName(string token)
    {
        var match = Regex.Match(token, @"^<?/?(\w+)");
        return match.Success ? match.Groups[1].Value : "";
    }


    private static Dictionary<string, string> ExtractAttributes(string tag)
    {
        var attrs = new Dictionary<string, string>();
        var matches = Regex.Matches(tag, @"(\w+)\s*=\s*['""]([^'""]+)['""]");
        foreach (Match m in matches)
            attrs[m.Groups[1].Value] = m.Groups[2].Value;
        return attrs;
    }


    private HtmlElement ParseTag(string tag)
    {
        tag = tag.Trim();

        // ננקה סוגריים <>
        tag = tag.Trim('<', '>', '/');

        var element = new HtmlElement();

        // שם התגית (המילה הראשונה)
        var parts = tag.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        element.Name = parts[0];

        // מאפיינים (id, class וכו')
        var attrMatches = Regex.Matches(tag, @"(\w+)\s*=\s*['""]([^'""]*)['""]");
        foreach (Match match in attrMatches)
        {
            string key = match.Groups[1].Value;
            string value = match.Groups[2].Value;

            element.Attributes[key] = value;

            if (key == "id")
                element.Id = value;
            else if (key == "class")
                element.Classes.AddRange(value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        return element;
    }


}

