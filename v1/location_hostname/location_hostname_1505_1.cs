using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Window;          // Provides Window and Location classes

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var svgDoc = new SvgDocument("input.svg");

        // Get the window associated with the document
        Window window = svgDoc.Window;

        // 1️⃣ Read the current hostname
        string currentHost = window.Location.Hostname;
        Console.WriteLine($"Current host: {currentHost}");

        // 2️⃣ Change the hostname – the window navigates automatically
        window.Location.Hostname = "newhost.example";

        // Verify the change (the full URL is available via Location.Href)
        Console.WriteLine($"New URL after host change: {window.Location.Href}");
    }
}
