using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // contains the Location class

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var document = new SvgDocument("sample.svg");

        // Create a window that can navigate the document
        var window = new Window(document);

        // ---- read the current fragment ----
        string currentHash = window.Location.Hash;   // e.g. "#intro" or ""
        Console.WriteLine($"Current fragment: '{currentHash}'");

        // ---- change the fragment ----
        // You can pass the value with or without the leading '#'
        window.Location.Hash = "details";   // navigates to "...#details"
        Console.WriteLine($"New fragment set to: '{window.Location.Hash}'");

        // The window now points to the same URL with the new fragment.
        // (In a real UI you could react to the change, e.g., scroll to an element.)
    }
}
