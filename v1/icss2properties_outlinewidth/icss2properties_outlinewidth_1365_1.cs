using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;          // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Pick an element whose outline we want to change.
        //    Here we use the root <svg> element for simplicity.
        var root = doc.RootElement;

        // 3. The style object of an element implements ICSS2Properties.
        //    Cast it to the interface so we can set CSS2 properties.
        if (root.Style is ICSS2Properties css)
        {
            // 4. Set the outline‑width – any valid CSS value works.
            css.OutlineWidth = "4px";          // thick outline
            css.OutlineStyle = "solid";        // optional – makes the outline visible
            css.Outline = "solid 4px red";     // shorthand (also works)
        }

        // 5. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Outline width applied and file saved.");
    }
}
