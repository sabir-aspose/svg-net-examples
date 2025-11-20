using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");   // replace with your file

        // 2. Get an element that supports CSS2 properties.
        //    Most SVG elements (e.g. <rect>, <g>, the root <svg>) implement ICSS2Properties.
        //    Here we use the root element.
        var root = doc.RootElement as ICSS2Properties;
        if (root == null)
        {
            Console.WriteLine("Root element does not implement ICSS2Properties.");
            return;
        }

        // 3. Read the current background‑position (if any)
        Console.WriteLine("Current background‑position: " + root.BackgroundPosition);

        // 4. Set a new background‑position value
        //    Syntax follows the CSS2 specification, e.g. "center top" or "10px 20px".
        root.BackgroundPosition = "center top";

        // 5. Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Background‑position updated and saved to output.svg");
    }
}
