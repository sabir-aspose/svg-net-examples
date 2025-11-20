using System;
using Aspose.Svg;
using Aspose.Svg.Window;   // contains IWindowEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var doc = new SvgDocument();
        doc.Load("sample.svg");

        // The document’s Window implements IWindowEventHandlers
        IWindowEventHandlers window = doc.Window;

        // Subscribe to the OnPageShow event
        window.OnPageShow += OnPageShowHandler;

        // Trigger rendering (or any other operation that causes the page to be shown)
        // Here we simply call RenderToBitmap as an example – the actual method
        // depends on your rendering pipeline.
        using var bitmap = doc.RenderToBitmap(800, 600);
        bitmap.Save("output.png");
    }

    // Event handler matching the DOMEventHandler delegate signature
    private static void OnPageShowHandler(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG page has been shown.");
        // Place any custom logic you need here.
    }
}
