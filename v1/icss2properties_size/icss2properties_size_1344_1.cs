using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Create the root <svg> element (it implements ICSS2Properties).
        var root = doc.CreateElement("svg") as SVGSVGElement;

        // 3. Set the CSS2 size property – e.g. an A4 page.
        //    The property is a simple string, so any valid CSS size value works.
        ((ICSS2Properties)root).Size = "210mm 297mm";

        // 4. Add a simple rectangle so the file is not empty.
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        root.AppendChild(rect);

        // 5. Attach the root element to the document and save.
        doc.AppendChild(root);
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with size = " + ((ICSS2Properties)root).Size);
    }
}
