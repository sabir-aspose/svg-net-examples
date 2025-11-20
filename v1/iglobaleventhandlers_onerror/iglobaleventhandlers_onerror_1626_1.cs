using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load a simple SVG document (any document will do)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element implements IGlobalEventHandlers
        var root = doc.RootElement;               // type: SVGSVGElement

        // Subscribe to the OnError event
        root.OnError += Root_OnError;

        // Force an error – for demonstration we try to load a non‑existent external image
        // (the <image> element will raise the error on the root element)
        var img = doc.CreateElement("image");
        img.SetAttribute("href", "nonexistent.png");
        root.AppendChild(img);

        // Trigger rendering (the error will be raised during this call)
        // In a real scenario you would render or otherwise process the document.
        try
        {
            doc.RenderToFile("output.png");
        }
        catch { /* rendering may still succeed; the error event is already handled */ }
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Root_OnError(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG error reported:");
        Console.WriteLine($"  Target element: {((ISvgElement)sender).TagName}");
        Console.WriteLine($"  Message: {e.Message}");
    }
}
