using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <marker> element.
        var doc = new SVGDocument("marker-example.svg");

        // 2. Find the marker by its id (e.g. id="MyMarker").
        var marker = doc.GetElementById("MyMarker") as SVGMarkerElement;
        if (marker == null)
        {
            Console.WriteLine("Marker not found.");
            return;
        }

        // 3. Access the viewBox (SVGAnimatedRect) and read the base values.
        SVGAnimatedRect animatedViewBox = marker.ViewBox;
        SVGRect baseRect = animatedViewBox.BaseVal;   // the actual rectangle

        // 4. Output the viewBox coordinates.
        Console.WriteLine($"Marker viewBox:");
        Console.WriteLine($"  minX   = {baseRect.X}");
        Console.WriteLine($"  minY   = {baseRect.Y}");
        Console.WriteLine($"  width  = {baseRect.Width}");
        Console.WriteLine($"  height = {baseRect.Height}");
    }
}
