using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Add a <text> element that we will control with the "speak" property
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello, world!";
        root.AppendChild(text);

        // 3. Obtain the CSS style object of the element.
        //    In Aspose.SVG the Style property implements ICSS2Properties.
        ICSS2Properties style = text.Style;

        // 4. Set the "speak" property – e.g., disable speech synthesis for this element
        style.Speak = "none";

        // 5. (Optional) read it back
        Console.WriteLine($"Speak value: {style.Speak}");

        // 6. Save the SVG to verify the generated style attribute
        doc.Save("output.svg");
    }
}
