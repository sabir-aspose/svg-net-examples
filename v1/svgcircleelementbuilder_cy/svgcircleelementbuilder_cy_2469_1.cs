using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for a <circle> element
        var circleBuilder = new SVGCircleElementBuilder()
            .Cx(100, LengthType.Px)   // x‑coordinate of the centre
            .Cy(150, LengthType.Px)   // y‑coordinate of the centre (the method we are demonstrating)
            .R(50, LengthType.Px);    // radius

        // The builder now holds a fully‑configured <circle> element.
        // You can add it to an SVG document, a group, etc.
        // Example (assuming you have an SVGDocument instance called 'doc'):
        // doc.Root.AppendChild(circleBuilder.Build());

        // For this minimal demo we simply output the element as XML.
        // The Build() method (inherited from SVGElementBuilder) returns the actual SVGCircleElement.
        SVGCircleElement circle = circleBuilder.Build();
        System.Console.WriteLine(circle.OuterXml);
    }
}
