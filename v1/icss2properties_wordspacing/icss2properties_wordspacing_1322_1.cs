using Aspose.Svg;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an SVG document (the usual way in Aspose.SVG)
        SvgDocument doc = new SvgDocument("input.svg");

        // Find a <text> element – for the example we assume the first one.
        // In real code you would locate the element you need (by id, tag, etc.).
        var textElement = doc.RootElement.GetElementsByTagName("text")[0];

        // The Style property of an SVG element implements ICSS2Properties.
        ICSS2Properties style = (ICSS2Properties)textElement.Style;

        // Set the word‑spacing to 8 pixels.
        style.WordSpacing = "8px";

        // Save the modified SVG.
        doc.Save("output.svg");
    }
}
