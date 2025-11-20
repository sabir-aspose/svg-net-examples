using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a <text> element at position (50,80) with the text “Hello”
        var textBuilder = new SVGTextElementBuilder()
            .AddA(a =>                     // add an <a> (hyperlink) inside the text
            {
                a.Href = "https://example.com";
                a.AddText("Hello");       // the linked text
            });

        // 3. Append the built <text> element to the root <svg>
        doc.Root.AppendChild(textBuilder.Build());

        // 4. Save the SVG file
        doc.Save("TextWithLink.svg");
    }
}
