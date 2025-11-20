using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder classes and extensions
using Aspose.Svg.Builder.Svg;      // for concrete element builders (e.g. SvgTextElementBuilder)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Add a <text> element to the root and set its content.
        //    SvgTextElementBuilder implements ISVGElementBuilder &
        //    ITextContentPositioningAttributeSetter, so the extension is available.
        SvgTextElementBuilder textBuilder = doc.Root()
                                                .AddText("Hello Aspose.SVG!");

        // 3. Force the text to occupy exactly 200 px (or any other unit you prefer).
        textBuilder.TextLength(200, LengthType.Px)   // ← the method we are demonstrating
                   .FontSize(24, LengthType.Px)    // optional – make the text readable
                   .Fill("darkblue");              // optional – colour the text

        // 4. Save the SVG file.
        doc.Save("TextLengthExample.svg");
    }
}
