using System.Drawing;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Path;   // hypothetical namespace for path commands

class Program
{
    static void Main()
    {
        // 1. Create a rendering device (the concrete type depends on the output you need)
        //    Here we use a generic Device that writes to a PNG stream.
        var renderingOptions = new SvgRenderingOptions();               // default options
        var device = new Device<Graphics2D, SvgRenderingOptions>(renderingOptions);

        // 2. Set the stroke brush (color, width, etc.) via the graphic context
        device.GraphicContext.StrokeBrush = new SolidBrush(Color.Red);
        device.GraphicContext.StrokeWidth = 2.0f;   // optional – sets line thickness

        // 3. Build a simple path: a triangle
        device.MoveTo(new PointF(50, 20));
        device.LineTo(new PointF(150, 20));
        device.LineTo(new PointF(100, 120));
        device.ClosePath();   // closes the shape (adds the final segment)

        // 4. Stroke the path – this draws the outline and clears the current path
        device.Stroke();

        // 5. Save the result (PNG in this case)
        device.Save("triangle.png");
        System.Console.WriteLine("Triangle saved to triangle.png");
    }
}
