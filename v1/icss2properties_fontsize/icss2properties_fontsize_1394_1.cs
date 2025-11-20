using System;
using Aspose.Svg;                     // Core namespace
using Aspose.Svg.Dom;                // DOM classes
using Aspose.Svg.Dom.Css;            // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // 2. Find the element whose font size we want to change.
        //    Here we assume the element has id="title".
        var element = doc.GetElementById("title");

        // 3. The element implements ICSS2Properties – cast it.
        if (element is ICSS2Properties cssProps)
        {
            // 4. Read the current font‑size (optional)
            Console.WriteLine("Original font‑size: " + cssProps.FontSize);

            // 5. Set a new font‑size (any CSS‑valid value)
            cssProps.FontSize = "24px";

            Console.WriteLine("New font‑size set to: " + cssProps.FontSize);
        }

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
