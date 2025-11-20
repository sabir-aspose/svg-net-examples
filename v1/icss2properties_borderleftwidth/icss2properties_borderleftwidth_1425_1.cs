using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Dom;            // DOM classes (SvgDocument, SvgElement, etc.)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Add a simple rectangle element
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightblue");
        doc.RootElement.AppendChild(rect);

        // 3. Access the element's style (it implements ICSS2Properties)
        var style = rect.Style;               // style : ICSS2Properties

        // 4. Set the left‑border width using the BorderLeftWidth property
        style.BorderLeftWidth = "4px";        // any valid CSS length

        // 5. Optionally set other border properties so the border becomes visible
        style.BorderLeftStyle = "solid";      // (border‑style property)
        style.BorderLeftColor = "#ff0000";    // (border‑color property)

        // 6. Save the SVG to a file
        doc.Save("BorderLeftWidthExample.svg");
        Console.WriteLine("SVG saved.");
    }
}
