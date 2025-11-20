using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <path> animated by <animate>.
        var doc = new SvgDocument("animated_path.svg");

        // 2. Find the first <path> element.
        var pathElement = (SVGPathElement)doc.RootElement
                                            .GetElementsByTagName("path")[0];

        // 3. Obtain the animated segment list.
        //    If the animation is active, this reflects the current animated value.
        SVGPathSegList animatedSegs = pathElement.AnimatedPathSegList;

        // 4. Walk through the list and print each segment type.
        Console.WriteLine("Animated path segments:");
        foreach (SVGPathSeg seg in animatedSegs)
        {
            // PathSegTypeAsLetter gives the SVG command letter (M, L, C, …)
            Console.WriteLine($"  {seg.PathSegTypeAsLetter}");
        }
    }
}
