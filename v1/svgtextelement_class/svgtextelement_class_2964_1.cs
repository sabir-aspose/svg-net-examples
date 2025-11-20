using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <text> element.
        var textBuilder = new SVGTextElementBuilder();

        // 3. Set a few common attributes via the Configurations object.
        // (The exact properties are not listed in the docs, but they are
        //  accessible through Configurations – e.g. X, Y, FontSize, Fill.)
        textBuilder.Configurations.X = new SVGLength { Value = 50 };
        textBuilder.Configurations.Y = new SVGLength { Value = 80 };
        textBuilder.Configurations.FontSize = new SVGLength { Value = 24 };
        textBuilder.Configurations.Fill = "darkblue";

        // 4. (Optional) Add an <a> child so part of the text becomes a hyperlink.
        textBuilder.AddA(a =>
        {
            a.Configurations.Href = "https://example.com";
            a.AddText("Click here");
        });

        // 5. Add plain text directly to the <text> element.
        // The builder exposes a method to add raw text – here we use the
        // generic AddText method that exists on the underlying element.
        // (If not available, you would set the TextContent property via Configurations.)
        textBuilder.AddText(" – welcome to Aspose.SVG!");

        // 6. Insert the built <text> node into the document root.
        SVGTextElement textElement = textBuilder.Build();
        doc.Root.AppendChild(textElement);

        // 7. Save the SVG file (the Save method is part of SVGDocument).
        doc.Save("minimal_text.svg");
    }
}
