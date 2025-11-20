using System;
using System.Drawing;                 // for Color
using Aspose.Svg;                     // SVG document handling
using Aspose.Svg.Rendering.Xps;       // XpsDevice & options

class Program
{
    static void Main()
    {
        // 1. Load the SVG you want to convert
        var svgDoc = new SvgDocument("input.svg");

        // 2. (optional) configure rendering options
        var options = new XpsRenderingOptions
        {
            BackgroundColor = Color.White   // fill page background
        };

        // 3. Create the XPS device – here we write directly to a file
        using var xpsDevice = new XpsDevice(options, "output.xps");

        // 4. Render the SVG into the XPS device
        svgDoc.RenderToDevice(xpsDevice);

        Console.WriteLine("SVG has been converted to XPS: output.xps");
    }
}
