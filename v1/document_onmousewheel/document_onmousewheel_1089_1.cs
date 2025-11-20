using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create (or load) an SVG document.
        // In a real scenario you would load an existing file, e.g.
        // var doc = new Document("sample.svg");
        var doc = new Document();

        // Subscribe to the mouse‑wheel event.
        doc.OnMouseWheel += OnMouseWheelHandler;

        // Keep the application alive so the event can fire.
        Console.WriteLine("Move the mouse wheel over the SVG document…");
        Console.ReadLine();   // placeholder for a UI/message loop
    }

    // Event handler – matches the DOMEventHandler signature.
    private static void OnMouseWheelHandler(object sender, DOMEventArgs e)
    {
        // e contains information about the wheel action (delta, etc.).
        // Here we simply write a message to the console.
        Console.WriteLine("Mouse wheel moved!");
    }
}
