using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SVGDocument("sample.svg");

        // Get the root <svg> element – it implements IGlobalEventHandlers
        var root = doc.RootElement;          // type: SVGSVGElement

        // Subscribe to the OnKeyDown event
        root.OnKeyDown += Root_OnKeyDown;

        // Give the element focus so it can receive keyboard events
        // (in a real UI you would render the document and set focus there)
        root.Focus();

        // Keep the console alive – in a UI app the message loop would do this
        Console.WriteLine("Press any key inside the SVG window...");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void Root_OnKeyDown(object sender, DOMEventArgs e)
    {
        // e.KeyCode contains the virtual‑key code of the pressed key
        Console.WriteLine($"Key down: {(Keys)e.KeyCode}");
    }
}
