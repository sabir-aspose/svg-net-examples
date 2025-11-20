using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SVGDocument();

        // 2. Build a <circle> element: centre (150,100), radius 80px.
        var circleBuilder = new SVGCircleElementBuilder()
                                .Cx(150)          // centre x
                                .Cy(100)          // centre y
                                .R(80);           // radius

        // 3. Append the built circle to the root <svg> element.
        document.RootElement.AppendChild(circleBuilder.Build());

        // 4. Retrieve the created element as SVGCircleElement.
        var circle = (SVGCircleElement)document.RootElement.LastChild;

        // 5. Read its attributes via SVGAnimatedLength.
        double cx = circle.Cx.BaseVal.Value;   // 150
        double cy = circle.Cy.BaseVal.Value;   // 100
        double r  = circle.R.BaseVal.Value;    // 80

        Console.WriteLine($"Circle – centre: ({cx}, {cy}), radius: {r}");

        // (Optional) Save the SVG to a file.
        document.Save("circle.svg");
    }
}
