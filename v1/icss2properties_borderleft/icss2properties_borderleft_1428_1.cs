using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Dom;            // DOM interfaces
using Aspose.Svg.Dom.Css;        // ICSS2Properties

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file (or create a new one)
        var doc = new SvgDocument("input.svg");

        // 2. Locate the element whose left border you want to change.
        //    For the purpose of this example we assume the first <rect> element.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0] as SvgElement;

        // 3. The element implements ICSS2Properties – cast it.
        var cssProps = rect as ICSS2Properties;
        if (cssProps == null)
            throw new InvalidOperationException("Element does not expose CSS2 properties.");

        // 4. Read the current border‑left value (optional)
        Console.WriteLine("Current border‑left: " + cssProps.BorderLeft);

        // 5. Set a new left border: 3 px solid blue
        cssProps.BorderLeft = "3px solid blue";

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
