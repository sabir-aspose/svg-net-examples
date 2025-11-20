using System;
using System.Drawing;                     // for Color
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load the SVG document
        var svg = new SvgDocument("sample.svg");

        // Configure rendering options
        var opts = new ImageRenderingOptions
        {
            Format = ImageFormat.Jpeg,                 // output format
            BackgroundColor = Color.White,            // fill background
            HorizontalResolution = 300,               // DPI
            VerticalResolution = 300,
            UseAntialiasing = true,
            Compression = Compression.LZW            // only relevant for TIFF
        };

        // Create an ImageDevice that writes to a file stream
        using (var stream = File.Create("output.jpg"))
        using (var device = new ImageDevice(opts, stream))
        {
            // Render the SVG onto the device
            device.Render(svg);
        }

        Console.WriteLine("SVG rendered to output.jpg");
    }
}
