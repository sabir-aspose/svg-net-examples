using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        // Load an SVG that references external resources (e.g. <image href="pic.png"/>)
        var svgDoc = new SVGDocument("input.svg");

        // Prepare save options and attach a FileSystemResourceHandler.
        // All external resources will be saved into the folder "output/resources".
        var saveOptions = new SvgSaveOptions();
        saveOptions.ResourceHandlers.Add(new FileSystemResourceHandler("output/resources"));

        // Save the SVG – the main file goes to "output/result.svg"
        // and the referenced resources are written to the folder above.
        svgDoc.Save("output/result.svg", saveOptions);
    }
}
