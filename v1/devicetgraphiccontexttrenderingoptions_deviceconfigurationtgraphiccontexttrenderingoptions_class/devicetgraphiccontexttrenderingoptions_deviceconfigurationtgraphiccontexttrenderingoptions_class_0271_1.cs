using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // ImageDevice lives here
using Aspose.Svg.Rendering.Image;   // ImageRenderingOptions lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create rendering options for an image (default = PNG)
        var imgOptions = new ImageRenderingOptions();

        // 3. Create the device that will produce the bitmap
        var imgDevice = new ImageDevice(imgOptions);

        // 4. Access the device configuration
        var config = imgDevice.Configuration;

        // 5. (optional) Inspect or change the page‑writing strategy
        Console.WriteLine($"Default strategy: {config.PageWritingStrategy}");
        // config.PageWritingStrategy = ... // set a specific strategy if needed

        // 6. Render the SVG into the device (writes to an internal stream)
        svgDoc.Render(imgDevice);

        // 7. Save the rendered image to a file
        System.IO.File.WriteAllBytes("output.png", imgDevice.OutputStream.ToArray());

        Console.WriteLine("SVG rendered to output.png");
    }
}
