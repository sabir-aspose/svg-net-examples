using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // 1. Create a window that loads an SVG document from a URL.
        // (The constructor signature is not shown in the docs, so assume a typical overload.)
        var window = new Window("https://example.com/graphics/old.svg");

        // 2. Get the Location object that represents the current URL.
        Location loc = window.Location;

        // 3. Show the original full URL and its pathname.
        Console.WriteLine("Original URL   : " + loc.ToString());   // https://example.com/graphics/old.svg
        Console.WriteLine("Original path  : " + loc.Pathname);      // /graphics/old.svg

        // 4. Change only the path – the window will navigate to the new URL.
        loc.Pathname = "/graphics/new.svg";

        // 5. Verify the navigation.
        Console.WriteLine("Updated URL    : " + loc.ToString());   // https://example.com/graphics/new.svg
        Console.WriteLine("Updated path   : " + loc.Pathname);      // /graphics/new.svg
    }
}
