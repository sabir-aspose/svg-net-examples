using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file into a Document (the Document itself is an EventTarget)
        using (var doc = new Document("sample.svg"))
        {
            // Get the root <svg> element – also an EventTarget
            SvgSvgElement root = doc.RootElement;

            // (Optional) Dispatch a custom event to demonstrate that the node works
            var customEvent = doc.CreateEvent("Event");
            root.DispatchEvent(customEvent);

            // When we are done with the node, release its unmanaged resources
            root.Dispose();   // frees native memory held by the element
        }   // Document.Dispose() is called automatically by the using‑block
    }
}
