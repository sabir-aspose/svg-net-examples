using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // contains IWindowEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG that uses the history API)
        var doc = new SVGDocument("sample.svg");

        // The window object implements IWindowEventHandlers
        var window = doc.Window;

        // Subscribe to the popstate event
        window.OnPopState += OnPopStateHandler;

        // Simulate a navigation that would trigger popstate.
        // In a real scenario this could be a call to history.pushState
        // from within the SVG script or a navigation performed by the viewer.
        // Here we just invoke the handler manually to demonstrate.
        window.OnPopState?.Invoke(window, EventArgs.Empty);

        // Keep console open
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnPopStateHandler(object sender, EventArgs e)
    {
        Console.WriteLine("PopState event fired – history entry changed.");
    }
}
