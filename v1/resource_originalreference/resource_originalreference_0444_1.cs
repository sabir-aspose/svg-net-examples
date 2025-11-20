using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class LogReferenceHandler : ResourceHandler
{
    // Called for every resource that the SVG contains.
    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // OriginalReference is the string that appeared in the source SVG.
        Console.WriteLine($"Resource '{resource.Name}' original reference: {resource.OriginalReference}");
        // Return the same reference – the parent SVG will keep it unchanged.
        return resource.OriginalReference;
    }

    // No special handling of the resource data itself.
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Let the default processing (copy to output folder) happen.
        base.HandleResource(resource, context);
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG that contains external resources (e.g. <image href="logo.png"/>)
        var doc = new SVGDocument("input.svg");

        // Configure saving options and plug in our custom handler.
        var saveOptions = new SvgSaveOptions
        {
            ResourceHandler = new LogReferenceHandler()
        };

        // Save – during this step the handler will be invoked for each resource.
        doc.Save("output.svg", saveOptions);
    }
}
