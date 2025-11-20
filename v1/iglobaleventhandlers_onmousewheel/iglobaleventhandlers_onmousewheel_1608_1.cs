using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // The document root implements IGlobalEventHandlers
        // Attach a handler for the mouse‑wheel event
        doc.OnMouseWheel += OnWheel;

        // Keep the console alive so you can move the mouse over the rendered SVG
        Console.WriteLine("Move the mouse wheel over the SVG window...");
        Console.ReadLine();   // press Enter to exit
    }

    // The DOMEventHandler delegate signature (object sender, EventArgs e)
    private static void OnWheel(object sender, EventArgs e)
    {
        Console.WriteLine("Mouse wheel moved!");
        // You can cast 'sender' to SVGElement if you need element‑specific data
    }
}
