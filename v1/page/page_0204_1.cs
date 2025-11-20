using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var svg = new SVGDocument("input.svg");

        // 2. Create rendering options.
        var renderOpts = new RenderingOptions();

        // 3. Configure the page that will be used for every rendered page.
        //    The default constructor creates an A4 page (210 × 297 mm).
        var page = new Page();

        // Optional: change size or margin if you need something else.
        // page.Size = new Size(800, 600);          // width/height in points
        // page.Margin = new Margin(10, 10, 10, 10); // left, top, right, bottom

        // 4. Assign the page to the “any page” slot of the page‑setup.
        renderOpts.PageSetup.AnyPage = page;

        // 5. Render the SVG – the renderer will honour the page settings.
        var device = new Device(renderOpts);
        svg.Render(device);

        // 6. Write the result to a file (PDF, PNG, … – format is chosen by the device).
        device.Save("output.pdf");

        Console.WriteLine("Rendered using page size: {0} × {1}",
            page.Size.Width, page.Size.Height);
    }
}
