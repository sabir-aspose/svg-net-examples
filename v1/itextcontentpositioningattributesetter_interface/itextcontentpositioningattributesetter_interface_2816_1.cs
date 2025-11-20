using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Obtain a builder for a <text> element.
        //    The builder implements ITextContentPositioningAttributeSetter.
        var textBuilder = doc.RootElement
                             .CreateChildBuilder<SvgTextElement>();

        // 3. Cast the builder to the positioning‑setter interface.
        var setter = (ITextContentPositioningAttributeSetter)textBuilder;

        // 4. Set the text content (method defined in ITextContentSetter).
        //    setter.SetText("Hello Aspose.SVG!");

        // 5. Set the position (methods defined in IXYAttributeSetter).
        //    setter.SetX(50);
        //    setter.SetY(100);

        // 6. Finish building the element and add it to the document.
        setter.Build();

        // 7. Save the SVG file.
        doc.Save("text_positioning.svg");
    }
}
