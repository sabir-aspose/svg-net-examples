using System;
using System.Drawing;
using Aspose.Svg.Rendering;          // IDevice and Device<TGraphicContext,TRenderingOptions>

class Program
{
    static void Main()
    {
        // 1. Bitmap that will receive the drawing
        using var bmp = new Bitmap(200, 200);
        using var gfx = Graphics.FromImage(bmp);

        // 2. Concrete rendering device (Graphics is the graphic context,
        //    the second generic argument can be any rendering‑options class – here we use object)
        using var device = new Device<Graphics, object>(gfx);

        // 3. Start a new sub‑path at (20,180)
        device.MoveTo(new PointF(20, 180));

        // 4. Append a cubic Bézier curve:
        //    control points (20,20) and (180,20), end point (180,180)
        device.CubicBezierTo(
            new PointF(20, 20),   // pt1 – first control point
            new PointF(180, 20),  // pt2 – second control point
            new PointF(180, 180)  // pt3 – end point (new current point)
        );

        // 5. Finish the path and stroke it
        device.StrokePath();

        // 6. Save the result
        bmp.Save("CubicBezier.png");
        Console.WriteLine("Image saved as CubicBezier.png");
    }
}
