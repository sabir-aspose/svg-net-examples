using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class Program
{
    static void Main()
    {
        // 1️⃣ Load an SVG that references external images, fonts, etc.
        var svgDoc = new SvgDocument("input.svg");

        // 2️⃣ Create save options and tell the saver to *save* every resource.
        var saveOpts = new SvgSaveOptions();
        saveOpts.ResourceHandlingOptions.Default = ResourceHandling.Save;   // optional – Save is the default

        // 3️⃣ (optional) Use a custom handler that puts all resources into an "assets" folder.
        //    The handler only needs to override the reference‑generation method.
        saveOpts.ResourceHandlingOptions.Default = ResourceHandling.Save; // keep default handling
        saveOpts.ResourceHandler = new MyFileSystemHandler(); // <-- this property exists in the library

        // 4️⃣ Save the SVG – external resources will be written to disk by the handler.
        svgDoc.Save("output.svg", saveOpts);
    }
}

// ---------------------------------------------------------------------------
// Custom handler that stores every resource in an "assets" sub‑folder and
// returns a relative URL (e.g. assets/image1.png) for the reference.
// ---------------------------------------------------------------------------
class MyFileSystemHandler : FileSystemResourceHandler
{
    public override string HandleResourceReference(Resource resource,
                                                   ResourceHandlingContext context)
    {
        // resource.OutputUrl is the absolute path that FileSystemResourceHandler will use.
        // We only need the file name and prepend our folder name.
        var fileName = System.IO.Path.GetFileName(resource.OutputUrl);
        return $"assets/{fileName}";
    }
}
