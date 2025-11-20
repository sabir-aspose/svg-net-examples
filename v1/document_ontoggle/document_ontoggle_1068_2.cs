using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a <details> element (or any element that can fire a toggle event)
        var doc = new Document("sample.svg");

        // Subscribe to the OnToggle event
        doc.OnToggle += Document_OnToggle;

        // At this point the handler will be called automatically
        // whenever the SVG engine raises a toggle event while the document is being processed.
        // For demonstration we simply keep the program alive.
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Document_OnToggle(object sender, DOMEventArgs e)
    {
        // e.Target gives the element that triggered the toggle
        var element = e.Target as Element;
        Console.WriteLine($"Toggle event fired on element <{element?.TagName}>");
    }
}
