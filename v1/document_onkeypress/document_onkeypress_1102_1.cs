using System;
using Aspose.Svg;                     // core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // Document, DOMEventHandler
using Aspose.Svg.Dom.Events;          // KeyboardEvent

class Program
{
    static void Main()
    {
        // Load an existing SVG file (any valid SVG will do)
        var doc = new Document("sample.svg");

        // Subscribe to the key‑press event
        doc.OnKeyPress += Document_OnKeyPress;

        // In a real UI the document would be displayed; here we just keep the process alive
        Console.WriteLine("Press any key while the SVG has focus (Ctrl‑C to exit)...");
        System.Threading.Thread.Sleep(-1);
    }

    // Event handler – receives the DOM event that caused the callback
    private static void Document_OnKeyPress(object sender, DOMEvent e)
    {
        // The event is a KeyboardEvent; cast to access key information
        if (e is KeyboardEvent ke)
        {
            Console.WriteLine($"Key pressed: '{ke.Key}'  (code: {ke.Code})");
        }
    }
}
