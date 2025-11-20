using Aspose.Svg;
using Aspose.Svg.Builder;          // builder‑related interfaces and extensions

class Program
{
    static void Main()
    {
        // 1️⃣ Create a builder for the root <svg> element.
        //    SVGRootElementBuilder implements ISVGElementBuilder and IConditionalProcessingAttributeSetter.
        var svgRootBuilder = new SVGRootElementBuilder();

        // 2️⃣ Set the requiredExtensions attribute.
        //    Here we declare that the document needs the (fictional) extension
        //    "http://example.com/svg/ext‑foo" to be processed.
        svgRootBuilder.RequiredExtensions("http://example.com/svg/ext-foo");

        // 3️⃣ Build the SVG document from the configured builder.
        //    Build() returns an SVGDocument that can be saved or further manipulated.
        SVGDocument document = svgRootBuilder.Build();

        // 4️⃣ Save the result.
        document.Save("output.svg");
    }
}
