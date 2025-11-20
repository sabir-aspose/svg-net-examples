using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var svg = new Document("input.svg");

        // Create rendering options – turn antialiasing off
        var options = new ImageRenderingOptions
        {
            Format = ImageFormat.Png,   // optional, PNG is default
            UseAntialiasing = false    // disable antialiasing
        };

        // Render to a PNG file
        using (var device = new ImageDevice(options, "output.png"))
        {
            device.Render(svg);
        }
    }
}
