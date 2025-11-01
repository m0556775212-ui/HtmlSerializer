using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class Selector
{
    public string TagName { get; set; } = "";
    public string Id { get; set; } = "";
    public List<string> Classes { get; set; } = new List<string>();

    public Selector Parent { get; set; }
    public Selector Child { get; set; }

    // פונקציה סטטית שממירה מחרוזת CSS ל־Selector
    public static Selector FromString(string query)
    {
        var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var root = new Selector();
        var current = root;

        foreach (var part in parts)
        {
            string remaining = part;
            var selector = new Selector { Parent = current };

            // חלוקה לפי id (#) ו־class (.)
            var idMatch = Regex.Match(remaining, @"#(\w+)");
            if (idMatch.Success)
            {
                selector.Id = idMatch.Groups[1].Value;
                remaining = remaining.Replace(idMatch.Value, "");
            }

            var classMatches = Regex.Matches(remaining, @"\.(\w+)");
            foreach (Match m in classMatches)
            {
                selector.Classes.Add(m.Groups[1].Value);
                remaining = remaining.Replace(m.Value, "");
            }

            // מה שנשאר זה שם תגית
            if (!string.IsNullOrEmpty(remaining))
            {
                selector.TagName = remaining;
            }

            current.Child = selector;
            current = selector;
        }

        return root.Child ?? root; // מחזיר את השורש הראשון שאמור לשמש
    }
}
