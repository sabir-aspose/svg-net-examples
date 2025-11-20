using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // for the builder helpers
using Aspose.Svg.Dom;              // SVGDocument, SVGCircleElement, etc.
using Aspose.Svg.Dom.Css;          // LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <circle> with a centre at (120, 80) and radius 40.
        var circleBuilder = new SVGCircleElementBuilder()
                                .Cx(120, LengthType.Px)   // <-- set cx
                                .Cy(80, LengthType.Px)    // set cy
                                .R(40, LengthType.Px);    // set radius

        // 3. Convert the builder into an actual SVGCircleElement.
        //    The builder’s Build() method returns the concrete element.
        SVGCircleElement circle = (SVGCircleElement)circleBuilder.Build();

        // 4. Add the circle to the document’s root <svg> element.
        doc.RootElement.AppendChild(circle);

        // 5. Read back the cx value via the SVGCircleElement.Cx property.
        SVGAnimatedLength cxAnimated = circle.Cx;          // the property we are interested in
        double cxValue = cxAnimated.BaseVal.Value;        // current (base) value in user units

        Console.WriteLine($"The circle’s centre X‑coordinate (cx) = {cxValue} px");

        // (Optional) Save the SVG to verify the output.
        doc.Save("output.svg");
    }
}
