using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        SvgDocument doc = new SvgDocument();
        doc.LoadSvg("input.svg");               // <-- replace with your file

        // Get the root <svg> element – it implements ICSS2Properties via its Style object
        SvgSvgElement root = doc.RootElement;

        // The Style property implements ICSS2Properties, so we can cast it
        ICSS2Properties css = (ICSS2Properties)root.Style;

        // Set the overflow handling to "hidden"
        css.Overflow = "hidden";

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Overflow set to 'hidden' and file saved.");
    }
}
