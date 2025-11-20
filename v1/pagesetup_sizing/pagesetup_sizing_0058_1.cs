using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for ImageSaveOptions (PNG, JPEG, …)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var document = new SVGDocument("input.svg");

        // 2. Create rendering options
        var renderOptions = new RenderingOptions();

        // 3. Set the desired sizing type (choose the appropriate enum value)
        //    SizingType enum members are defined by the library – pick the one you need.
        //    Example placeholder: renderOptions.PageSetup.Sizing = SizingType.FitToPage;
        renderOptions.PageSetup.Sizing = /* SizingType value */;

        // 4. Render the SVG to a PNG file using the options
        var pngOptions = new ImageSaveOptions(SaveFormat.Png);
        document.Render(pngOptions, renderOptions, "output.png");

        Console.WriteLine("SVG rendered with custom PageSetup.Sizing.");
    }
}
