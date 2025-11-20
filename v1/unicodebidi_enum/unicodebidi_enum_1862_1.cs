using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // SVG DOM objects
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface
using Aspose.Svg.Builder;             // UnicodeBidi enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Add a <text> element that contains right‑to‑left Arabic text.
        var text = doc.CreateElement("text");
        text.TextContent = "مرحبا بالعالم";

        // 3. Set the CSS unicode‑bidi property using the enum.
        //    The enum value is converted to its string representation.
        var css = (ICSS2Properties)text.Style;
        css.UnicodeBidi = UnicodeBidi.Isolate.ToString();   // results in "Isolate"

        // 4. Append the element to the root and save the SVG.
        doc.RootElement.AppendChild(text);
        doc.Save("bidi_example.svg");
    }
}
