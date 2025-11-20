using System;
using System.Drawing;                     // PointF, Color
using Aspose.Svg;                         // core SVG types
using Aspose.Svg.Rendering;               // Device, GraphicContext
using Aspose.Svg.Rendering;               // IBrush, SolidBrush (via GraphicContext)

class Program
{
    static void Main()
    {
        // -------------------------------------------------
        // 1. Create a concrete rendering device.
        //    (Replace MyPngDevice with any real device class
        //     that derives from Device<TGraphicContext,TRenderingOptions>.)
        // -------------------------------------------------
        var device = new MyPngDevice();   // <-- concrete device provided by Aspose.SVG

        // -------------------------------------------------
        // 2. Choose a brush for the stroke (optional – default is black).
        // -------------------------------------------------
        device.GraphicContext.StrokeBrush = new SolidBrush(Color.DarkRed);

        // -------------------------------------------------
        // 3. Stroke the text "Hello Aspose!" at position (50,100).
        // -------------------------------------------------
        device.StrokeText("Hello Aspose!", new PointF(50, 100));

        // -------------------------------------------------
        // 4. Finish the page / save the output (device‑specific).
        // -------------------------------------------------
        device.Save("output.png");        // method name depends on the concrete device
        Console.WriteLine("Image saved.");
    }
}
