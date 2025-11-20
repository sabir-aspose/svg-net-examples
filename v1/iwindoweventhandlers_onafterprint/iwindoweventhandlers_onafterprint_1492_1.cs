using System;
using Aspose.Svg;
using Aspose.Svg.Window;          // contains IWindowEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var doc = new SvgDocument("sample.svg");

        // The window object implements IWindowEventHandlers
        var window = doc.Window;

        // Subscribe to the OnAfterPrint event
        window.OnAfterPrint += OnAfterPrintHandler;

        // Trigger printing – the actual print call is part of the window API
        // (here we just illustrate the flow; the real method may be Window.Print())
        // window.Print();   // <-- uncomment when the Print method is available

        Console.WriteLine("Print started – wait for OnAfterPrint to fire...");
    }

    // Event handler that runs after the print operation finishes
    private static void OnAfterPrintHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Print operation completed.");
        // Additional post‑print logic can be placed here
    }
}
