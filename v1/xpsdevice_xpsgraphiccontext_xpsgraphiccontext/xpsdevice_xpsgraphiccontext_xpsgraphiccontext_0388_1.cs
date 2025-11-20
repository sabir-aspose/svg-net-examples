using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a graphic context with default values
        var graphicContext = new XpsGraphicContext();

        // (optional) change a parameter – e.g., character spacing
        graphicContext.CharacterSpacing = 1.5f;

        // 3. Set up rendering options (optional)
        var options = new XpsRenderingOptions();
        options.BackgroundColor = System.Drawing.Color.White;

        // 4. Create the XPS device – write to a file
        using (var device = new XpsDevice(options, "output.xps"))
        {
            // 5. Assign the custom graphic context to the device
            // (the Device<TGraphicContext,TRenderingOptions> base class exposes
            //  the GraphicContext property – it is automatically initialised,
            //  but we can replace it with our own instance)
            device.GraphicContext = graphicContext;

            // 6. Render the SVG into the XPS document
            device.Render(svgDoc);
        }

        Console.WriteLine("XPS file created: output.xps");
    }
}
