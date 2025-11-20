using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        Document doc = new Document();

        // Subscribe to the OnChange event
        doc.OnChange += Document_OnChange;

        // Any modification that touches the DOM will fire the event.
        // Here we change an attribute of the document itself.
        doc.SetAttribute("width", "200");   // <-- triggers OnChange
        doc.SetAttribute("height", "100");  // <-- triggers OnChange again
    }

    // Event handler that will be called each time the document changes
    private static void Document_OnChange(object sender, DOMEventArgs e)
    {
        Console.WriteLine($"Document changed – event type: {e.Type}");
    }
}
