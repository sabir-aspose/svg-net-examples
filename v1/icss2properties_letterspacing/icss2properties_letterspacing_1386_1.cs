using Aspose.Svg;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        SvgDocument doc = new SvgDocument("input.svg");

        // 2. Find the element whose text you want to affect.
        //    Here we simply take the first <text> element.
        var textElement = doc.RootElement.GetElementsByTagName("text")[0];

        // 3. The element’s style implements ICSS2Properties.
        //    Cast it to the interface so we can set LetterSpacing.
        ICSS2Properties style = (ICSS2Properties)textElement.Style;

        // 4. Set the desired spacing – any valid CSS length value.
        style.LetterSpacing = "0.2em";   // increase space between characters

        // 5. Save the modified SVG.
        doc.Save("output.svg");
    }
}
