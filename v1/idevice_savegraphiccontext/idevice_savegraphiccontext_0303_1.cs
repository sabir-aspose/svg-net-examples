using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var svgDoc = new SVGDocument("sample.svg");

        // Create a rendering device – here we use the built‑in SVG renderer.
        // The concrete type derives from Device<TGraphicContext, TRenderingOptions>
        // and implements IDevice, so we can work with the IDevice interface.
        using (var device = new SvgRenderer())
        {
            // Attach the SVG document to the device
            device.Render(svgDoc);

            // ---- Save the current graphic context ----
            device.SaveGraphicContext();

            // Change some state (e.g., translate the origin)
            device.GraphicContext.Transform.Translate(50, 50);

            // Draw something with the modified state
            device.MoveTo(0, 0);
            device.LineTo(100, 0);
            device.Stroke();   // draws a line shifted by (50,50)

            // ---- Restore the original graphic context ----
            device.RestoreGraphicContext();

            // Any further drawing will use the original state again
            device.MoveTo(0, 0);
            device.LineTo(0, 100);
            device.Stroke();   // draws a vertical line at the original position

            // Save the rendered image to a PNG file
            using (var outStream = File.Create("output.png"))
                device.OutputStream = outStream;
        }

        Console.WriteLine("Rendering finished – output.png created.");
    }
}
