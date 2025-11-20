using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1️⃣ Load the SVG document
        var svg = new SVGDocument("sample.svg");

        // 2️⃣ Prepare rendering options (optional)
        var options = new ImageRenderingOptions
        {
            // Choose the output format – PNG in this case
            ImageFormat = ImageFormat.Png,
            // Set the desired image size (pixels)
            Width = 800,
            Height = 600
        };

        // 3️⃣ Create the raster‑image device – it will write to a file
        using (var device = new ImageDevice("sample.png"))
        {
            // 4️⃣ Render the SVG into the device using the options
            svg.RenderToDevice(device, options);
        }

        Console.WriteLine("SVG has been rasterized to sample.png");
    }
}
