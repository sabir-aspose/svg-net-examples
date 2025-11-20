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

        // 2. Add a <text> element that will be spoken.
        SvgElement text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello, Aspose SVG!";

        // 3. Access the element's CSS style (implements ICSS2Properties)
        //    and set the speech‑rate.
        ICSS2Properties css = (ICSS2Properties)text.Style;
        css.SpeechRate = "fast";          // possible values: x-slow … x-fast, percentages, etc.

        // 4. Append the element to the SVG root.
        doc.RootElement.AppendChild(text);

        // 5. Save the SVG – a speech‑enabled viewer will read the text at the
        //    speed defined above.
        doc.Save("SpeechRateExample.svg");

        Console.WriteLine("SVG saved – open it with a speech‑aware viewer to hear the effect.");
    }
}
