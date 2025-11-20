using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // contains SpreadMode and brush types
using Aspose.Svg.Drawing.Brushes; // hypothetical namespace for brush classes

class Program
{
    static void Main()
    {
        // 1. Create an SVG document.
        var doc = new SvgDocument();

        // 2. Create a rectangle that will be filled with a gradient.
        var rect = new SvgRectElement
        {
            X = 0, Y = 0, Width = 200, Height = 100
        };
        doc.Root.AppendChild(rect);

        // 3. Create a linear gradient brush (any ITransformableBrush implementation works).
        var gradient = new LinearGradientBrush
        {
            StartPoint = new PointF(0, 0),
            EndPoint   = new PointF(200, 0)
        };
        gradient.GradientStops.Add(new GradientStop(Color.Red,   0f));
        gradient.GradientStops.Add(new GradientStop(Color.Blue,  1f));

        // 4. Tell the brush how to tile when it is smaller than the shape.
        //    Here we choose to flip the gradient horizontally on each tile.
        gradient.SpreadMode = SpreadMode.TileFlipX;

        // 5. Apply the brush to the rectangle’s fill.
        rect.Fill = gradient;

        // 6. Save the SVG file.
        doc.Save("gradient_tileflipx.svg");
        Console.WriteLine("SVG saved – check gradient_tileflipx.svg");
    }
}
