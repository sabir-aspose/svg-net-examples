using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var svg = new SvgDocument();
        svg.Load("sample.svg");

        // Create rendering options and enable text hinting
        var renderOpts = new ImageRenderingOptions();
        renderOpts.Text.UseHinting = true;   // ← enable hinting

        // Render the SVG to a PNG image (ImageDevice consumes the options)
        using (var device = new ImageDevice("sample.png", renderOpts))
        {
            device.Render(svg);
        }
    }
}
