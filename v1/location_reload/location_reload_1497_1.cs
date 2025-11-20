using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Create a window that can render an SVG document.
        // (The concrete window class name may differ – use the one provided by Aspose.SVG for .NET.)
        var window = new SvgWindow();

        // Load an SVG page (any URL you like).
        window.Location.Navigate("https://example.com/sample.svg");

        // ... do something with the page, e.g. wait a moment
        Console.WriteLine("Page loaded. Press ENTER to reload.");
        Console.ReadLine();

        // Reload the current page – equivalent to a browser refresh.
        window.Location.Reload();

        Console.WriteLine("Page reloaded.");
    }
}
