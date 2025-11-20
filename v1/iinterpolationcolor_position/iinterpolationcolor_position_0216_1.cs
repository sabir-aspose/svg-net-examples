using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create a drawing factory (the entry point for SVG objects)
        IDrawingFactory factory = new SvgDocument().Factory;

        // 2. Build two interpolation colors:
        //    – Red at the start (position 0.0)
        //    – Blue at the end (position 1.0)
        IInterpolationColor start = factory.CreateInterpolationColor(Color.Red, 0.0f);
        IInterpolationColor end   = factory.CreateInterpolationColor(Color.Blue, 1.0f);

        // 3. Create a linear‑gradient brush and assign the stops
        ILinearGradientBrush linearBrush = factory.CreateLinearGradientBrush();
        linearBrush.InterpolationColors = new[] { start, end };

        // 4. Use the brush to fill a rectangle (example only – no file saved)
        Console.WriteLine($"Start position: {start.Position}, color: {start.Color}");
        Console.WriteLine($"End   position: {end.Position},   color: {end.Color}");
    }
}
