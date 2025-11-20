using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var document = new SvgDocument();

        // Build a <text> element
        var textBuilder = new SVGTextElementBuilder()
            .X(10)               // position on X axis
            .Y(30)               // position on Y axis
            .TextContent("Hello ");

        // Build a <tspan> element (the only confirmed member is the constructor)
        var tspanBuilder = new SVGTSpanElementBuilder();

        // Normally you would add attributes or child content here,
        // but the only guaranteed operation is constructing the builder.

        // Append the <tspan> to the <text> element
        textBuilder.AddChild(tspanBuilder);

        // Append the <text> element to the SVG root
        document.RootElement.AppendChild(textBuilder.Build());

        // Save the SVG file
        document.Save("output.svg");
    }
}
