using System;
using Aspose.Svg;
using Aspose.Svg.Saving;          // SaveOptions lives here

class Program
{
    static void Main()
    {
        // Load an SVG document
        var document = new SVGDocument("input.svg");

        // Create save options and restrict URLs to the same host
        var options = new SaveOptions
        {
            UrlRestriction = UrlRestriction.SameHost   // <-- apply the enum
        };

        // Save the SVG (or any other format) using the options
        document.Save("output.svg", options);

        Console.WriteLine("Saved with UrlRestriction = SameHost");
    }
}
