using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG document
        var doc = new SVGDocument();
        doc.LoadSvg(@"example.svg");               // <-- your SVG file

        // 2. Find the first <rect> element (any element works)
        var rect = doc.QuerySelector("rect") as SVGRectElement;
        if (rect == null) return;

        // 3. Get the attribute node we want to delete.
        //    Here we remove the "fill" attribute.
        var fillAttr = rect.GetAttributeNode("fill");
        if (fillAttr == null) return;

        // 4. Remove the attribute node from the element
        rect.RemoveAttributeNode(fillAttr);

        // 5. (Optional) Save the modified SVG to see the result
        doc.Save(@"example_modified.svg");
        Console.WriteLine("The 'fill' attribute has been removed.");
    }
}
