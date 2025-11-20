using Aspose.Svg;
using Aspose.Svg.Builder;          // for the fluent LengthAdjust extension
using Aspose.Svg.Builder.Enums;   // contains the LengthAdjust enum

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <text> element and set its length‑adjust mode to “spacing”
        //    (the builder returns a TextElementBuilder that implements
        //     ITextContentPositioningAttributeSetter, so the extension works)
        doc.RootElement()
           .AddText("Aspose.SVG demo")
           .TextLength(200)                     // desired total length (px)
           .LengthAdjust(LengthAdjust.Spacing)  // <-- uses the enum value
           .Build();                            // finalises the element

        // 3. Save the SVG – the generated <text> will contain:
        //    lengthAdjust="spacing" textLength="200"
        doc.Save("lengthAdjust_spacing.svg");
    }
}
