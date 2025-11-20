using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document object
        Document doc = new Document("sample.svg");

        // Subscribe to the OnMouseEnter event
        doc.OnMouseEnter += Document_OnMouseEnter;

        // Render the document (the rendering engine will fire the event
        // when the user moves the mouse into the SVG area)
        // Here we just call a placeholder method – the actual rendering
        // depends on the Aspose.SVG viewer you use.
        RenderDocument(doc);
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Document_OnMouseEnter(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Mouse entered the SVG document.");
        // You can also inspect e.Target, e.CurrentTarget, etc.
    }

    // Placeholder – replace with your actual rendering logic
    private static void RenderDocument(Document doc)
    {
        // For example, you could use Aspose.SVG's rendering API:
        // var renderer = new SvgRenderer();
        // renderer.Render(doc, "output.png");
    }
}
