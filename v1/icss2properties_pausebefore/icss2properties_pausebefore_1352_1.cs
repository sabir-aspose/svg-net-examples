using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <text> element that we will make speakable
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "40");
        text.TextContent = "Hello, world!";
        doc.RootElement.AppendChild(text);

        // 3. The style object of the element implements ICSS2Properties.
        //    Cast it and set the pause‑before value.
        if (text.Style is ICSS2Properties cssProps)
        {
            // Insert a half‑second pause before the text is spoken
            cssProps.PauseBefore = "0.5s";
        }

        // 4. Save the SVG (optional – you can open it in a speech‑aware viewer)
        doc.Save("PauseBeforeExample.svg");
        Console.WriteLine("SVG saved with pause‑before = 0.5s");
    }
}
