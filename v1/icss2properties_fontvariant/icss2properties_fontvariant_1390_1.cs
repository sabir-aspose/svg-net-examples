using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // DOM objects
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (or create a new one)
        var doc = new SvgDocument();
        var root = doc.RootElement;               // <svg> element

        // 2. Add a simple text element
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "40");
        text.TextContent = "Hello, Aspose.SVG!";
        root.AppendChild(text);

        // 3. The style object of the element implements ICSS2Properties.
        //    Cast it and set the font‑variant to small‑caps.
        if (text.Style is ICSS2Properties cssProps)
        {
            cssProps.FontVariant = "small-caps";   // ← the API we are demonstrating
        }

        // 4. Save the result
        doc.Save("output.svg");
        Console.WriteLine("SVG saved – text uses font‑variant: small-caps");
    }
}
