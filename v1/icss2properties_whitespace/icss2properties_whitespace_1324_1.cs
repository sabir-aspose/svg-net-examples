using System;
using Aspose.Svg;                     // Core SVG API
using Aspose.Svg.Dom;                 // DOM classes
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file)
        SvgDocument doc = new SvgDocument("input.svg");

        // 2. Find a <text> element – here we assume it has id="title"
        SvgElement textElem = doc.GetElementById("title");

        // 3. The element’s style implements ICSS2Properties
        ICSS2Properties style = (ICSS2Properties)textElem.Style;

        // 4. Read the current white‑space handling
        Console.WriteLine($"Original white-space: {style.WhiteSpace}");

        // 5. Change it – preserve all spaces and line‑feeds
        style.WhiteSpace = "pre";

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
