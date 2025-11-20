using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Dom;              // SVGDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Obtain a builder for a <text> element.
        //    (Any element builder that implements IAttributeSetter /
        //     IPresentationAttributeSetter can be used.)
        var textBuilder = doc.Root.AddText("Hello Aspose.SVG");

        // 3. Set the dominant‑baseline attribute.
        //    Here we align the text vertically to the middle of the line.
        textBuilder.DominantBaseline(DominantBaseline.Middle);

        // 4. (Optional) add a few more presentation attributes.
        textBuilder.FontSize(32).Fill("darkblue");

        // 5. Save the SVG file.
        doc.Save("dominant-baseline-example.svg");
    }
}
