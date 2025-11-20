using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a <text> element that will be spoken.
        SvgText txt = new SvgText("Hello, Aspose.SVG!");
        doc.RootElement.AppendChild(txt);

        // 3. The Style object of an SVG element implements ICSS2Properties.
        //    Cast it and set the voice‑family.
        ICSS2Properties css = (ICSS2Properties)txt.Style;
        css.VoiceFamily = "female";

        // 4. Save the SVG – a screen‑reader will now use a female voice for this text.
        doc.Save("VoiceFamilyExample.svg");
    }
}
