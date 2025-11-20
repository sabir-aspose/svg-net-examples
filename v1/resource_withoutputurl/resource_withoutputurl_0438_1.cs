using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains external resources (e.g. images)
        var svgDoc = new SvgDocument("input.svg");

        // Custom handler that changes the output location of each resource
        var handler = new MyResourceHandler();

        // Attach the handler to the saving options
        var saveOptions = new SvgSavingOptions();
        saveOptions.ResourceHandlers.Add(handler);

        // Save the SVG – the handler will be invoked for every resource
        svgDoc.Save("output.svg", saveOptions);
    }
}

// -----------------------------------------------------------------
// A simple ResourceHandler that redirects each resource to a new folder
// -----------------------------------------------------------------
class MyResourceHandler : ResourceHandler
{
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Build a new URL for the resource (e.g. place it under "processed/")
        var newUrl = new Url($"processed/{resource.Name}");

        // Tell Aspose.SVG to write the resource to this URL
        resource.WithOutputUrl(newUrl);

        // Actually save the resource to the file system
        using (var stream = File.Create(resource.OutputUrl.ToString()))
        {
            resource.Save(stream, context);
        }
    }

    // The reference that will be written into the parent SVG.
    // By default Aspose.SVG uses resource.OutputUrl, so we can leave it empty.
    public override void HandleResourceReference(Resource resource, ResourceHandlingContext context) { }
}
