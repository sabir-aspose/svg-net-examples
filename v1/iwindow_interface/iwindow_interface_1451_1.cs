using System;
using Aspose.Svg;                 // core SVG types
using Aspose.Svg.Dom;            // SVG DOM
using Aspose.Svg.Window;         // IWindow, DOMEventHandler

class Program
{
    static void Main()
    {
        // 1. Load an SVG file.
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Get the window that hosts the document.
        IWindow window = svgDoc.Window;          // IBrowsingContext.Window

        // 3. Change the browsing‑context name.
        window.Name = "MySvgWindow";

        // 4. Subscribe to global window events.
        window.OnOnline  += (DOMEvent e) => Console.WriteLine("Browser is online");
        window.OnOffline += (DOMEvent e) => Console.WriteLine("Browser is offline");

        // 5. Schedule a one‑time callback (2 seconds later).
        int timeoutId = window.SetTimeout(
            new Action(() =>
            {
                Console.WriteLine("Timeout fired – turning the SVG red");
                // Example modification: set the root <svg> fill attribute.
                svgDoc.RootElement.SetAttribute("fill", "red");
            }),
            2000);   // timeout in milliseconds

        // (Optional) Wait so the timeout can fire before the program ends.
        System.Threading.Thread.Sleep(2500);

        // 6. Clean up.
        window.Dispose();
    }
}
