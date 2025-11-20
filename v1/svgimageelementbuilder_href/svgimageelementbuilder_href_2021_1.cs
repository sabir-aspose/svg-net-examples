using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build an <image> element and set its href to an external PNG file.
        var imageBuilder = new SVGImageElementBuilder()
                               .Href("https://example.com/logo.png");   // ← the URL of the image

        // 3. Append the built element to the root <svg>.
        svgDoc.Root.AppendChild(imageBuilder.Build());

        // 4. Save the resulting SVG file.
        svgDoc.Save("result.svg");
    }
}
