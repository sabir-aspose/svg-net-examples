using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <linearGradient> element.
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .X1(0, LengthType.Px)   // start‑point x = 0px
            .Y1(0, LengthType.Px)   // start‑point y = 0px
            .X2(0, LengthType.Px)   // end‑point x = 0px (vertical gradient)
            .Y2(100, LengthType.Px); // end‑point y = 100px

        // 3. Obtain the concrete SVGLinearGradientElement.
        SVGLinearGradientElement gradient = gradientBuilder.Build();

        // 4. Give the gradient an id so it can be referenced.
        gradient.Id = "myGrad";

        // 5. Add the gradient to the <defs> section of the document.
        var defs = doc.RootElement.GetOrCreateDefs();
        defs.AppendChild(gradient);

        // 6. Use the gradient to fill a rectangle.
        var rect = new SVGRectElement(doc);
        rect.X = 10; rect.Y = 10; rect.Width = 180; rect.Height = 80;
        rect.SetAttribute("fill", "url(#myGrad)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG.
        doc.Save("linearGradient_example.svg");
    }
}
