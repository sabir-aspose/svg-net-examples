using Aspose.Svg;
using Aspose.Svg.Builder;          // builder extensions
using Aspose.Svg.Rendering.Image; // for the TextRendering enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Get a builder for the root <svg> element.
        var rootBuilder = new SVGRootElementBuilder(doc);

        // 3. Add a <text> element and set the text‑rendering hint.
        rootBuilder
            .AddText(
                content: "Hello Aspose!",
                x: 20,                     // X position
                y: 40,                     // Y position
                fontSize: 24)              // Font size
            .TextRendering(TextRendering.OptimizeLegibility); // ← the API we are demonstrating

        // 4. Save the resulting SVG file.
        doc.Save("output.svg");
    }
}
