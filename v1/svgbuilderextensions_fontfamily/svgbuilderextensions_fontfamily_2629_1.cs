using Aspose.Svg;
using Aspose.Svg.Builder;      // contains the builder classes and the extension methods

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <text> element and set its font‑family.
        //    SvgTextBuilder implements IAttributeSetter & IPresentationAttributeSetter,
        //    so the FontFamily extension method is available.
        var textBuilder = new SvgTextBuilder(svgDoc)
                              .FontFamily("Arial");   // <-- sets font-family="Arial"

        // 3. Add the built element to the document.
        svgDoc.RootElement.AppendChild(textBuilder.Build());

        // 4. Save the result.
        svgDoc.Save("font-family-example.svg");
    }
}
