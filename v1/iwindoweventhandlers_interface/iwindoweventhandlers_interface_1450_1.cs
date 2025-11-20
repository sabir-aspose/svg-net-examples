using System;
using Aspose.Svg;                 // core SVG types
using Aspose.Svg.Window;          // IWindowEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load an SVG document (the file path is just an example)
        var svgDoc = new SvgDocument("sample.svg");

        // --------------------------------------------------------------
        // Get the window object that implements IWindowEventHandlers.
        // In Aspose.SVG the document’s Window property returns such an object.
        // --------------------------------------------------------------
        IWindowEventHandlers window = svgDoc.Window;

        // Subscribe to the “before unload” event
        window.OnBeforeUnload += (sender, e) =>
        {
            Console.WriteLine(">>> Window is about to unload.");
        };

        // Subscribe to the “hash change” event
        window.OnHashChange += (sender, e) =>
        {
            Console.WriteLine(">>> URL hash changed.");
        };

        // (Optional) trigger a navigation that will fire the events.
        // The exact method to navigate is not shown in the current docs,
        // but any operation that causes the SVG document to be closed or
        // its location hash to change will raise the handlers above.
    }
}
