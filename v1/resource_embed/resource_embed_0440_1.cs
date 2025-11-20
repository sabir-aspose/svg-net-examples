using System.IO;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Saving.ResourceHandlers;

class EmbedAllResourcesHandler : ResourceHandler
{
    // Called for each resource that has to be processed.
    public override void HandleResource(Resource resource, ResourceHandlingContext context)
    {
        // Build a data‑URL prefix (mime type may be null – handle that safely).
        string mime = resource.MimeType ?? "application/octet-stream";
        resource.OutputUrl = $"data:{mime};base64,";

        // Perform the embedding – the Base64 string is written to OutputUrl.
        resource.Embed(context);
    }

    // No special handling of the reference is required – the embed already set it.
    public override void HandleResourceReference(Resource resource, ResourceHandlingContext context) { }
}

class Program
{
    static void Main()
    {
        // Load an SVG that references external images, fonts, etc.
        var doc = new SVGDocument("input.svg");

        // Configure saving options to use our handler.
        var saveOptions = new SvgSaveOptions
        {
            ResourceHandler = new EmbedAllResourcesHandler()
        };

        // Save the SVG – all resources will be in‑lined.
        using (var outStream = File.Create("output.svg"))
            doc.Save(outStream, saveOptions);
    }
}
