using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;   // GraphicContext lives here

class Program
{
    static void Main()
    {
        // Create a fresh graphic context
        GraphicContext gc = new GraphicContext();

        // Set the desired font size (points)
        gc.FontSize = 36f;               // 36‑point text

        // Verify the value
        Console.WriteLine($"Current FontSize = {gc.FontSize} pt");

        // (Optional) Use the context when rendering an SVG document
        // SvgDocument doc = new SvgDocument("input.svg");
        // doc.RenderToBitmap("output.png", gc);
    }
}
