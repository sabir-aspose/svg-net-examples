using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class SaveAndCheckResourceHandler : ResourceHandler
{
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Save the resource to a file (or any stream you need)
        using (var fs = new FileStream(resource.OutputUrl, FileMode.Create, FileAccess.Write))
        {
            resource.Save(fs, context);
        }
        // At this point the resource.Status will be ResourceStatus.Saved
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG that references an external image (or any external resource)
        var doc = new SVGDocument("sample.svg");

        // Prepare save options and plug‑in our custom handler
        var options = new SVGSaveOptions
        {
            ResourceHandler = new SaveAndCheckResourceHandler()
        };

        // Save the SVG – the handler will be invoked for each external resource
        doc.Save("output.svg", options);

        // After saving you can inspect the status of a particular resource.
        // Here we simply demonstrate with the first resource the handler processed.
        // (In a real scenario you would keep a reference to the Resource object you need.)
        // Example output:
        // Console.WriteLine($"Resource status: {resource.Status}");
    }
}
