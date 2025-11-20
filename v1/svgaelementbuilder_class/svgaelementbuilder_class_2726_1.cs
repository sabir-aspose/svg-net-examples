using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // For Document and SVGAElement
using Aspose.Svg.Builder;             // For the builder classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build an <a> element that points to an external file
        //    and forces the browser to download it as "sample.txt".
        var aBuilder = new SVGAElementBuilder()
                           .Attribute("href", "https://example.com/sample.txt")
                           .Download("sample.txt");

        // 3. Convert the builder into a concrete SVGAElement.
        SVGAElement aElement = aBuilder.Build(doc);

        // 4. (Optional) Add some visible content inside the link,
        //    e.g., a simple text element.
        var textBuilder = new SVGTextElementBuilder()
                              .Attribute("x", "10")
                              .Attribute("y", "30")
                              .AddA("Click to download");
        var text = textBuilder.Build(doc);
        aElement.AppendChild(text);

        // 5. Append the <a> element to the root <svg>.
        doc.RootElement.AppendChild(aElement);

        // 6. Save the SVG file.
        doc.Save("hyperlink.svg");
        Console.WriteLine("SVG with <a> element created.");
    }
}
