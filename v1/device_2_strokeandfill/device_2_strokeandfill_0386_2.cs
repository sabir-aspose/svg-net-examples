using System;
using System.Drawing;                     // PointF
using Aspose.Svg.Rendering;               // Device, FillRule

// NOTE: Replace the generic arguments with the concrete types that match
// your rendering target (e.g., SvgRenderer, PdfRenderer, etc.).
class Program
{
    static void Main()
    {
        // 1. Create a rendering device.
        //    The concrete device type determines where the output goes.
        var device = new Device<object, object>();   // <-- use real types in real code

        // 2. Build a simple rectangle path.
        device.MoveTo(new PointF(50, 50));
        device.LineTo(new PointF(200, 50));
        device.LineTo(new PointF(200, 150));
        device.LineTo(new PointF(50, 150));
        device.ClosePath();                         // closes the sub‑path

        // 3. Stroke and fill the path.
        device.StrokeAndFill(FillRule.NonZero);

        // 4. (Optional) Indicate that the operation finished.
        Console.WriteLine("Rectangle has been stroked and filled.");
    }
}
