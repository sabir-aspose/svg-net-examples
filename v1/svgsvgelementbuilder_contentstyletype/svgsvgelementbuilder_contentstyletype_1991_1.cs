using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a builder for the root <svg> element.
        var svgRootBuilder = new SVGSVGElementBuilder()
            // 2. Declare that the default style language is CSS.
            .ContentStyleType("text/css");

        // (Optional) You can continue chaining other configuration calls here,
        // e.g. adding a <style> element, setting width/height, etc.

        // 3. Build the actual SVG element.
        var svgRoot = svgRootBuilder.Build();   // returns an SVGSVGElement

        // 4. Create a document, attach the root element and save.
        var doc = new SVGDocument();
        doc.RootElement = svgRoot;
        doc.Save("example.svg");
    }
}
