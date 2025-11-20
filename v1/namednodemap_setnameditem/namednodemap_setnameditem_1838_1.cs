using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document
        var doc = new SVGDocument();
        doc.Load("sample.svg");                     // any existing SVG file

        // 2. Get the first element (e.g., the root <svg> node)
        var root = doc.RootElement;                 // type: SvgElement

        // 3. Obtain the attribute map of that element
        NamedNodeMap attrs = root.Attributes;       // collection of Attr objects

        // 4. Create a new attribute (or reuse an existing one)
        Attr fillAttr = doc.CreateAttribute("fill"); // nodeName = "fill"
        fillAttr.Value = "red";

        // 5. Add / replace the attribute in the map
        attrs.SetNamedItem(fillAttr);               // ← the API we are demonstrating

        // 6. Save the modified SVG
        doc.Save("sample_modified.svg");
        Console.WriteLine("Attribute added – new file saved.");
    }
}
