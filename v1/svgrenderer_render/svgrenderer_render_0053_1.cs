using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // ImageDevice lives in this namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Load the SVG document
        string svgPath = @"C:\Temp\sample.svg";
        SVGDocument svgDoc = new SVGDocument(svgPath);

        // 2️⃣ Create a raster device (PNG, 800×600)
        using (var device = new ImageDevice(
                   width: 800,
                   height: 600,
                   format: ImageDeviceFormat.Png,
                   outputStream: new FileStream(@"C:\Temp\output.png", FileMode.Create)))
        {
            // 3️⃣ Render the SVG onto the device (30‑second timeout)
            var renderer = new SvgRenderer();
            renderer.Render(device, timeout: TimeSpan.FromSeconds(30), sources: svgDoc);
        }

        Console.WriteLine("SVG rendered to C:\\Temp\\output.png");
    }
}
