using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <path>.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <path> element.
        var pathElement = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 3. Read the existing segment list.
        SVGPathSegList segList = pathElement.PathSegList;

        Console.WriteLine("Original segments:");
        foreach (SVGPathSeg seg in segList)
        {
            Console.WriteLine($"  {seg.PathSegTypeAsLetter}  (type={seg.PathSegType})");
        }

        // 4. Create a new absolute lineto segment (L 200 200).
        var newLine = new SVGPathSegLinetoAbs
        {
            X = 200,
            Y = 200
        };

        // 5. Append the new segment to the existing list.
        var updatedSegments = new List<SVGPathSeg>(segList) { newLine };
        pathElement.PathSegList = new SVGPathSegList(updatedSegments);

        // 6. Save the modified SVG.
        doc.Save("sample_modified.svg");
        Console.WriteLine("Added a line segment and saved the file.");
    }
}
