using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class HtmlParser
{
    public List<string> ExtractTextBlocks(string html)
    {
        var regex = new Regex(@"<[^>]+>(.*?)</[^>]+>", RegexOptions.Singleline);
        var matches = regex.Matches(html);
        var results = new List<string>();

        foreach (Match m in matches)
        {
            string inner = m.Groups[1].Value;

            // מסיר כל תגיות פנימיות
            inner = Regex.Replace(inner, @"<[^>]+>", "");

            // מחליף כל תווי שורה ורווחים מרובים ברווח אחד
            inner = Regex.Replace(inner, @"\s+", " ").Trim();

            if (!string.IsNullOrWhiteSpace(inner))
                results.Add(inner);
        }

        return results;
    }

}
