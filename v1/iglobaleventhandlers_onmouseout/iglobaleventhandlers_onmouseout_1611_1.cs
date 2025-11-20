using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document
        var doc = new SvgDocument();
        var rect = (SvgRect)doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "steelblue");

        // 2. Attach a handler for the OnMouseOut event
        //    All SVG elements implement IGlobalEventHandlers, so we can use the event directly.
        rect.OnMouseOut += Rect_OnMouseOut;

        // 3. Add the rectangle to the document
        doc.RootElement.AppendChild(rect);

        // 4. Save the SVG (the event will be usable when the SVG is displayed in a viewer that supports DOM events)
        doc.Save("mouseout_example.svg");
    }

    // Event handler – runs when the mouse leaves the rectangle
    private static void Rect_OnMouseOut(object sender, DOMEventArgs e)
    {
        // Cast back to the element to modify it (e.g., change fill colour)
        if (sender is SvgRect r)
        {
            r.SetAttribute("fill", "orange");   // visual feedback on mouse‑out
            Console.WriteLine("Mouse left the rectangle.");
        }
    }
}
