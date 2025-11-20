using System;
using Aspose.Svg;
using Aspose.Svg.Window;          // IWindowEventHandlers lives here

class Program
{
    static void Main()
    {
        // Load an SVG document (any valid SVG file)
        var doc = new SvgDocument("sample.svg");

        // The document’s Window implements IWindowEventHandlers
        IWindowEventHandlers window = doc.Window;

        // Subscribe to the OnOnline event
        window.OnOnline += OnBrowserWentOnline;

        // Keep the application alive so the event can fire
        Console.WriteLine("Press ENTER to exit...");
        Console.ReadLine();
    }

    // Event handler that matches the DOMEventHandler delegate signature
    private static void OnBrowserWentOnline(object sender, DOMEventArgs e)
    {
        Console.WriteLine("The host went online – you can now fetch external resources.");
    }
}
