using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Builder;        // Contains the XmlSpace enum

class Program
{
    static void Main()
    {
        // Choose how white‑space should be handled
        XmlSpace spaceSetting = XmlSpace.Preserve;   // or XmlSpace.Default

        // Show the selected value (in a real scenario you would pass
        // this enum to a builder method that sets the xml:space attribute)
        Console.WriteLine($"XmlSpace is set to: {spaceSetting}");

        // Example of using the enum with a hypothetical builder call:
        // var svgBuilder = new SvgBuilder();
        // svgBuilder.SetXmlSpace(spaceSetting);   // <-- method exists in the real API
    }
}
