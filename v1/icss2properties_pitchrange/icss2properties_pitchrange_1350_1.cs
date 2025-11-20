using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();

        // 2. Create a simple <text> element that will be spoken.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "10");
        text.SetAttribute("y", "30");
        text.TextContent = "Hello, world!";

        // 3. The style object of the element implements ICSS2Properties.
        //    Cast it to the interface so we can set the pitch‑range.
        if (text.Style is ICSS2Properties css2)
        {
            // Set the CSS2 pitch‑range (e.g., "50%" – 50 percent of the default range)
            css2.PitchRange = "50%";
        }

        // 4. Add the element to the document and save.
        doc.RootElement.AppendChild(text);
        doc.Save("output.svg");
        Console.WriteLine("SVG saved with pitch‑range set.");
    }
}
