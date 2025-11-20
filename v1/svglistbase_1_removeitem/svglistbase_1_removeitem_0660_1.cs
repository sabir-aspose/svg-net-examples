using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <path> element
        var path = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 3. The stroke‑dasharray is stored as an SVGNumberList
        //    (inherits from SVGListBase<double>)
        SVGNumberList dashArray = path.StrokeDashArray;

        Console.WriteLine($"Original dash array length: {dashArray.NumberOfItems}");

        // 4. Remove the first dash value (index 0)
        double removed = dashArray.RemoveItem(0);

        Console.WriteLine($"Removed value: {removed}");
        Console.WriteLine($"New dash array length: {dashArray.NumberOfItems}");

        // 5. Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
