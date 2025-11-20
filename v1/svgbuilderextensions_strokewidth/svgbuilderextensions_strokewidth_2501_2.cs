using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Rendering;        // for LengthType

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a simple rectangle (any builder that implements
        //    IAttributeSetter / IPresentationAttributeSetter can be used)
        var rectBuilder = svgDoc.RootElement()
                               .CreateRectangleBuilder()   // builder for <rect>
                               .X(20)                       // X‑position
                               .Y(20)                       // Y‑position
                               .Width(150)                  // width attribute
                               .Height(80)                  // height attribute
                               .Stroke("black")             // stroke colour
                               .StrokeWidth(4, LengthType.Px); // ← set stroke‑width

        // 3. Finish the element and add it to the document
        rectBuilder.Build();

        // 4. Save the SVG file
        svgDoc.Save("rectangle.svg");
    }
}
