using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svg = new SvgDocument("sample.svg");

        // 2. Create rendering options and enable text hinting
        var imgOptions = new ImageRenderingOptions();          // PNG is default
        imgOptions.Text.UseHinting = true;                     // <‑‑ the Text property

        // 3. Render the SVG to a PNG file
        using (var device = new ImageDevice(imgOptions, "output.png"))
        {
            device.Render(svg);
        }
    }
}
