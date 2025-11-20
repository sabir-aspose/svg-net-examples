using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var document = new SvgDocument("sample.svg");

        // Get the root <svg> element
        Element root = document.RootElement;

        // Query all <rect> elements – returns an HTMLCollection
        HTMLCollection rects = root.GetElementsByTagName("rect");

        // 1) Use the indexer
        if (rects.Length > 0)                     // Length is a public property of HTMLCollection
        {
            Element firstRect = rects[0];
            Console.WriteLine($"First <rect> id: {firstRect.GetAttribute("id")}");
        }

        // 2) Enumerate with foreach (HTMLCollection implements IEnumerable<Element>)
        Console.WriteLine("All <rect> elements:");
        foreach (Element el in rects)
        {
            Console.WriteLine($"  id={el.GetAttribute("id")}  width={el.GetAttribute("width")}");
        }

        // 3) Manual enumerator (calls GetEnumerator())
        var enumerator = rects.GetEnumerator();
        while (enumerator.MoveNext())
        {
            Element el = enumerator.Current;
            // Do something with each element
        }
    }
}
