using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom.Css;   // contains the Spacing enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <text> element, set its content and word‑spacing.
        svgDoc.RootElement()
              .AddText("Hello world from Aspose.SVG")
              .WordSpacing(Spacing.Wide);   // ← adds word-spacing="wide"

        // 3. Save the result.
        svgDoc.Save("WordSpacingExample.svg");
    }
}
