using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // fluent builders
using Aspose.Svg.Dom;              // document model
using Aspose.Svg.Dom.Css;          // LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a <text> element with the builder API.
        //    The builder implements IAttributeSetter & IPresentationAttributeSetter,
        //    so LetterSpacing can be applied.
        var textBuilder = doc.RootElement
            .CreateElement("text")               // <text>
            .SetAttribute("x", "20")             // position
            .SetAttribute("y", "50")
            .SetAttribute("font-size", "24px")   // visible size
            .LetterSpacing(2.5, LengthType.Px)   // ← increase spacing by 2.5 px
            .SetContent("Aspose.SVG");

        // 3. Append the built element to the SVG root.
        doc.RootElement.AppendChild(textBuilder.Element);

        // 4. Save the SVG file.
        doc.Save("letter-spacing.svg");
        Console.WriteLine("SVG saved – check letter-spacing.svg");
    }
}
