using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class FileSavingResourceHandler : ResourceHandler
{
    // Called for each external asset found in the SVG
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Build a local file name (fallback to a generic name if OriginalUrl is missing)
        string fileName = Path.GetFileName(resource.OriginalUrl?.ToString() ?? "resource.bin");
        string outDir   = Path.Combine(Directory.GetCurrentDirectory(), "SavedResources");
        Directory.CreateDirectory(outDir);
        string outPath  = Path.Combine(outDir, fileName);

        // Save the raw bytes of the resource
        using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(fs, context);
        }

        // Tell the framework where the resource will be located after processing
        resource.OutputUrl = new Uri(outPath);
    }

    // Determines what reference will be written back into the parent SVG
    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Return a relative path to the saved file
        return resource.OutputUrl?.OriginalString ?? string.Empty;
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG that contains external resources (e.g., <image href="logo.png"/>)
        var svgDoc = new SVGDocument("example.svg");

        // Replace the default handlers with our custom one
        svgDoc.ResourceHandlers.Clear();
        svgDoc.ResourceHandlers.Add(new FileSavingResourceHandler());

        // Save the SVG – the handler will be invoked for each resource
        svgDoc.Save("example_processed.svg");

        Console.WriteLine("SVG saved; external resources are stored in the 'SavedResources' folder.");
    }
}
