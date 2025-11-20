using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Load an initial SVG document.
        var doc = new SVGDocument("input.svg");

        // 2. Obtain the window that hosts the document.
        //    (Every SVGDocument has a Window property.)
        Window window = doc.Window;

        // 3. Read the current URL.
        Console.WriteLine("Current URL: " + window.Location.Href);

        // 4. Navigate to a different SVG file by setting Href.
        //    The window will automatically load the new document.
        window.Location.Href = "https://example.com/other.svg";

        // 5. Verify that the navigation succeeded.
        Console.WriteLine("New URL after navigation: " + window.Location.Href);
    }
}
