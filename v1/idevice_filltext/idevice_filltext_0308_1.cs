using System;
using System.Drawing;                     // PointF, SizeF
using System.IO;
using Aspose.Svg;                         // SVGDocument
using Aspose.Svg.Rendering;               // IDevice, Device<TGraphicContext,TRenderingOptions>

class Program
{
    static void Main()
    {
        // Load any SVG (or start with an empty document)
        var svgDoc = new SVGDocument();   // empty document – we only use the renderer

        // Create a device that writes a PNG file (the concrete generic type
        // depends on the rendering backend – here we use the generic Device class)
        using (var outStream = new FileStream("filled_text.png", FileMode.Create))
        {
            // Device<TGraphicContext,TRenderingOptions> is the concrete implementation of IDevice
            var device = new Device<GraphicContext, RenderingOptions>(outStream);

            // Start a page of the desired size (e.g., 500 × 400 points)
            device.BeginPage(new SizeF(500, 400));

            // Fill the text "Hello Aspose!" at position (50,100)
            device.FillText("Hello Aspose!", new PointF(50, 100));

            // Finish writing the page and flush everything to the file
            device.Flush();
        }

        Console.WriteLine("Image with filled text saved as filled_text.png");
    }
}
