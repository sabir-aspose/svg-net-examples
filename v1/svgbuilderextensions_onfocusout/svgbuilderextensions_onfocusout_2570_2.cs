using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // 2. Add a rectangle and set its visual attributes
        var rectBuilder = docBuilder
            .AddRect()
            .X(10).Y(10)
            .Width(100).Height(50)
            .Fill("lightblue")
            .Stroke("black")
            .StrokeWidth(2);

        // 3. Attach an onfocusout handler (JavaScript)
        rectBuilder.OnFocusOut("handleFocusOut(evt)");

        // 4. Finish the document
        SvgDocument svgDoc = docBuilder.Build();

        // 5. Save the SVG file
        svgDoc.Save("focusout_example.svg");
    }
}
