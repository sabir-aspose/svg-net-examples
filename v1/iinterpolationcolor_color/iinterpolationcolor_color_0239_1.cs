using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Dom.Css;   // for Color creation (RGBColor)

class MyInterpolationColor : IInterpolationColor
{
    public Color Color { get; set; }
    public float Position { get; set; }
}

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Create a linear gradient brush (the concrete type is provided by the library)
        ILinearGradientBrush gradient = doc.CreateLinearGradientBrush(
            x1: 0, y1: 0, x2: 200, y2: 0);   // horizontal gradient

        // 3. Define two gradient stops
        var stop1 = new MyInterpolationColor
        {
            Position = 0.0f,
            Color = new RGBColor(255, 0, 0).ToNative()   // red
        };
        var stop2 = new MyInterpolationColor
        {
            Position = 1.0f,
            Color = new RGBColor(0, 0, 255).ToNative()   // blue
        };

        // 4. Assign the stops to the brush
        gradient.InterpolationColors = new IInterpolationColor[] { stop1, stop2 };

        // 5. Draw a rectangle that uses the gradient
        var rect = doc.CreateRectangle(0, 0, 200, 100);
        rect.Fill = gradient;
        doc.Root.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("gradient.svg");
        Console.WriteLine("SVG with gradient saved as gradient.svg");
    }
}
