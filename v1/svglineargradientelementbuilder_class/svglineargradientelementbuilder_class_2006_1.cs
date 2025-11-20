using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create an empty SVG document
using (var document = new Document())
{
    // 2. Build a <linearGradient> element
    var gradientBuilder = new SVGLinearGradientElementBuilder()
        .X1(0, LengthType.Px)   // start point (x‑coordinate)
        .X2(200, LengthType.Px); // end point (x‑coordinate)

    // 3. Materialise the element inside the document
    SVGLinearGradientElement gradient = gradientBuilder.Build(document);

    // 4. Give the gradient an id so it can be referenced
    gradient.Id = "myGrad";

    // 5. Add a couple of <stop> elements (required for a visible gradient)
    var stop1 = new SVGStopElement(document);
    stop1.Offset = "0%";
    stop1.StopColor = "red";
    gradient.AppendChild(stop1);

    var stop2 = new SVGStopElement(document);
    stop2.Offset = "100%";
    stop2.StopColor = "blue";
    gradient.AppendChild(stop2);

    // 6. Put the gradient into the <defs> section
    var defs = document.RootElement.GetOrCreateDefs();
    defs.AppendChild(gradient);

    // 7. Create a rectangle that uses the gradient as its fill
    var rectBuilder = new SVGRectElementBuilder()
        .X(10).Y(10).Width(180).Height(80)
        .Fill("url(#myGrad)");   // reference the gradient by id

    SVGRectElement rect = rectBuilder.Build(document);
    document.RootElement.AppendChild(rect);

    // 8. Save the SVG file
    document.Save("LinearGradientExample.svg");
}
