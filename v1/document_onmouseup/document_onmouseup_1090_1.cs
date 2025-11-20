using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with a real path)
        var doc = new Document("sample.svg");

        // Subscribe to the OnMouseUp event
        doc.OnMouseUp += Doc_OnMouseUp;

        // Normally the document would be displayed in a viewer.
        // For this demo we just keep the process alive so you can
        // interact with the rendered SVG (e.g., in a WinForms picture box).
        Console.WriteLine("Press ENTER to exit...");
        Console.ReadLine();
    }

    // Event handler that matches DOMEventHandler
    private static void Doc_OnMouseUp(object sender, DOMEventArgs e)
    {
        // e.Target gives the element that received the mouse‑up
        Console.WriteLine($"Mouse button released on element: {e.Target?.NodeName}");
    }
}
