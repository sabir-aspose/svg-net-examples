using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // Create (or load) an SVG document
        Document svgDoc = new Document();               // empty document for the demo

        // Subscribe to the OnKeyDown event
        svgDoc.OnKeyDown += Document_OnKeyDown;

        // Normally the document would be rendered in a viewer or saved.
        // For this example we just keep the process alive so you can press keys.
        Console.WriteLine("Press any key while the SVG has focus (Ctrl‑C to exit)...");
        System.Threading.Thread.Sleep(-1);
    }

    // Event handler that receives the key‑down event
    private static void Document_OnKeyDown(object sender, DOMEvent e)
    {
        // The event is a KeyboardEvent – it contains the pressed key.
        if (e is KeyboardEvent ke)
        {
            Console.WriteLine($"Key down: '{ke.Key}'");
        }
    }
}
