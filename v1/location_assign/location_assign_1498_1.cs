using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var document = new SVGDocument("sample.svg");

        // 2. Get the window that hosts the document
        IWindow window = document.DefaultWindow;

        // 3. Access the Location object for that window
        Location loc = window.Location;

        // 4. Show the current URL (for illustration)
        Console.WriteLine("Original URL: " + loc.Href);   // 'Href' is a read‑only property in the docs

        // 5. Change only the fragment part of the URL.
        //    This is equivalent to navigating to the same page with a different hash.
        loc.Hash = "#new-section";

        // 6. Verify that the location has been updated
        Console.WriteLine("Updated URL: " + loc.Href);
    }
}
