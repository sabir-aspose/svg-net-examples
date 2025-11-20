using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;   // contains IMediaList and related CSS types

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <style> element with a media rule.
        // (Replace "sample.svg" with the path to your own file.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Find the first <style> element.
        var styleElem = doc.RootElement.GetElementsByTagName("style")[0] as SvgStyleElement;
        if (styleElem == null) return;

        // The style sheet is parsed into a CSSOM. The first rule is assumed to be a
        // CSSMediaRule – it exposes its media list via the Media property.
        var mediaRule = styleElem.Sheet.CssRules[0] as ICssMediaRule;
        if (mediaRule == null) return;

        // The Media property implements IMediaList.
        IMediaList mediaList = mediaRule.Media;

        // 1️⃣ Get the number of media entries.
        long count = mediaList.Length;
        Console.WriteLine($"Media list contains {count} entry(ies).");

        // 2️⃣ Access each entry by index (Item property).
        for (long i = 0; i < count; i++)
        {
            string media = mediaList[i];          // equivalent to mediaList.Item[i]
            Console.WriteLine($"  [{i}] = {media}");
        }

        // 3️⃣ Or enumerate it (IMediaList implements IEnumerable<string>).
        Console.WriteLine("Enumerated via foreach:");
        foreach (string m in mediaList)
            Console.WriteLine($"  - {m}");

        // 4️⃣ The textual representation of the whole list.
        Console.WriteLine($"MediaText: {mediaList.MediaText}");
    }
}
