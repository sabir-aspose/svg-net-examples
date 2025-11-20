using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a shape filled with a texture brush
        var doc = new SVGDocument("input.svg");

        // Find the first element that uses a texture brush (e.g., a <rect>)
        var textureElement = doc.RootElement.GetElementsByTagName("rect")[0];

        // The Fill property returns an IBrush – cast it to ITextureBrush
        if (textureElement.Fill is ITextureBrush texBrush)
        {
            // Replace pure red (old) with pure blue (new) in the texture image
            texBrush.ColorMap = new[]
            {
                Color.FromArgb(255, 255, 0, 0), // old: red
                Color.FromArgb(255, 0, 0, 255)  // new: blue
            };
        }

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("ColorMap applied and SVG saved.");
    }
}
