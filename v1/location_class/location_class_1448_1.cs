using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Load an SVG document from a file (any valid SVG will do)
        var document = new SvgDocument("sample.svg");

        // Get the window that hosts the document
        IWindow window = document.Window;

        // The Location object for this window
        Location loc = window.Location;

        // ----- read current URL parts -----
        Console.WriteLine($"Full URL   : {loc}");               // ToString() → full URL
        Console.WriteLine($"Protocol   : {loc.Protocol}");
        Console.WriteLine($"Host       : {loc.Host}");
        Console.WriteLine($"Pathname   : {loc.Pathname}");
        Console.WriteLine($"Hash (frag): {loc.Hash}");
        Console.WriteLine($"Origin     : {loc.Origin}");

        // ----- navigate to a different page within the same host -----
        // Change only the path – the window will load the new SVG automatically
        loc.Pathname = "/new-folder/another.svg";

        // Verify that the URL has changed
        Console.WriteLine($"New URL    : {loc}");
    }
}
