using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the builder types

class Program
{
    static void Main()
    {
        // A builder that creates a <line> element.
        // All builder types in Aspose.Svg implement IAttributeSetter
        // and IPresentationAttributeSetter, so the extension is available.
        var lineBuilder = new SvgLineBuilder()
            // Set a dash pattern: 5‑unit dash, 3‑unit gap, repeat.
            .StrokeDashArray(5, 3);

        // The builder can now be added to an SVG document (omitted for brevity).
        // For example:
        // var doc = new SvgDocument();
        // doc.RootElement().Add(lineBuilder.Build());
        // doc.Save("dashedLine.svg");
    }
}
