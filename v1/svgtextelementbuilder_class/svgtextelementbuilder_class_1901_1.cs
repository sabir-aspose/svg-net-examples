using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <text> element at (50,50) with the string "Hello Aspose"
        var textBuilder = new SVGTextElementBuilder()
            .Attribute("x", "50")
            .Attribute("y", "50")
            .Attribute("font-size", "24")
            .Attribute("fill", "darkblue");

        // 3. Optionally add a hyperlink to part of the text
        textBuilder.AddA(a =>
        {
            a.Attribute("href", "https://www.aspose.com")
             .Attribute("target", "_blank")
             .Attribute("fill", "red")
             .Attribute("font-weight", "bold")
             .Attribute("x", "50")   // position inside the <a>
             .Attribute("y", "50")
             .Attribute("text", "Aspose");
        });

        // 4. Build the element and attach it to the root <svg>
        var textElement = textBuilder.Build(doc);
        doc.RootElement.AppendChild(textElement);

        // 5. Save the SVG file
        doc.Save("TextWithLink.svg");
    }
}
