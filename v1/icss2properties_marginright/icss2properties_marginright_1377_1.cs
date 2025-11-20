using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;   // contains ICSS2Properties

class Program
{
    static void Main()
    {
        // Load an SVG file (or create a new one)
        SvgDocument doc = new SvgDocument("input.svg");

        // Get the first <rect> element (any element works)
        SvgRectElement rect = doc.RootElement.GetElementsByTagName("rect")[0] as SvgRectElement;

        // The Style property implements ICSS2Properties
        if (rect?.Style is ICSS2Properties cssProps)
        {
            // Read the current margin‑right
            Console.WriteLine("Original margin‑right: " + cssProps.MarginRight);

            // Set a new right‑margin
            cssProps.MarginRight = "20px";

            Console.WriteLine("Updated margin‑right: " + cssProps.MarginRight);
        }

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
