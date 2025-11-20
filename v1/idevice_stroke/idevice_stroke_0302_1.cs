using System.Drawing;                     // PointF, Color
using Aspose.Svg;                         // SvgDocument
using Aspose.Svg.Rendering;               // Device, GraphicContext, RenderingOptions, IBrush, SolidBrush

class Program
{
    static void Main()
    {
        // 1. Create a blank SVG document (size 200×200)
        var doc = new SvgDocument();
        doc.Width = new SvgLength(200);
        doc.Height = new SvgLength(200);

        // 2. Prepare a rendering device for the document
        var renderingOptions = new RenderingOptions();               // default options
        var device = new Device<GraphicContext, RenderingOptions>(doc, renderingOptions);

        // 3. Build a triangle path
        device.MoveTo(new PointF(50, 150));      // start point
        device.LineTo(new PointF(150, 150));    // base
        device.LineTo(new PointF(100, 50));     // top
        device.ClosePath();                     // close the shape (optional)

        // 4. Define the stroke appearance
        IBrush redBrush = new SolidBrush(Color.Red);
        device.GraphicContext.StrokeBrush = redBrush;   // use red for the outline

        // 5. Render the outline
        device.Stroke();                         // <-- the method we are demonstrating

        // 6. Save the SVG file
        doc.Save("triangle.svg");
        System.Console.WriteLine("SVG saved as triangle.svg");
    }
}
