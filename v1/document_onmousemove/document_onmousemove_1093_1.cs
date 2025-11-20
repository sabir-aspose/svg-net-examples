using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with a real path)
        var doc = new Document("sample.svg");

        // Subscribe to the mouse‑move event
        doc.OnMouseMove += Doc_OnMouseMove;

        // Normally the document would be rendered in a viewer that
        // forwards mouse events to the DOM. For this demo we just
        // keep the program alive so the handler could be triggered.
        Console.WriteLine("Move the mouse over the rendered SVG...");
        Console.ReadLine();   // keep the app running
    }

    // Event handler matching the DOMEventHandler delegate
    private static void Doc_OnMouseMove(object sender, DOMEventArgs e)
    {
        // e contains information about the mouse event (e.g., coordinates)
        Console.WriteLine($"Mouse moved – clientX:{e.ClientX}, clientY:{e.ClientY}");
    }
}
