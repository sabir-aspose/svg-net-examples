using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SvgDocument();

        // 2. Create a rectangle that will receive a background image
        var rect = new SvgRect(doc)
        {
            X      = new SvgLength(20),
            Y      = new SvgLength(20),
            Width  = new SvgLength(200),
            Height = new SvgLength(100)
        };

        // 3. Set the CSS background‑image via ICSS2Properties
        if (rect is ICSS2Properties cssProps)
        {
            // CSS syntax – you can also use local file paths or data‑uri strings
            cssProps.BackgroundImage = "url('https://example.com/pattern.png')";
        }

        // 4. Add the rectangle to the SVG root
        doc.RootElement.AppendChild(rect);

        // 5. Save the result
        doc.Save("output.svg");
    }
}
