using System;
using Aspose.Svg;                 // Root namespace
using Aspose.Svg.Dom;            // DOM classes
using Aspose.Svg.Dom.Svg;        // SVG‑specific elements
using Aspose.Svg.Builder;        // Builder enums (including CoordinateUnits)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Create a <filter> element.
        var filter = (SvgFilterElement)svgDoc.CreateElementNS(SvgNamespace.Uri, "filter");
        filter.Id = "myBlur";

        // 3. Choose the coordinate system for the filter.
        //    Here we use ObjectBoundingBox so the filter scales with the target element.
        filter.SetAttribute("filterUnits",
            CoordinateUnits.ObjectBoundingBox.ToString().ToLower()); // "objectboundingbox"

        // 4. Add a primitive (e.g., Gaussian blur) to the filter.
        var feBlur = (SvgFEGaussianBlurElement)svgDoc.CreateElementNS(SvgNamespace.Uri, "feGaussianBlur");
        feBlur.SetAttribute("stdDeviation", "4");
        filter.AppendChild(feBlur);

        // 5. Insert the filter into <defs>.
        var defs = (SvgDefsElement)svgDoc.CreateElementNS(SvgNamespace.Uri, "defs");
        defs.AppendChild(filter);
        svgDoc.RootElement.AppendChild(defs);

        // 6. Create a rectangle that uses the filter.
        var rect = (SvgRectElement)svgDoc.CreateElementNS(SvgNamespace.Uri, "rect");
        rect.X = new SvgLength(20);
        rect.Y = new SvgLength(20);
        rect.Width = new SvgLength(160);
        rect.Height = new SvgLength(100);
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#myBlur)");
        svgDoc.RootElement.AppendChild(rect);

        // 7. Save the SVG file.
        svgDoc.Save("filter-coordinate-units.svg");
        Console.WriteLine("SVG created – filter uses ObjectBoundingBox coordinates.");
    }
}
