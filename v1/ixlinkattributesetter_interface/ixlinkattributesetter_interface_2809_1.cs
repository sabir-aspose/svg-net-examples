using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Obtain a builder for the <image> element.
        //    The builder implements IXLinkAttributeSetter.
        var imageBuilder = doc.CreateElementBuilder("image")
                               .Cast<IXLinkAttributeSetter>();

        // 3. Set the required XLink attribute (xlink:href) using the
        //    generic Attribute method inherited from IAttributeSetter.
        imageBuilder.Attribute("xlink:href", "https://example.com/logo.png");

        // 4. Optionally set other common attributes (width, height, etc.).
        imageBuilder.Attribute("x", "10")
                    .Attribute("y", "20")
                    .Attribute("width", "200")
                    .Attribute("height", "100");

        // 5. Append the built element to the SVG root.
        doc.RootElement.AppendChild(imageBuilder.Build());

        // 6. Save the SVG file.
        doc.Save("output.svg");
        Console.WriteLine("SVG with linked image saved as output.svg");
    }
}
