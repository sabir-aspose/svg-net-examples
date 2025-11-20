using System;
using Aspose.Svg;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Create a window that loads an SVG document from a URL
        var window = new Window("https://demo.example.com:8080/gallery/index.svg");

        // Get the Location object of the window
        Location loc = window.Location;

        // 1. Read the current host (includes port because 8080 is non‑default)
        Console.WriteLine("Current host: " + loc.Host);   // → demo.example.com:8080

        // 2. Change only the host (and optionally the port)
        loc.Host = "static.example.org";   // default port (443 for https) is assumed

        // 3. The window automatically navigates to the new URL
        Console.WriteLine("New URL after host change: " + loc.ToString());
        // → https://static.example.org/gallery/index.svg
    }
}
