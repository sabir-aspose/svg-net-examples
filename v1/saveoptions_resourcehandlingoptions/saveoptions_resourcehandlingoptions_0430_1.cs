using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that references external images, CSS and JS
        var doc = new SVGDocument("input.svg");

        // Create save options for plain‑SVG output
        var saveOptions = new SVGSaveOptions();

        // ---- Resource handling configuration ----
        // Save external resources to a sibling folder (default behaviour)
        saveOptions.ResourceHandlingOptions.Default = ResourceHandling.Save;

        // Do NOT copy JavaScript files – just ignore the reference
        saveOptions.ResourceHandlingOptions.JavaScript = ResourceHandling.Ignore;

        // Process linked SVG pages of any depth (-1 = all)
        saveOptions.ResourceHandlingOptions.MaxHandlingDepth = -1;

        // Allow only resources that reside on the same host as the SVG
        saveOptions.ResourceHandlingOptions.ResourceUrlRestriction = UrlRestriction.SameHost;
        // ------------------------------------------------

        // Save the document; resources will be written to "output_files" folder
        doc.Save("output.svg", saveOptions);

        Console.WriteLine("SVG saved with custom resource handling.");
    }
}
