using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create a drawing factory (the entry point for brushes, shapes, etc.)
        IDrawingFactory factory = new DrawingFactory();

        // 2. Create a linear‑gradient brush.
        ILinearGradientBrush linGrad = factory.CreateLinearGradientBrush();

        // 3. Define a custom fall‑off:
        //    – three positions: start (0), middle (0.5), end (1)
        //    – corresponding blend factors: 0 (transparent), 0.8 (mostly opaque), 1 (fully opaque)
        linGrad.BlendPositions = new float[] { 0f, 0.5f, 1f };
        linGrad.BlendFactors   = new float[] { 0f, 0.8f, 1f };

        // 4. Use the brush to fill a rectangle.
        var rect = factory.CreateRectangle(0, 0, 200, 100);
        rect.Fill = linGrad;               // apply the gradient brush

        // 5. Add the rectangle to a new SVG document and save it.
        var doc = new SvgDocument();
        doc.Root.AppendChild(rect);
        doc.Save("GradientWithBlend.svg");

        Console.WriteLine("SVG saved – check GradientWithBlend.svg");
    }
}
