using System;
using System.Drawing;                     // Color, RectangleF
using Aspose.Svg;
using Aspose.Svg.Drawing;                 // IDrawingFactory, ILinearGradientBrush, IInterpolationColor

class Program
{
    static void Main()
    {
        // 1. Factory that creates brushes and interpolation colors
        IDrawingFactory factory = new DrawingFactory();

        // 2. Define three colour stops (0 % → red, 50 % → green, 100 % → blue)
        IInterpolationColor red   = factory.CreateInterpolationColor(Color.Red,   0f);
        IInterpolationColor green = factory.CreateInterpolationColor(Color.Green, 0.5f);
        IInterpolationColor blue  = factory.CreateInterpolationColor(Color.Blue,  1f);
        IInterpolationColor[] stops = new[] { red, green, blue };

        // 3. Create a linear‑gradient brush for a 200×200 rectangle
        RectangleF rect = new RectangleF(0, 0, 200, 200);
        ILinearGradientBrush linBrush = factory.CreateLinearGradientBrush(rect, stops);

        // 4. (optional) change the stops later via the InterpolationColors property
        linBrush.InterpolationColors = stops;   // same array, just demonstrates the setter

        // 5. Build a simple SVG document and apply the brush to a rectangle shape
        var doc = new SvgDocument();
        var shape = doc.CreateRectangle(rect);
        shape.Fill = linBrush;                  // use the gradient as fill
        doc.Root.AppendChild(shape);

        // 6. Save the result
        doc.Save("gradient.svg");
        Console.WriteLine("SVG with gradient saved as gradient.svg");
    }
}
