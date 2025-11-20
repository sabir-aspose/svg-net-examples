using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                 // DOM classes
using Aspose.Svg.Dom.Svg;             // SVG element classes

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("sample.svg");

        // Get the first <g> element – every SVG element has a Transform list
        var group = (SvgGElement)doc.RootElement.GetElementsByTagName("g")[0];

        // The Transform property is a list that derives from SVGListBase<SvgTransform>
        var transformList = group.Transform;

        // NumberOfItems tells us how many transform definitions the element has
        ulong count = transformList.NumberOfItems;

        Console.WriteLine($"The <g> element contains {count} transform item(s).");
    }
}
