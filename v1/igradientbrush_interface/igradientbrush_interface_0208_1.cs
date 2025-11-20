using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create a drawing factory – the entry point for all drawing objects.
        IDrawingFactory factory = new SvgDrawingFactory();

        // 2. Create a linear gradient brush (implements IGradientBrush).
        ILinearGradientBrush linearGrad = factory.CreateLinearGradientBrush();

        // 3. Define the colors that make up the gradient.
        //    IInterpolationColor objects are provided by the library.
        linearGrad.InterpolationColors = new IInterpolationColor[]
        {
            factory.CreateInterpolationColor(0.0f, Color.Red),   // start (offset 0)
            factory.CreateInterpolationColor(1.0f, Color.Blue)   // end   (offset 1)
        };

        // 4. (Optional) Custom fall‑off for the gradient.
        linearGrad.BlendFactors   = new float[] { 0.0f, 0.5f, 1.0f };
        linearGrad.BlendPositions = new float[] { 0.0f, 0.5f, 1.0f };

        // 5. (Optional) How the gradient should repeat.
        linearGrad.SpreadMode = SpreadMode.Pad;   // other values: Reflect, Repeat

        // 6. Apply the brush to a rectangle shape.
        var rect = factory.CreateRectangle(10, 10, 200, 100);
        rect.Fill = linearGrad;   // IBrush property of the shape

        // 7. Add the rectangle to a document and save.
        var doc = factory.CreateDocument();
        doc.Root.AppendChild(rect);
        doc.Save("gradient_example.svg");

        Console.WriteLine("SVG with linear gradient saved as gradient_example.svg");
    }
}
