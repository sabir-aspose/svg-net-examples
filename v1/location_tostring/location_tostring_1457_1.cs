using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Window;          // Contains the Location class

class Program
{
    static void Main()
    {
        // Create a Location object that points to an SVG file (or any URL)
        Location loc = new Location("https://example.com/graphics/logo.svg");

        // The ToString() method returns the URL stored in the Location object
        string url = loc.ToString();

        Console.WriteLine("Location URL: " + url);
        // Output: Location URL: https://example.com/graphics/logo.svg
    }
}
