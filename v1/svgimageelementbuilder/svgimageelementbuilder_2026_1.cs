using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build an <image> element that embeds a PNG file.
        var imageBuilder = new SVGImageElementBuilder()
            // set required attributes: href (image source) and size/position
            .Attribute("href", "https://example.com/logo.png")
            .Attribute("x", "10")
            .Attribute("y", "20")
            .Attribute("width", "200")
            .Attribute("height", "100")

            // optional: attach a simple script to the image element
            .AddScript(script =>
            {
                script
                    .Attribute("type", "application/ecmascript")
                    .Content("console.log('Image loaded');");
            });

        // 3. Build the element and add it to the root <svg>.
        SVGImageElement imageElement = imageBuilder.Build(doc);
        doc.RootElement.AppendChild(imageElement);

        // 4. Save the SVG file.
        doc.Save("output.svg");
        Console.WriteLine("SVG with embedded image created.");
    }
}
