using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;            // Contains IGlobalEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Create a new SVG document (it implements IGlobalEventHandlers)
        var svgDoc = new SvgDocument();

        // Subscribe to the OnLoad event
        svgDoc.OnLoad += OnSvgLoaded;

        // Load an SVG file – when loading completes the handler is invoked
        svgDoc.Load("sample.svg");
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnSvgLoaded(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG document has been loaded successfully.");
        // You can now work with the document, e.g. inspect its DOM, render, etc.
    }
}
