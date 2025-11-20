using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // IWindowEventHandlers lives here

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var svgDoc = new SvgDocument("sample.svg");

        // The document’s window implements IWindowEventHandlers.
        // (In Aspose.SVG the window is accessible via the Document’s DefaultView property.)
        var window = svgDoc.DefaultView;   // IWindowEventHandlers

        // Subscribe to the Unload event
        window.OnUnload += Window_OnUnload;

        // Simulate normal usage – when the document is disposed the event fires.
        svgDoc.Dispose();   // triggers OnUnload
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Window_OnUnload(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG window is unloading – perform clean‑up here.");
    }
}
