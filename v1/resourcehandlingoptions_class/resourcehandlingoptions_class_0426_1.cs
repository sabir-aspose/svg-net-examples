using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that references external images / CSS / JS
        var doc = new SVGDocument("input.svg");

        // Create SaveOptions and configure resource handling
        var saveOpts = new SaveOptions();

        // Save all external resources as separate files (default behavior)
        saveOpts.ResourceHandlingOptions.Default = ResourceHandling.Save;

        // Embed JavaScript instead of saving separate .js files
        saveOpts.ResourceHandlingOptions.JavaScript = ResourceHandling.Embed;

        // Allow only resources that reside on the same host as the SVG
        saveOpts.ResourceHandlingOptions.ResourceUrlRestriction = UrlRestriction.SameHost;

        // Optional: limit handling to the first level of linked pages
        saveOpts.ResourceHandlingOptions.MaxHandlingDepth = 1;

        // Save the SVG using the configured options
        doc.Save("output.svg", saveOpts);

        Console.WriteLine("SVG saved with custom resource handling.");
    }
}
