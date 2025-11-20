using System;
using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.DataTypes;      // SVGNumber type

class Program
{
    static void Main()
    {
        // Load any SVG – we only need the root element to call CreateSVGNumber.
        // (The SVG file can be empty; the number is created outside the tree.)
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element.
        SVGSVGElement root = doc.RootElement;

        // 1️⃣ Create a fresh SVGNumber (value = 0).
        SVGNumber num = root.CreateSVGNumber();

        // 2️⃣ Change its value.
        num.Value = 42.5;

        // 3️⃣ Use it – here we just print it.
        Console.WriteLine($"Created SVGNumber: {num}");   // calls SVGNumber.ToString()
        Console.WriteLine($"Numeric value: {num.Value}");
    }
}
