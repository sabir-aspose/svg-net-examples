using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a simple rectangle (it implements IGlobalEventHandlers).
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "60");
        rect.SetAttribute("fill", "orange");

        // 3. Subscribe to the OnClick event.
        //    The delegate type is DOMEventHandler (defined by Aspose.SVG).
        rect.OnClick += (sender, e) =>
        {
            Console.WriteLine("Rectangle was clicked!");
            // You can modify the element here, e.g. change its colour.
            ((SvgElement)sender).SetAttribute("fill", "lime");
        };

        // 4. Append the rectangle to the document root.
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG – the click handler will work when the file is opened
        //    in an SVG‑aware viewer that supports DOM events (e.g. Aspose.SVG viewer
        //    or a browser that loads the SVG via Aspose.SVG’s rendering engine).
        doc.Save("ClickableRect.svg");
    }
}
