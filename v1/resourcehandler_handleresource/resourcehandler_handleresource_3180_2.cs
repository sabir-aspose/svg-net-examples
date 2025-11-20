using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class MyFileSystemHandler : ResourceHandler
{
    private readonly string _targetFolder;

    public MyFileSystemHandler(string targetFolder)
    {
        _targetFolder = targetFolder;
        Directory.CreateDirectory(_targetFolder);
    }

    // Called for each external resource (image, font, …)
    public override void HandleResource(Resource resource,
                                        ResourceHandlingContext context)
    {
        // Build a file name from the original reference (or a GUID if missing)
        string fileName = Path.GetFileName(resource.OriginalReference);
        if (string.IsNullOrEmpty(fileName))
            fileName = Guid.NewGuid().ToString() + ".bin";

        string outPath = Path.Combine(_targetFolder, fileName);

        // Save the raw bytes to the file system
        using (FileStream fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
        {
            resource.Save(fs, context);
        }

        // Tell the parent SVG what the new URL will be
        resource.OutputUrl = "Resources/" + fileName;
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG that references external images
        var doc = new SVGDocument("input.svg");

        // Prepare saving options and plug in our handler
        var options = new SvgSavingOptions();
        options.ResourceHandlers.Add(new MyFileSystemHandler("Resources"));

        // Save the SVG – the handler will be invoked for each resource
        doc.Save("output.svg", options);
    }
}
