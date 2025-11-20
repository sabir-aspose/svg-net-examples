using System;
using Aspose.Svg;                 // Document, SvgSaveOptions, etc.
using Aspose.Svg.Dom;            // SVG element classes
using Aspose.Svg.Builder;        // SVG*ElementBuilder classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Define a reusable rectangle inside <defs>.
        var rect = new SVGRectElementBuilder()
                       .X("0").Y("0")
                       .Width("100").Height("50")
                       .Fill("orange")
                       .BuildElement(doc);
        rect.SetAttribute("id", "myRect");   // give it an id to reference
        doc.Root.AppendChild(rect);

        // 3. Build a <use> element that references the rectangle.
        var use = new SVGUseElementBuilder()
                      .Href("#myRect")               // reference the id above
                      .Attribute("x", "150")         // position of the instance
                      .Attribute("y", "30")
                      .BuildElement(doc);            // creates the SVGUseElement

        // 4. Add the <use> element to the document.
        doc.Root.AppendChild(use);

        // 5. Save the SVG.
        doc.Save("output.svg");
    }
}
