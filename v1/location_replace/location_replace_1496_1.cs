using System;
using Aspose.Svg;               // Core SVG types
using Aspose.Svg.Window;        // Location class lives here

class Program
{
    static void Main()
    {
        // Load an initial SVG document (any valid SVG file)
        var doc = new SvgDocument("input.svg");

        // The document’s Window gives access to the Location object
        Location loc = doc.Window.Location;

        // Show the current URL (for demonstration)
        Console.WriteLine("Current page: " + loc.ToString());

        // Replace the current page with another SVG document.
        // The current entry is removed from the history.
        loc.Replace("https://example.com/other.svg");

        // After replacement the Location now points to the new page
        Console.WriteLine("After Replace: " + loc.ToString());
    }
}
