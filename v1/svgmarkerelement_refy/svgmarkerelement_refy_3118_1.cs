using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <marker> element
        var doc = new SVGDocument("marker-example.svg");

        // Find the first <marker> element in the document
        var marker = doc.GetElementsByTagName("marker")[0] as SVGMarkerElement;
        if (marker == null)
        {
            Console.WriteLine("No <marker> element found.");
            return;
        }

        // Access the RefY property – it returns an SVGAnimatedLength
        SVGAnimatedLength refYAnimated = marker.RefY;

        // The animated length contains the base (static) value.
        // Here we simply output the value as a string.
        Console.WriteLine($"refY (as string) = {refYAnimated.BaseVal.ValueAsString}");
        Console.WriteLine($"refY (numeric)   = {refYAnimated.BaseVal.Value}");
    }
}
