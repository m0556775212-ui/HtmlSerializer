public static class HtmlQueryExtensions
{
    public static List<HtmlElement> QuerySelectorAll(this HtmlElement root, Selector selector)
    {
        var results = new HashSet<HtmlElement>(); // מונע כפילויות
        SearchRecursive(root, selector, results);
        return results.ToList();
    }

    private static void SearchRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
    {
        foreach (var child in element.Descendants())
        {
            if (MatchesSelector(child, selector))
            {
                results.Add(child);
                // ממשיכים לרקורסיה עם Selector.Child אם קיים
                if (selector.Child != null)
                    SearchRecursive(child, selector.Child, results);
            }
        }
    }

    private static bool MatchesSelector(HtmlElement element, Selector selector)
    {
        bool tagMatch = string.IsNullOrEmpty(selector.TagName) || element.Name == selector.TagName;
        bool idMatch = string.IsNullOrEmpty(selector.Id) || element.Id == selector.Id;
        bool classMatch = selector.Classes.All(c => element.Classes.Contains(c));

        return tagMatch && idMatch && classMatch;
    }
}
