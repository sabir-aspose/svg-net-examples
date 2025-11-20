using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // ICSS2Properties lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("input.svg");

        // 2. Pick an element that supports CSS2 properties.
        //    Here we use the root <svg> element, but any element works.
        var root = doc.RootElement;

        // 3. Cast the element to ICSS2Properties to manipulate CSS2 values.
        if (root is ICSS2Properties cssProps)
        {
            // 4. Set the background using the CSS shorthand syntax.
            //    Example: solid red background.
            cssProps.Background = "red";

            // 5. (Optional) read it back
            Console.WriteLine("Background set to: " + cssProps.Background);
        }

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
