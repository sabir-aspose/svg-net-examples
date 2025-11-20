using System;
using System.Drawing;                 // PointF
using System.IO;
using Aspose.Svg.Rendering;           // IDevice, FillRule, etc.

class Program
{
    static void Main()
    {
        // 1️⃣ Create an output stream (PNG in this case)
        using var outStream = new FileStream("line.png", FileMode.Create);

        // 2️⃣ Obtain a concrete IDevice implementation.
        //    Aspose.SVG provides several – here we use a generic Device<TGraphicContext,TRenderingOptions>.
        //    Replace <YourGraphicContext, YourRenderingOptions> with the actual types you need.
        IDevice device = new Device<YourGraphicContext, YourRenderingOptions>(outStream);

        // 3️⃣ Build a simple poly‑line
        device.MoveTo(new PointF(20, 20));          // start point
        device.LineTo(new PointF(180, 20));         // first edge
        device.LineTo(new PointF(180, 120));        // second edge
        device.LineTo(new PointF(20, 120));         // third edge
        device.LineTo(new PointF(20, 20));          // close the shape

        // 4️⃣ Render the path
        device.Stroke();                           // draw the outline
        device.Flush();                            // flush to the file

        Console.WriteLine("Image saved to line.png");
    }
}
