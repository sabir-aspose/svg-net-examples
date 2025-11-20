using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a prefixed root element.
        //    (Assume test.svg contains: <svg:svg xmlns:svg="http://www.w3.org/2000/svg">…</svg:svg>)
        var doc = new SVGDocument("test.svg");

        // 2. The document element is a Node (inherits from Aspose.Svg.Dom.Node).
        Node root = doc.DocumentElement;   // root is the <svg:svg> element

        // 3. Read the existing namespace prefix.
        Console.WriteLine($"Original prefix: {root.Prefix ?? "null"}");

        // 4. Change the prefix – the namespace URI stays the same, only the prefix text changes.
        root.Prefix = "mysvg";

        // 5. Verify the change.
        Console.WriteLine($"New prefix: {root.Prefix}");

        // 6. Save the modified SVG (the prefix will appear as <mysvg:svg …>).
        doc.Save("test_modified.svg");
    }
}
