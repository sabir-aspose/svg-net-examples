using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG that contains a <rect> element)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Get the first <rect> element from the document
        SvgElement rect = (SvgElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // The element implements IGlobalEventHandlers – attach a handler for OnMouseLeave
        ((IGlobalEventHandlers)rect).OnMouseLeave += Rect_OnMouseLeave;

        // (Optional) render the SVG so the event can be triggered in a viewer.
        // Here we just save the document; the event will fire when the SVG is displayed
        // in a UI that supports Aspose.SVG interactive rendering.
        doc.Save("output.svg");
    }

    // This method matches the DOMEventHandler delegate signature.
    private static void Rect_OnMouseLeave(object sender, DOMEventArgs e)
    {
        Console.WriteLine("Mouse left the rectangle element.");
    }
}
