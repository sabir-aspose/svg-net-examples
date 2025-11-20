using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // Document‑related interfaces
using Aspose.Svg.Window;         // IWindow and related types

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any simple SVG will do)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Obtain the browsing context of the document
        //    IBrowsingContext is implemented by SvgDocument
        IBrowsingContext browsingContext = svgDoc;

        // 3. Get the window that belongs to this context
        IWindow currentWindow = browsingContext.Window;

        // 4. Use IWindow.Top to reach the top‑level window
        IWindow topWindow = currentWindow.Top;

        // 5. Demonstrate that we really have the top window.
        //    The Name property is defined on IWindow, so we can read it.
        Console.WriteLine($"Current window name : {currentWindow.Name}");
        Console.WriteLine($"Top‑level window name: {topWindow.Name}");

        // 6. Clean up
        svgDoc.Dispose();
    }
}
