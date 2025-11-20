using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builders and extension methods
using Aspose.Svg.Dom;              // SVG DOM classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build a <text> element with the builder API.
        //    The concrete builder type (SvgTextElementBuilder) implements
        //    ISVGElementBuilder and ITextContentPositioningAttributeSetter,
        //    therefore the Rotate extension is available.
        var textBuilder = new SvgTextElementBuilder()
            .Content("ABC")                     // the text to display
            .X(50)                               // x‑position
            .Y(100)                              // y‑position
            .Rotate(0, 45, 90);                  // rotate each character

        // 3. Append the built element to the document.
        doc.RootElement.AppendChild(textBuilder.Build());

        // 4. Save the SVG file (or stream) – just to see the result.
        doc.Save("rotated-text.svg");
    }
}
