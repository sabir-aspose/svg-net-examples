using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Create a new empty SVG document
        SvgDocument doc = new SvgDocument();

        // Add a simple rectangle to the document
        SvgRect rect = new SvgRect(doc)
        {
            Width  = "120",   // width of the rectangle
            Height = "60",    // height of the rectangle
            X      = "0",
            Y      = "0"
        };

        // The rectangle implements ICSS2Properties – cast to the interface
        if (rect is ICSS2Properties cssProps)
        {
            // Set the CSS 'bottom' property (e.g., position 30 px from the bottom of its container)
            cssProps.Bottom = "30px";
        }

        // Append the rectangle to the root <svg> element
        doc.RootElement.AppendChild(rect);

        // Save the SVG file – the generated file will contain the bottom style
        doc.Save("output.svg");
    }
}
