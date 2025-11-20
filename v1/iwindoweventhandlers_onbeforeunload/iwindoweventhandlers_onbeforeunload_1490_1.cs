using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // contains IWindowEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG file will do)
        var svgDoc = new SvgDocument("sample.svg");

        // The Window object implements IWindowEventHandlers
        IWindowEventHandlers window = svgDoc.Window;

        // Subscribe to the OnBeforeUnload event
        window.OnBeforeUnload += OnBeforeUnloadHandler;

        // Simulate a navigation that triggers the unload sequence
        // (In a real scenario this happens when the document is closed or replaced)
        svgDoc.Close();   // Close triggers the unload events internally
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnBeforeUnloadHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Window is about to unload – performing cleanup.");
        // You can add any custom logic here (e.g., release resources, log, etc.)
    }
}
