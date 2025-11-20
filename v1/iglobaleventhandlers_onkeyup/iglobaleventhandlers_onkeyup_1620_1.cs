using System;
using Aspose.Svg.Dom;          // contains IGlobalEventHandlers, DOMEventHandler, etc.
using Aspose.Svg;              // core Aspose.SVG namespace

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The document element implements IGlobalEventHandlers
        var root = doc.RootElement as IGlobalEventHandlers;

        // Attach a handler for the key‑up event
        root.OnKeyUp += (sender, args) =>
        {
            Console.WriteLine("A key was released inside the SVG.");
            // You can inspect args (e.g., which key) if needed
        };

        // Keep the application alive so you can test the key‑up event
        Console.WriteLine("Press any key in the SVG window, then press Enter to exit...");
        Console.ReadLine();
    }
}
