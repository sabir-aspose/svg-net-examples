using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Window;          // IWindow interface

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG file will do)
        var doc = new SvgDocument("sample.svg");

        // The document’s browsing context exposes an IWindow instance
        IWindow win = doc.Window;   // IWindow.Window property is confirmed

        // Show a simple modal alert
        win.Alert("Processing of the SVG has finished.");

        Console.WriteLine("Alert was dismissed – program continues.");
    }
}
