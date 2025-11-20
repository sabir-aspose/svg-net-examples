using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Devices;

class Program
{
    static void Main()
    {
        // 1. Load an SVG (any simple SVG will do)
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a rendering device – here we render to a bitmap.
        //    The concrete device class (e.g., BitmapDevice) implements IDevice.
        using (var device = new BitmapDevice(300, 200))
        {
            // 3. Obtain the graphics context from the device.
            GraphicContext gc = device.GraphicContext;

            // 4. Build a simple path – a rectangle in this case.
            gc.BeginPath();
            gc.MoveTo(new PointF(50, 50));
            gc.LineTo(new PointF(250, 50));
            gc.LineTo(new PointF(250, 150));
            gc.LineTo(new PointF(50, 150));
            gc.ClosePath();               // closes the rectangle

            // 5. Set stroke and fill brushes (optional, defaults exist)
            gc.StrokeBrush = new SolidBrush(Color.Blue);
            gc.FillBrush   = new SolidBrush(Color.LightCoral);

            // 6. Stroke and fill the rectangle using the NonZero fill rule.
            device.StrokeAndFill(FillRule.NonZero);
            
            // 7. Save the rendered bitmap.
            device.Save("output.png");
        }

        System.Console.WriteLine("Rendered image saved as output.png");
    }
}
