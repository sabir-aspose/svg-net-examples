using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var svg = new SvgDocument("input.svg");

        // Create rendering options and change the CSS media type
        var renderOpts = new RenderingOptions();
        renderOpts.Css.MediaType = "Screen";   // use screen‑media queries instead of the default Print

        // Render the SVG to a bitmap (or any other format you need)
        using (var bitmap = svg.RenderToBitmap(renderOpts))
        {
            bitmap.Save("output.png");
        }

        Console.WriteLine("Rendered with MediaType = " + renderOpts.Css.MediaType);
    }
}
