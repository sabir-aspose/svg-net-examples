using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SvgDocument();
        var root = doc.RootElement;

        // 2. Create a simple line element.
        var line = new SvgLineElement(doc)
        {
            X1 = 10, Y1 = 20,
            X2 = 200, Y2 = 20,
            Stroke = new SvgPaint("black"),
            StrokeWidth = 2
        };
        root.AppendChild(line);

        // 3. Obtain the rendering context and set a dash pattern.
        var renderingOptions = new RenderingOptions();               // default options
        var device = new SvgDevice(renderingOptions);                // device that renders the SVG
        var graphicContext = device.GraphicContext;                  // current GraphicContext

        // Dash: 10 units on, 5 units off, 2 units on, 5 units off …
        graphicContext.LineDashPattern = new float[] { 10, 5, 2, 5 };
        graphicContext.LineDashOffset = 0; // optional phase offset

        // 4. Render the SVG to a PNG file (or any supported format).
        using (var stream = System.IO.File.Create("dashed-line.png"))
        {
            device.Render(doc, stream);
        }

        Console.WriteLine("SVG rendered with dashed line – see 'dashed-line.png'.");
    }
}
