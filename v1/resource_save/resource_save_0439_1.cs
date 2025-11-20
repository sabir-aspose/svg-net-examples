using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class MyResourceHandler : ResourceHandler
{
    // Called for every external resource (image, font, …) found in the SVG.
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Define the file name that will be used for this resource.
        // The OutputUrl must be set before calling Save.
        resource.WithOutputUrl(new Url("resource_" + Guid.NewGuid() + ".png"));

        // Save the resource to a file on disk.
        using (FileStream fs = File.Create(resource.OutputUrl.ToString()))
        {
            resource.Save(fs, context);
        }

        Console.WriteLine($"Saved resource to {resource.OutputUrl}");
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG that references external images/fonts.
        var document = new SVGDocument("input.svg");

        // Use the custom handler when saving the SVG.
        var saveOptions = new SVGSaveOptions();
        saveOptions.ResourceHandlingOptions.ResourceHandler = new MyResourceHandler();

        // Save the SVG – resources will be processed by MyResourceHandler.
        document.Save("output.svg", saveOptions);
    }
}
