using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document (root <svg> element)
        var doc = new Document();
        var svg = doc.CreateElement("svg");
        svg.SetAttribute("width", "200");
        svg.SetAttribute("height", "100");
        doc.AppendChild(svg);

        // Add a selectable rectangle
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "160");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "lightblue");
        // The element is selectable by default; no extra attribute is required
        svg.AppendChild(rect);

        // 2. Subscribe to the OnSelect event
        doc.OnSelect += Document_OnSelect;

        // 3. (In a real UI scenario the user would click the rectangle.)
        //    For demonstration we manually dispatch a synthetic select event.
        //    The DOM provides DispatchEvent, but the exact call is outside the
        //    scope of the retrieved documentation – the important part is the
        //    subscription shown above.

        Console.WriteLine("Select the rectangle in a viewer to see the event.");
        Console.ReadKey();
    }

    // Event handler that matches the DOMEventHandler delegate
    private static void Document_OnSelect(object sender, DOMEventArgs e)
    {
        Console.WriteLine("OnSelect event fired – an element was selected.");
    }
}
