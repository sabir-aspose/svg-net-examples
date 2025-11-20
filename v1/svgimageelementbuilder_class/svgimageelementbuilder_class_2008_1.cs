using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build an <image> element
        var imageBuilder = new SVGImageElementBuilder()
            // set the image source (href attribute)
            .Attribute("href", "https://example.com/logo.png")
            // position and size
            .Attribute("x", "10")
            .Attribute("y", "20")
            .Attribute("width", "120")
            .Attribute("height", "60")
            // optional: keep aspect ratio
            .Attribute("preserveAspectRatio", "xMidYMid meet");

        // 3. Create the element inside the document
        SVGImageElement imageElement = imageBuilder.Build(doc);

        // 4. Append the image to the root <svg> element
        doc.RootElement.AppendChild(imageElement);

        // 5. Save the SVG file
        doc.Save("output.svg");
    }
}
