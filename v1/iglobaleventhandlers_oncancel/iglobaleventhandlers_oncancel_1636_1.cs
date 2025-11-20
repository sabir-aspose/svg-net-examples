using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element implements IGlobalEventHandlers
        var root = doc.RootElement as IGlobalEventHandlers;

        if (root != null)
        {
            // Subscribe to the OnCancel event
            root.OnCancel += OnCancelHandler;

            // (Optional) force a cancel event for demonstration – 
            // in real scenarios the event is raised by the SVG runtime.
            // Here we just show that the handler is attached.
            Console.WriteLine("OnCancel handler attached. Press any key to exit.");
            Console.ReadKey();
        }
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnCancelHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Cancel event received from element: " + ((ISvgElement)sender).Id);
    }
}
