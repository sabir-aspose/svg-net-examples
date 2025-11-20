using System;
using Aspose.Svg;
using Aspose.Svg.Saving;

class Program
{
    static void Main()
    {
        // Load an SVG that references external resources (CSS, images, …)
        var svgDocument = new SVGDocument("input.svg");

        // Create save options and get the ResourceHandlingOptions object
        var saveOptions = new SvgSaveOptions();
        var resOptions = saveOptions.ResourceHandlingOptions;

        // Change the URL restriction for external resources.
        // Example: allow only resources that are on the same host (default).
        resOptions.ResourceUrlRestriction = UrlRestriction.SameHost;

        // Save the SVG – the chosen restriction will be applied while handling resources.
        svgDocument.Save("output.svg", saveOptions);

        Console.WriteLine("SVG saved with ResourceUrlRestriction = SameHost");
    }
}
