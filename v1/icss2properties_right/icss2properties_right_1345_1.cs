using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG file (any SVG will do)
        var doc = new SvgDocument("sample.svg");

        // Get the first element that supports CSS2 properties.
        // Most SVG DOM elements (e.g., <rect>, <text>, <g>) implement ICSS2Properties.
        SvgElement element = doc.RootElement;               // root <svg> element
        var cssProps = element as ICSS2Properties;          // cast to the CSS2 interface

        if (cssProps != null)
        {
            // Read the current value (if any)
            Console.WriteLine($"Original right: {cssProps.Right}");

            // Set a new right offset – the same syntax you would use in CSS.
            cssProps.Right = "30px";

            Console.WriteLine($"Updated right: {cssProps.Right}");
        }

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
