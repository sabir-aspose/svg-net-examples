using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Builder;        // Builder classes
using Aspose.Svg.Dom;            // SVGDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (800 × 600 px)
        var doc = new SVGDocument();
        doc.Width = 800;
        doc.Height = 600;

        // 2. Build a <circle> element:
        //    • centre at (200,150)   – Cx / Cy
        //    • radius 80 px          – R
        var circleBuilder = new SVGCircleElementBuilder()
                                .Cx(200)                 // x‑coordinate of centre
                                .Cy(150)                 // y‑coordinate of centre
                                .R(80);                  // radius (default unit = px)

        // 3. Convert the builder to an actual SVG element and add it to the document.
        //    The builder inherits from SVGElementBuilder<SVGCircleElement>,
        //    so calling Build() returns the concrete SVGCircleElement.
        SVGCircleElement circle = circleBuilder.Build();

        // 4. Append the circle to the root <svg> element.
        doc.RootElement.AppendChild(circle);

        // 5. Save the SVG file.
        doc.Save("circle.svg");
        Console.WriteLine("SVG file created.");
    }
}
