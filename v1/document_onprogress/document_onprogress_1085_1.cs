using System;
using Aspose.Svg.Dom;          // Document, DOMEventHandler, DOMEvent

class Program
{
    static void Main()
    {
        // Create a new SVG document instance
        Document svgDoc = new Document();

        // Subscribe to the OnProgress event
        svgDoc.OnProgress += SvgDoc_OnProgress;

        // Load an SVG file – the engine will raise OnProgress while reading it
        // (the Load method is part of the Document API; replace the path with yours)
        svgDoc.Load("sample.svg");

        // At this point the document is fully loaded; you can work with it further
        Console.WriteLine("SVG loading completed.");
    }

    // Event handler that matches DOMEventHandler signature
    private static void SvgDoc_OnProgress(object sender, DOMEvent e)
    {
        // The DOMEvent does not expose a numeric percentage in the current API,
        // but you can use its type or any custom data you attach.
        Console.WriteLine("Progress event fired: " + e.Type);
    }
}
