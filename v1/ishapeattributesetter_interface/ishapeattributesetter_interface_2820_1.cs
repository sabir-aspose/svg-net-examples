using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Get a builder for a <rect> element.
        //    The builder implements IShapeAttributeSetter.
        IShapeAttributeSetter rectBuilder = doc
            .CreateElementBuilder<SVGRectElement>()
            .SetX(10)               // from IXAttributeSetter (inherited)
            .SetY(20)               // from IYAttributeSetter (inherited)
            .SetWidth(150)          // from IWidthAttributeSetter (inherited)
            .SetHeight(100);        // from IHeightAttributeSetter (inherited)

        // 3. Set shape‑specific presentation attributes.
        //    These methods come from the inherited interfaces
        //    (e.g., IPresentationAttributeSetter, ICoreAttributeSetter).
        //    The exact method names are defined in those interfaces;
        //    here we illustrate the typical usage pattern.
        //    (Replace with the real method names from the SDK.)
        // rectBuilder.SetFill("red");
        // rectBuilder.SetStroke("black");
        // rectBuilder.SetStrokeWidth(2);

        // 4. Append the built element to the document.
        doc.RootElement.AppendChild(rectBuilder.Build());

        // 5. Save the SVG.
        doc.Save("shape.svg");
    }
}
