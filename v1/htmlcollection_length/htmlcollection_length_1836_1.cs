using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // Get all <rect> elements in document order
        HTMLCollection rects = doc.GetElementsByTagName("rect");

        // 1️⃣ Number of <rect> nodes
        int count = rects.Length;
        Console.WriteLine($"Found {count} <rect> elements.");

        // 2️⃣ Access elements by index (if any)
        for (int i = 0; i < count; i++)
        {
            Element elem = rects[i];               // indexer defined in HTMLCollection
            Console.WriteLine($"Rect #{i + 1} – id: {elem.GetAttribute("id")}");
        }

        // 3️⃣ Or iterate with the enumerator
        foreach (Element e in rects)
        {
            // Same as above – just demonstrating GetEnumerator usage
            Console.WriteLine($"[Enumerator] id = {e.GetAttribute("id")}");
        }
    }
}
