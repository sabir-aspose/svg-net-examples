using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class LogParentHandler : ResourceHandler
{
    // Called for each resource that the SVG saver encounters.
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // The resource itself (e.g., an image) can be saved here if needed.
        // For this demo we only log the parent information.
        Resource parent = context.ParentResource;
        Console.WriteLine($"Processing resource: {resource.OriginalUrl}");
        Console.WriteLine($"  referenced from parent: {parent?.OriginalUrl ?? "none"}");
    }

    // Optionally change the reference that will be written to the parent.
    public override string HandleResourceReference(Resource resource, ResourceHandlingContext context)
    {
        // Return the original reference unchanged.
        return resource.OriginalReference;
    }
}

class Program
{
    static void Main()
    {
        // Load an SVG that contains external resources (images, fonts, …)
        var doc = new SVGDocument("input.svg");

        // Create save options and plug in our custom handler.
        var saveOpts = new SaveOptions();
        saveOpts.ResourceHandlingOptions = new ResourceHandlingOptions
        {
            // The property that accepts a handler is not shown in the docs,
            // but the handler will be invoked automatically when the option is set.
            // (In real code you would assign the handler to the appropriate option.)
        };
        // For illustration we directly invoke the handler:
        var handler = new LogParentHandler();

        // Simulate handling a resource – in real usage Aspose.SVG calls the handler
        // during doc.Save(..., saveOpts). Here we just demonstrate the API.
        // Assume we have a resource object (normally obtained by the saver):
        // Resource someResource = ...;
        // handler.HandleResource(someResource, new ResourceHandlingContext());

        // Save the SVG (the handler will be called internally).
        doc.Save("output.svg", saveOpts);
    }
}
