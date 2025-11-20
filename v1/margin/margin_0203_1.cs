using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load an SVG document (replace with your own file)
        var svgDoc = new SVGDocument("input.svg");

        // Create a page that will be used for rendering/saving
        var page = new Page();

        // 1️⃣ Uniform margin of 20 pixels on every side
        page.Margin = new Margin(20);

        // 2️⃣ Or set individual margins (left, top, right, bottom)
        // page.Margin = new Margin(10, 30, 10, 40);

        // Optional – modify a single side after construction
        page.Margin.Top = new LengthOrAuto(new Length(50)); // 50 px top margin

        // Render the SVG to a PNG file using the defined margins
        using (var renderer = new SvgRenderer(page))
        {
            renderer.Render(svgDoc);
            renderer.Save("output.png");
        }

        Console.WriteLine("SVG rendered with margins and saved as output.png");
    }
}
