using System;
using System.Drawing;                     // for Color, RectangleF
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load an SVG (any simple SVG will do – here we create an empty one)
        var document = new SvgDocument();

        // 2. Obtain the drawing factory that belongs to the document
        using (IDrawingFactory factory = document.DrawingFactory)
        {
            // 3a. Create a solid red brush
            ISolidBrush redBrush = factory.CreateSolidBrush(Color.Red);

            // 3b. Create a linear‑gradient brush (blue at 0%, green at 100%)
            IInterpolationColor[] colors = new[]
            {
                factory.CreateInterpolationColor(Color.Blue, 0f),   // position 0%
                factory.CreateInterpolationColor(Color.Green, 1f)   // position 100%
            };
            RectangleF gradRect = new RectangleF(0, 0, 200, 100);
            ILinearGradientBrush gradientBrush = (ILinearGradientBrush)
                factory.CreateLinearGradientBrush(gradRect, colors);
            gradientBrush.Angle = 0;   // left‑to‑right

            // 4. Render the two brushes onto a bitmap (using the built‑in renderer)
            var renderer = new SvgRenderer(document);
            renderer.DrawRectangle(redBrush, new RectangleF(10, 10, 80, 80));
            renderer.DrawRectangle(gradientBrush, new RectangleF(110, 10, 80, 80));

            // 5. Save the result
            renderer.Save("output.png", SvgImageFormat.Png);
        }

        Console.WriteLine("Image saved as output.png");
    }
}
