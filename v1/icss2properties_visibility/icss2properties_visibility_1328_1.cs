using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Add a simple rectangle that we will hide later.
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "40");
        rect.SetAttribute("fill", "steelblue");
        doc.Root.AppendChild(rect);

        // 3. Obtain the style declaration of the rectangle.
        //    The Style property implements ICSSStyleDeclaration,
        //    which in turn implements ICSS2Properties.
        ICSSStyleDeclaration style = rect.Style;

        // 4. Change the CSS visibility using the Visibility property.
        style.Visibility = "hidden";   // other options: "visible", "collapse"

        // 5. Save the SVG – the rectangle will not be drawn.
        doc.Save("output.svg");
    }
}
