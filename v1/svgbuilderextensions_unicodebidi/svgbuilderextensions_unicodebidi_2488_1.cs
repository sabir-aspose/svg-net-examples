using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Builder.Enums;   // (the enum lives in the Builder namespace)

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Build a <text> element.
        //    The concrete builder type (e.g., SvgTextBuilder) implements
        //    IAttributeSetter and IPresentationAttributeSetter, so the
        //    UnicodeBidi extension is available.
        var textBuilder = new SvgTextBuilder()
            .UnicodeBidi(UnicodeBidi.Isolate)   // ← set unicode‑bidi attribute
            .SetAttribute("x", "20")            // position the text
            .SetAttribute("y", "40")
            .SetContent("مرحبا world");          // mixed RTL/LTR sample

        // 3. Add the built element to the document.
        svgDoc.RootElement().AppendChild(textBuilder.Build());

        // 4. Save the result.
        svgDoc.Save("unicode-bidi-example.svg");
    }
}
