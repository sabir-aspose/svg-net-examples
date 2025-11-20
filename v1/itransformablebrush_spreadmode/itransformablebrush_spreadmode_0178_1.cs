using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load an empty SVG document (or create a new one)
        var doc = new SvgDocument();

        // Create a linear gradient brush (concrete class comes from the drawing factory)
        IGradientBrush gradient = doc.DrawingFactory.CreateLinearGradientBrush(
            startX: 0, startY: 0, endX: 200, endY: 0);

        // ---- 1️⃣  Set the spread mode -------------------------------------------------
        // The gradient is smaller than the rectangle we will draw, so we decide how it repeats.
        gradient.SpreadMode = SpreadMode.TileFlipY;   // flip vertically while tiling

        // Define the gradient colours (optional, just to see the effect)
        gradient.InterpolationColors = new[]
        {
            new InterpolationColor(0.0f,   new Color(255, 0, 0)),   // red at start
            new InterpolationColor(1.0f,   new Color(0, 0, 255))    // blue at end
        };

        // ---- 2️⃣  Use the brush to fill a rectangle ----------------------------------
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "400");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", gradient);   // assign the brush

        doc.Root.AppendChild(rect);

        // ---- 3️⃣  Save the SVG -------------------------------------------------------
        string outPath = "gradient_spreadmode.svg";
        doc.Save(outPath);
        Console.WriteLine($"SVG saved to {outPath}");
    }
}
