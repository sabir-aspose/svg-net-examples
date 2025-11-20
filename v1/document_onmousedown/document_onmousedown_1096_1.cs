using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document instance
        var svgDoc = new Document("sample.svg");

        // Subscribe to the mouse‑down event
        svgDoc.OnMouseDown += OnSvgMouseDown;

        // Keep the program alive so the event can fire (e.g., a UI loop or viewer)
        Console.WriteLine("SVG loaded – click inside the image to trigger OnMouseDown.");
        Console.WriteLine("Press ENTER to exit.");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void OnSvgMouseDown(object sender, EventArgs e)   // signature follows DOMEventHandler
    {
        Console.WriteLine("Mouse button pressed on the SVG document.");
        // You can inspect the event arguments (e) for coordinates, button info, etc.
    }
}
