using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Events;

class Program
{
    static void Main()
    {
        // 1. Create a simple SVG document with a rectangle.
        var doc = new SVGDocument();
        var rect = doc.CreateElementNS(SVGNamespace.SVG, "rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "lightblue");
        doc.RootElement.AppendChild(rect);

        // 2. Simulate a mouse click where the Ctrl key is held.
        //    The init dictionary can contain the "ctrlKey" entry.
        var init = new Dictionary<string, object>
        {
            { "ctrlKey", true }          // Ctrl key is pressed
        };
        var mouseEvent = new MouseEvent("click", init);

        // 3. Use the CtrlKey property.
        if (mouseEvent.CtrlKey)
        {
            Console.WriteLine("Ctrl key was pressed during the click.");
            // Example reaction: change the rectangle colour.
            rect.SetAttribute("fill", "orange");
        }
        else
        {
            Console.WriteLine("Ctrl key was NOT pressed.");
        }

        // 4. (Optional) Save the SVG to see the colour change.
        doc.Save("result.svg");
    }
}
