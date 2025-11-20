using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SvgDocument();

        // 2. Add a rectangle with a width of 2 inches
        var rect = svgDoc.CreateElement("rect");
        // Use UnitType.In to express the width in inches
        rect.SetAttribute("width", new Unit(2, UnitType.In).ToString()); // "2in"
        rect.SetAttribute("height", "1in");          // any other unit works as a string
        rect.SetAttribute("fill", "steelblue");
        svgDoc.RootElement.AppendChild(rect);

        // 3. Read the width back and check its unit type
        var widthUnit = new Unit(rect.GetAttribute("width"));
        bool isInches = widthUnit.UnitType == UnitType.In;
        Console.WriteLine($"Width = {widthUnit.Value}{widthUnit.UnitType}  (Is inches? {isInches})");

        // 4. Save the SVG (optional)
        svgDoc.Save("rectangle.svg");
    }
}
