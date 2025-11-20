using System;
using System.Drawing;                     // for Color, SolidBrush
using Aspose.Svg;                         // SVGDocument
using Aspose.Svg.Rendering.Xps;           // XpsDevice, XpsRenderingOptions
using Aspose.Svg.Rendering.Xps.XpsDevice; // XpsGraphicContext

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var svg = new SVGDocument("sample.svg");

        // 2. Create rendering options (optional)
        var opts = new XpsRenderingOptions
        {
            BackgroundColor = Color.White
        };

        // 3. Create an XPS device that writes to a file
        using var device = new XpsDevice("sample.xps", opts);

        // 4. Obtain the device’s graphic context and customise it
        XpsGraphicContext gc = device.GraphicContext;   // inherits from GraphicContext
        gc.CharacterSpacing = 1.2f;                     // extra spacing between characters
        gc.FillBrush = new SolidBrush(Color.LightBlue); // fill colour for shapes
        // gc.Font = new TrueTypeFont("Arial", 12);     // (if a TrueTypeFont object is available)

        // 5. Render the SVG into the XPS document
        svg.Render(device);
    }
}
