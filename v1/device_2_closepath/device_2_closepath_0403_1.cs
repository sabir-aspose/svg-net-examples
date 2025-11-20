using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;          // for ImageDevice
using Aspose.Svg.Rendering.Image.Options; // for ImageRenderingOptions
using Aspose.Svg.Rendering.Image.Enums;   // for FillRule

class ClosePathDemo
{
    static void Main()
    {
        // 1. Load any SVG (here we just create an empty document)
        var svgDoc = new SVGDocument();

        // 2. Create an image rendering device (PNG, 200×200)
        var renderOptions = new ImageRenderingOptions
        {
            Width = 200,
            Height = 200,
            // optional: background colour, etc.
        };
        using (IDevice device = new ImageDevice("triangle.png", renderOptions))
        {
            // 3. Start a new sub‑path – move to the first vertex
            device.MoveTo(50, 150);   // first point

            // 4. Add the remaining edges
            device.LineTo(150, 150);  // second point
            device.LineTo(100, 50);   // third point

            // 5. Close the path – this adds the line back to (50,150)
            device.ClosePath();

            // 6. Fill the closed triangle (non‑zero winding rule)
            device.Fill(FillRule.NonZero);
        }

        Console.WriteLine("triangle.png has been created.");
    }
}
