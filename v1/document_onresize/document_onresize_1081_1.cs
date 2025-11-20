using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any valid SVG will do)
        var doc = new Document("sample.svg");

        // Subscribe to the OnResize event
        doc.OnResize += Document_OnResize;

        // Simulate a resize – in a real UI the browser/window would raise it.
        // Here we just invoke the event manually for demonstration.
        doc.OnResize?.Invoke(doc, EventArgs.Empty);

        // Keep the console open
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Document_OnResize(object sender, EventArgs e)
    {
        Console.WriteLine("The SVG document has been resized.");
        // Place any custom logic you need here.
    }
}
