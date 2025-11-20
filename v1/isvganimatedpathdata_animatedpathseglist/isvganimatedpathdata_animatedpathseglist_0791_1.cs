using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;   // for SVGPathSegList and segment types

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // 2. Get the first <path> element in the document
        SVGPathElement path = doc.GetElementsByTagName("path")[0] as SVGPathElement;
        if (path == null)
        {
            Console.WriteLine("No <path> element found.");
            return;
        }

        // 3. Access the animated path‑segment list
        SVGPathSegList animatedList = path.AnimatedPathSegList;

        // 4. Enumerate the segments and display their SVG command letters
        Console.WriteLine("Animated path segments:");
        foreach (var seg in animatedList)
        {
            // Each segment implements ISVGPathSeg – its PathSegType gives the command letter
            Console.WriteLine($"  {seg.PathSegType}");
        }
    }
}
