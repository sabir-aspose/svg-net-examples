using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Path to an SVG file (any valid SVG will do)
        const string svgPath = @"C:\Temp\sample.svg";

        // Load the SVG document synchronously – the constructor blocks until loading finishes
        var doc = new SVGDocument(svgPath);

        // Subscribe to the OnLoad event
        doc.OnLoad += Document_OnLoad;

        // At this point the document is already loaded, but the event handler
        // will be invoked immediately after the constructor finishes.
        // You can now work with the DOM, e.g.:
        Console.WriteLine($"Root element: {doc.RootNode.NodeName}");
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Document_OnLoad(object sender, DOMEventArgs e)
    {
        Console.WriteLine("✅ SVG document has been loaded successfully.");
        // Example of DOM manipulation:
        // var doc = (Document)sender;
        // var title = doc.CreateElement("title");
        // title.TextContent = "Added by OnLoad handler";
        // doc.RootNode.AppendChild(title);
    }
}
