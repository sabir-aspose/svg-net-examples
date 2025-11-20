using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;          // contains ICompositeElementBuilder

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Obtain a composite element builder.
        //    The concrete type returned implements ICompositeElementBuilder.
        ICompositeElementBuilder builder = doc.CreateElementBuilder("circle");

        // 3. Set shape‑related attributes (from IShapeElementBuilder / IAttributeSetter).
        builder.SetAttribute("cx", "50");      // centre X
        builder.SetAttribute("cy", "50");      // centre Y
        builder.SetAttribute("r",  "40");      // radius

        // 4. Set paint‑server attributes (from IPaintServerElementBuilder).
        builder.SetAttribute("fill", "url(#grad1)");

        // 5. Add a simple animation (from IAnimationElementBuilder).
        builder.SetAttribute("attributeName", "r");
        builder.SetAttribute("from", "40");
        builder.SetAttribute("to",   "20");
        builder.SetAttribute("dur",  "2s");
        builder.SetAttribute("repeatCount", "indefinite");

        // 6. Build the SVG element and attach it to the document.
        SvgElement circle = builder.BuildElement(doc);
        doc.RootElement.AppendChild(circle);

        // 7. (Optional) Define the gradient that the circle refers to.
        var defs = doc.CreateElement("defs");
        var grad = doc.CreateElement("linearGradient");
        grad.SetAttribute("id", "grad1");
        grad.SetAttribute("x1", "0%");
        grad.SetAttribute("y1", "0%");
        grad.SetAttribute("x2", "100%");
        grad.SetAttribute("y2", "0%");

        var stop1 = doc.CreateElement("stop");
        stop1.SetAttribute("offset", "0%");
        stop1.SetAttribute("stop-color", "red");
        var stop2 = doc.CreateElement("stop");
        stop2.SetAttribute("offset", "100%");
        stop2.SetAttribute("stop-color", "blue");

        grad.AppendChild(stop1);
        grad.AppendChild(stop2);
        defs.AppendChild(grad);
        doc.RootElement.PrependChild(defs);

        // 8. Save the SVG file.
        doc.Save("composite-circle.svg", new SvgSaveOptions(SvgSaveType.Xml));
    }
}
