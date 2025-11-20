using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (or load an existing one)
        var doc = new SvgDocument();

        // 2. Add a simple <text> element that a screen‑reader would speak
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello, world!";
        doc.RootElement.AppendChild(text);

        // 3. The Style object of any SVG element implements ICSS2Properties.
        //    Cast the style to the interface and set the pause‑after value.
        if (text.Style is ICSS2Properties cssProps)
        {
            // Insert a 1.5‑second pause after this text is spoken
            cssProps.PauseAfter = "1.5s";
        }

        // 4. Save the SVG – the pause‑after attribute will be written as a CSS rule
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with pause-after = 1.5s");
    }
}
