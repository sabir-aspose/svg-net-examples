using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Builder;        // Builder extensions (including OnMouseOver)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a simple <rect> element.
        //    The concrete builder type (SvgRectBuilder) implements
        //    ISVGElementBuilder and IGlobalEventAttributeSetter,
        //    therefore the extension method can be used.
        var rectBuilder = new SvgRectBuilder()
            .SetX(20)                     // position X
            .SetY(20)                     // position Y
            .SetWidth(150)                // width
            .SetHeight(100)               // height
            .SetFill("lightblue")         // fill colour
            // 3. Attach a mouse‑over handler.
            .OnMouseOver("alert('Mouse over the rectangle!')");

        // 4. Add the built rectangle to the document.
        rectBuilder.Build(svgDoc.RootElement);

        // 5. Save the SVG file.
        svgDoc.Save("RectangleWithMouseOver.svg");
        Console.WriteLine("SVG file created.");
    }
}
