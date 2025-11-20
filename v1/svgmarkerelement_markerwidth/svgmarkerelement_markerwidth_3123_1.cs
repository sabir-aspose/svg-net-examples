using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <marker id="arrow"> element
        SVGDocument doc = new SVGDocument("marker.svg");

        // Find the marker element (by id, tag name, etc.)
        // Here we use GetElementById – any DOM‑search method works.
        SVGMarkerElement marker = (SVGMarkerElement)doc.GetElementById("arrow");

        // Access the MarkerWidth property
        SVGAnimatedLength markerWidth = marker.MarkerWidth;

        // The base (static) value of the width
        double widthValue = markerWidth.BaseVal.Value;
        LengthType widthUnit = markerWidth.BaseVal.UnitType;   // e.g., LengthType.Px

        Console.WriteLine($"Marker width = {widthValue}{widthUnit}");
    }
}
