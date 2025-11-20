using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Create a browsing context (the environment that hosts the SVG document)
        IBrowsingContext browsingContext = new BrowsingContext();

        // 2. Load an SVG document from a file or URL
        //    (replace the path with a real SVG file on your machine)
        IDocument document = browsingContext.OpenDocument("sample.svg");

        // 3. Get the window that belongs to this browsing context
        IWindow window = browsingContext.Window;

        // 4. Obtain the Location object for the document
        Location location = window.Location;

        // 5. Use the Location information – here we print the full URL (Href)
        //    (The Location class exposes typical URL properties; Href is the most common)
        Console.WriteLine($"Document URL: {location.Href}");
    }
}
