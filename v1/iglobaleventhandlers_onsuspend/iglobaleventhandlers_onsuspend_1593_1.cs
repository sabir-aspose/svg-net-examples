using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG that may contain media elements)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element implements IGlobalEventHandlers
        var root = doc.RootElement as IGlobalEventHandlers;

        if (root != null)
        {
            // Subscribe to the OnSuspend event
            root.OnSuspend += OnSuspendHandler;
        }

        // Render or otherwise process the document – the event will fire
        // when the engine suspends a media element (e.g., network pause).
        doc.RenderToBitmap("output.png");
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnSuspendHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Suspend event received from element: " + ((ISvgElement)sender).Id);
    }
}
