using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load or create a document that already contains a graphic.
        //    Here we assume a simple SVG file with a rectangle having id="myRect".
        Document doc = new Document("input.svg");

        // 2. Build a <use> element that references the rectangle.
        SVGUseElementBuilder useBuilder = new SVGUseElementBuilder()
                                            .Href("#myRect")               // reference the element
                                            .Attribute("x", "50")          // optional extra attributes
                                            .Attribute("y", "20");

        // 3. Create the SVGUseElement instance.
        var useElement = useBuilder.Build(doc);   // returns an SVGUseElement

        // 4. Append the <use> element to the root of the document.
        doc.Root.AppendChild(useElement);

        // 5. Save the modified SVG.
        doc.Save("output.svg");
    }
}
