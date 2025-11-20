using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <linearGradient> element.
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .AddStop(stop => stop
                .Offset("0%")
                .StopColor("red"))
            .AddStop(stop => stop
                .Offset("100%")
                .StopColor("blue"));

        // 3. Attach a <script> element to the gradient.
        gradientBuilder.AddScript(script => script
            .Type("text/javascript")               // set MIME type
            .Content("console.log('gradient script');")); // inline JS

        // 4. Add the gradient to the document’s <defs> section.
        doc.RootElementBuilder
            .AddDefs(defs => defs
                .AddElement(gradientBuilder));

        // 5. Save the SVG file.
        doc.Save("gradient-with-script.svg");
    }
}
