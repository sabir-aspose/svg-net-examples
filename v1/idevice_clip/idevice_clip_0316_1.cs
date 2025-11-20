using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Device;   // contains IDevice and FillRule

class ClipDemo
{
    static void Main()
    {
        // 1. Load any SVG (the content is not important for the demo)
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create a device that renders to a bitmap (size 300×300)
        using (IDevice device = new SvgDevice(300, 300))
        {
            // 3. Begin a new page (required before drawing)
            device.BeginPage();

            // 4. Define a rectangular path that will become the clip region
            device.BeginPath();
            device.MoveTo(50, 50);
            device.LineTo(250, 50);
            device.LineTo(250, 250);
            device.LineTo(50, 250);
            device.ClosePath();               // close the rectangle

            // 5. Intersect the current clipping path with the rectangle
            device.Clip(FillRule.EvenOdd);    // uses Even‑Odd filling rule

            // 6. Draw something that exceeds the rectangle – only the clipped part is kept
            device.BeginPath();
            device.Arc(150, 150, 120, 0, 360); // a large circle
            device.ClosePath();
            device.Fill();                     // fill the circle (clipped)

            // 7. Finish the page and write the bitmap to disk
            device.EndPage();
            device.Save("clipped_output.png");
        }

        Console.WriteLine("Rendering finished – see clipped_output.png");
    }
}
