using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create a Unit that holds the value 500 and the unit type "milliseconds".
        Unit duration = new Unit(500, UnitType.Ms);

        // 2. Verify the unit type.
        Console.WriteLine($"Value: {duration.Value}  UnitType: {duration.UnitType}");

        // 3. (Optional) Apply the unit to an SVG animation attribute.
        //    Here we create a simple SVG document with a rectangle that fades out
        //    after 500 ms using the <animate> element.
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        doc.Root.AppendChild(rect);

        var animate = doc.CreateElement("animate");
        animate.SetAttribute("attributeName", "opacity");
        animate.SetAttribute("from", "1");
        animate.SetAttribute("to", "0");
        // Use the Unit we created – the library converts it to the string "500ms".
        animate.SetAttribute("dur", duration.ToString());
        rect.AppendChild(animate);

        // Save the SVG (or display it in any way you need).
        doc.Save("example.svg");
        Console.WriteLine("SVG saved as example.svg");
    }
}
