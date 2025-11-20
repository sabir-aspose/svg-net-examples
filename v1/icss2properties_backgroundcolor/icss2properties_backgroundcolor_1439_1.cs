using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // DOM classes (SvgDocument, SvgElement, …)
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new document)
        var doc = new SvgDocument("input.svg");

        // 2. Find the element whose background we want to change.
        //    Here we simply take the first <rect> element as an example.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SvgElement;
        if (rect == null) return;

        // 3. The element’s style object implements ICSS2Properties.
        //    Cast it so we can access the BackgroundColor property.
        var cssProps = rect.Style as ICSS2Properties;
        if (cssProps == null) return;

        // 4. Read the current background‑color (may be empty if not set)
        Console.WriteLine("Current background‑color: " + cssProps.BackgroundColor);

        // 5. Assign a new background colour.
        cssProps.BackgroundColor = "rgba(0,128,255,0.3)";   // semi‑transparent blue

        // 6. Save the modified SVG.
        doc.Save("output.svg");
    }
}
