using System;
using Aspose.Svg;                     // core SVG classes
using Aspose.Svg.Builder;            // contains the Spacing enum

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Create a <text> element
        var text = svgDoc.CreateElement("text");
        text.SetAttribute("x", "20");
        text.SetAttribute("y", "40");
        text.TextContent = "Hello Aspose.SVG";

        // 3. Apply the spacing behaviour – Normal is the only option now
        //    (the enum value is converted to the string expected by the attribute)
        text.SetAttribute("spacing", Spacing.Normal.ToString().ToLower());

        // 4. Add the text element to the root <svg>
        svgDoc.Root.AppendChild(text);

        // 5. Save the SVG file
        svgDoc.Save("spacing_example.svg");
        Console.WriteLine("SVG saved.");
    }
}
