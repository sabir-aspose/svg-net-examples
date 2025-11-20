using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a rectangle that we will give a cue‑before value.
        SvgElement rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "steelblue");

        // 3. The element’s style implements ICSS2Properties.
        //    Cast the style to the interface and set CueBefore.
        ICSS2Properties css = (ICSS2Properties)rect.Style;
        css.CueBefore = "url('click.wav')";   // play click.wav before the element is spoken

        // 4. Append the rectangle to the SVG root and save.
        doc.RootElement.AppendChild(rect);
        doc.Save("CueBeforeExample.svg");
    }
}
