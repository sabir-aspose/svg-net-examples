using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Get a drawing‑factory instance (the factory is exposed by SvgDocument)
        using (var doc = new SvgDocument())
        {
            IDrawingFactory factory = doc.DrawingFactory;

            // 2. Create two interpolation colours – red at the start, blue at the end
            IInterpolationColor start = factory.CreateInterpolationColor(
                Color.FromInt(0xFFFF0000),   // ARGB = opaque red
                0.0f);                       // position 0 (gradient start)

            IInterpolationColor end = factory.CreateInterpolationColor(
                Color.FromInt(0xFF0000FF),   // ARGB = opaque blue
                1.0f);                       // position 1 (gradient end)

            // 3. Build a linear gradient brush that uses the two stops
            var brush = factory.CreateLinearGradientBrush(
                new RectangleF(0, 0, 200, 200),
                new IInterpolationColor[] { start, end });

            // 4. Use the brush to fill a rectangle (for demonstration we just output the colours)
            Console.WriteLine($"Start colour: {start.Color.ToInt():X8} at {start.Position}");
            Console.WriteLine($"End   colour: {end.Color.ToInt():X8} at {end.Position}");

            // (In a real scenario you would assign 'brush' to a shape’s Fill property
            // and then save the SVG: doc.Save("gradient.svg"); )
        }
    }
}
