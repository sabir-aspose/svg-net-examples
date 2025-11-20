using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class AzimuthDemo
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SVGDocument("input.svg");

        // 2. Pick the first graphical element (e.g., a <rect>)
        var element = doc.RootElement.GetElementsByTagName("rect")[0] as SVGElement;
        if (element == null) return;

        // 3. The element’s CSS properties implement ICSS2Properties
        var cssProps = element.CssProperties as ICSS2Properties;
        if (cssProps == null) return;

        // 4. Read the current azimuth (may be empty if not set)
        Console.WriteLine("Original Azimuth: " + cssProps.Azimuth);

        // 5. Set a new azimuth value – 90 degrees (sound coming from the right)
        cssProps.Azimuth = "90deg";

        // 6. Verify the change
        Console.WriteLine("Updated Azimuth: " + cssProps.Azimuth);

        // 7. Save the modified SVG
        doc.Save("output.svg");
    }
}
