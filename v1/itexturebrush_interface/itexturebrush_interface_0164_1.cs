using System;
using System.Drawing;                     // RectangleF
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that already contains a texture brush.
        var doc = new SVGDocument("input.svg");

        // 2. Find the first element whose Fill is a texture brush.
        ITextureBrush texBrush = null;
        foreach (var node in doc.RootElement.Descendants())
        {
            if (node is IShape shape && shape.Fill is ITextureBrush tb)
            {
                texBrush = tb;
                break;
            }
        }

        if (texBrush == null)
        {
            Console.WriteLine("No texture brush found.");
            return;
        }

        // 3. Inspect the brush properties.
        Console.WriteLine($"Image bytes length : {texBrush.Image.Length}");
        Console.WriteLine($"ImageArea (px)     : {texBrush.ImageArea}");
        Console.WriteLine($"Opacity (0‑1)      : {texBrush.Opacity}");

        // 4. (Optional) change opacity and save.
        texBrush.Opacity = 0.5f;               // 50 % transparent
        doc.Save("output.svg");
        Console.WriteLine("Modified SVG saved as output.svg");
    }
}
