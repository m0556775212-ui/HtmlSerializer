using System.Collections.Generic;
using System.Collections.Generic;

public class HtmlElement
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<string> Classes { get; set; } = new List<string>();
    public Dictionary<string, string> Attributes { get; set; } = new Dictionary<string, string>();
    public string InnerHtml { get; set; } = "";

    public HtmlElement Parent { get; set; }
    public List<HtmlElement> Children { get; set; } = new List<HtmlElement>();


    public IEnumerable<HtmlElement> Descendants()
    {
        var queue = new Queue<HtmlElement>();
        queue.Enqueue(this);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var child in current.Children)
                queue.Enqueue(child);

            if (current != this) // לא מחזירים את השורש עצמו
                yield return current;
        }
    }

    public IEnumerable<HtmlElement> Ancestors()
    {
        var current = this.Parent;
        while (current != null)
        {
            yield return current;
            current = current.Parent;
        }
    }

}