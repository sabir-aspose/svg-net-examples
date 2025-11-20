using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <symbol> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <symbol> element (you can use any selector you need)
        var symbol = (SVGSymbolElement)doc.GetElementsByTagName("symbol")[0];

        // Access the animated preserveAspectRatio object
        SVGAnimatedPreserveAspectRatio animated = symbol.PreserveAspectRatio;

        // The static (base) value holds the actual attribute data
        SVGPreserveAspectRatio preserve = animated.BaseVal;

        // Show the two parts of the attribute
        Console.WriteLine($"Align      : {preserve.Align}");
        Console.WriteLine($"MeetOrSlice: {preserve.MeetOrSlice}");
    }
}
