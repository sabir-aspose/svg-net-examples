using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a builder for a <line> element.
        var lineBuilder = new SVGLineElementBuilder()
            // start point (x1, y1) – other setters exist in the same builder
            .X1(30)                     // x‑coordinate of the start point
            .Y1(40)                     // y‑coordinate of the start point
            // end point (x2, y2)
            .X2(180)                    // x‑coordinate of the end point
            .Y2(120)                    // y‑coordinate of the end point
            // optional visual styling
            .Stroke("steelblue")        // line colour
            .StrokeWidth(3);            // line thickness

        // 2️⃣ Build the actual SVGLineElement.
        SVGLineElement lineElement = lineBuilder.Build();

        // 3️⃣ Create an SVG document, add the line, and save.
        var document = new SVGDocument();
        document.Root.AppendChild(lineElement);
        document.Save("SimpleLine.svg");
    }
}
