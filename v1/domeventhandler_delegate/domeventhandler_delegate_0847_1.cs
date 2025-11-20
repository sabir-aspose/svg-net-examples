using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;
using Aspose.Svg.Window;

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid file)
        var svgDoc = new SvgDocument("sample.svg");

        // ---- Global SVG error handling -------------------------------------------------
        // IGlobalEventHandlers defines the OnError event that uses DOMEventHandler.
        ((IGlobalEventHandlers)svgDoc).OnError += SvgErrorHandler;

        // ---- Window unload handling ----------------------------------------------------
        // The document’s default view may expose a Window that implements IWindowEventHandlers.
        var window = svgDoc.DefaultView?.Window;
        if (window != null)
        {
            ((IWindowEventHandlers)window).OnUnload += WindowUnloadHandler;
        }

        // Perform any operation that could raise the events (e.g., rendering).
        // Here we simply keep the program alive to demonstrate the handlers.
        Console.WriteLine("Press any key to exit …");
        Console.ReadKey();
    }

    // -------------------------------------------------------------------------------
    // Method that matches the DOMEventHandler delegate signature.
    // It will be called when the SVG document raises an error.
    private static void SvgErrorHandler(object sender, Event e)
    {
        Console.WriteLine($"[Error] Raised by: {sender.GetType().Name}");
        // The Event object can be cast to more specific types if needed.
    }

    // -------------------------------------------------------------------------------
    // Called when the window unloads (e.g., when the document is closed).
    private static void WindowUnloadHandler(object sender, Event e)
    {
        Console.WriteLine("[Unload] Window is being unloaded.");
    }
}
