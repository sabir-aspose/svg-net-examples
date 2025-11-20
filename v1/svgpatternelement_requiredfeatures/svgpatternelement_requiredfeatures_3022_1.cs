using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <pattern> element.
        //    (Replace the path with your own file.)
        var doc = new SVGDocument("pattern-example.svg");

        // 2. Find the first <pattern> element in the document.
        //    Aspose.SVG provides LINQ‑style access via GetElementsByTagName.
        var pattern = (SVGPatternElement)doc.RootElement
                                            .GetElementsByTagName("pattern")[0];

        // 3. Read the required‑features list.
        SVGStringList features = pattern.RequiredFeatures;

        // 4. Display the values (the list may be empty if the attribute is absent).
        Console.WriteLine("requiredFeatures for the <pattern> element:");
        foreach (string f in features)
        {
            Console.WriteLine($" - {f}");
        }
    }
}
