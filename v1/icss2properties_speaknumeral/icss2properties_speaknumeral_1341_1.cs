using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var svgDoc = new SVGDocument();

        // 2. Add a <text> element that will contain a number
        var text = (SVGTextElement)svgDoc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "12345";

        // 3. Access the CSS style of the element.
        //    The Style object implements ICSS2Properties, so we can set SpeakNumeral.
        var style = text.Style;                 // CssStyleDeclaration
        var css2 = (ICSS2Properties)style;      // cast to the CSS‑2 interface
        css2.SpeakNumeral = "digits";           // numbers will be spoken as separate digits

        // 4. Append the element to the SVG root and save the file
        svgDoc.RootElement.AppendChild(text);
        svgDoc.Save("SpeakNumeralExample.svg");

        Console.WriteLine("SVG created – the <text> element has SpeakNumeral='digits'.");
    }
}
