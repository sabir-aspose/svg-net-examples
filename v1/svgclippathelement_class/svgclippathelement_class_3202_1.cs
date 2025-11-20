using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class ClipPathDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <clipPath> element
        var clipPath = (SVGClipPathElement)doc.CreateElement("clipPath");

        // 3. Assign an id – the Attributes collection is the only
        //    confirmed way to set/get element attributes.
        clipPath.Attributes["id"] = "myClip";

        // 4. Create a rectangle that will be used as the clipping shape
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.Attributes["x"] = "0";
        rect.Attributes["y"] = "0";
        rect.Attributes["width"] = "100";
        rect.Attributes["height"] = "100";

        // 5. Append the rectangle to the clipPath (standard DOM method)
        clipPath.AppendChild(rect);

        // 6. Add the clipPath to the document’s <defs> section
        var defs = (SVGDefsElement)doc.CreateElement("defs");
        defs.AppendChild(clipPath);
        doc.RootElement.AppendChild(defs);

        // 7. Create a circle that will be clipped by the clipPath
        var circle = (SVGCircleElement)doc.CreateElement("circle");
        circle.Attributes["cx"] = "50";
        circle.Attributes["cy"] = "50";
        circle.Attributes["r"]  = "80";
        // Reference the clipPath by its id
        circle.Attributes["clip-path"] = "url(#myClip)";

        // 8. Add the circle to the SVG root
        doc.RootElement.AppendChild(circle);

        // 9. Inspect the clipPath – e.g., number of child elements
        Console.WriteLine($"ClipPath contains {clipPath.ChildElementCount} child element(s).");

        // 10. Save the result
        doc.Save("clipped.svg");
    }
}
