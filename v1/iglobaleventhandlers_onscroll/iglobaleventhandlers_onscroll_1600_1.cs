using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple file will do)
        var doc = new SvgDocument("sample.svg");

        // The root <svg> element implements IGlobalEventHandlers
        var root = doc.RootElement;   // type: SvgSvgElement

        // Subscribe to the OnScroll event
        root.OnScroll += OnSvgScroll;

        // (Optional) Force a render – the event will fire only when a scroll
        // occurs in an interactive viewer. Here we just demonstrate the hookup.
        Console.WriteLine("Scroll handler attached. Press any key to exit.");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnSvgScroll(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG viewport scrolled at: " + DateTime.Now);
        // You can inspect e.Target, e.Type, etc., if needed
    }
}
