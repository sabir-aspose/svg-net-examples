using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class MyReferenceHandler : ResourceHandler
{
    // Save the resource to a local folder.
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        const string outFolder = "assets";
        Directory.CreateDirectory(outFolder);

        string filePath = Path.Combine(outFolder, resource.Name);
        using (FileStream fs = new FileStream(filePath, FileMode.Create))
        {
            // Resource.Save writes the raw bytes of the resource.
            resource.Save(fs, context);
        }

        // Let the saver know where the resource will finally live.
        resource.OutputUrl = filePath;
    }

    // Return the reference that will be written into the parent SVG.
    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // We want the SVG to refer to the file inside the "assets" folder.
        return $"assets/{resource.Name}";
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG that contains external resources (e.g., <image href="logo.png"/>)
        using (var doc = new SVGDocument("input.svg"))
        {
            // Prepare save options and plug in our handler.
            var saveOptions = new SvgSaveOptions();
            saveOptions.ResourceHandlers.Add(new MyReferenceHandler());

            // Save – the handler will be invoked for every external resource.
            doc.Save("output.svg", saveOptions);
        }

        Console.WriteLine("SVG saved with custom resource references.");
    }
}
