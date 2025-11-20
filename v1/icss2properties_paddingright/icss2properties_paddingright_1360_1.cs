using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // DOM types
using Aspose.Svg.Dom.Css;             // ICSS2Properties interface

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. The root <svg> element implements ICSS2Properties
        if (doc.RootElement is ICSS2Properties cssProps)
        {
            // 3. Read the current padding‑right (may be empty)
            Console.WriteLine("Original padding‑right: " + cssProps.PaddingRight);

            // 4. Set a new right padding value
            cssProps.PaddingRight = "20px";

            Console.WriteLine("New padding‑right set to: " + cssProps.PaddingRight);
        }

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
