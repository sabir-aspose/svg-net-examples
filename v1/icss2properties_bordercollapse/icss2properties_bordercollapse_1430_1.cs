using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;               // <svg> element

        // 2. Cast the element to ICSS2Properties – all SVG elements implement this interface
        if (root is ICSS2Properties cssProps)
        {
            // 3. Set the CSS border‑collapse property
            cssProps.BorderCollapse = "collapse";
        }

        // 4. (Optional) add a simple rectangle so we can see the file is valid
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "lightblue");
        root.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with BorderCollapse = collapse");
    }
}
