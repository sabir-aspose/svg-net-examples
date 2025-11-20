using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;   // contains SVGPathSeg, SVGPathSegList, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <path> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <path> element.
        var pathElement = doc.RootElement.GetElementsByTagName("path")[0] as SVGPathElement;
        if (pathElement == null) return;

        // 3. Cast the element to ISVGAnimatedPathData to access PathSegList.
        var animatedPathData = (ISVGAnimatedPathData)pathElement;

        // 4. Get the static list of path segments.
        SVGPathSegList segList = animatedPathData.PathSegList;

        // 5. Iterate over the segments and print their command letters.
        Console.WriteLine("Static path segments in the 'd' attribute:");
        foreach (SVGPathSeg seg in segList)
        {
            // PathSegTypeAsLetter gives the one‑character command (M, L, A, Z, …)
            Console.WriteLine($"  {seg.PathSegTypeAsLetter}");
        }
    }
}
