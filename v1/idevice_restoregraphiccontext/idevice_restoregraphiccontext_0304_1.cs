using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Create a concrete rendering device (here we use SvgDevice to produce a PNG file)
        // Replace the device type with the one you need (e.g., PdfDevice, SvgDevice, etc.).
        using (var device = new SvgDevice("output.png"))
        {
            // ---- 1. Save the current graphic state ----
            device.SaveGraphicContext();

            // 2. Change something in the graphic context (example: stroke width)
            //    The GraphicContext class exposes many drawing‑related properties.
            device.GraphicContext.StrokeWidth = 8;   // make the line thicker

            // 3. Perform drawing operations with the modified state
            //    (any drawing calls – e.g., MoveTo, LineTo, Stroke, DrawImage, …)
            //    are omitted here to keep the example short.

            // ---- 4. Restore the previous graphic state ----
            device.RestoreGraphicContext();

            // 5. Continue drawing – now the stroke width is back to its original value.
            //    (additional drawing calls could follow here)

            Console.WriteLine("Rendering finished – output saved to output.png");
        }
    }
}
