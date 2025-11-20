using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Dom;              // SVG DOM classes
using Aspose.Svg.Dom.Svg;          // specific SVG element classes
using Aspose.Svg.Dom.Svg.Enums;    // BaseLineShift, LengthType

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build a <text> element with a baseline shift.
        //    The builder implements IAttributeSetter / IPresentationAttributeSetter,
        //    therefore the BaselineShift extension is available.
        var textBuilder = new SvgTextElementBuilder(doc)
            .Text("Baseline‑shifted")
            .X(20)                     // horizontal position
            .Y(60)                     // vertical baseline position
            // 3. Shift the baseline down by 0.5 em (pre‑defined enum value)
            .BaselineShift(BaseLineShift.Sub)
            // 4. (optional) you could also use the numeric overload:
            // .BaselineShift(-5, LengthType.Px)
            .Build();                  // creates the actual SvgTextElement

        // 5. Add the built element to the document root.
        doc.RootElement.AppendChild(textBuilder);

        // 6. Save the SVG file.
        doc.Save("baseline-shift.svg");
    }
}
