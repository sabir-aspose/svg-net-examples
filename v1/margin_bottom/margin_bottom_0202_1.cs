using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file if needed)
        var doc = new SvgDocument("input.svg");

        // Create a new Margin instance and set only the bottom value
        var pageMargin = new Margin();                 // default margins (0)
        pageMargin.Bottom = new LengthOrAuto(30);      // 30 px bottom margin

        // Apply the margin to the first page (or create a new Page if you render to PDF)
        var page = new Page
        {
            Size = new Size(800, 600),   // optional page size
            Margin = pageMargin
        };

        // Render the SVG to a PNG using the page with the custom bottom margin
        var pngOptions = new PngExportOptions { Page = page };
        doc.Save("output.png", pngOptions);

        Console.WriteLine("SVG rendered with bottom margin = 30 px.");
    }
}
