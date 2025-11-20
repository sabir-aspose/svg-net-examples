using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // contains IGlobalEventHandlers and DOMEventHandler

class Program
{
    static void Main()
    {
        // Load a simple SVG document (or create a new one)
        var svgDoc = new SVGDocument();
        var root   = svgDoc.RootElement;               // root implements IGlobalEventHandlers

        // Attach a handler to the OnAbort event
        root.OnAbort += (sender, args) =>
        {
            Console.WriteLine("Abort event received.");
        };

        // Simulate an abort – in real scenarios the abort is triggered by the
        // rendering engine or by calling Abort() on a media element.
        // Here we invoke the event manually for demonstration purposes:
        root.OnAbort?.Invoke(root, EventArgs.Empty);

        // Save the document (optional)
        svgDoc.Save("output.svg");
    }
}
