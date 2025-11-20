using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        SvgDocument doc = new SvgDocument();

        // 2. Add a simple rectangle that we will style.
        SvgRect rect = new SvgRect(doc)
        {
            X = "20", Y = "20",
            Width = "150", Height = "80"
        };
        doc.RootNode.AppendChild(rect);

        // 3. The Style property of any SVG element implements ICSS2Properties.
        //    Cast it to the interface and set the margin shorthand.
        ICSS2Properties style = (ICSS2Properties)rect.Style;
        style.Margin = "10px 20px";   // top/bottom = 10px, left/right = 20px

        // 4. Save the SVG – the generated file will contain the margin declaration.
        doc.Save("margin_example.svg");
        Console.WriteLine("SVG saved with margin set via ICSS2Properties.Margin.");
    }
}
