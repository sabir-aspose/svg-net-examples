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
        SvgText txt = new SvgText("Hello, world!");
        txt.SetAttribute("x", "10");
        txt.SetAttribute("y", "30");

        // 3. The <text> element implements ICSS2Properties, so we can set
        //    the speak‑punctuation property directly.
        //    Here we ask a speech engine to spell out the comma.
        txt.SpeakPunctuation = "spell-out";

        // 4. Append the element to the SVG root.
        doc.RootElement.AppendChild(txt);

        // 5. Save the SVG – a screen‑reader that respects CSS2 speech properties
        //    will now read “Hello comma world”.
        doc.Save("SpeakPunctuationExample.svg");
        Console.WriteLine("SVG saved.");
    }
}
