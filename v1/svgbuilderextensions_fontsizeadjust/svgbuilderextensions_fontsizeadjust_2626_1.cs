using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <text> element.
        //    SvgTextBuilder implements IAttributeSetter / IPresentationAttributeSetter,
        //    so the FontSizeAdjust extension is available.
        var textBuilder = new SvgTextBuilder(svgDoc)
                              .Content("Hello, Aspose.SVG!")   // set the text content
                              .FontSize(32)                    // optional: set font-size
                              .FontSizeAdjust(0.6);            // <-- sets font-size-adjust

        // 3. Add the built element to the SVG root.
        svgDoc.RootElement.AppendChild(textBuilder.Build());

        // 4. Save the result.
        svgDoc.Save("font-size-adjust-example.svg");
    }
}
