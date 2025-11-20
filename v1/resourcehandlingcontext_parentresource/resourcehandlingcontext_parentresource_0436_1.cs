using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class SimpleReferenceHandler : ResourceHandler
{
    // Called for each resource (image, font, …) that the saver meets.
    public override string HandleResourceReference(Resource resource,
                                                   ResourceHandlingContext context)
    {
        // The resource that will receive the reference (usually the SVG document)
        Resource parent = context.ParentResource;

        // For demo purposes just show the parent’s type and the resource name.
        Console.WriteLine($"Parent type: {parent.GetType().Name}, handling: {resource.Name}");

        // Return a custom reference string that will be written into the parent.
        return $"url('{resource.Name}')";
    }

    // No actual saving is needed for this demo.
    public override void HandleResource(Resource resource, ResourceHandlingContext context) { }
}

class Program
{
    static void Main()
    {
        // Load an SVG that contains an external image.
        var doc = new SVGDocument("input.svg");

        // Configure saving – plug our custom handler.
        var opts = new SaveOptions();
        opts.ResourceHandlingOptions = new ResourceHandlingOptions();
        opts.ResourceHandlingOptions.ResourceHandler = new SimpleReferenceHandler();

        // Save – the handler will be invoked for each resource.
        doc.Save("output.svg", opts);
    }
}
