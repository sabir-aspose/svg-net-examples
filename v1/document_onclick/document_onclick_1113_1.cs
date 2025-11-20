using System;
using Aspose.Svg.Dom;          // Document, Element, DOMEventHandler

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (or load one with a constructor that
        //    accepts a stream/file – that overload exists in the library).
        Document svgDoc = new Document();

        // 2. Attach a handler to the OnClick event.
        svgDoc.OnClick += Document_OnClick;

        // 3. (Optional) Add a simple rectangle so the document has something
        //    visible that can be clicked when rendered.
        Element rect = svgDoc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        svgDoc.DocumentElement.AppendChild(rect);

        // 4. Render or display the document with an Aspose.SVG viewer.
        //    When the user clicks anywhere inside the SVG, Document_OnClick
        //    will be executed.
        //    (Rendering code is omitted – focus is on the event subscription.)
    }

    // Event handler that matches the DOMEventHandler delegate signature.
    private static void Document_OnClick(object sender, DOMEventArgs e)
    {
        Console.WriteLine("SVG document was clicked!");
        // You can inspect e.Target, e.CurrentTarget, etc., if needed.
    }
}
