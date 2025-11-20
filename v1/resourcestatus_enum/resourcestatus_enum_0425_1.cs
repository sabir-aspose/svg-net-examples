using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var doc = new SVGDocument("input.svg");

        // 2. Save the document – resources will be handled automatically
        var saveOptions = new SVGSaveOptions
        {
            // You can change handling here if needed, e.g.:
            // ResourceHandling = ResourceHandling.Embed
        };
        doc.Save("output.svg", saveOptions);

        // 3. After saving, each resource has a status.
        //    The ResourceHandlingContext collection is available through
        //    the SaveOptions object (as documented).
        foreach (var ctx in saveOptions.ResourceHandlingContexts)
        {
            Console.WriteLine($"Resource: {ctx.ResourceUri}");
            Console.WriteLine($"Status  : {ctx.Status}");   // ctx.Status is of type ResourceStatus
        }
    }
}
