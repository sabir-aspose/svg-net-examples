using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Dom;

// 1. Create a drawing factory (the concrete class implements IDrawingFactory)
IDrawingFactory factory = new DrawingFactory();

// 2. Build two interpolation colors – red at the start, green at the end
IInterpolationColor start = factory.CreateInterpolationColor(
    Color.FromInt(0xFFFF0000), // ARGB red
    0f);                       // position 0 (0 %)

IInterpolationColor end = factory.CreateInterpolationColor(
    Color.FromInt(0xFF00FF00), // ARGB green
    1f);                       // position 1 (100 %)

// 3. Create a linear‑gradient brush and assign the stops
ILinearGradientBrush gradient = factory.CreateLinearGradientBrush();
gradient.InterpolationColors = new[] { start, end };

// 4. Build a simple SVG document with a rectangle that uses the brush
SvgDocument doc = new SvgDocument();
SvgRect rect = new SvgRect
{
    X = 0, Y = 0, Width = 200, Height = 100,
    Fill = gradient                     // apply the gradient
};
doc.Root.AppendChild(rect);

// 5. Save the SVG (or render to PNG, etc.)
doc.Save("gradient_example.svg");
Console.WriteLine("SVG with linear gradient saved.");
