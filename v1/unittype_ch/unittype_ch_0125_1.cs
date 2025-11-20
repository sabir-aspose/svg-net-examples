using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a LengthOrAuto value expressed in "ch" units
        var size = new LengthOrAuto();          // default ctor
        size.Length = 5;                         // numeric part
        size.UnitType = UnitType.Ch;             // <-- use UnitType.Ch

        Console.WriteLine($"Length = {size.Length}");
        Console.WriteLine($"Unit   = {size.UnitType}");   // prints "ch"

        // 2️⃣ Simple check – the unit really is "ch"
        if (size.UnitType == UnitType.Ch)
            Console.WriteLine("The unit is 'ch' (width of the character \"0\").");

        // 3️⃣ Build an SVG document and use the same unit in an attribute
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");

        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        // Width and height expressed with the "ch" unit
        rect.SetAttribute("width",  "5ch");
        rect.SetAttribute("height", "2ch");
        rect.SetAttribute("fill",  "lightblue");

        doc.RootElement.AppendChild(rect);

        // Save the SVG – you will see the "5ch" and "2ch" values in the file
        doc.Save("example_ch.svg");
        Console.WriteLine("SVG saved as 'example_ch.svg'.");
    }
}
