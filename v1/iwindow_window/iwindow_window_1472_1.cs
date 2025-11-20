using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // For IBrowsingContext
using Aspose.Svg.Window;        // For IWindow

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var doc = new SvgDocument("sample.svg");

        // 2. Obtain the browsing context that owns the document
        //    (IBrowsingContext is exposed by the document)
        IBrowsingContext browsingContext = doc.BrowsingContext;

        // 3. Get the top‑level window object
        IWindow topWindow = browsingContext.Window;

        // 4. From that window, obtain its WindowProxy via the Window property
        IWindow proxy = topWindow.Window;

        // 5. Use a window method – show a modal alert
        proxy.Alert("Hello from IWindow.Window!");

        // 6. Access another window‑level property (the topmost window proxy)
        IWindow topProxy = proxy.Top;
        Console.WriteLine("Top window name: " + topProxy.Name);
    }
}
