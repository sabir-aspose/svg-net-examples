using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;
using Aspose.Svg.Saving.ResourceHandlers;   // for Resource, ResourceHandlingContext

// ------------------------------------------------------------
// 1. Load an SVG that references an external image (or any resource)
var svgDoc = new SVGDocument(@"Input\sample-with-image.svg");

// ------------------------------------------------------------
// 2. Use the built‑in FileSystemResourceHandler
//    All external resources will be written to the folder "Output\Resources"
var resourceHandler = new FileSystemResourceHandler(@"Output\Resources");

// Configure saving options
var saveOptions = new SvgSavingOptions
{
    // Tell the saver to use our handler for every external resource
    ResourceHandler = resourceHandler
};

// ------------------------------------------------------------
// 3. Save the SVG – the handler will automatically be invoked
svgDoc.Save(@"Output\result.svg", saveOptions);

// ------------------------------------------------------------
// 4. (Optional) Custom handler – just to illustrate the method signature
class LoggingFileSystemHandler : FileSystemResourceHandler
{
    public LoggingFileSystemHandler(string outputPath) : base(outputPath) { }

    // The method that Aspose.SVG calls for each resource
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // You can add any custom logic here (e.g., logging, renaming, etc.)
        Console.WriteLine($"Saving resource '{resource.Name}' to '{resource.Path}'");

        // Call the base implementation to actually write the file
        base.HandleResource(resource, context);
    }
}

// Usage of the custom handler (replace step 2 with this if you need logging)
// var customHandler = new LoggingFileSystemHandler(@"Output\Resources");
// var saveOptions = new SvgSavingOptions { ResourceHandler = customHandler };
// svgDoc.Save(@"Output\result.svg", saveOptions);
