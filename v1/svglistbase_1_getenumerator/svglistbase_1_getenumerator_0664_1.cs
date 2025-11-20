using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <path> element (any SVGElement works)
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 3. The PathSegList property is an SVGListBase<SVGPathSeg>
        SVGListBase<SVGPathSeg> segList = path.PathSegList;

        // 4. Use the enumerator explicitly
        IEnumerator<SVGPathSeg> enumerator = segList.GetEnumerator();

        Console.WriteLine($"Path has {segList.Length} segment(s):");
        while (enumerator.MoveNext())
        {
            SVGPathSeg seg = enumerator.Current;
            // For demonstration we just print the segment type
            Console.WriteLine($" - {seg.GetType().Name}");
        }

        // 5. The same can be done with a foreach (uses GetEnumerator internally)
        // foreach (var seg in segList) { … }
    }
}
