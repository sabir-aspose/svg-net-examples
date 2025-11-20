using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that may reference other SVG pages
        var doc = new SVGDocument("input.svg");

        // Create SaveOptions and adjust the page‑URL restriction
        var saveOpts = new SaveOptions();
        // Allow pages only from the same host (instead of the default RootAndSubFolders)
        saveOpts.ResourceHandlingOptions.PageUrlRestriction = UrlRestriction.SameHost;

        // Save the document – the option will be applied while handling page resources
        doc.Save("output.svg", saveOpts);

        Console.WriteLine("Saved with PageUrlRestriction = SameHost");
    }
}
