using Aspose.Svg;
using Aspose.Svg.Builder;          // builder‑related extensions
using Aspose.Svg.Builder.Enums;   // FontStyle, FontWeight, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a <text> element inside the root <svg>.
        //    SVGTextElementBuilder implements IAttributeSetter &
        //    IPresentationAttributeSetter, so the extension methods are available.
        var textBuilder = svgDoc.Root()
            .AddText("Hello Aspose!")          // create the <text> element
            .FontFamily("Arial")               // set font-family
            .FontWeight(FontWeight.Bold)       // set font-weight
            .FontStyle(FontStyle.Italic);      // <-- set font-style

        // 3. Save the SVG file.
        svgDoc.Save("output.svg");
    }
}
