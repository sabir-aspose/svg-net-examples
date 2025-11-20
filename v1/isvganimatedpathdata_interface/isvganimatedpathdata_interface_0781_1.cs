using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // Load an SVG document that contains at least one <path> element.
        var doc = new SVGDocument("sample.svg");

        // Find the first <path> element – it implements ISVGAnimatedPathData.
        var pathElement = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 1️⃣ Base (static) path data
        SVGPathSegList baseList = pathElement.PathSegList;
        Console.WriteLine("Base path segments:");
        foreach (SVGPathSeg seg in baseList)
        {
            Console.WriteLine($"  {seg.PathSegTypeAsLetter} (type={seg.PathSegType})");
        }

        // 2️⃣ Animated path data (if the element is animated this will differ)
        SVGPathSegList animatedList = pathElement.AnimatedPathSegList;
        Console.WriteLine("\nAnimated path segments:");
        foreach (SVGPathSeg seg in animatedList)
        {
            Console.WriteLine($"  {seg.PathSegTypeAsLetter} (type={seg.PathSegType})");
        }
    }
}
